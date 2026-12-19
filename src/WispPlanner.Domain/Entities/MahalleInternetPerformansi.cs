
using NetTopologySuite.Geometries;

namespace WispPlanner.Domain.Entities;
/// <summary>
/// Represents aggregated internet performance statistics
/// at the neighborhood level.
/// </summary>
/// <remarks>
/// Stores neighborhood identification, district association,
/// spatial geometry, and aggregated network performance metrics.
///
/// Performance metrics include download and upload speeds in
/// megabits per second (Mbps), latency in milliseconds (ms),
/// the number of contributing spatial cells, and estimated
/// test weight.
///
/// Spatial geometry enables geographical visualization,
/// neighborhood-level performance comparisons, and integration
/// with other geospatial datasets.
///
/// Supports the identification of underserved areas, potential
/// wireless broadband deployment opportunities, and strategic
/// POP infrastructure planning.
///
/// Aggregated performance measurements indicate regional
/// internet service quality but do not independently establish
/// infrastructure availability or actual subscriber demand.
/// </remarks>
public class MahalleInternetPerformansi
{
    public Guid MahalleId { get; set; }

    public string MahalleAdi { get; set; } = string.Empty;

    public Guid? IlceId { get; set; }

    public Geometry? Geometry { get; set; }

    public decimal? DownloadMbps { get; set; }

    public decimal? UploadMbps { get; set; }

    public decimal? LatencyMs { get; set; }

    public long HucreSayisi { get; set; }

    public decimal? TahminiTestAgirligi { get; set; }
}
