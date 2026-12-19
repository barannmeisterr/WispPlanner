namespace WispPlanner.Application.Algorithms.Los
{
    /// <summary>
    /// Represents aggregated visibility statistics and
    /// computational performance measurements produced
    /// by a line-of-sight analysis operation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// VISIBILITY AGGREGATION
    /// </para>
    /// Stores the aggregated results of individual
    /// source-to-target LOS evaluations.
    ///
    /// Maintains separate counters for:
    ///
    /// - Total analyzed building records.
    /// - Visible building records.
    /// - Blocked building records.
    /// - Building records with unknown visibility.
    ///
    /// Unknown results are preserved independently rather
    /// than being automatically classified as blocked
    /// or visible.
    ///
    /// This distinction prevents missing elevation data
    /// from being interpreted as a confirmed obstruction
    /// or successful visibility determination.
    ///
    /// <para>
    /// VISIBILITY RATIOS
    /// </para>
    /// Provides percentage-based measurements describing
    /// the distribution of visibility classifications.
    ///
    /// Visibility Ratio =
    /// (Visible Buildings / Analyzed Buildings) * 100.
    ///
    /// Blocked Ratio =
    /// (Blocked Buildings / Analyzed Buildings) * 100.
    ///
    /// Unknown Ratio =
    /// (Unknown Buildings / Analyzed Buildings) * 100.
    ///
    /// Ratios describe the evaluated target building
    /// population rather than the geographical area
    /// covered by a POP candidate.
    ///
    /// A building visibility percentage is therefore
    /// conceptually different from a raster-based
    /// geographical viewshed coverage percentage.
    ///
    /// <para>
    /// STATISTICAL CONSISTENCY
    /// </para>
    /// Supports validation of the relationship between
    /// the total analyzed building count and the
    /// individual visibility classification counters.
    ///
    /// The expected counting invariant is:
    ///
    /// Analyzed Buildings =
    /// Visible Buildings + Blocked Buildings + Unknown Buildings.
    ///
    /// This invariant supports correctness verification
    /// and detection of inconsistent result aggregation.
    ///
    /// It is particularly important when comparing
    /// sequential and parallel execution strategies.
    ///
    /// <para>
    /// COMPUTATIONAL WORKLOAD MEASUREMENT
    /// </para>
    /// Maintains the total number of intermediate LOS
    /// samples evaluated during the analysis.
    ///
    /// Uses a 64-bit integer representation for cumulative
    /// sampling counts to accommodate workloads involving
    /// large numbers of POP candidates, target buildings,
    /// and intermediate raster sampling positions.
    ///
    /// Sample counts provide an implementation-level
    /// workload measurement that complements elapsed
    /// execution time.
    ///
    /// The total sample count represents sampling operations
    /// rather than the number of distinct raster cells
    /// or unique geographical locations.
    ///
    /// <para>
    /// EXECUTION PERFORMANCE
    /// </para>
    /// Stores elapsed analysis execution time in milliseconds.
    ///
    /// Supports performance comparisons between sequential,
    /// target-level parallel, and POP-level parallel
    /// execution strategies.
    ///
    /// Elapsed analysis time should be interpreted according
    /// to the execution scope measured by the calling
    /// algorithm.
    ///
    /// It does not necessarily include database retrieval,
    /// raster grid construction, spatial index initialization,
    /// or complete HTTP request processing.
    ///
    /// <para>
    /// COMPUTATIONAL COMPLEXITY
    /// </para>
    /// Maintains a fixed number of aggregate counters
    /// and numerical performance measurements.
    ///
    /// Storage complexity is O(1) with respect to the
    /// number of analyzed buildings and LOS samples.
    ///
    /// Derived ratio calculations and counter consistency
    /// checks require O(1) time.
    ///
    /// The statistics representation does not require
    /// retaining every individual LosResult instance.
    ///
    /// This allows large visibility workloads to be
    /// summarized without storing complete per-target
    /// analysis results.
    ///
    /// <para>
    /// PARALLEL AGGREGATION
    /// </para>
    /// Supports statistics produced by sequential and
    /// parallel LOS analysis components.
    ///
    /// Thread-local counter accumulation and synchronized
    /// merging are performed by the corresponding
    /// parallel execution algorithm.
    ///
    /// This class represents the aggregated output and
    /// does not independently provide thread scheduling
    /// or synchronization guarantees.
    ///
    /// <para>
    /// INTERPRETATION LIMITATIONS
    /// </para>
    /// Building counters represent evaluated database
    /// address records rather than guaranteed counts
    /// of unique physical structures or subscribers.
    ///
    /// Visibility statistics describe geometric LOS
    /// conditions and do not establish actual RF
    /// coverage, network capacity, or service availability.
    /// </remarks>
    public sealed class LosStatistics
    {
        public int AnalyzedBuildings { get; set; }

        public int VisibleBuildings { get; set; }

        public int BlockedBuildings { get; set; }

        public int UnknownBuildings { get; set; }

        public long TotalSamplesChecked { get; set; }

        public double ExecutionTimeMs { get; set; }

        public double ExecutionTimeSeconds =>
            ExecutionTimeMs / 1000.0;

        public double VisibilityRatio =>
            AnalyzedBuildings > 0
                ? VisibleBuildings * 100.0 /
                    AnalyzedBuildings
                : 0;

        public double BlockedRatio =>
            AnalyzedBuildings > 0
                ? BlockedBuildings * 100.0 /
                    AnalyzedBuildings
                : 0;

        public double UnknownRatio =>
            AnalyzedBuildings > 0
                ? UnknownBuildings * 100.0 /
                    AnalyzedBuildings
                : 0;

        public double AverageSamplesPerBuilding =>
            AnalyzedBuildings > 0
                ? (double)TotalSamplesChecked /
                    AnalyzedBuildings
                : 0;

        public double AverageLosMicroseconds =>
            AnalyzedBuildings > 0
                ? ExecutionTimeMs * 1000.0 /
                    AnalyzedBuildings
                : 0;

        public double BuildingsPerSecond =>
            ExecutionTimeSeconds > 0
                ? AnalyzedBuildings /
                    ExecutionTimeSeconds
                : 0;

        public bool CountValidation =>
            AnalyzedBuildings ==
            VisibleBuildings +
            BlockedBuildings +
            UnknownBuildings;
    }
}
