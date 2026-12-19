
namespace WispPlanner.Application.DTOs.Optimization;
/// <summary>
/// Defines the supported antenna sector configurations
/// used during automatic sector optimization.
/// </summary>
/// <remarks>
/// Supports four geometrical coverage configurations:
///
/// - Sector90: Single 90-degree directional sector.
/// - Sector120: Single 120-degree directional sector.
/// - Omni360: Single 360-degree omnidirectional sector.
/// - FourSector90: Four non-overlapping 90-degree sectors
///   providing complete angular coverage.
///
/// Used to identify and compare sector configurations
/// according to building coverage and load distribution.
/// </remarks>
public enum SectorConfigurationType
{
    Sector90 = 1,
    Sector120 = 2,
    Omni360 = 3,
    FourSector90 = 4
}

/// <summary>
/// Represents an individual sector produced by the
/// automatic sector optimization algorithm.
/// </summary>
/// <remarks>
/// Contains the sector number, center azimuth,
/// horizontal beamwidth, and assigned building count.
///
/// Represents geometrical angular coverage rather than
/// verified radio connectivity or actual network capacity.
/// </remarks>
public sealed record OptimizedSectorDto(
    int SectorNumber,
    double AzimuthDegrees,
    double BeamwidthDegrees,
    int BuildingCount
);

/// <summary>
/// Represents the optimization result of a specific
/// antenna sector configuration.
/// </summary>
/// <remarks>
/// Contains the configuration type, sector count,
/// covered building count, coverage percentage,
/// and individual optimized sector definitions.
///
/// Supports comparison of alternative sector layouts
/// based on geometrical coverage and the distribution
/// of potential subscriber buildings.
/// </remarks>
public sealed record SectorOptimizationResultDto(
    SectorConfigurationType Configuration,
    int SectorCount,
    int CoveredBuildingCount,
    double CoveragePercentage,
    IReadOnlyList<OptimizedSectorDto> Sectors
);

/// <summary>
/// Represents the aggregated results of automatic sector
/// configuration and orientation optimization for a POP.
/// </summary>
/// <remarks>
/// Contains the selected POP identifier, total target
/// building count, analysis radius, and optimization
/// results for the supported sector configurations.
///
/// Provides a unified response for comparing directional,
/// omnidirectional, and multi-sector deployment strategies.
///
/// Coverage results are based on geographical azimuth
/// distribution rather than radio propagation feasibility.
/// </remarks>
public sealed record AutomaticSectorOptimizationDto(
    Guid PopCandidateId,
    int TotalBuildingCount,
    double SearchRadiusMeters,
    IReadOnlyList<SectorOptimizationResultDto> Configurations
);
