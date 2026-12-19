
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace WispPlanner.Application.DTOs.Adres;
/// <summary>
/// Represents building-level address and geographical
/// information transferred between application layers.
/// </summary>
/// <remarks>
/// Used by the address retrieval pipeline to transfer
/// building records associated with streets and neighborhoods.
///
/// Separates application-level data representation from
/// domain entities and database persistence models.
/// </remarks>
public class BinaDto
{
    public Guid Id { get; set; }

    public Guid YolId { get; set; }

    public Guid MahalleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Geometry? Geometry { get; set; }

    public JsonDocument? Properties { get; set; }

    public JsonDocument? RawGeometry { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public double? DsmYukseklikGem15Dsmp95 { get; set; }

    public double? DtmYukseklikGem15Dtm { get; set; }

    public double? TahminiBinaYuksekligi { get; set; }
}
