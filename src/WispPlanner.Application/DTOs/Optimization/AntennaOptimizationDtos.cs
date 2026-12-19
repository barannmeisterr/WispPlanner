
namespace WispPlanner.Application.DTOs.Optimization;
/// <summary>
/// Represents the optimization result of an individual
/// antenna model evaluated for a selected POP candidate.
/// </summary>
/// <remarks>
/// Contains antenna identification, technical specifications,
/// optimal azimuth, reachable building count, coverage percentage,
/// and calculated radio link budget statistics.
///
/// Nullable signal power and link margin values represent
/// unavailable evaluation statistics.
/// </remarks>
public sealed record AntennaOptimizationResultDto(
    string PatternSha256,
    string Manufacturer,
    string ModelName,
    string Polarization,
    double NominalGainDbi,
    double BeamwidthDegrees,
    double BestAzimuthDegrees,
    int ReachableBuildingCount,
    double CoveragePercentage,
    double? AverageReceivedPowerDbm,
    double? AverageLinkMarginDb,
    double? MinimumLinkMarginDb
);
/// <summary>
/// Represents the aggregated results of automatic antenna
/// selection and orientation optimization for a POP candidate.
/// </summary>
/// <remarks>
/// Contains the analysis frequency, search radius, total
/// target building count, evaluated antenna count, and
/// individual antenna optimization results.
///
/// Provides a unified response for comparing antenna models
/// based on calculated coverage and radio link performance.
/// </remarks>
public sealed record AutomaticAntennaOptimizationDto(
    Guid PopCandidateId,
    int TotalBuildingCount,
    double SearchRadiusMeters,
    double FrequencyMHz,
    int EvaluatedAntennaCount,
    IReadOnlyList<AntennaOptimizationResultDto> Antennas
);
