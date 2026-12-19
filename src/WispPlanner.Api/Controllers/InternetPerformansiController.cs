
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Api.Controllers;

/// <summary>
/// Provides RESTful HTTP endpoints for neighborhood-level
/// internet performance analysis, geographical visualization,
/// statistical aggregation, and performance-based ranking.
/// </summary>
/// <remarks>
/// <para>
/// INTERNET PERFORMANCE ANALYSIS
/// </para>
/// Provides access to neighborhood-level download speeds,
/// upload speeds, latency measurements, spatial cell counts,
/// and estimated test weights.
///
/// Supports optional district-based filtering across
/// all analytical endpoints.
///
/// Identifies neighborhoods with the lowest download speeds,
/// supporting geographical analysis of potential areas
/// requiring improved internet infrastructure.
///
/// <para>
/// DATABASE-SIDE PROCESSING
/// </para>
/// Uses Entity Framework Core and LINQ to perform filtering,
/// ordering, projection, ranking, and statistical aggregation
/// at the database level.
///
/// Calculates record counts, data availability, arithmetic
/// averages, and minimum and maximum download speeds.
///
/// Limits slowest-neighborhood results to a configurable
/// range of 1 to 100 records, with a default limit of 20.
///
/// <para>
/// MEMORY AND QUERY OPTIMIZATION
/// </para>
/// Uses AsNoTracking for read-only database operations,
/// avoiding unnecessary entity change tracking.
///
/// Applies selective column projection to reduce database
/// transfer costs and unnecessary memory allocations.
///
/// Performs statistical aggregation at the database level
/// rather than loading all records into application memory.
///
/// Materializes selected query results using ToListAsync.
///
/// GeoJSON generation requires additional in-memory
/// collections and coordinate arrays; therefore, this
/// implementation does not provide streaming or zero-copy
/// geographical data serialization.
///
/// <para>
/// GEOSPATIAL VISUALIZATION
/// </para>
/// Converts NetTopologySuite Polygon and MultiPolygon
/// geometries into GeoJSON-compatible coordinate structures.
///
/// Preserves exterior boundaries and interior polygon rings.
///
/// Constructs GeoJSON FeatureCollection responses containing
/// neighborhood geometries and internet performance attributes.
///
/// Preserves source coordinates without performing
/// coordinate reference system transformations.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let N represent the number of returned neighborhoods
/// and V the total number of geometry vertices.
///
/// GeoJSON feature construction: O(N + V).
/// In-memory GeoJSON representation: O(N + V).
///
/// Database query complexity depends on filtering,
/// indexing, ordering, and aggregation execution plans.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// WispPlannerDbContext.
///
/// Provides asynchronous, read-only HTTP operations
/// with cancellation token propagation.
///
/// Returns HTTP 200 (OK) for successful analytical queries
/// and provides default statistics for empty result sets.
///
/// Does not independently measure internet connection
/// performance or execute POP discovery, LOS analysis,
/// or antenna optimization algorithms.
/// </remarks>

[ApiController]
[Route("api/internet-performansi")]
public sealed class InternetPerformansiController : ControllerBase
{
    private readonly WispPlannerDbContext _context;

    public InternetPerformansiController(
        WispPlannerDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // 1. MAHALLE PERFORMANS LİSTESİ
    // GET /api/internet-performansi/mahalleler
    // ==========================================

    [HttpGet("mahalleler")]
    public async Task<IActionResult> GetMahalleler(
        [FromQuery] Guid? ilceId,
        CancellationToken cancellationToken)
    {
        var query = _context.MahalleInternetPerformanslari
            .AsNoTracking()
            .AsQueryable();

        if (ilceId.HasValue)
        {
            query = query.Where(x =>
                x.IlceId == ilceId.Value);
        }

        var mahalleler = await query
            .OrderBy(x => x.MahalleAdi)
            .Select(x => new
            {
                x.MahalleId,
                x.MahalleAdi,
                x.IlceId,
                x.DownloadMbps,
                x.UploadMbps,
                x.LatencyMs,
                x.HucreSayisi,
                x.TahminiTestAgirligi
            })
            .ToListAsync(cancellationToken);

        return Ok(mahalleler);
    }

    // ==========================================
    // 2. GEOJSON HARİTA VERİLERİ
    // GET /api/internet-performansi/geojson
    // ==========================================

    [HttpGet("geojson")]
    public async Task<IActionResult> GetGeoJson(
        [FromQuery] Guid? ilceId,
        CancellationToken cancellationToken)
    {
        var query = _context.MahalleInternetPerformanslari
            .AsNoTracking()
            .Where(x => x.Geometry != null);

        if (ilceId.HasValue)
        {
            query = query.Where(x =>
                x.IlceId == ilceId.Value);
        }

        var mahalleler = await query
            .Select(x => new
            {
                x.MahalleId,
                x.MahalleAdi,
                x.IlceId,
                x.DownloadMbps,
                x.UploadMbps,
                x.LatencyMs,
                x.HucreSayisi,
                x.TahminiTestAgirligi,
                x.Geometry
            })
            .ToListAsync(cancellationToken);

        var features = mahalleler.Select(x => new
        {
            type = "Feature",
            id = x.MahalleId,

            geometry = ConvertGeometry(x.Geometry!),

            properties = new
            {
                mahalleId = x.MahalleId,
                mahalleAdi = x.MahalleAdi,
                ilceId = x.IlceId,
                downloadMbps = x.DownloadMbps,
                uploadMbps = x.UploadMbps,
                latencyMs = x.LatencyMs,
                hucreSayisi = x.HucreSayisi,
                tahminiTestAgirligi = x.TahminiTestAgirligi
            }
        });

        return Ok(new
        {
            type = "FeatureCollection",
            features = features.ToList()
        });
    }

    // ==========================================
    // 3. EN YAVAŞ MAHALLELER
    // GET /api/internet-performansi/en-yavas?limit=20
    // ==========================================

    [HttpGet("en-yavas")]
    public async Task<IActionResult> GetEnYavasMahalleler(
        [FromQuery] int limit = 20,
        [FromQuery] Guid? ilceId = null,
        CancellationToken cancellationToken = default)
    {
        limit = Math.Clamp(limit, 1, 100);

        var query = _context.MahalleInternetPerformanslari
            .AsNoTracking()
            .Where(x => x.DownloadMbps != null);

        if (ilceId.HasValue)
        {
            query = query.Where(x =>
                x.IlceId == ilceId.Value);
        }

        var result = await query
            .OrderBy(x => x.DownloadMbps)
            .Take(limit)
            .Select(x => new
            {
                x.MahalleId,
                x.MahalleAdi,
                x.IlceId,
                x.DownloadMbps,
                x.UploadMbps,
                x.LatencyMs,
                x.HucreSayisi,
                x.TahminiTestAgirligi
            })
            .ToListAsync(cancellationToken);

        return Ok(result);
    }

    // ==========================================
    // 4. GENEL İSTATİSTİKLER
    // GET /api/internet-performansi/istatistikler
    // ==========================================

    [HttpGet("istatistikler")]
    public async Task<IActionResult> GetIstatistikler(
        [FromQuery] Guid? ilceId,
        CancellationToken cancellationToken)
    {
        var query = _context.MahalleInternetPerformanslari
            .AsNoTracking()
            .AsQueryable();

        if (ilceId.HasValue)
        {
            query = query.Where(x =>
                x.IlceId == ilceId.Value);
        }

        var result = await query
            .GroupBy(x => 1)
            .Select(g => new
            {
                toplamMahalle = g.Count(),

                veriOlanMahalle = g.Count(x =>
                    x.DownloadMbps != null),

                veriOlmayanMahalle = g.Count(x =>
                    x.DownloadMbps == null),

                ortalamaDownloadMbps = g.Average(x =>
                    x.DownloadMbps),

                ortalamaUploadMbps = g.Average(x =>
                    x.UploadMbps),

                ortalamaLatencyMs = g.Average(x =>
                    x.LatencyMs),

                enDusukDownloadMbps = g.Min(x =>
                    x.DownloadMbps),

                enYuksekDownloadMbps = g.Max(x =>
                    x.DownloadMbps)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return Ok(result ?? new
        {
            toplamMahalle = 0,
            veriOlanMahalle = 0,
            veriOlmayanMahalle = 0,
            ortalamaDownloadMbps = (decimal?)null,
            ortalamaUploadMbps = (decimal?)null,
            ortalamaLatencyMs = (decimal?)null,
            enDusukDownloadMbps = (decimal?)null,
            enYuksekDownloadMbps = (decimal?)null
        });
    }

    // ==========================================
    // GEOMETRY -> GEOJSON GEOMETRY
    // ==========================================

    private static object ConvertGeometry(Geometry geometry)
    {
        return geometry switch
        {
            Polygon polygon => new
            {
                type = "Polygon",
                coordinates = PolygonCoordinates(polygon)
            },

            MultiPolygon multiPolygon => new
            {
                type = "MultiPolygon",
                coordinates = Enumerable
                    .Range(0, multiPolygon.NumGeometries)
                    .Select(i => PolygonCoordinates(
                        (Polygon)multiPolygon.GetGeometryN(i)))
                    .ToArray()
            },

            _ => throw new NotSupportedException(
                $"Desteklenmeyen geometri türü: {geometry.GeometryType}")
        };
    }

    private static double[][][] PolygonCoordinates(
        Polygon polygon)
    {
        var rings = new List<double[][]>
        {
            RingCoordinates(polygon.ExteriorRing)
        };

        for (int i = 0; i < polygon.NumInteriorRings; i++)
        {
            rings.Add(
                RingCoordinates(polygon.GetInteriorRingN(i))
            );
        }

        return rings.ToArray();
    }

    private static double[][] RingCoordinates(
        LineString ring)
    {
        return ring.Coordinates
            .Select(c => new[] { c.X, c.Y })
            .ToArray();
    }
}
