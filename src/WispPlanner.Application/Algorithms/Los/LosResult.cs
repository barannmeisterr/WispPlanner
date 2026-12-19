namespace WispPlanner.Application.Algorithms.Los
{
    /// <summary>
    /// Represents the result of an individual geometric
    /// line-of-sight calculation between a POP candidate
    /// and a target building.
    /// </summary>
    /// <remarks>
    /// <para>
    /// RESULT REPRESENTATION
    /// </para>
    /// Encapsulates the visibility classification and numerical
    /// measurements produced by a single LOS evaluation.
    ///
    /// Contains:
    ///
    /// - Visibility status.
    /// - Horizontal source-to-target distance.
    /// - Minimum evaluated vertical clearance.
    /// - Number of evaluated intermediate samples.
    ///
    /// Distance and clearance measurements are expressed
    /// in meters.
    ///
    /// <para>
    /// VISIBILITY STATUS
    /// </para>
    /// Distinguishes between visible, blocked, and unknown
    /// line-of-sight conditions.
    ///
    /// A visible result indicates that the evaluated
    /// intermediate surface samples do not obstruct the
    /// theoretical line of sight.
    ///
    /// A blocked result indicates that at least one valid
    /// intermediate surface sample intersects or exceeds
    /// the theoretical visibility line.
    ///
    /// An unknown result indicates that available spatial
    /// or elevation information is insufficient for a
    /// definitive classification.
    ///
    /// <para>
    /// MINIMUM CLEARANCE
    /// </para>
    /// Vertical clearance is calculated as the difference
    /// between the interpolated LOS elevation and the
    /// corresponding raster surface elevation.
    ///
    /// Clearance = LOS Elevation - Surface Elevation.
    ///
    /// Positive clearance represents separation above the
    /// sampled surface, while zero or negative clearance
    /// indicates a potential obstruction.
    ///
    /// The minimum clearance describes the samples actually
    /// evaluated by the algorithm.
    ///
    /// When early termination occurs, it does not necessarily
    /// represent the minimum clearance across the entire link.
    ///
    /// Clearance is not a Fresnel zone clearance measurement.
    ///
    /// <para>
    /// SAMPLE COUNT
    /// </para>
    /// Records the number of intermediate samples evaluated
    /// during the visibility calculation.
    ///
    /// Supports computational workload measurement,
    /// algorithm benchmarking, and aggregate analysis statistics.
    ///
    /// The sample count does not necessarily equal the number
    /// of distinct raster cells visited because multiple
    /// sampling positions may reference the same raster cell.
    ///
    /// <para>
    /// MEMORY REPRESENTATION
    /// </para>
    /// Implemented as an immutable value-type result using
    /// a readonly record struct.
    ///
    /// Provides value semantics and prevents modification
    /// of result fields after construction.
    ///
    /// The fixed-size representation requires O(1) storage
    /// per individual visibility result.
    ///
    /// Avoids requiring a separate reference-type object
    /// allocation for every ordinary LOS result.
    ///
    /// This representation is particularly suitable for
    /// computational workloads involving large numbers
    /// of independent visibility evaluations.
    ///
    /// <para>
    /// CONCURRENT PROCESSING
    /// </para>
    /// Independent LOS results can be produced by parallel
    /// workers without sharing mutable result state.
    ///
    /// Aggregate counters and execution statistics are
    /// maintained by higher-level analysis components.
    ///
    /// This result does not retain raster arrays, database
    /// connections, spatial indexes, or complete line
    /// sampling sequences.
    /// </remarks>
    public readonly record struct LosResult(
        LosStatus Status,
        double Distance,
        double MinimumClearance,
        int SamplesChecked)
    {
        public bool IsVisible =>
            Status == LosStatus.Visible;

        public bool IsBlocked =>
            Status == LosStatus.Blocked;

        public bool IsUnknown =>
            Status == LosStatus.Unknown;
    }
}