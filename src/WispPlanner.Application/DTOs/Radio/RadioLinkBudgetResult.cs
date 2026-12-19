
namespace WispPlanner.Application.DTOs.Radio;
/// <summary>
/// Represents the calculated radio link budget and
/// feasibility assessment of a wireless connection.
/// </summary>
/// <remarks>
/// Contains link distance, operating frequency, free-space
/// path loss, transmission power, antenna gains, additional
/// signal losses, and estimated received signal power.
///
/// Includes receiver sensitivity, calculated link margin,
/// required fade margin, and link viability status.
///
/// Uses meters for distance, MHz for frequency, dBm for
/// absolute power, dBi for antenna gains, and dB for
/// propagation losses and link margins.
///
/// Link viability indicates whether the calculated link
/// margin satisfies the required fade margin.
///
/// Represents theoretical radio link performance rather
/// than guaranteed physical wireless connectivity.
///
/// Transfers calculated results from RadioLinkBudgetCalculator
/// without independently performing radio propagation calculations.
/// </remarks>
public sealed record RadioLinkBudgetResult(
    double DistanceMeters,
    double FrequencyMHz,
    double FreeSpacePathLossDb,
    double TransmitPowerDbm,
    double TransmitAntennaGainDbi,
    double ReceiveAntennaGainDbi,
    double AdditionalLossDb,
    double ReceivedPowerDbm,
    double ReceiverSensitivityDbm,
    double LinkMarginDb,
    double FadeMarginDb,
    bool IsLinkViable
);
