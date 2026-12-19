
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace WispPlanner.Application.DTOs.Adres;
/// <summary>
/// Represents province-level administrative information
/// within the geographical address hierarchy.
/// </summary>
/// <remarks>
/// Serves as the highest administrative level in the
/// hierarchical address selection process.
///
/// Used to transfer province information without directly
/// exposing domain entities or persistence models.
/// </remarks>
public class IlDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }
}
