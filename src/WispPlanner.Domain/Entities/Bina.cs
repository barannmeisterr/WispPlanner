
using NetTopologySuite.Geometries;
using System.Text.Json;
using System.ComponentModel.DataAnnotations.Schema;
namespace WispPlanner.Domain.Entities;
/// <summary>
/// Represents a georeferenced building address record within
/// the administrative hierarchy of a province, district,
/// neighborhood, and road.
/// </summary>
/// <remarks>
/// Stores building identification, spatial geometry, source metadata,
/// legacy elevation values, and GEM-15 elevation measurements.
///
/// Building records serve as input for POP candidate discovery,
/// spatial indexing, line-of-sight analysis, antenna optimization,
/// and wireless network coverage estimation.
///
/// GEM-15 elevation values are derived from raster data with a
/// spatial resolution of 15 meters. The sampling strategy selects
/// the cell with the highest nDSM P95 value within a 3x3 neighborhood
/// surrounding the original building location.
///
/// Estimated building heights are derived from elevation models
/// and should not be interpreted as field-verified measurements.
/// </remarks>
public class Bina
{
    public Guid Id { get; set; }

    public Guid YolId { get; set; }

    
    public Guid MahalleId { get; set; }

    public Mahalle?Mahalle { get; set; }
    
    
    public Yol?Yol { get; set; }

    [NotMapped]
    public string? YolAdi => Yol?.Name;
    [NotMapped]
    public string? MahalleAdi => Mahalle?.Name;
    [NotMapped]
    public string? IlceAdi => Mahalle?.Ilce?.Name;
    [NotMapped]
    public string? IlAdi => Mahalle?.Ilce?.Il?.Name;

    public string Name { get; set; } = string.Empty;

    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public double? DsmYukseklik { get; set; }

    public double? DtmYukseklik { get; set; }

    public double? TahminiBinaYuksekligi { get; set; }
    public double ? gem15_dsm {  get; set; }
    public double? gem15_dtm { get; set; }

    public double? gem15_dsm_p05 { get; set; }
    public double? gem15_dsm_p50 { get; set; }
    public double? gem15_dsm_p95 { get; set; }

    public double? gem15_dsm_std { get; set; }

    public double? gem15_ndsm { get; set; }

    public double? gem15_ndsm_p05 { get; set; }

    public double? gem15_ndsm_p50 { get; set; }

    public double? gem15_ndsm_p95 { get; set; }

    public double? gem15_percentile_spread { get; set; }

    public double? gem15_upper_deviation { get; set; }

    public double? gem15_lower_deviation { get; set; }

    public short? gem15_offset_x {  get; set; }

    public short? gem15_offset_y { get; set; }

    public Geometry? gem15_sample_geometry { get; set; }

    public double? gem15_center_ndsm_p95 { get; set; }

    public double? gem15_height_gain { get; set; }
}