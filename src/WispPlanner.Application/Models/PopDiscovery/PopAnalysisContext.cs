using NetTopologySuite.Geometries;
using WispPlanner.Application.DTOs.PopDiscovery;
using WispPlanner.Application.DataStructures.Raster;
using WispPlanner.Application.DataStructures.Spatial;

namespace WispPlanner.Application.Models.PopDiscovery
{
    /// <summary>
    /// Represents the shared in-memory geospatial analysis
    /// context required for automated POP discovery and
    /// multi-candidate line-of-sight evaluation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// SHARED MEMORY ARCHITECTURE
    /// </para>
    /// Consolidates all geographical data and spatial data
    /// structures required during a POP discovery analysis.
    ///
    /// Maintains references to:
    ///
    /// - Neighborhood identifier and analysis radius.
    /// - Buffered geographical analysis boundary.
    /// - Selected POP candidates.
    /// - Surrounding building records.
    /// - Shared DSM, DSM P95, and DTM raster grid.
    /// - STRtree-based building spatial index.
    ///
    /// Retains references to existing collections and data
    /// structures without duplicating their underlying data.
    ///
    /// <para>
    /// GEOSPATIAL CONSISTENCY
    /// </para>
    /// Validates the neighborhood identifier, analysis radius,
    /// required object references, and buffer geometry.
    ///
    /// Requires both the buffer geometry and raster grid
    /// to use EPSG:32636 (UTM Zone 36N), providing a common
    /// projected coordinate system for metric spatial analysis.
    ///
    /// <para>
    /// SHARED DATA REUSE
    /// </para>
    /// Enables multiple POP candidates and parallel LOS workers
    /// to access the same geographical data pool in RAM.
    ///
    /// Supports candidate-specific zero-copy raster views,
    /// spatial radius queries, and direct raster cell access
    /// without repeated database communication.
    ///
    /// Exposes candidate and building collections through
    /// IReadOnlyList interfaces.
    ///
    /// Concurrent read access requires the underlying collections,
    /// geometries, and raster arrays to remain unchanged.
    ///
    /// <para>
    /// MEMORY LIFECYCLE
    /// </para>
    /// Represents the shared data pool for an individual
    /// POP discovery analysis rather than a permanent
    /// application-wide cache.
    ///
    /// Referenced data remains available while the analysis
    /// context or other components retain references to it.
    ///
    /// <para>
    /// COMPUTATIONAL COMPLEXITY
    /// </para>
    /// Let P represent the raster pixel count,
    /// B the building count, and C the candidate count.
    ///
    /// Context construction: O(1).
    /// Candidate and building count retrieval: O(1).
    /// Additional context storage: O(1).
    ///
    /// Referenced analysis data storage: O(P + B + C),
    /// excluding variable-sized geometry and DTO payloads.
    ///
    /// Does not allocate additional raster arrays or
    /// duplicate the spatial index during construction.
    ///
    /// <para>
    /// ARCHITECTURAL RESPONSIBILITY
    /// </para>
    /// Separates geospatial data preparation from computational
    /// analysis by providing a centralized context model.
    ///
    /// Acts as the shared data foundation for
    /// FindPopCandidateAlgorithm, MultiPopLosAlgorithm,
    /// and candidate-specific LOS calculations.
    ///
    /// Does not independently retrieve database records,
    /// construct spatial indexes, execute LOS calculations,
    /// or determine candidate rankings.
    /// </remarks>
    public sealed class PopAnalysisContext
    {
        public Guid MahalleId { get; }

        public double AnalysisRadius { get; }

        public Geometry BufferGeometry { get; }

        public IReadOnlyList<PopCandidateDto> Candidates { get; }

        public IReadOnlyList<BinaDto> Buildings { get; }

        public RasterGrid RasterGrid { get; }

        public BuildingSpatialIndex SpatialIndex { get; }

        public int CandidateCount => Candidates.Count;

        public int BuildingCount => Buildings.Count;

        public PopAnalysisContext(
            Guid mahalleId,
            double analysisRadius,
            Geometry bufferGeometry,
            IReadOnlyList<PopCandidateDto> candidates,
            IReadOnlyList<BinaDto> buildings,
            RasterGrid rasterGrid,
            BuildingSpatialIndex spatialIndex)
        {
            if (mahalleId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Mahalle ID cannot be empty.",
                    nameof(mahalleId));
            }

            if (!double.IsFinite(analysisRadius)
                || analysisRadius <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(analysisRadius));
            }

            ArgumentNullException.ThrowIfNull(bufferGeometry);
            ArgumentNullException.ThrowIfNull(candidates);
            ArgumentNullException.ThrowIfNull(buildings);
            ArgumentNullException.ThrowIfNull(rasterGrid);
            ArgumentNullException.ThrowIfNull(spatialIndex);

            if (bufferGeometry.IsEmpty ||
                bufferGeometry.SRID != 32636)
            {
                throw new ArgumentException(
                    "Buffer geometry must be non-empty " +
                    "and use EPSG:32636.",
                    nameof(bufferGeometry));
            }

            if (rasterGrid.Srid != 32636)
            {
                throw new ArgumentException(
                    "Raster grid must use EPSG:32636.",
                    nameof(rasterGrid));
            }

            MahalleId = mahalleId;
            AnalysisRadius = analysisRadius;
            BufferGeometry = bufferGeometry;
            Candidates = candidates;
            Buildings = buildings;
            RasterGrid = rasterGrid;
            SpatialIndex = spatialIndex;
        }
    }
}