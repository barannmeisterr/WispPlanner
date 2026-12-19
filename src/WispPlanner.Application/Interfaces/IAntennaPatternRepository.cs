
using WispPlanner.Domain.Entities;

namespace WispPlanner.Application.Interfaces;
/// <summary>
/// Defines the repository contract for retrieving antenna
/// radiation patterns and associated technical specifications.
/// </summary>
/// <remarks>
/// Provides asynchronous operations for manufacturer retrieval,
/// manufacturer-based filtering, and antenna pattern lookup
/// using SHA-256 identifiers.
///
/// Supports frequency-based antenna retrieval for automatic
/// antenna selection and orientation optimization.
///
/// Exposes read-only collection interfaces for antenna results
/// and supports cooperative cancellation.
///
/// Separates antenna data acquisition from radiation pattern
/// evaluation and radio link optimization algorithms.
/// </remarks>
public interface IAntennaPatternRepository
{
    Task<IReadOnlyList<string>> GetManufacturersAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AntennaPattern>> GetAllAsync(
        string? manufacturer = null,
        CancellationToken cancellationToken = default);

    Task<AntennaPattern?> GetBySha256Async(
        string sha256,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AntennaPattern>>
        GetOptimizationAntennasAsync(
            double frequencyMHz,
            CancellationToken cancellationToken = default);
}
