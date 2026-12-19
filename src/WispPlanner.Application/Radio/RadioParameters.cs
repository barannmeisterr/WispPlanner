
namespace WispPlanner.Application.Radio;
/// <summary>
/// Represents configurable physical and radio frequency
/// parameters for wireless link calculations.
/// </summary>
/// <remarks>
/// Defines antenna heights, antenna gains, transmission
/// power, operating frequency, receiver sensitivity,
/// additional signal losses, and maximum coverage radius.
///
/// Provides the following default configuration:
///
/// - Transmitting antenna height: 15 meters.
/// - Receiving antenna height: 15 meters.
/// - Transmitting antenna gain: 30 dBi.
/// - Receiving antenna gain: 30 dBi.
/// - Transmission power: 25 dBm.
/// - Operating frequency: 5800 MHz.
/// - Receiver sensitivity: -75 dBm.
/// - Additional signal losses: 0 dB.
/// - Maximum coverage radius: 3000 meters.
///
/// Uses init-only properties to prevent property
/// reassignment after object initialization.
///
/// Antenna height parameters describe installation
/// characteristics but are not directly used by the
/// current RadioLinkCalculator implementation.
/// </remarks>
public sealed record RadioParameters
{
    public double AntennaAHeightMeters { get; init; } = 15;
    public double AntennaAGainDbi { get; init; } = 30;

    public double AntennaBHeightMeters { get; init; } = 15;
    public double AntennaBGainDbi { get; init; } = 30;

    public double TxPowerDbm { get; init; } = 25;
    public double FrequencyMhz { get; init; } = 5800;
    public double RxThresholdDbm { get; init; } = -75;

    public double AdditionalLossDb { get; init; } = 0;
    public double CoverageRadiusMeters { get; init; } = 3000;
}
