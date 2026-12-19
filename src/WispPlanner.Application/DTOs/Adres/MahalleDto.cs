
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace WispPlanner.Application.DTOs.Adres;
/// <summary>
/// Represents neighborhood-level administrative information
/// within the geographical address hierarchy.
/// </summary>
/// <remarks>
/// Used to transfer neighborhood records associated
/// with a selected district.
///
/// Supports hierarchical address selection and
/// neighborhood-based geographical filtering.
/// </remarks>
public class MahalleDto
{
    public Guid Id { get; set; }

    public Guid IlceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }
}

