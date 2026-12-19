
namespace WispPlanner.Domain.Enums;
/// <summary>
/// Defines the physical structure or geographical feature
/// associated with a POP candidate.
/// </summary>
/// <remarks>
/// Classifies potential installation locations, including building
/// rooftops, poles, telecommunications towers, hills, mountain
/// summits, industrial facilities, and water storage structures.
///
/// Supports structural classification, field surveys, antenna
/// installation planning, and physical site feasibility assessments.
///
/// The Other category accommodates candidate structures that
/// do not belong to the predefined classifications.
///
/// Structural classification alone does not establish installation
/// suitability, load-bearing capacity, or deployment feasibility.
/// </remarks>
public enum PopYapiTuru
{
    BinaCatisi = 1,
    Direk = 2,
    TelekomunikasyonKulesi = 3,
    Tepe = 4,
    DagZirvesi = 5,
    SanayiTesisi = 6,
    SuDeposu = 7,
    Diger = 99
}
