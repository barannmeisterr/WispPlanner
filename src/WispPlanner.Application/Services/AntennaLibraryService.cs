
using WispPlanner.Application.Interfaces;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Application.Services;
/// <summary>
/// Provides application-level access to antenna radiation
/// patterns, manufacturers, and antenna model information.
/// </summary>
/// <remarks>
/// <para>
/// ANTENNA LIBRARY OPERATIONS
/// </para>
/// Supports asynchronous retrieval of antenna manufacturers,
/// antenna models, and individual radiation patterns.
///
/// Provides optional manufacturer-based filtering and
/// SHA-256-based antenna pattern identification.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// the IAntennaPatternRepository abstraction.
///
/// Acts as an intermediary between presentation components
/// and antenna data persistence operations.
///
/// Maintains separation of concerns and follows the
/// Dependency Inversion Principle (DIP).
///
/// <para>
/// ASYNCHRONOUS EXECUTION
/// </para>
/// Returns repository tasks directly without introducing
/// unnecessary async/await state machines.
///
/// Propagates cancellation tokens to repository operations.
///
/// <para>
/// DESIGN SCOPE
/// </para>
/// Does not independently perform database queries,
/// antenna pattern parsing, radiation pattern evaluation,
/// radio link calculations, or antenna optimization.
///
/// Delegates data retrieval operations to the underlying
/// repository implementation without additional processing.
/// </remarks>
public sealed class AntennaLibraryService
{
    private readonly IAntennaPatternRepository _repository;

    public AntennaLibraryService(
        IAntennaPatternRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<string>>
        GetManufacturersAsync(
            CancellationToken cancellationToken = default)
    {
        return _repository.GetManufacturersAsync(
            cancellationToken);
    }

    public Task<IReadOnlyList<AntennaPattern>>
        GetModelsAsync(
            string? manufacturer = null,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(
            manufacturer,
            cancellationToken);
    }

    public Task<AntennaPattern?>
        GetPatternAsync(
            string sha256,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetBySha256Async(
            sha256,
            cancellationToken);
    }
}
