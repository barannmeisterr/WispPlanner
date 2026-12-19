
using NetTopologySuite.Geometries;
using System.Text.Json;

namespace WispPlanner.Domain.Entities;
/// <summary>
/// Represents a province within the administrative address hierarchy.
/// </summary>
/// <remarks>
/// A province constitutes the highest administrative level in the
/// address hierarchy used by WispPlanner:
/// Province, District, Neighborhood, Road, and Building.
///
/// Stores provincial identification, associated districts, spatial
/// geometry, and original source metadata.
///
/// Supports hierarchical address queries, geographical filtering,
/// and spatial analysis within the wireless network planning system.
/// </remarks>

public class Il
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Ilce> Ilceler { get; set; } = new List<Ilce>();
    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }
}
