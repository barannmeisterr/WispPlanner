
using WispPlanner.Application.DTOs.Radio;

namespace WispPlanner.Application.Algorithms;
/// <summary>
/// Calculates radio link budgets and evaluates wireless link
/// feasibility using the Free Space Path Loss (FSPL) model,
/// antenna gains, transmission power, and receiver sensitivity.
/// </summary>
/// <remarks>
/// <para>
/// INPUT VALIDATION
/// </para>
/// Validates all numerical input parameters before performing
/// radio propagation calculations.
///
/// Requires positive and finite distance and frequency values,
/// non-negative additional losses and fade margin, and finite
/// transmission power, antenna gains, and receiver sensitivity.
///
/// <para>
/// FREE SPACE PATH LOSS (FSPL)
/// </para>
/// Calculates signal attenuation caused by electromagnetic
/// wave propagation through free space.
///
/// Converts the supplied distance from meters to kilometers
/// and applies the following mathematical model:
///
/// FSPL = 32.44 + 20 * log10(f) + 20 * log10(d).
///
/// Where:
/// - f represents the operating frequency in MHz.
/// - d represents the link distance in kilometers.
/// - FSPL represents the propagation loss in decibels.
///
/// <para>
/// RECEIVED SIGNAL POWER
/// </para>
/// Calculates the estimated received signal power by combining
/// transmission power, directional transmitting antenna gain,
/// subscriber antenna gain, and propagation losses.
///
/// P_rx = P_tx + G_tx + G_rx - FSPL - L_additional.
///
/// Power values are expressed in dBm, antenna gains in dBi,
/// and propagation losses in dB.
///
/// <para>
/// LINK MARGIN AND FEASIBILITY
/// </para>
/// Calculates the available link margin relative to the
/// receiver sensitivity threshold.
///
/// LinkMargin = P_rx - ReceiverSensitivity.
///
/// A wireless link is classified as viable when its calculated
/// link margin is greater than or equal to the required
/// fade margin.
///
/// The fade margin provides an engineering allowance for
/// potential signal degradation.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Provides the mathematical radio link evaluation component
/// used by AutomaticAntennaOptimizer.
///
/// Operates independently of database access, geographical
/// data acquisition, antenna pattern interpretation, and
/// antenna orientation optimization.
///
/// Accepts precomputed link distances and directional antenna
/// gains from the calling algorithm.
///
/// Performs deterministic calculations without maintaining
/// mutable internal state.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Time complexity: O(1).
/// Auxiliary space complexity: O(1).
///
/// Performs a fixed number of validation checks,
/// logarithmic calculations, arithmetic operations,
/// and numerical comparisons for each radio link.
///
/// <para>
/// MODEL LIMITATIONS
/// </para>
/// Assumes free-space propagation with configurable
/// additional signal losses.
///
/// Does not independently evaluate terrain obstructions,
/// building interference, line-of-sight visibility,
/// Fresnel zone clearance, diffraction, multipath propagation,
/// or radio frequency interference.
///
/// A viable link result indicates that the configured radio
/// link budget requirements are satisfied, rather than
/// guaranteeing physical wireless connectivity.
///
/// Returns calculated propagation losses, received power,
/// link margin, and feasibility through RadioLinkBudgetResult.
/// </remarks>
public sealed class RadioLinkBudgetCalculator
{
    public RadioLinkBudgetResult Calculate(
        double distanceMeters,
        double transmitAntennaGainDbi,
        RadioLinkProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        ValidatePositiveFinite(
            distanceMeters, nameof(distanceMeters));

        ValidatePositiveFinite(
            profile.FrequencyMHz,
            nameof(profile.FrequencyMHz));

        ValidateFinite(
            transmitAntennaGainDbi,
            nameof(transmitAntennaGainDbi));

        ValidateFinite(
            profile.TransmitPowerDbm,
            nameof(profile.TransmitPowerDbm));

        ValidateFinite(
            profile.SubscriberGainDbi,
            nameof(profile.SubscriberGainDbi));

        ValidateFinite(
            profile.ReceiverSensitivityDbm,
            nameof(profile.ReceiverSensitivityDbm));

        ValidateNonNegativeFinite(
            profile.AdditionalLossDb,
            nameof(profile.AdditionalLossDb));

        ValidateNonNegativeFinite(
            profile.FadeMarginDb,
            nameof(profile.FadeMarginDb));

        // Metre -> kilometre
        double distanceKm = distanceMeters / 1000.0;

        // Free Space Path Loss (FSPL)
        // Frekans: MHz
        // Mesafe: km
        double fsplDb =
            32.44 +
            20.0 * Math.Log10(profile.FrequencyMHz) +
            20.0 * Math.Log10(distanceKm);

        // Alınan sinyal gücü (dBm)
        double receivedPowerDbm =
            profile.TransmitPowerDbm +
            transmitAntennaGainDbi +
            profile.SubscriberGainDbi -
            fsplDb -
            profile.AdditionalLossDb;

        // Alıcı hassasiyetine göre bağlantı marjı
        double linkMarginDb =
            receivedPowerDbm -
            profile.ReceiverSensitivityDbm;

        // Bağlantı değerlendirmesi
        bool isLinkViable =
            linkMarginDb >= profile.FadeMarginDb;

        return new RadioLinkBudgetResult(
            DistanceMeters: distanceMeters,
            FrequencyMHz: profile.FrequencyMHz,
            FreeSpacePathLossDb: fsplDb,
            TransmitPowerDbm: profile.TransmitPowerDbm,
            TransmitAntennaGainDbi: transmitAntennaGainDbi,
            ReceiveAntennaGainDbi: profile.SubscriberGainDbi,
            AdditionalLossDb: profile.AdditionalLossDb,
            ReceivedPowerDbm: receivedPowerDbm,
            ReceiverSensitivityDbm: profile.ReceiverSensitivityDbm,
            LinkMarginDb: linkMarginDb,
            FadeMarginDb: profile.FadeMarginDb,
            IsLinkViable: isLinkViable
        );
    }

    private static void ValidatePositiveFinite(
        double value,
        string parameterName)
    {
        if (!double.IsFinite(value) || value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                "Değer pozitif ve sonlu olmalıdır.");
        }
    }

    private static void ValidateNonNegativeFinite(
        double value,
        string parameterName)
    {
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                "Değer negatif olamaz ve sonlu olmalıdır.");
        }
    }

    private static void ValidateFinite(
        double value,
        string parameterName)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                "Değer sonlu olmalıdır.");
        }
    }
}
