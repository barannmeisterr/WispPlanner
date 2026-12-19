
using Microsoft.AspNetCore.Mvc;
using WispPlanner.Application.Algorithms;
using WispPlanner.Application.DTOs.Optimization;
using WispPlanner.Application.DTOs.Radio;
using WispPlanner.Application.Interfaces;
using WispPlanner.Application.Services;

namespace WispPlanner.Api.Controllers;

/// <summary>
/// Provides RESTful HTTP endpoints for POP site analysis,
/// geometric sector optimization, and radiation pattern-based
/// radio frequency antenna optimization.
/// </summary>
/// <remarks>
/// <para>
/// ANALYSIS CONTEXT PREPARATION
/// </para>
/// Delegates geographical data acquisition and physical
/// site preparation to PopOptimizationService.
///
/// Retrieves the selected POP site, surrounding buildings,
/// target distances, azimuth angles, and elevation data.
///
/// Prepares antenna height above ground level (AGL)
/// and antenna elevation above mean sea level (AMSL).
///
/// <para>
/// GEOMETRIC SECTOR OPTIMIZATION
/// </para>
/// Delegates sector configuration analysis to
/// AutomaticSectorOptimizer.
///
/// Supports the following antenna configurations:
///
/// - Single 90-degree sector.
/// - Single 120-degree sector.
/// - Omnidirectional coverage.
/// - Four 90-degree sectors.
///
/// Uses angular sorting, circular sliding window analysis,
/// and sector distribution optimization to evaluate
/// geographical building coverage.
///
/// <para>
/// RADIO FREQUENCY ANTENNA OPTIMIZATION
/// </para>
/// Retrieves frequency-compatible antenna models through
/// IAntennaPatternRepository.
///
/// Constructs a RadioLinkProfile containing transmission
/// power, operating frequency, subscriber antenna gain,
/// receiver sensitivity, fade margin, and additional losses.
///
/// Delegates radiation pattern-based optimization to
/// AutomaticAntennaOptimizer.
///
/// Evaluates antenna orientations using directional gain,
/// circular interpolation, free-space path loss,
/// received signal power, and available link margin.
///
/// Supports antenna ranking based on viable target
/// building count and average link margin.
///
/// <para>
/// SHARED IN-MEMORY COMPUTATION
/// </para>
/// Loads the selected POP and surrounding building
/// records into application memory (RAM) during
/// analysis context preparation.
///
/// Reuses the same building collection across multiple
/// sector configurations, antenna models, and azimuth
/// evaluations without repeated database queries.
///
/// The underlying antenna optimization algorithm
/// reuses parsed radiation pattern samples and
/// precomputed target distances during evaluation.
///
/// Avoids duplicating the geographical building dataset
/// for each antenna orientation.
///
/// The prepared data is request-scoped rather than
/// maintained as a permanent application-wide cache.
///
/// <para>
/// RF CONFIGURATION AND VALIDATION
/// </para>
/// Provides configurable radio frequency parameters:
///
/// - Operating frequency: 5500 MHz by default.
/// - Transmission power: 20 dBm by default.
/// - Receiver sensitivity: -80 dBm by default.
/// - Fade margin: 10 dB by default.
/// - Additional signal losses: 0 dB by default.
/// - Azimuth sampling step: 1 degree by default.
///
/// Uses a default search radius of 3000 meters for
/// context preparation and sector optimization,
/// and 1000 meters for antenna optimization.
///
/// Validates numerical finiteness, positive frequency,
/// non-negative signal losses, and azimuth step ranges.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let B represent the number of target buildings,
/// A the number of compatible antenna models,
/// K the number of evaluated azimuth orientations,
/// and N the number of radiation pattern samples.
///
/// Geometric sector optimization: O(B log B).
///
/// Antenna optimization workload:
/// O(A * K * B * log N).
///
/// Azimuth orientation count:
/// K = ceil(360 / AzimuthStepDegrees).
///
/// These estimates describe the underlying optimization
/// algorithms and exclude database retrieval,
/// pattern preparation, result sorting, and serialization.
///
/// Shared building collection storage: O(B).
///
/// <para>
/// HTTP RESPONSE AND ERROR HANDLING
/// </para>
/// Returns HTTP 200 (OK) for successful context preparation
/// and optimization operations.
///
/// Returns HTTP 400 (Bad Request) for invalid analysis
/// parameters or application operation errors.
///
/// Returns HTTP 404 (Not Found) when the selected
/// POP candidate cannot be located.
///
/// Returns an informational successful response when
/// no compatible antenna models are available.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// application services, repository abstractions,
/// and specialized optimization algorithms.
///
/// Propagates cancellation tokens to asynchronous
/// data acquisition operations.
///
/// Executes the optimization algorithms synchronously
/// after asynchronous data preparation.
///
/// Does not directly execute SQL queries, perform LOS
/// calculations, evaluate Fresnel zone clearance,
/// or manage parallel computational workers.
/// </remarks>

[ApiController]
[Route("api/pop-optimization")]
public sealed class PopOptimizationController : ControllerBase
{
    private readonly PopOptimizationService _service;
    private readonly AutomaticSectorOptimizer _optimizer;
    private readonly IAntennaPatternRepository _antennaRepository;
    private readonly AutomaticAntennaOptimizer _antennaOptimizer;

    public PopOptimizationController(
        PopOptimizationService service,
        AutomaticSectorOptimizer optimizer,
        IAntennaPatternRepository antennaRepository,
        AutomaticAntennaOptimizer antennaOptimizer)
    {
        _service = service;
        _optimizer = optimizer;
        _antennaRepository = antennaRepository;
        _antennaOptimizer = antennaOptimizer;
    }

    // ============================================================
    // 1. PREPARE
    // PostgreSQL/PostGIS üzerinden POP ve bina verilerini hazırlar.
    // ============================================================

    [HttpPost("prepare")]
    public async Task<IActionResult> Prepare(
        [FromBody] PopOptimizationRequest request,
        [FromQuery] double radiusMeters = 3000,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var context = await _service.PrepareAnalysisAsync(
                request,
                radiusMeters,
                cancellationToken);

            return Ok(context);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ============================================================
    // 2. SECTOR OPTIMIZATION
    // 90°, 120°, Omni ve 4x90° konfigürasyonlarını değerlendirir.
    // ============================================================

    [HttpPost("optimize")]
    public async Task<IActionResult> Optimize(
        [FromBody] PopOptimizationRequest request,
        [FromQuery] double radiusMeters = 3000,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 1. POP ve bina verilerini hazırla.
            var context = await _service.PrepareAnalysisAsync(
                request,
                radiusMeters,
                cancellationToken);

            // 2. Geometrik sektör optimizasyonunu çalıştır.
            var result = _optimizer.Optimize(context);

            // 3. Sonucu döndür.
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ============================================================
    // 3. ANTENNA OPTIMIZATION
    // Gerçek anten paternleriyle RF optimizasyonu yapar.
    // ============================================================

    [HttpPost("optimize-antennas")]
    public async Task<IActionResult> OptimizeAntennas(
        [FromBody] PopOptimizationRequest request,
        [FromQuery] double radiusMeters = 1000,
        [FromQuery] double frequencyMHz = 5500,
        [FromQuery] double transmitPowerDbm = 20,
        [FromQuery] double receiverSensitivityDbm = -80,
        [FromQuery] double fadeMarginDb = 10,
        [FromQuery] double additionalLossDb = 0,
        [FromQuery] int azimuthStepDegrees = 1,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // ---------------------------------------------
            // 1. Gelen RF parametrelerini doğrula.
            // ---------------------------------------------

            if (!double.IsFinite(frequencyMHz) ||
                frequencyMHz <= 0)
            {
                return BadRequest(new
                {
                    error = "Frekans pozitif ve sonlu olmalıdır."
                });
            }

            if (!double.IsFinite(transmitPowerDbm))
            {
                return BadRequest(new
                {
                    error = "Verici gücü geçersiz."
                });
            }

            if (!double.IsFinite(receiverSensitivityDbm))
            {
                return BadRequest(new
                {
                    error = "Alıcı hassasiyeti geçersiz."
                });
            }

            if (!double.IsFinite(fadeMarginDb) ||
                fadeMarginDb < 0)
            {
                return BadRequest(new
                {
                    error = "Fade margin negatif olamaz."
                });
            }

            if (!double.IsFinite(additionalLossDb) ||
                additionalLossDb < 0)
            {
                return BadRequest(new
                {
                    error = "Ek kayıp negatif olamaz."
                });
            }

            if (azimuthStepDegrees < 1 ||
                azimuthStepDegrees > 360)
            {
                return BadRequest(new
                {
                    error = "Azimut adımı 1 ile 360 arasında olmalıdır."
                });
            }

            // ---------------------------------------------
            // 2. Prepare
            // POP ve çevredeki binaları getir.
            // ---------------------------------------------

            var context = await _service.PrepareAnalysisAsync(
                request,
                radiusMeters,
                cancellationToken);

            // ---------------------------------------------
            // 3. Anten kütüphanesinden uygun modelleri getir.
            // ---------------------------------------------

            var antennas = await _antennaRepository
                .GetOptimizationAntennasAsync(
                    frequencyMHz,
                    cancellationToken);

            if (antennas.Count == 0)
            {
                return Ok(new
                {
                    message =
                        "Belirtilen frekansta optimizasyona uygun anten bulunamadı.",
                    popCandidateId = request.PopCandidateId,
                    frequencyMHz,
                    evaluatedAntennaCount = 0
                });
            }

            // ---------------------------------------------
            // 4. RF profilini oluştur.
            // ---------------------------------------------

            var profile = new RadioLinkProfile
            {
                FrequencyMHz = frequencyMHz,
                TransmitPowerDbm = transmitPowerDbm,
                SubscriberGainDbi = request.SubscriberGainDbi,
                ReceiverSensitivityDbm = receiverSensitivityDbm,
                FadeMarginDb = fadeMarginDb,
                AdditionalLossDb = additionalLossDb
            };

            // ---------------------------------------------
            // 5. Gerçek anten optimizasyonunu çalıştır.
            // ---------------------------------------------

            var result = _antennaOptimizer.Optimize(
                context,
                antennas,
                profile,
                azimuthStepDegrees);

            // ---------------------------------------------
            // 6. Sıralanmış anten sonuçlarını döndür.
            // ---------------------------------------------

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
