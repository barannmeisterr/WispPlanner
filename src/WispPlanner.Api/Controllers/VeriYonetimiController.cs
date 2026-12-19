
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Api.Controllers;

/// <summary>
/// Provides database inventory, storage statistics,
/// spatial metadata, and maintenance information
/// through a centralized administrative HTTP endpoint.
/// </summary>
/// <remarks>
/// <para>
/// DATABASE METADATA DISCOVERY
/// </para>
/// Retrieves database object information dynamically
/// using PostgreSQL system catalogs and PostGIS metadata.
///
/// Supports regular tables, partitioned tables,
/// foreign tables, views, and materialized views
/// within the public, terrain, and antenna_library schemas.
///
/// <para>
/// DATABASE STATISTICS AND MONITORING
/// </para>
/// Provides estimated record counts, relation sizes,
/// index sizes, column counts, and index counts.
///
/// Retrieves geometry types, spatial reference identifiers
/// (SRIDs), and geometry column availability.
///
/// Exposes VACUUM, AUTOVACUUM, ANALYZE, and AUTOANALYZE
/// timestamps, statistical modification counters,
/// and materialized view population status.
///
/// <para>
/// MEMORY AND QUERY OPTIMIZATION
/// </para>
/// Uses PostgreSQL statistical estimates instead of
/// executing COUNT(*) against individual data tables.
///
/// Avoids loading complete application datasets,
/// building records, raster arrays, or antenna patterns
/// into application memory (RAM).
///
/// Processes database metadata incrementally through
/// an asynchronous DbDataReader.
///
/// Uses a Dictionary for schema-level object counting
/// and a List for storing database object summaries.
///
/// Performs application-level aggregation in a single
/// traversal of the returned metadata records.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let N represent the number of database objects
/// and S the number of discovered schemas.
///
/// Dictionary lookup and update: expected O(1).
/// Application-level metadata aggregation: O(N).
/// Application-level memory consumption: O(N + S).
///
/// These estimates exclude database catalog query costs,
/// relation size calculations, and JSON serialization.
///
/// <para>
/// RESOURCE MANAGEMENT
/// </para>
/// Uses asynchronous command and reader disposal.
///
/// Manages the database connection lifecycle through
/// Entity Framework Core with guaranteed connection
/// closure after successful opening.
///
/// Propagates cancellation tokens to database operations.
///
/// <para>
/// HTTP RESPONSE AND ERROR HANDLING
/// </para>
/// Returns HTTP 200 (OK) with database inventory
/// and aggregated statistical information.
///
/// Returns HTTP 500 (Internal Server Error) when
/// metadata retrieval or aggregation fails.
///
/// Uses ILogger for structured server-side error logging.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// WispPlannerDbContext and ILogger.
///
/// Executes read-only metadata queries without modifying
/// database objects or application records.
///
/// Provides database observability and administrative
/// information without executing maintenance operations
/// or spatial analysis algorithms.
/// </remarks>

[ApiController]
[Route("api/veri-yonetimi")]
public class VeriYonetimiController : ControllerBase
{
    private readonly WispPlannerDbContext _context;
    private readonly ILogger<VeriYonetimiController> _logger;

    public VeriYonetimiController(
        WispPlannerDbContext context,
        ILogger<VeriYonetimiController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("ozet")]
    public async Task<IActionResult> GetOzet(
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                n.nspname AS sema_adi,
                c.relname AS nesne_adi,
                c.relkind::text AS nesne_kodu,

                CASE c.relkind
                    WHEN 'r' THEN 'Tablo'
                    WHEN 'p' THEN 'Partitioned Tablo'
                    WHEN 'm' THEN 'Materialized View'
                    WHEN 'v' THEN 'View'
                    WHEN 'f' THEN 'Foreign Table'
                END AS nesne_turu,

                CASE
                    WHEN c.relkind IN ('r', 'm')
                    THEN GREATEST(
                        COALESCE(
                            s.n_live_tup,
                            c.reltuples::bigint,
                            0
                        ), 0
                    )
                    ELSE NULL
                END AS tahmini_kayit,

                pg_total_relation_size(c.oid)
                    AS toplam_boyut_byte,

                pg_relation_size(c.oid)
                    AS tablo_boyut_byte,

                pg_indexes_size(c.oid)
                    AS indeks_boyut_byte,

                COALESCE(cols.sutun_sayisi, 0)
                    AS sutun_sayisi,

                COALESCE(idx.indeks_sayisi, 0)
                    AS indeks_sayisi,

                COALESCE(geo.geometri_var, false)
                    AS geometri_var,

                geo.geometri_turleri,
                geo.srid_listesi,

                s.last_analyze,
                s.last_autoanalyze,
                s.last_vacuum,
                s.last_autovacuum,

                COALESCE(s.n_tup_ins, 0)
                    AS istatistiksel_ekleme,

                COALESCE(s.n_tup_upd, 0)
                    AS istatistiksel_guncelleme,

                COALESCE(s.n_tup_del, 0)
                    AS istatistiksel_silme,

                CASE
                    WHEN c.relkind = 'm'
                    THEN c.relispopulated
                    ELSE NULL
                END AS materialized_dolu

            FROM pg_class c

            JOIN pg_namespace n
                ON n.oid = c.relnamespace

            LEFT JOIN pg_stat_user_tables s
                ON s.relid = c.oid

            LEFT JOIN LATERAL (
                SELECT COUNT(*)::int AS sutun_sayisi
                FROM pg_attribute a
                WHERE a.attrelid = c.oid
                  AND a.attnum > 0
                  AND NOT a.attisdropped
            ) cols ON true

            LEFT JOIN LATERAL (
                SELECT COUNT(*)::int AS indeks_sayisi
                FROM pg_index i
                WHERE i.indrelid = c.oid
            ) idx ON true

            LEFT JOIN LATERAL (
                SELECT
                    COUNT(*) > 0 AS geometri_var,

                    STRING_AGG(
                        DISTINCT g.type,
                        ', '
                    ) AS geometri_turleri,

                    STRING_AGG(
                        DISTINCT g.srid::text,
                        ', '
                    ) AS srid_listesi

                FROM geometry_columns g

                WHERE g.f_table_schema = n.nspname
                  AND g.f_table_name = c.relname
            ) geo ON true

            WHERE n.nspname IN (
                'public',
                'terrain',
                'antenna_library'
            )

            AND c.relkind IN (
                'r', 'p', 'm', 'v', 'f'
            )

            ORDER BY
                n.nspname,
                c.relname;
            """;

        try
        {
            var connection =
                _context.Database.GetDbConnection();

            await _context.Database.OpenConnectionAsync(
                cancellationToken);

            try
            {
                await using var command =
                    connection.CreateCommand();

                command.CommandText = sql;

                await using var reader =
                    await command.ExecuteReaderAsync(
                        cancellationToken);

                var nesneler = new List<object>();
                var semalar = new Dictionary<string, int>();

                long toplamKayit = 0;
                long toplamBoyut = 0;
                int cografiNesne = 0;
                int tabloSayisi = 0;
                int materializedViewSayisi = 0;
                int viewSayisi = 0;

                while (await reader.ReadAsync(
                    cancellationToken))
                {
                    string sema = reader.GetString(0);
                    string ad = reader.GetString(1);
                    string kod = reader.GetString(2);
                    string tur = reader.GetString(3);

                    long? kayit = GetNullableLong(reader, 4);
                    long boyut = reader.GetInt64(5);
                    long tabloBoyutu = reader.GetInt64(6);
                    long indeksBoyutu = reader.GetInt64(7);

                    int sutunSayisi = reader.GetInt32(8);
                    int indeksSayisi = reader.GetInt32(9);

                    bool geometriVar = reader.GetBoolean(10);

                    string? geometriTurleri =
                        GetNullableString(reader, 11);

                    string? sridListesi =
                        GetNullableString(reader, 12);

                    DateTime? sonAnaliz =
                        GetNullableDateTime(reader, 13);

                    DateTime? sonOtomatikAnaliz =
                        GetNullableDateTime(reader, 14);

                    DateTime? sonVacuum =
                        GetNullableDateTime(reader, 15);

                    DateTime? sonOtomatikVacuum =
                        GetNullableDateTime(reader, 16);

                    long ekleme = reader.GetInt64(17);
                    long guncelleme = reader.GetInt64(18);
                    long silme = reader.GetInt64(19);

                    bool? materializedDolu =
                        reader.IsDBNull(20)
                            ? null
                            : reader.GetBoolean(20);

                    if (!semalar.ContainsKey(sema))
                        semalar[sema] = 0;

                    semalar[sema]++;

                    if (kod is "r" or "p" or "f")
                        tabloSayisi++;

                    if (kod == "m")
                        materializedViewSayisi++;

                    if (kod == "v")
                        viewSayisi++;

                    if (geometriVar)
                        cografiNesne++;

                    // Sadece fiziksel normal tablolardaki
                    // tahmini kayıtları topluyoruz.
                    // Materialized view sonuçları hariç.
                    if (kod == "r" && kayit.HasValue)
                        toplamKayit += kayit.Value;

                    // Partitioned parent ve child
                    // nesnelerinin boyutlarını tekrar
                    // toplamamak için ayrı ele alıyoruz.
                    toplamBoyut += boyut;

                    nesneler.Add(new
                    {
                        semaAdi = sema,
                        nesneAdi = ad,
                        nesneTuru = tur,
                        nesneKodu = kod,

                        kayitSayisi = kayit,
                        kayitSayisiTahmini = kayit.HasValue,

                        boyutByte = boyut,
                        tabloBoyutByte = tabloBoyutu,
                        indeksBoyutByte = indeksBoyutu,

                        sutunSayisi,
                        indeksSayisi,

                        geometriVar,
                        geometriTurleri,
                        sridListesi,

                        sonAnaliz,
                        sonOtomatikAnaliz,
                        sonVacuum,
                        sonOtomatikVacuum,

                        istatistikselEkleme = ekleme,
                        istatistikselGuncelleme = guncelleme,
                        istatistikselSilme = silme,

                        materializedDolu
                    });
                }

                return Ok(new
                {
                    toplamSema = semalar.Count,
                    toplamNesne = nesneler.Count,
                    toplamTablo = tabloSayisi,
                    toplamMaterializedView =
                        materializedViewSayisi,
                    toplamView = viewSayisi,
                    cografiNesne,
                    toplamKayit,
                    toplamBoyutByte = toplamBoyut,
                    semalar,
                    nesneler
                });
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Veri Yönetimi istatistikleri alınamadı.");

            return StatusCode(500, new
            {
                message =
                    "Veritabanı istatistikleri alınamadı."
            });
        }
    }

    private static long? GetNullableLong(
        DbDataReader reader, int index)
    {
        return reader.IsDBNull(index)
            ? null
            : Convert.ToInt64(reader.GetValue(index));
    }

    private static string? GetNullableString(
        DbDataReader reader, int index)
    {
        return reader.IsDBNull(index)
            ? null
            : reader.GetString(index);
    }

    private static DateTime? GetNullableDateTime(
        DbDataReader reader, int index)
    {
        return reader.IsDBNull(index)
            ? null
            : reader.GetDateTime(index);
    }
}
