using System.ComponentModel.DataAnnotations;

namespace WispPlanner.Application.DTOs.PopCandidates;
/// <summary>
/// Represents the editable information required to update
/// an existing POP candidate.
/// </summary>
/// <remarks>
/// Supports modifications to candidate identification details,
/// site characteristics, measured building height,
/// antenna mounting height, infrastructure availability,
/// property permission status, and field observations.
///
/// Preserves the original geographical location,
/// administrative address associations, and previously
/// recorded analytical results.
///
/// Separates editable operational information from
/// geographical and computational analysis data.
/// </remarks>
public sealed class UpdatePopCandidateRequest
{
    // ==========================================
    // 1. TEMEL BİLGİLER
    // ==========================================

    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = "";

    [StringLength(1000)]
    public string? KonumTarifi { get; set; }





    // ==========================================
    // 3. POP ADAYI SINIFLANDIRMASI
    // ==========================================

    public int AdayTuru { get; set; }

    public int YapiTuru { get; set; }


    // ==========================================
    // 4. YÜKSEKLİK BİLGİLERİ
    // ==========================================

    [Range(0, 1000)]
    public double? OlculenYapiYuksekligi { get; set; }

    [Range(0, 1000)]
    public double? AntenYuksekligi { get; set; }


    // ==========================================
    // 5. SAHA VE ALTYAPI BİLGİLERİ
    // ==========================================

    [Range(0, int.MaxValue)]
    public int? TahminiHaneSayisi { get; set; }

    public int ElektrikDurumu { get; set; }

    public int MulkIzniDurumu { get; set; }

    [StringLength(2000)]
    public string? MulkSahibiGorusmeNotu { get; set; }

    [StringLength(2000)]
    public string? BackhaulAciklamasi { get; set; }


    // ==========================================
    // 6. SAHA GÖZLEM VE PAZAR NOTLARI
    // ==========================================

    [StringLength(5000)]
    public string? SahaGozlemNotu { get; set; }

    [StringLength(5000)]
    public string? RakipPazarNotu { get; set; }
}