namespace WispPlanner.Application.DTOs.PopCandidates;
/// <summary>
/// Represents a registered POP candidate returned
/// by candidate retrieval and listing operations.
/// </summary>
/// <remarks>
/// Consolidates candidate identification, geographical location,
/// address information, physical site characteristics,
/// infrastructure availability, and field observation details.
///
/// Includes associated geographical analysis, visibility
/// statistics, and optimization results when available.
///
/// Provides a unified data representation for candidate
/// management, geographical visualization, and result inspection
/// without directly exposing the persisted domain entity.
/// </remarks>
public sealed class PopCandidateListItem
{
    public Guid Id { get; set; }

    public string Name { get; set; } = "";

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public Guid? MahalleId { get; set; }

    public Guid? YolId { get; set; }

    public string? MahalleAdi { get; set; }

    public string? YolAdi { get; set; }

    public string? IlceAdi { get; set; }

    public string KonumTarifi { get; set; } = "";

    public string AdayTuru { get; set; } = "";

    public string YapiTuru { get; set; } = "";

    public string ElektrikDurumu { get; set; } = "";

    public string MulkIzniDurumu { get; set; } = "";

    public double? DsmYukseklik { get; set; }

    public double? DtmYukseklik { get; set; }

    public double? TahminiBinaYuksekligi { get; set; }

    public double? OlculenYapiYuksekligi { get; set; }

    public double? AntenYuksekligi { get; set; }

    public int? TahminiHaneSayisi { get; set; }

    public string? MulkSahibiGorusmeNotu { get; init; }

    public string? BackhaulAciklamasi { get; set; }

    public string? SahaGozlemNotu { get; set; }

    public string? RakipPazarNotu { get; set; }

    public PopCandidateAnalysisDto? Analysis { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}