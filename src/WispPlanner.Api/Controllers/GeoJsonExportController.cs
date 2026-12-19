
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text;
using System.Text.Json;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Api.Controllers
{

    /// <summary>
    /// Provides memory-efficient GeoJSON export functionality
    /// for PostgreSQL/PostGIS spatial datasets through
    /// asynchronous HTTP response streaming.
    /// </summary>
    /// <remarks>
    /// <para>
    /// SPATIAL METADATA DISCOVERY
    /// </para>
    /// Dynamically discovers geometry columns using PostGIS
    /// metadata and PostgreSQL system catalogs.
    ///
    /// Supports spatial tables, partitioned tables,
    /// materialized views, and database views.
    ///
    /// Restricts export operations to explicitly allowed
    /// database schemas using a HashSet-based whitelist.
    ///
    /// <para>
    /// SQL INJECTION PREVENTION
    /// </para>
    /// Validates database object names against system catalogs
    /// before constructing dynamic SQL statements.
    ///
    /// Uses parameterized SQL queries and safely quoted
    /// PostgreSQL identifiers to prevent SQL injection.
    ///
    /// <para>
    /// GEOSPATIAL DATA CONVERSION
    /// </para>
    /// Transforms spatial geometries into EPSG:4326 (WGS 84)
    /// using PostGIS ST_Transform.
    ///
    /// Converts geometries into GeoJSON using ST_AsGeoJSON
    /// and serializes remaining row attributes as JSON properties.
    ///
    /// Excludes records containing null primary geometries.
    ///
    /// <para>
    /// STREAMING AND MEMORY OPTIMIZATION
    /// </para>
    /// Implements a streaming export architecture rather than
    /// loading the entire spatial dataset into application
    /// memory (RAM).
    ///
    /// Uses Npgsql SequentialAccess to process database
    /// records incrementally.
    ///
    /// Writes individual GeoJSON features directly into
    /// the HTTP response stream through a buffered StreamWriter.
    ///
    /// Avoids materializing the complete result set into
    /// collections or constructing an entire GeoJSON
    /// FeatureCollection in memory.
    ///
    /// Reduces peak RAM consumption and enables the export
    /// of large geographical datasets.
    ///
    /// Individual geometry and property values are still
    /// materialized in memory during row processing;
    /// therefore, the implementation is not zero-copy.
    ///
    /// <para>
    /// COMPUTATIONAL COMPLEXITY
    /// </para>
    /// Let N represent the number of exported records,
    /// S the total serialized data size, and M the maximum
    /// serialized size of an individual record.
    ///
    /// Schema whitelist lookup: expected O(1).
    /// Record traversal: O(N).
    /// Application-level serialization and streaming: O(S).
    /// Application-level working memory: O(M), excluding
    /// provider, network, and response buffering overhead.
    ///
    /// Database-side transformation and serialization costs
    /// depend on geometry complexity and attribute sizes.
    ///
    /// <para>
    /// RESOURCE MANAGEMENT
    /// </para>
    /// Uses asynchronous disposal to manage PostgreSQL
    /// connections, commands, data readers, and stream writers.
    ///
    /// Propagates cancellation tokens to database operations,
    /// row retrieval, and final stream flushing.
    ///
    /// Preserves the underlying HTTP response stream when
    /// disposing the StreamWriter.
    ///
    /// <para>
    /// HTTP RESPONSE AND ERROR HANDLING
    /// </para>
    /// Produces downloadable UTF-8 GeoJSON FeatureCollection
    /// files using the application/geo+json media type.
    ///
    /// Returns HTTP 400 (Bad Request) for invalid schema
    /// selections or missing geometry columns.
    ///
    /// Logs exceptions occurring during export streaming
    /// and aborts the HTTP connection when streaming fails.
    ///
    /// <para>
    /// ARCHITECTURAL RESPONSIBILITY
    /// </para>
    /// Uses direct Npgsql access to support incremental
    /// spatial data export without Entity Framework entity
    /// materialization or change tracking.
    ///
    /// Combines spatial metadata discovery, database-side
    /// GeoJSON conversion, and HTTP response streaming.
    ///
    /// Does not maintain a permanent in-memory dataset cache
    /// or perform application-level spatial analysis.
    /// </remarks>


    [ApiController]
    [Route("api/veri-yonetimi")]
    public class GeoJsonExportController : ControllerBase
    {
        private readonly WispPlannerDbContext _context;
        private readonly ILogger<GeoJsonExportController> _logger;

        public GeoJsonExportController(
            WispPlannerDbContext context,
            ILogger<GeoJsonExportController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("geojson")]
        public async Task ExportGeoJson(
            [FromQuery] string schema,
            [FromQuery] string table,
            CancellationToken cancellationToken)
        {
            // İzin verilen şemalar
            var allowedSchemas = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                "public",
                "terrain",
                "antenna_library"
            };

            if (string.IsNullOrWhiteSpace(schema) ||
                string.IsNullOrWhiteSpace(table) ||
                !allowedSchemas.Contains(schema))
            {
                Response.StatusCode = 400;
                await Response.WriteAsync(
                    "Geçersiz şema veya tablo.",
                    cancellationToken);
                return;
            }

            // SQL identifier güvenliği
            // Şema ve tablo isimleri yalnızca katalogdan
            // doğrulandıktan sonra SQL'e eklenir.
            await using var connection =
                new NpgsqlConnection(
                    _context.Database.GetConnectionString());

            await connection.OpenAsync(cancellationToken);

            const string metadataSql = """
                SELECT
                    g.f_geometry_column,
                    c.relkind::text
                FROM geometry_columns g
                JOIN pg_namespace n
                    ON n.nspname = g.f_table_schema
                JOIN pg_class c
                    ON c.relnamespace = n.oid
                   AND c.relname = g.f_table_name
                WHERE g.f_table_schema = @schema
                  AND g.f_table_name = @table
                  AND c.relkind IN ('r', 'p', 'm', 'v')
                ORDER BY g.f_geometry_column
                LIMIT 1;
                """;

            string? geometryColumn;

            await using (var metadataCommand =
                new NpgsqlCommand(metadataSql, connection))
            {
                metadataCommand.Parameters.AddWithValue(
                    "schema", schema);

                metadataCommand.Parameters.AddWithValue(
                    "table", table);

                geometryColumn = (string?)
                    await metadataCommand.ExecuteScalarAsync(
                        cancellationToken);
            }

            if (geometryColumn == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsync(
                    "Bu nesnede GeoJSON için uygun " +
                    "bir geometri sütunu bulunamadı.",
                    cancellationToken);
                return;
            }

            // PostgreSQL identifier'larını güvenli alıntıla

            // PostgreSQL identifier'larını güvenli biçimde alıntıla
            var commandBuilder = new NpgsqlCommandBuilder();

            string quotedSchema =
                commandBuilder.QuoteIdentifier(schema);

            string quotedTable =
                commandBuilder.QuoteIdentifier(table);

            string quotedGeometry =
                commandBuilder.QuoteIdentifier(geometryColumn);


            // Geometry dışındaki sütunları JSON properties
            // olarak döndür.
            string exportSql = $"""
                SELECT
                    ST_AsGeoJSON(
                        ST_Transform(
                            {quotedGeometry},
                            4326
                        )
                    ) AS geometry_json,

                    to_jsonb(t) - @geometryColumn
                        AS properties_json

                FROM {quotedSchema}.{quotedTable} AS t

                WHERE {quotedGeometry} IS NOT NULL;
                """;

            var fileName =
                $"{schema}_{table}.geojson";

            Response.ContentType =
                "application/geo+json; charset=utf-8";

            Response.Headers.ContentDisposition =
                $"attachment; filename=\"{fileName}\"";

            await using var writer =
                new StreamWriter(
                    Response.Body,
                    new UTF8Encoding(false),
                    leaveOpen: true);

            await writer.WriteAsync(
                "{\"type\":\"FeatureCollection\",\"features\":[");

            bool first = true;

            try
            {
                await using var command =
                    new NpgsqlCommand(exportSql, connection);

                command.Parameters.AddWithValue(
                    "geometryColumn", geometryColumn);

                // Büyük sonuç kümeleri için satır satır okuma
                await using var reader =
                    await command.ExecuteReaderAsync(
                        System.Data.CommandBehavior.SequentialAccess,
                        cancellationToken);

                while (await reader.ReadAsync(
                    cancellationToken))
                {
                    if (!first)
                    {
                        await writer.WriteAsync(",");
                    }

                    first = false;

                    string geometry =
                        reader.GetString(0);

                    string properties =
                        reader.GetFieldValue<JsonElement>(1)
                            .GetRawText();

                    await writer.WriteAsync(
                        "{\"type\":\"Feature\",\"geometry\":");

                    await writer.WriteAsync(geometry);

                    await writer.WriteAsync(
                        ",\"properties\":");

                    await writer.WriteAsync(properties);

                    await writer.WriteAsync("}");
                }

                await writer.WriteAsync("]}");

                await writer.FlushAsync(
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GeoJSON dışa aktarma hatası: {Schema}.{Table}",
                    schema,
                    table);

                // Akış başladıktan sonra HTTP durum kodunu
                // değiştiremeyiz; bağlantıyı sonlandır.
                HttpContext.Abort();
            }
        }
    }
}
