using NetTopologySuite.Geometries;
using WispPlanner.Application.DTOs.PopDiscovery;
namespace WispPlanner.Application.Interfaces;
/// <summary>
/// Defines the geospatial data acquisition contract required
/// for automated POP discovery and visibility analysis.
/// </summary>
/// <remarks>
/// <para>
/// GEOGRAPHICAL DATA ACQUISITION
/// </para>
/// Provides asynchronous retrieval of neighborhood statistics,
/// buffered geographical boundaries, surrounding building
/// records, and potential POP candidates.
///
/// Supports candidate selection based on configurable
/// result limits, minimum building height, and minimum
/// geographical separation.
///
/// <para>
/// RASTER DATA ACQUISITION
/// </para>
/// Provides access to DSM, DSM P95, and DTM raster tiles
/// intersecting the requested geographical analysis area.
///
/// Supplies the elevation data required to construct
/// a shared in-memory raster grid.
///
/// <para>
/// SHARED ANALYSIS CONTEXT
/// </para>
/// Supplies building and raster data required by
/// PopAnalysisContextBuilder to prepare the shared
/// analysis data pool in application memory (RAM).
///
/// Enables subsequent spatial indexing and parallel
/// LOS calculations without repeated database access
/// during individual visibility evaluations.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Separates geospatial data acquisition from raster
/// construction, spatial indexing, LOS calculations,
/// and candidate optimization algorithms.
///
/// Allows application components to depend on a repository
/// abstraction rather than database-specific implementations.
/// </remarks>
public interface IPopDiscoveryRepository
{

    Task<MahalleStatisticsDto?> GetMahalleStatisticsAsync(
    Guid mahalleId,
    CancellationToken cancellationToken = default);

    Task<Geometry?> GetMahalleBufferGeometryAsync(
       
        Guid mahalleId,
        double bufferDistance = 3000
    );
    Task<List<BinaDto>> GetBinalarInBufferAsync(
     Geometry bufferGeometry
 );
    Task<List<DsmRasterTileDto>> GetDsmRasterTilesInBufferAsync(
    Geometry bufferGeometry);

    Task<List<DtmRasterTileDto>> GetDtmRasterTilesInBufferAsync(
        Geometry bufferGeometry);

    Task<List<PopCandidateDto>> GetTallestBuildingsInMahalleAsync(
        Guid mahalleId,
        int limit = 100,
        double minimumSpacing = 100.0,
        double minimumHeight = 10.0
    );


}
