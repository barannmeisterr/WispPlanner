
using WispPlanner.Application.DTOs.PopCandidates;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Application.Interfaces;
/// <summary>
/// Defines the repository contract for persistence and
/// management of registered Point of Presence (POP) candidates.
/// </summary>
/// <remarks>
/// Provides asynchronous operations for candidate creation,
/// retrieval, modification, and deletion.
///
/// Supports geographical location existence checks to assist
/// in preventing duplicate candidate registration.
///
/// Uses domain entities for persistence operations and
/// application DTOs for retrieval and update operations.
///
/// Supports cooperative cancellation through CancellationToken.
///
/// Abstracts database-specific persistence mechanisms from
/// application services and candidate management logic.
/// </remarks>
public interface IPopCandidateRepository
{
    Task AddAsync(
        Pop_adaylari candidate,
        CancellationToken cancellationToken = default);
   
    Task<IReadOnlyList<PopCandidateListItem>>
    GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
    Guid id,
    UpdatePopCandidateRequest request,
    CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
    Guid id,
    CancellationToken cancellationToken = default);


    Task<bool> ExistsAtLocationAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default);
}
