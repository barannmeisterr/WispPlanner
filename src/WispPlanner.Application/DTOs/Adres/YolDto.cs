
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace WispPlanner.Application.DTOs.Adres;
/// <summary>
/// Represents street and road information within
/// the geographical address hierarchy.
/// </summary>
/// <remarks>
/// Used to transfer road records associated with
/// a selected neighborhood.
///
/// Supports hierarchical address selection and
/// road-based building retrieval operations.
/// </remarks>
public class YolDto
{
    public Guid Id { get; set; }

    public Guid MahalleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }
}
