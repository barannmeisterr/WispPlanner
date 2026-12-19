using WispPlanner.Application.Algorithms.Los;
using WispPlanner.Application.DTOs.PopDiscovery;
using WispPlanner.Application.Services.PopDiscovery;
using WispPlanner.Application.DataStructures.Raster;
using WispPlanner.Application.Models.PopDiscovery;

namespace WispPlanner.Application.Algorithms
{
    /// <summary>
    /// Orchestrates automated Point of Presence (POP) candidate
    /// discovery and visibility-based optimization using shared
    /// in-memory geospatial data and parallel line-of-sight analysis.
    /// </summary>
    /// <remarks>
    /// <para>
    /// ANALYSIS CONTEXT INITIALIZATION
    /// </para>
    /// Uses PopAnalysisContextBuilder to prepare a shared analysis
    /// context containing POP candidates, surrounding building records,
    /// GEM-15 elevation layers, and spatial indexing structures.
    ///
    /// Geographical data is loaded into application memory (RAM)
    /// during context initialization and reused across all candidates.
    ///
    /// This shared-memory architecture avoids redundant database
    /// queries and unnecessary duplication of elevation datasets.
    ///
    /// <para>
    /// CANDIDATE SELECTION PARAMETERS
    /// </para>
    /// Supports configurable candidate selection constraints:
    ///
    /// - Maximum candidate count (default: 100).
    /// - Minimum candidate separation (default: 100 meters).
    /// - Minimum estimated building height (default: 10 meters).
    /// - LOS sampling interval (default: 7.5 meters).
    /// - Maximum degree of parallelism (default: 4).
    ///
    /// Validates input parameters before initiating the analysis.
    ///
    /// <para>
    /// PARALLEL LOS ANALYSIS
    /// </para>
    /// Delegates multi-candidate visibility calculations to
    /// MultiPopLosAlgorithm using TargetLevelParallel execution.
    ///
    /// POP candidates are processed individually, while their
    /// associated target building LOS calculations are distributed
    /// across parallel workers.
    ///
    /// Uses GEM-15 DSM P95 elevations for geometric rooftop-to-rooftop
    /// visibility analysis.
    ///
    /// All workers reuse the shared raster grid and building
    /// collection without independently retrieving geographical data.
    ///
    /// <para>
    /// SPATIAL INDEXING AND ZERO-COPY RASTER ACCESS
    /// </para>
    /// Uses the shared STRtree-based spatial index to identify
    /// target buildings within the candidate-specific analysis radius.
    ///
    /// Constructs lightweight RasterGridView instances that reference
    /// the underlying raster arrays without copying elevation data.
    ///
    /// Direct raster cell indexing provides O(1) elevation access,
    /// eliminating database communication during LOS calculations.
    ///
    /// <para>
    /// RESULT MAPPING AND OPTIMIZATION
    /// </para>
    /// Transfers calculated visibility statistics, optimization ranks,
    /// sampling counts, and execution performance measurements
    /// into the existing PopCandidateDto instances.
    ///
    /// Preserves the candidate ordering established by
    /// MultiPopLosAlgorithm.
    ///
    /// Does not independently recalculate candidate rankings.
    ///
    /// <para>
    /// OPTIONAL TARGET BUILDING ANALYSIS
    /// </para>
    /// Supports detailed per-building visibility results when
    /// explicitly requested through includeTargetBuildings.
    ///
    /// Repeats candidate-specific spatial queries and LOS calculations
    /// using Parallel.For and the configured degree of parallelism.
    ///
    /// Stores individual results in a preallocated indexed array,
    /// allowing parallel workers to write to independent positions
    /// without shared collection synchronization.
    ///
    /// Excludes the POP candidate itself using its composite identity:
    /// building ID, road ID, and neighborhood ID.
    ///
    /// Converts non-finite distance and clearance values to null
    /// before constructing the detailed result DTOs.
    ///
    /// Detailed target analysis is disabled by default to avoid
    /// redundant calculations, additional memory consumption,
    /// and unnecessarily large API responses.
    ///
    /// <para>
    /// COMPUTATIONAL COMPLEXITY
    /// </para>
    /// Let C represent the number of POP candidates,
    /// K the maximum number of targets per candidate,
    /// N the maximum number of LOS sampling segments,
    /// P the shared raster pixel count, and
    /// B the shared building record count.
    ///
    /// Worst-case LOS workload: O(C * K * N).
    /// Candidate result mapping: O(C).
    /// Shared analysis storage: O(P + B + C).
    ///
    /// These estimates exclude context construction, spatial query
    /// costs, candidate sorting, and parallel scheduling overhead.
    ///
    /// Enabling detailed target results introduces an additional
    /// LOS evaluation pass and up to O(C * K) result storage.
    ///
    /// <para>
    /// CANCELLATION SUPPORT
    /// </para>
    /// Supports cooperative cancellation before and after context
    /// initialization, during multi-candidate LOS analysis,
    /// result mapping, and optional parallel target evaluation.
    ///
    /// Context initialization itself does not receive the
    /// cancellation token in the current implementation.
    ///
    /// <para>
    /// DESIGN OBJECTIVE
    /// </para>
    /// Provides a unified application-level entry point for
    /// automated POP discovery by combining shared-memory
    /// geospatial data structures, spatial indexing, parallel
    /// visibility analysis, and optimization result mapping.
    ///
    /// Maintains separation of concerns between data acquisition,
    /// mathematical LOS calculations, parallel execution,
    /// candidate ranking, and application result representation.
    ///
    /// Results describe geometric visibility rather than
    /// guaranteed radio frequency link feasibility.
    /// </remarks>
    public sealed class FindPopCandidateAlgorithm
    {
        private readonly PopAnalysisContextBuilder
            _contextBuilder;

        public FindPopCandidateAlgorithm(
            PopAnalysisContextBuilder contextBuilder)
        {
            _contextBuilder = contextBuilder;
        }

        public async Task<List<PopCandidateDto>> ExecuteAsync(
            Guid mahalleId,
            int limit = 100,
            double minimumSpacing = 100.0,
            double minimumHeight = 10.0,
            double step = LineSampler.DefaultStep,
            int maxDegreeOfParallelism = 4,
            bool includeTargetBuildings = false,
            CancellationToken cancellationToken = default)
        {
            if (mahalleId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Invalid mahalle ID.",
                    nameof(mahalleId));
            }

            if (limit <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(limit));
            }

            if (!double.IsFinite(step) || step <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(step));
            }

            if (maxDegreeOfParallelism <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxDegreeOfParallelism));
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

            cancellationToken.ThrowIfCancellationRequested();

            // 1. Ortak analiz context'ini hazırla.

            PopAnalysisContext context =
                await _contextBuilder.BuildAsync(
                    mahalleId,
                    limit,
                    minimumSpacing,
                    minimumHeight);

            cancellationToken.ThrowIfCancellationRequested();

            // 2. Bütün POP adaylarını analiz et.

            MultiPopLosResult analysisResult =
                MultiPopLosAlgorithm.Calculate(
                    context,
                    LosExecutionMode.TargetLevelParallel,
                    maxDegreeOfParallelism,
                    step,
                    cancellationToken);

            // 3. Sonuçları mevcut DTO'lara aktar.

            var candidates =
                new List<PopCandidateDto>(
                    analysisResult.AnalyzedPopCount);

            foreach (PopLosResult result
                     in analysisResult.Results)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                PopCandidateDto candidate =
                    result.Candidate;

                LosStatistics statistics =
                    result.Statistics;

                candidate.OptimizationRank =
                    result.OptimizationRank;

                candidate.LosAnalyzedBuildings =
                    statistics.AnalyzedBuildings;

                candidate.LosVisibleBuildings =
                    statistics.VisibleBuildings;

                candidate.LosBlockedBuildings =
                    statistics.BlockedBuildings;

                candidate.LosUnknownBuildings =
                    statistics.UnknownBuildings;

                candidate.LosVisibilityRatio =
                    statistics.VisibilityRatio;

                candidate.LosAnalysisTimeMs =
                    statistics.ExecutionTimeMs;

                candidate.LosTotalSamplesChecked =
                    statistics.TotalSamplesChecked;

                candidate.SpatialQueryMs =
                    result.SpatialQueryMs;

                candidate.RasterViewCreationMs =
                    result.RasterViewCreationMs;

                candidate.TotalAnalysisTimeMs =
                    result.TotalExecutionMs;

                candidate.LosCountValidation =
                    statistics.CountValidation;

                // 4. İstenirse hedef bina detaylarını üret.

                if (includeTargetBuildings)
                {
                    candidate.TargetBuildings =
                        GetTargetBuildings(
                            context,
                            candidate,
                            step,
                            maxDegreeOfParallelism,
                            cancellationToken);
                }

                candidates.Add(candidate);
            }

            // MultiPopLosAlgorithm zaten sıralama yaptı.

            return candidates;
        }

        private static List<LosTargetBuildingDto>
            GetTargetBuildings(
                PopAnalysisContext context,
                PopCandidateDto candidate,
                double step,
                int maxDegreeOfParallelism,
                CancellationToken cancellationToken)
        {
            var geometry = candidate.geometry_utm;

            if (geometry is null || geometry.IsEmpty)
            {
                throw new InvalidOperationException(
                    $"Invalid POP geometry: {candidate.Id}");
            }

            double x = geometry.Coordinate.X;
            double y = geometry.Coordinate.Y;

            // Zero-Copy Raster View

            var view = new RasterGridView(
                context.RasterGrid,
                x,
                y,
                context.AnalysisRadius);

            // STRtree radius query

            var targetIndices =
                context.SpatialIndex.QueryRadius(
                    x,
                    y,
                    context.AnalysisRadius);

            var results =
                new LosTargetBuildingDto?[targetIndices.Count];

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism =
                    maxDegreeOfParallelism,

                CancellationToken =
                    cancellationToken
            };

            Parallel.For(
                0,
                targetIndices.Count,
                options,
                i =>
                {
                    BinaDto target =
                        context.SpatialIndex.GetBuilding(
                            targetIndices[i]);

                    // POP'un kendisini hariç tut.

                    if (target.Id == candidate.Id &&
                        target.YolId == candidate.YolId &&
                        target.MahalleId == candidate.MahalleId)
                    {
                        return;
                    }

                    LosResult result =
                        LosAlgorithm.Calculate(
                            candidate,
                            target,
                            view,
                            step);

                    results[i] = new LosTargetBuildingDto
                    {
                        Building = target,

                        Status = result.Status,

                        Distance =
                            double.IsFinite(result.Distance)
                                ? result.Distance
                                : null,

                        MinimumClearance =
                            double.IsFinite(
                                result.MinimumClearance)
                                    ? result.MinimumClearance
                                    : null,

                        SamplesChecked =
                            result.SamplesChecked
                    };
                });

            return results
                .OfType<LosTargetBuildingDto>()
                .ToList();
        }
    }
}