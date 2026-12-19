
using WispPlanner.Application.DTOs.Optimization;

namespace WispPlanner.Application.Interfaces;
/// <summary>
/// Defines the repository contract for retrieving geographical
/// and physical site information required by POP optimization.
/// </summary>
/// <remarks>
/// Provides asynchronous retrieval of a selected POP site
/// and surrounding building records within a specified radius.
///
/// Supplies site elevation parameters, building coordinates,
/// distances, azimuths, and rooftop elevation information
/// required by antenna and sector optimization algorithms.
///
/// Supports cooperative cancellation and exposes a read-only
/// collection interface for surrounding building records.
///
/// Separates spatial data acquisition from radio link budget
/// calculations, antenna selection, sector orientation,
/// and optimization logic.
/// </remarks>
public interface IPopOptimizationRepository
{
    Task<PopOptimizationSiteDto?> GetPopAsync(
        Guid popId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OptimizationBuildingDto>>
        GetNearbyBuildingsAsync(
            Guid popId,
            double radiusMeters,
            CancellationToken cancellationToken = default);
}
