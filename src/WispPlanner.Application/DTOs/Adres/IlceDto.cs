
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace WispPlanner.Application.DTOs.Adres;
/// <summary>
/// Represents district-level administrative information
/// within the geographical address hierarchy.
/// </summary>
/// <remarks>
/// Used to transfer district records associated with
/// a selected province.
///
/// Supports hierarchical address retrieval and
/// district-based filtering across application layers.
/// </remarks>
public class IlceDto
{
    public Guid Id { get; set; }

    public Guid IlId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }
}

