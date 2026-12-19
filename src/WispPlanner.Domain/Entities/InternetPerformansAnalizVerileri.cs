
using NetTopologySuite.Geometries;

namespace WispPlanner.Domain.Entities;
/// <summary>
/// Represents geospatial internet performance measurement data
/// used for regional network performance analysis.
/// </summary>
/// <remarks>
/// Stores aggregated internet performance metrics, including
/// average download and upload speeds in kilobits per second (Kbps),
/// latency measurements, test counts, and device counts.
///
/// Spatial information is represented through geometry, Quadkey
/// identifiers, and tile coordinates, enabling geographical
/// filtering and spatial aggregation of performance measurements.
///
/// Supports the identification of regions with poor internet
/// performance, potential wireless broadband service opportunities,
/// and data-driven network infrastructure planning.
///
/// These aggregated measurements provide indicators of regional
/// internet performance rather than definitive evidence of
/// infrastructure availability or individual subscriber experience.
/// </remarks>
public class InternetPerformansAnalizVerileri
{
    public int Id { get; set; }

    public Geometry? Geom { get; set; }

    public long? Fid { get; set; }

    public string? Quadkey { get; set; }

    public double? TileX { get; set; }

    public double? TileY { get; set; }

    public long? AvgDKbps { get; set; }

    public long? AvgUKbps { get; set; }

    public long? AvgLatMs { get; set; }

    public double? AvgLatDo { get; set; }

    public double? AvgLatUp { get; set; }

    public long? Tests { get; set; }

    public long? Devices { get; set; }
}
