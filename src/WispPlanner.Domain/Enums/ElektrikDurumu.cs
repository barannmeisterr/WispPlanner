
namespace WispPlanner.Domain.Enums;
/// <summary>
/// Defines the electrical power availability status of a POP candidate.
/// </summary>
/// <remarks>
/// Classifies candidate locations according to existing electrical
/// infrastructure, additional installation requirements, and the
/// feasibility of establishing a power supply.
///
/// Supports field surveys, infrastructure feasibility assessments,
/// and operational readiness evaluation before POP deployment.
/// </remarks>
public enum ElektrikDurumu
{
    Bilinmiyor = 0,
    VarHazir = 1,
    VarYeniHatGerekli = 2,
    YokGetirilebilir = 3,
    YokGetirilemez = 4
}

