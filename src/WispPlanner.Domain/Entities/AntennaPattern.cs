
using System.Text.Json;

namespace WispPlanner.Domain.Entities;

/// <summary>
/// Represents an imported antenna radiation pattern, including its
/// identification, technical specifications, radiation samples,
/// source metadata, and data quality information.
/// </summary>
/// <remarks>
/// Antenna patterns provide the technical data required for directional
/// gain evaluation, RF link budget calculations, and antenna optimization
/// in wireless network planning.
///
/// Technical specifications and radiation samples are stored as JSON
/// documents to accommodate different antenna manufacturers and
/// source file formats.
/// </remarks>

public class AntennaPattern
{
    public string PatternSha256 { get; set; } = string.Empty;

    public string Manufacturer { get; set; } = string.Empty;

    public string ModelName { get; set; } = string.Empty;

    public string AntennaCategory { get; set; } = string.Empty;

    public string Polarization { get; set; } = string.Empty;

    public string SourceArchive { get; set; } = string.Empty;

    public string SourceMember { get; set; } = string.Empty;

    public string SourceFormat { get; set; } = string.Empty;

    public int SampleCount { get; set; }

    public string QualityStatus { get; set; } = string.Empty;

    public string AngleMapping { get; set; } = string.Empty;

    public string ValueSemantics { get; set; } = string.Empty;

    public JsonDocument TechnicalSpecs { get; set; } = null!;

    public JsonDocument Samples { get; set; } = null!;

    public DateTime ImportedAt { get; set; }
}
