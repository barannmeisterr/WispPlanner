
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace WispPlanner.Domain.Entities;
/// <summary>
/// Represents a road or street within the administrative address hierarchy.
/// </summary>
/// <remarks>
/// A road belongs to a neighborhood and contains a collection
/// of associated building address records.
///
/// Stores road identification, administrative relationships,
/// spatial geometry, and original source metadata.
///
/// Provides derived neighborhood, district, and province names
/// through navigation properties without storing redundant
/// administrative information in the database.
///
/// Supports hierarchical address queries, building retrieval,
/// geographical visualization, and spatial filtering within
/// the wireless network planning system.
///
/// Spatial geometry enables geographical operations through
/// NetTopologySuite and PostGIS, while JSON documents preserve
/// original source attributes and geometry representations.
///
/// Serves as an intermediate administrative entity connecting
/// neighborhood-level geographical data with individual
/// building address records.
/// </remarks>
public class Yol
{
    public Guid Id { get; set; }

    public Guid MahalleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Mahalle?Mahalle{ get; set; }
    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }
    public ICollection<Bina> Binalar { get; set; } = new List<Bina>();

    [NotMapped]
    public string? MahalleAdi => Mahalle?.Name;
    [NotMapped]
    public string? IlceAdi => Mahalle?.Ilce?.Name;
    [NotMapped]
    public string? IlAdi => Mahalle?.Ilce?.Il?.Name;

}

