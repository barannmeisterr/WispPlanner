
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using WispPlanner.Application.DTOs.Optimization;
using WispPlanner.Application.Interfaces;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Infrastructure.Repositories;
/// <summary>
/// Provides geospatial data access operations required for POP site
/// analysis, sector optimization, and automatic antenna selection.
/// </summary>
/// <remarks>
/// Retrieves persistent POP candidate information, geographical
/// coordinates, terrain elevation, measured structure height,
/// and antenna mounting height from PostgreSQL/PostGIS.
///
/// Retrieves surrounding building address records within a
/// configurable geographical analysis radius.
///
/// Uses PostGIS spatial operations to calculate geographical
/// distances and azimuth angles between the selected POP
/// location and surrounding buildings.
///
/// Applies bounding-box filtering and geographical distance
/// constraints to restrict building retrieval to the
/// specified analysis region.
///
/// Provides building-specific elevation information required
/// for three-dimensional radio link distance calculations.
///
/// Geographical distances are expressed in meters, azimuth
/// angles in degrees, and elevation values in meters.
///
/// Uses parameterized SQL queries through Npgsql to retrieve
/// spatial and relational data independently of application-level
/// optimization algorithms.
///
/// Supplies the geographical input required by automatic sector
/// optimization, directional antenna gain evaluation, free-space
/// path loss calculations, and RF link budget analysis.
///
/// Does not directly perform antenna optimization, radio propagation
/// calculations, line-of-sight analysis, or Fresnel zone evaluation.
///
/// Maintains separation between database-side spatial processing
/// and application-side mathematical modeling, radio frequency
/// calculations, and optimization logic.
/// </remarks>
public sealed class PopOptimizationRepository
    : IPopOptimizationRepository
{
    private readonly WispPlannerDbContext _context;

    public PopOptimizationRepository(
        WispPlannerDbContext context)
    {
        _context = context;
    }

    private NpgsqlConnection CreateConnection()
    {
        string connectionString =
            _context.Database.GetConnectionString()
            ?? throw new InvalidOperationException(
                "PostgreSQL bağlantısı bulunamadı.");

        return new NpgsqlConnection(connectionString);
    }

    public async Task<PopOptimizationSiteDto?> GetPopAsync(
        Guid popId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id,
                name,
                ST_X(geometry) AS longitude,
                ST_Y(geometry) AS latitude,
                gem15_dtm,
                olculen_yapi_yuksekligi,
                anten_yuksekligi
            FROM public.pop_adaylari
            WHERE id = @popId;
            """;

        await using var connection = CreateConnection();

        await connection.OpenAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.Add(
            "popId",
            NpgsqlDbType.Uuid
        ).Value = popId;

        await using var reader =
            await command.ExecuteReaderAsync(
                cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;


        return new PopOptimizationSiteDto(
            Id: reader.GetGuid(0),
            Name: reader.GetString(1),
            Longitude: reader.GetDouble(2),
            Latitude: reader.GetDouble(3),
            GroundElevationMeters:
                ReadNullableDouble(reader, 4),
            MeasuredBuildingHeightMeters:
                ReadNullableDouble(reader, 5),
            AntennaHeightMeters:
                ReadNullableDouble(reader, 6)
        );

    }

    public async Task<IReadOnlyList<OptimizationBuildingDto>>
        GetNearbyBuildingsAsync(
            Guid popId,
            double radiusMeters,
            CancellationToken cancellationToken = default)
    {
        if (!double.IsFinite(radiusMeters) ||
            radiusMeters <= 0 ||
            radiusMeters > 30000)
        {
            throw new ArgumentOutOfRangeException(
                nameof(radiusMeters));
        }

        const string sql = """
    WITH pop AS (
        SELECT geometry AS geom
        FROM public.pop_adaylari
        WHERE id = @popId
    ),
    nearby AS (
        SELECT
            b.id,
            b.yol_id,
            b.mahalle_id,
            b.geometry,
            b.gem15_dtm,
            b.gem15_ndsm_p95,
            b.gem15_dsm_p95,
            p.geom AS pop_geom
        FROM pop p
        JOIN public.binalar b
          ON b.geometry && ST_Envelope(
              ST_Buffer(
                  p.geom::geography,
                  @radiusMeters
              )::geometry
          )
        WHERE b.geometry IS NOT NULL
    )
    SELECT
        b.id,
        b.yol_id,
        b.mahalle_id,
        ST_X(b.geometry) AS longitude,
        ST_Y(b.geometry) AS latitude,
        ST_Distance(
            b.pop_geom::geography,
            b.geometry::geography
        ) AS distance_meters,
        DEGREES(
            ST_Azimuth(
                b.pop_geom::geography,
                b.geometry::geography
            )
        ) AS azimuth_degrees,
        b.gem15_dtm,
        b.gem15_ndsm_p95,
        b.gem15_dsm_p95
    FROM nearby b
    WHERE ST_DWithin(
        b.pop_geom::geography,
        b.geometry::geography,
        @radiusMeters
    )
    AND NOT ST_Equals(
        b.geometry,
        b.pop_geom
    )
    ORDER BY distance_meters;
    """;

        var buildings =
            new List<OptimizationBuildingDto>();

        await using var connection = CreateConnection();

        await connection.OpenAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.Add(
            "popId",
            NpgsqlDbType.Uuid
        ).Value = popId;

        command.Parameters.Add(
            "radiusMeters",
            NpgsqlDbType.Double
        ).Value = radiusMeters;

        await using var reader =
            await command.ExecuteReaderAsync(
                cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            buildings.Add(
                new OptimizationBuildingDto(
                    Id: reader.GetGuid(0),
                    RoadId: reader.GetGuid(1),
                    NeighborhoodId: reader.GetGuid(2),
                    Longitude: reader.GetDouble(3),
                    Latitude: reader.GetDouble(4),
                    DistanceMeters: reader.GetDouble(5),
                    AzimuthDegrees: reader.GetDouble(6),
                    GroundElevationMeters:
                        ReadNullableDouble(reader, 7),
                    EstimatedBuildingHeightMeters:
                        ReadNullableDouble(reader, 8),
                    RoofElevationMeters:
                        ReadNullableDouble(reader, 9)
                )
            );
        }

        return buildings;
    }

    private static double? ReadNullableDouble(
        NpgsqlDataReader reader,
        int index)
    {
        return reader.IsDBNull(index)
            ? null
            : reader.GetDouble(index);
    }
}