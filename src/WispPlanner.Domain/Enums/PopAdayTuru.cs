
namespace WispPlanner.Domain.Enums;
/// <summary>
/// Defines the functional classification of a candidate location
/// within the wireless network infrastructure.
/// </summary>
/// <remarks>
/// Distinguishes between Point of Presence (POP) locations,
/// central stations, and intermediate relay points.
///
/// Supports candidate classification according to the intended
/// operational role of each location within the network topology.
///
/// Provides a standardized representation of infrastructure roles
/// for candidate management and network deployment planning.
/// </remarks>
public enum PopAdayTuru
{
    PopNoktasi = 1,
    MerkezIstasyon = 2,
    RoleAraNokta = 3
}

