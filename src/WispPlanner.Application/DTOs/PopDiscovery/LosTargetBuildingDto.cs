using WispPlanner.Application.Algorithms.Los;

namespace WispPlanner.Application.DTOs.PopDiscovery
{
    /// <summary>
    /// Represents the individual line-of-sight analysis result
    /// of a target building relative to a POP candidate.
    /// </summary>
    /// <remarks>
    /// Contains the target building record, visibility status,
    /// calculated distance, minimum clearance, and the number
    /// of raster samples examined during LOS evaluation.
    ///
    /// Supports three visibility classifications:
    /// Visible, Blocked, and Unknown.
    ///
    /// Nullable distance and clearance values represent
    /// unavailable or non-finite calculation results.
    ///
    /// Generated when detailed target building analysis
    /// is explicitly requested.
    ///
    /// References the existing building DTO without creating
    /// a duplicate building record.
    ///
    /// Represents geometric visibility rather than guaranteed
    /// radio link feasibility.
    /// </remarks>
    public sealed class LosTargetBuildingDto
    {
        public required BinaDto Building { get; init; }

        public LosStatus Status { get; init; }

        public double? Distance { get; init; }

        public double? MinimumClearance { get; init; }

        public int SamplesChecked { get; init; }

        public bool IsVisible =>
            Status == LosStatus.Visible;

        public bool IsBlocked =>
            Status == LosStatus.Blocked;

        public bool IsUnknown =>
            Status == LosStatus.Unknown;
    }
}
