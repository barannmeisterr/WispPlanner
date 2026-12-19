using System.Text.Json;
using NetTopologySuite.Geometries;

namespace WispPlanner.Application.DTOs.PopDiscovery;
/// <summary>
/// Represents a building record used in automated POP
/// discovery and geographical visibility analysis.
/// </summary>
/// <remarks>
/// Contains building identification, administrative address
/// information, geographical coordinates, and elevation data.
///
/// Includes GEM-15 surface and terrain measurements,
/// normalized building heights, raster sampling offsets,
/// and projected coordinates in EPSG:32636.
///
/// Provides the geographical input required by spatial
/// indexing, candidate selection, and LOS algorithms.
///
/// Building records can be loaded into a shared in-memory
/// collection and reused across multiple POP candidates.
/// </remarks>
public class BinaDto
{
    public Guid Id { get; set; }

    public Guid YolId { get; set; }


    public Guid MahalleId { get; set; }

   

    public string Name { get; set; } = string.Empty;

    public string? IlceAdi { get; set; }

    public string? MahalleAdi { get; set; }

    public string? YolAdi { get; set; }


    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public double? DsmYukseklik { get; set; }

    public double? DtmYukseklik { get; set; }

    public double? TahminiBinaYuksekligi { get; set; }
    public double? gem15_dsm { get; set; }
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

    public short? gem15_offset_x { get; set; }

    public short? gem15_offset_y { get; set; }

    public Geometry? gem15_sample_geometry { get; set; }

    public double? gem15_center_ndsm_p95 { get; set; }

    public double? gem15_height_gain { get; set; }

    public Geometry? geometry_utm { get; set; }
}
