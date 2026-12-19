
namespace WispPlanner.Application.Radio;
/// <summary>
/// Represents the calculated radio propagation results
/// and threshold assessment of a wireless link.
/// </summary>
/// <remarks>
/// Contains link distance, free-space path loss,
/// estimated received signal power, and link margin.
///
/// Indicates whether the wireless link satisfies both
/// the configured receiver sensitivity threshold and
/// maximum coverage radius.
///
/// Represents theoretical radio link performance rather
/// than guaranteed physical wireless connectivity.
/// </remarks>
public sealed record RadioLinkResult(
    double DistanceMeters,
    double FreeSpacePathLossDb,
    double ReceivedPowerDbm,
    double LinkMarginDb,
    bool MeetsReceiverThreshold
);
/// <summary>
/// Provides stateless radio link calculations based on
/// the Free Space Path Loss (FSPL) propagation model.
/// </summary>
/// <remarks>
/// <para>
/// FREE SPACE PATH LOSS
/// </para>
/// Converts the supplied distance from meters to kilometers
/// and calculates propagation loss using:
///
/// FSPL = 32.44 + 20 * log10(d) + 20 * log10(f).
///
/// Where d represents distance in kilometers and
/// f represents operating frequency in MHz.
///
/// <para>
/// RECEIVED SIGNAL POWER
/// </para>
/// Calculates received signal power by combining
/// transmitter power, transmitting and receiving
/// antenna gains, and propagation losses.
///
/// P_rx = P_tx + G_a + G_b - FSPL - L_additional.
///
/// <para>
/// LINK FEASIBILITY
/// </para>
/// Calculates the available link margin relative
/// to the configured receiver sensitivity threshold.
///
/// A link satisfies the configured requirements when:
///
/// - Distance does not exceed the coverage radius.
/// - Calculated link margin is greater than or equal to zero.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Time complexity: O(1).
/// Auxiliary space complexity: O(1).
///
/// Performs a fixed number of mathematical operations
/// without database access or mutable internal state.
///
/// <para>
/// MODEL LIMITATIONS
/// </para>
/// Assumes free-space propagation with configurable
/// additional signal losses.
///
/// Does not independently evaluate antenna heights,
/// terrain obstructions, LOS, Fresnel zone clearance,
/// diffraction, or interference.
///
/// Does not apply a separate configurable fade margin.
///
/// Returns calculated propagation metrics and threshold
/// assessment through RadioLinkResult.
/// </remarks>
public static class RadioLinkCalculator
{
    public static RadioLinkResult Calculate(
        double distanceMeters,
        RadioParameters radio)
    {
        if (radio is null)
            throw new ArgumentNullException(nameof(radio));

        if (distanceMeters <= 0 ||
            radio.FrequencyMhz <= 0 ||
            radio.CoverageRadiusMeters <= 0 ||
            radio.AdditionalLossDb < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(distanceMeters),
                "Radyo parametreleri geçersiz.");
        }

        // FSPL: mesafe km, frekans MHz
        double distanceKm = distanceMeters / 1000.0;

        double fsplDb =
            32.44 +
            20.0 * Math.Log10(distanceKm) +
            20.0 * Math.Log10(radio.FrequencyMhz);

        double receivedPowerDbm =
            radio.TxPowerDbm +
            radio.AntennaAGainDbi +
            radio.AntennaBGainDbi -
            fsplDb -
            radio.AdditionalLossDb;

        double linkMarginDb =
            receivedPowerDbm - radio.RxThresholdDbm;

        bool meetsThreshold =
            distanceMeters <= radio.CoverageRadiusMeters &&
            linkMarginDb >= 0;

        return new RadioLinkResult(
            DistanceMeters: distanceMeters,
            FreeSpacePathLossDb: fsplDb,
            ReceivedPowerDbm: receivedPowerDbm,
            LinkMarginDb: linkMarginDb,
            MeetsReceiverThreshold: meetsThreshold
        );
    }
}

