
namespace WispPlanner.Application.DTOs.Radio;
/// <summary>
/// Represents the configurable radio frequency parameters
/// required for wireless link budget calculations.
/// </summary>
/// <remarks>
/// Defines the operating frequency, transmitter output power,
/// subscriber antenna gain, receiver sensitivity, additional
/// signal losses, and required fade margin.
///
/// Additional losses represent configurable attenuation
/// caused by cables, connectors, and other system components.
///
/// Fade margin provides a safety allowance against potential
/// signal degradation during wireless communication.
///
/// Additional loss and fade margin default to zero decibels
/// when not explicitly configured.
///
/// Uses required and init-only properties to enforce
/// initialization of essential radio parameters and prevent
/// subsequent property reassignment.
///
/// Provides a reusable configuration model for radio link
/// budget calculations and automatic antenna optimization.
///
/// Numerical validation is delegated to
/// RadioLinkBudgetCalculator.
/// </remarks>
public sealed record RadioLinkProfile
{
    // Çalışma frekansı
    public required double FrequencyMHz { get; init; }

    // POP tarafındaki verici çıkış gücü
    public required double TransmitPowerDbm { get; init; }

    // Abone anteninin kazancı
    public required double SubscriberGainDbi { get; init; }

    // Kablo, konnektör vb. toplam ek kayıp
    public double AdditionalLossDb { get; init; } = 0;

    // Bağlantının kullanılabilir sayılması için
    // gereken minimum alınan sinyal gücü
    public required double ReceiverSensitivityDbm { get; init; }

    // Sinyal seviyesinin eşikten ne kadar
    // yüksek olmasını istediğimiz
    public double FadeMarginDb { get; init; } = 0;
}
