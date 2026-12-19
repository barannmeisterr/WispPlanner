using WispPlanner.Application.DTOs.PopDiscovery;

namespace WispPlanner.Application.Algorithms.Los
{
    /// <summary>
    /// Represents the complete aggregated line-of-sight
    /// analysis result of an individual Point of Presence
    /// (POP) candidate.
    /// </summary>
    /// <remarks>
    /// <para>
    /// CANDIDATE ANALYSIS REPRESENTATION
    /// </para>
    /// Associates a POP candidate with its calculated
    /// visibility statistics, optimization rank,
    /// spatial query measurements, and computational
    /// performance information.
    ///
    /// Preserves the relationship between the original
    /// candidate record and the results generated
    /// during application-side LOS analysis.
    ///
    /// <para>
    /// VISIBILITY STATISTICS
    /// </para>
    /// Contains the aggregated LosStatistics produced
    /// by the corresponding candidate evaluation.
    ///
    /// Includes analyzed, visible, blocked, and
    /// unknown building counts, visibility ratios,
    /// total sampling workload, and LOS execution time.
    ///
    /// These statistics describe the candidate-specific
    /// target population selected within the configured
    /// geographical analysis radius.
    ///
    /// <para>
    /// SPATIAL QUERY MEASUREMENTS
    /// </para>
    /// Records the number of building records returned
    /// by the candidate-specific spatial radius query.
    ///
    /// The spatial query count may differ from the
    /// final analyzed building count because the
    /// POP candidate itself is excluded from
    /// visibility evaluation.
    ///
    /// Stores the elapsed duration of target
    /// building selection through the shared
    /// STRtree-based spatial index.
    ///
    /// <para>
    /// RASTER VIEW PERFORMANCE
    /// </para>
    /// Records the duration required to initialize
    /// the candidate-specific RasterGridView.
    ///
    /// The raster view provides zero-copy access
    /// to the common in-memory elevation grid.
    ///
    /// This measurement describes view construction
    /// rather than database raster retrieval or
    /// complete shared raster grid construction.
    ///
    /// <para>
    /// TOTAL CANDIDATE PROCESSING TIME
    /// </para>
    /// Stores the elapsed duration of the complete
    /// candidate-specific analysis operation.
    ///
    /// Includes the candidate-level processing
    /// stages measured by the orchestration algorithm,
    /// such as spatial target selection, raster view
    /// initialization, and LOS evaluation.
    ///
    /// Execution durations are expressed in milliseconds.
    ///
    /// Under POP-level parallel execution, individual
    /// candidate processing durations may overlap.
    ///
    /// <para>
    /// OPTIMIZATION RANK
    /// </para>
    /// Stores the final application-side optimization
    /// rank assigned by MultiPopLosAlgorithm.
    ///
    /// Distinguishes the LOS-based optimization rank
    /// from the original database-generated POP rank.
    ///
    /// The final ranking reflects the implemented
    /// hierarchical comparison of visible building
    /// count, visibility ratio, estimated building
    /// height, and original candidate rank.
    ///
    /// <para>
    /// MEMORY REPRESENTATION
    /// </para>
    /// Retains aggregated candidate-level results
    /// rather than requiring a complete collection
    /// of individual LOS sampling positions.
    ///
    /// The result wrapper requires O(1) additional
    /// storage per candidate, excluding referenced
    /// candidate metadata and optional detailed
    /// target analysis results.
    ///
    /// Does not independently allocate a raster grid,
    /// construct a spatial index, or duplicate
    /// the shared geographical analysis context.
    ///
    /// <para>
    /// ARCHITECTURAL ROLE
    /// </para>
    /// Provides the candidate-level output representation
    /// used by multi-candidate result aggregation,
    /// visibility-based optimization, performance
    /// reporting, and application DTO mapping.
    ///
    /// Does not perform visibility calculations,
    /// spatial queries, database operations,
    /// or candidate sorting independently.
    /// </remarks>
    public sealed class PopLosResult
    {
        public required PopCandidateDto Candidate
        {
            get;
            init;
        }

        public required LosStatistics Statistics
        {
            get;
            init;
        }

        public int OptimizationRank
        {
            get;
            set;
        }

        public int RadiusQueryCount
        {
            get;
            init;
        }

        public double SpatialQueryMs
        {
            get;
            init;
        }

        public double RasterViewCreationMs
        {
            get;
            init;
        }

        public double TotalExecutionMs
        {
            get;
            init;
        }
    }
}