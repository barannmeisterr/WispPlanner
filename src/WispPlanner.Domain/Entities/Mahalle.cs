
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace WispPlanner.Domain.Entities;
/// <summary>
/// Represents a neighborhood within the administrative address hierarchy.
/// </summary>
/// <remarks>
/// A neighborhood belongs to a district and contains collections
/// of associated roads and building address records.
///
/// Stores neighborhood identification, administrative relationships,
/// spatial geometry, and original source metadata.
///
/// Serves as the primary geographical unit for POP candidate discovery,
/// building distribution analysis, terrain and surface elevation
/// statistics, and wireless network coverage planning.
///
/// Spatial geometry enables boundary-based building queries,
/// geographical buffering, raster-based elevation analysis,
/// and spatial filtering through NetTopologySuite and PostGIS.
/// </remarks>
public class Mahalle
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Guid IlceId { get; set; }

    public Ilce?Ilce { get; set; }

    [NotMapped]
    public string? IlceAdi => Ilce?.Name;
    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }
    public ICollection<Yol> Yollar { get; set; } = new List<Yol>();
    public ICollection<Bina> Binalar { get; set; } = new List<Bina>();
}

