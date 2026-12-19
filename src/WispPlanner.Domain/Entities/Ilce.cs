
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace WispPlanner.Domain.Entities;
/// <summary>
/// Represents a district within the administrative address hierarchy.
/// </summary>
/// <remarks>
/// A district belongs to a province and contains a collection
/// of neighborhoods.
///
/// Stores district identification, administrative relationships,
/// spatial geometry, and original source metadata.
///
/// Supports hierarchical address queries, geographical filtering,
/// administrative boundary visualization, and spatial analysis
/// within the wireless network planning system.
/// </remarks>
public class Ilce
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Guid IlId { get; set; }

    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }

 
    public Il? Il { get; set; }
    [NotMapped]
    public string? IlAdi => Il?.Name;
    public ICollection<Mahalle> Mahalleler { get; set; } = new List<Mahalle>();

}

