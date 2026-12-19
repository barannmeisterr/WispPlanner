
namespace WispPlanner.Application.DTOs.PopCandidates;
/// <summary>
/// Represents the result of a successful POP candidate
/// creation operation.
/// </summary>
/// <remarks>
/// Contains the assigned candidate identifier, name,
/// geographical coordinates, and creation timestamp.
///
/// Provides a lightweight response without exposing
/// the complete persisted domain entity.
/// </remarks>
public sealed class CreatePopCandidateResult
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
