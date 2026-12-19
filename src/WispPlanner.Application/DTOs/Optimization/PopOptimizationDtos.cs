
namespace WispPlanner.Application.DTOs.Optimization;

/// <summary>
/// Represents the user-defined input parameters required
/// to initiate POP optimization.
/// </summary>
/// <remarks>
/// Identifies the selected POP candidate and specifies
/// the subscriber antenna gain in dBi.
///
/// Separates user-provided configuration parameters from
/// geographical and technical data retrieved by the application.
/// </remarks>
public sealed record PopOptimizationRequest(
    Guid PopCandidateId,
    double SubscriberGainDbi
);

/// <summary>
/// Represents the geographical location and physical
/// installation characteristics of a selected POP site.
/// </summary>
/// <remarks>
/// Contains geographical coordinates, ground elevation,
/// measured building height, and antenna mounting height.
///
/// Provides the source elevation parameters required to
/// calculate antenna height above ground level (AGL)
/// and elevation above mean sea level (AMSL).
///
/// Nullable elevation and height values indicate
/// unavailable site measurements.
/// </remarks>
public sealed record PopOptimizationSiteDto(
    Guid Id,
    string Name,
    double Longitude,
    double Latitude,
    double? GroundElevationMeters,
    double? MeasuredBuildingHeightMeters,
    double? AntennaHeightMeters
);

/// <summary>
/// Represents a potential subscriber building located
/// within the POP optimization search area.
/// </summary>
/// <remarks>
/// Contains the composite building identity, geographical
/// coordinates, distance, and azimuth relative to the POP.
///
/// Includes ground elevation, estimated building height,
/// and absolute rooftop elevation for elevation-aware
/// radio link calculations.
///
/// Supplies precomputed spatial information to antenna
/// and sector optimization algorithms, reducing repeated
/// geographical calculations.
/// </remarks>
public sealed record OptimizationBuildingDto(
    Guid Id,
    Guid RoadId,
    Guid NeighborhoodId,
    double Longitude,
    double Latitude,
    double DistanceMeters,
    double AzimuthDegrees,
    double? GroundElevationMeters,
    double? EstimatedBuildingHeightMeters,
    double? RoofElevationMeters
);

/// <summary>
/// Represents the shared analysis context required by
/// automatic antenna and sector optimization algorithms.
/// </summary>
/// <remarks>
/// Consolidates POP site information, calculated antenna
/// elevations, subscriber antenna gain, search radius,
/// and surrounding target building records.
///
/// Maintains a read-only collection interface for target
/// buildings, allowing optimization algorithms to reuse
/// prepared geographical data in application memory.
///
/// Separates data acquisition and context preparation
/// from computational optimization operations.
///
/// AGL represents antenna height above ground level.
/// AMSL represents absolute antenna elevation above
/// mean sea level.
/// </remarks>
public sealed record PopOptimizationContextDto(
    PopOptimizationSiteDto Pop,
    double PopAntennaHeightAglMeters,
    double? PopAntennaElevationAmsl,
    double SubscriberGainDbi,
    double SearchRadiusMeters,
    int BuildingCount,
    IReadOnlyList<OptimizationBuildingDto> Buildings
);
