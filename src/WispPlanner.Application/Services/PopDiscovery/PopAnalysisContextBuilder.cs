using WispPlanner.Application.DataStructures.Raster;
using WispPlanner.Application.DataStructures.Spatial;
using WispPlanner.Application.Interfaces;

using WispPlanner.Application.Models.PopDiscovery;

namespace WispPlanner.Application.Services.PopDiscovery

/// <summary>
/// Constructs the shared in-memory geospatial analysis context
/// required for automated POP discovery and parallel LOS analysis.
/// </summary>
/// <remarks>
/// <para>
/// SPATIAL ANALYSIS CONFIGURATION
/// </para>
/// Uses a fixed analysis radius of 3000 meters and a
/// neighborhood buffer distance of 3075 meters.
///
/// The additional 75-meter buffer provides a spatial
/// safety margin beyond the nominal analysis radius.
///
/// Supports configurable candidate limits, minimum building
/// heights, and minimum geographical separation distances.
///
/// <para>
/// SEQUENTIAL DATA ACQUISITION
/// </para>
/// Retrieves the required geographical datasets asynchronously
/// through IPopDiscoveryRepository in the following order:
///
/// 1. Buffered neighborhood geometry.
/// 2. POP candidates and GDAL viewshed results.
/// 3. Shared target building records.
/// 4. DSM and DSM P95 raster tiles.
/// 5. DTM raster tiles.
///
/// Repository operations are awaited sequentially rather
/// than executed concurrently.
///
/// <para>
/// SHARED IN-MEMORY DATA POOL
/// </para>
/// Loads geographical datasets into application memory (RAM)
/// once per analysis context construction.
///
/// Uses RasterGridBuilder to consolidate GEM-15 raster tiles
/// into three spatially aligned elevation arrays.
///
/// Constructs an STRtree-based BuildingSpatialIndex over
/// the shared building collection.
///
/// Allows all POP candidates and parallel LOS workers to
/// reuse the same raster grid and spatial index, avoiding
/// redundant database queries and raster duplication.
///
/// <para>
/// MEMORY AND REFERENCE MANAGEMENT
/// </para>
/// Exposes candidate and building collections through
/// read-only wrappers without copying their elements.
///
/// Transfers references to the prepared data structures
/// into a centralized PopAnalysisContext instance.
///
/// Source raster tile arrays are copied into the unified
/// grid during construction and may become eligible for
/// garbage collection when no longer referenced.
///
/// The resulting context is specific to an analysis run
/// rather than a permanent application-wide cache.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let P represent the destination raster pixel count,
/// T the number of raster tiles, S the number of source
/// elevation values, B the number of building records,
/// and C the number of POP candidates.
///
/// Raster construction: expected O(T + P + S).
/// Spatial index construction: typically O(B log B).
/// Context assembly: O(1).
///
/// Overall expected in-memory preparation complexity:
/// O(T + P + S + B log B).
///
/// Persistent analysis storage: O(P + B + C),
/// excluding variable-sized geometry and DTO payloads.
///
/// These estimates exclude database query execution,
/// GDAL viewshed processing, and network transfer costs.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Separates database access and geospatial data preparation
/// from computationally intensive visibility algorithms.
///
/// Uses constructor-based dependency injection to access
/// repository abstractions and raster construction services.
///
/// Does not independently execute application-level LOS
/// calculations, candidate ranking, or antenna optimization.
///
/// The current BuildAsync implementation does not expose
/// a CancellationToken parameter.
/// </remarks>
{
    public sealed class PopAnalysisContextBuilder
    {
        private const double AnalysisRadius = 3000.0;

        private const double BufferDistance = 3075.0;

        private readonly IPopDiscoveryRepository _repository;

        private readonly RasterGridBuilder _rasterGridBuilder;

        public PopAnalysisContextBuilder(
            IPopDiscoveryRepository repository,
            RasterGridBuilder rasterGridBuilder)
        {
            _repository = repository;
            _rasterGridBuilder = rasterGridBuilder;
        }

        public async Task<PopAnalysisContext> BuildAsync(
            Guid mahalleId,
            int limit = 100,
            double minimumSpacing = 100.0,
            double minimumHeight = 10.0)
        {
            if (mahalleId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Mahalle ID cannot be empty.",
                    nameof(mahalleId));
            }

            if (limit <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(limit));
            }

            if (!double.IsFinite(minimumSpacing) ||
                minimumSpacing < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minimumSpacing));
            }

            if (!double.IsFinite(minimumHeight) ||
                minimumHeight < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minimumHeight));
            }

            // 1. Buffer geometrisini oluştur.

            var bufferGeometry =
                await _repository.GetMahalleBufferGeometryAsync(
                    mahalleId,
                    BufferDistance);

            if (bufferGeometry is null ||
                bufferGeometry.IsEmpty)
            {
                throw new InvalidOperationException(
                    "Buffer geometry could not be created.");
            }

            // 2. POP adaylarını ve Viewshed sonuçlarını getir.

            var candidates =
                await _repository.GetTallestBuildingsInMahalleAsync(
                    mahalleId,
                    limit,
                    minimumSpacing,
                    minimumHeight);

            // 3. Ortak hedef bina havuzunu getir.

            var buildings =
                await _repository.GetBinalarInBufferAsync(
                    bufferGeometry);

            // 4. DSM raster tile'larını getir.

            var dsmTiles =
                await _repository.GetDsmRasterTilesInBufferAsync(
                    bufferGeometry);

            // 5. DTM raster tile'larını getir.

            var dtmTiles =
                await _repository.GetDtmRasterTilesInBufferAsync(
                    bufferGeometry);

            // 6. Ortak RasterGrid oluştur.

            var rasterGrid = _rasterGridBuilder.Build(
                dsmTiles,
                dtmTiles);

            // 7. STRtree mekânsal indeksini oluştur.

            var spatialIndex =
                new BuildingSpatialIndex(buildings);

            // 8. Ortak analiz context'ini döndür.

            return new PopAnalysisContext(
                mahalleId,
                AnalysisRadius,
                bufferGeometry,
                candidates.AsReadOnly(),
                buildings.AsReadOnly(),
                rasterGrid,
                spatialIndex);
        }
    }
}