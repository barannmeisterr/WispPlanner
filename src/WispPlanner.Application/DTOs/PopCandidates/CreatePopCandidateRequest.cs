using System.ComponentModel.DataAnnotations;
using WispPlanner.Domain.Enums;

namespace WispPlanner.Application.DTOs.PopCandidates;
/// <summary>
/// Represents the input data required to create
/// a new Point of Presence (POP) candidate.
/// </summary>
/// <remarks>
/// Contains geographical coordinates, address information,
/// physical installation characteristics, infrastructure
/// availability, and field observation details.
///
/// Supports both manual candidate registration and candidate
/// creation using automated POP discovery results.
///
/// May include analytical data containing elevation measurements,
/// visibility statistics, and optimization results.
/// </remarks>
public sealed class CreatePopCandidateRequest
{
    public Guid? Id { get; set; }

    public PopCandidateAnalysisDto? Analysis { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public PopAdayTuru? AdayTuru { get; set; }

    [Required]
    public PopYapiTuru? YapiTuru { get; set; }

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    public Guid? MahalleId { get; set; }

    public Guid? YolId { get; set; }

    [StringLength(150)]
    public string? IlceAdi { get; set; }

    [StringLength(300)]
    public string? MahalleAdi { get; set; }

    [StringLength(300)]
    public string? YolAdi { get; set; }

    [StringLength(1000)]
    public string? KonumTarifi { get; set; }

    [Range(0, 1000)]
    public double? TahminiBinaYuksekligi { get; set; }

    [Range(0, 1000)]
    public double? OlculenYapiYuksekligi { get; set; }

    [Range(0, 1000)]
    public double? AntenYuksekligi { get; set; }

    [Range(0, int.MaxValue)]
    public int? TahminiHaneSayisi { get; set; }

    public ElektrikDurumu ElektrikDurumu { get; set; }
        = ElektrikDurumu.Bilinmiyor;

    public MulkIzniDurumu MulkIzniDurumu { get; set; }
        = MulkIzniDurumu.Gorusulmedi;

    [StringLength(2000)]
    public string? MulkSahibiGorusmeNotu { get; set; }

    [StringLength(2000)]
    public string? BackhaulAciklamasi { get; set; }

    [StringLength(5000)]
    public string? SahaGozlemNotu { get; set; }

    [StringLength(5000)]
    public string? RakipPazarNotu { get; set; }

    public double? DtmYukseklik { get; set; }

    public double? DsmYukseklik { get; set; }
}