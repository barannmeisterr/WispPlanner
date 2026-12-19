
using WispPlanner.Application.DTOs.Optimization;
using WispPlanner.Application.Interfaces;

namespace WispPlanner.Application.Services;
/// <summary>
/// Prepares the geographical, physical, and radio frequency
/// analysis context required for POP antenna and sector
/// configuration optimization.
/// </summary>
/// <remarks>
/// <para>
/// REQUEST VALIDATION
/// </para>
/// Validates the selected POP identifier, subscriber antenna
/// gain, and geographical search radius.
///
/// Supports search radii greater than zero and up to
/// 30000 meters.
///
/// Requires finite, non-negative measured building and
/// antenna installation heights.
///
/// <para>
/// ANTENNA ELEVATION MODEL
/// </para>
/// Calculates antenna height above ground level (AGL)
/// using the following formula:
///
/// H_AGL = H_building + H_antenna.
///
/// Calculates antenna elevation above mean sea level (AMSL)
/// when a valid DTM ground elevation is available:
///
/// H_AMSL = DTM + H_building + H_antenna.
///
/// Preserves a null AMSL value when valid ground elevation
/// data is unavailable rather than assuming zero elevation.
///
/// <para>
/// IN-MEMORY OPTIMIZATION CONTEXT
/// </para>
/// Retrieves only the selected POP site and surrounding
/// building records within the specified search radius.
///
/// Consolidates the retrieved geographical data and radio
/// parameters into a PopOptimizationContextDto instance.
///
/// Retains the building collection by reference without
/// duplicating its elements in application memory (RAM).
///
/// Enables downstream antenna and sector optimization
/// algorithms to reuse the prepared building dataset
/// across multiple configuration evaluations without
/// repeatedly querying the database.
///
/// The prepared dataset is analysis-scoped rather than
/// a permanent application-wide memory cache.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Antenna elevation calculation: O(1).
/// Context assembly: O(1).
/// Additional context storage: O(1).
///
/// Let B represent the number of retrieved buildings.
///
/// Referenced building collection storage: O(B).
///
/// Overall execution time depends primarily on spatial
/// database queries and building data retrieval.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// the IPopOptimizationRepository abstraction.
///
/// Separates geographical data acquisition and analysis
/// preparation from computational optimization algorithms.
///
/// Performs asynchronous repository operations sequentially
/// and propagates cancellation tokens.
///
/// Does not independently evaluate antenna radiation
/// patterns, calculate radio link budgets, optimize sector
/// orientations, or execute LOS calculations.
/// </remarks>
public sealed class PopOptimizationService
{
    private readonly IPopOptimizationRepository _repository;

    public PopOptimizationService(
        IPopOptimizationRepository repository)
    {
        _repository = repository;
    }

    public async Task<PopOptimizationContextDto>
        PrepareAnalysisAsync(
            PopOptimizationRequest request,
            double radiusMeters,
            CancellationToken cancellationToken = default)
    {
        // 1. Kullanıcının gönderdiği verileri doğrula.
        ValidateRequest(request, radiusMeters);

        // 2. Yalnızca seçilen POP noktasını veritabanından getir.
        var pop = await _repository.GetPopAsync(
            request.PopCandidateId,
            cancellationToken);

        if (pop is null)
        {
            throw new KeyNotFoundException(
                "Seçilen POP noktası bulunamadı.");
        }

        // 3. POP bina yüksekliğini doğrula.
        if (!pop.MeasuredBuildingHeightMeters.HasValue ||
            !double.IsFinite(
                pop.MeasuredBuildingHeightMeters.Value) ||
            pop.MeasuredBuildingHeightMeters.Value < 0)
        {
            throw new InvalidOperationException(
                "POP yapı yüksekliği eksik veya geçersiz.");
        }

        // 4. POP anten yüksekliğini doğrula.
        if (!pop.AntennaHeightMeters.HasValue ||
            !double.IsFinite(
                pop.AntennaHeightMeters.Value) ||
            pop.AntennaHeightMeters.Value < 0)
        {
            throw new InvalidOperationException(
                "POP anten yüksekliği eksik veya geçersiz.");
        }

        // 5. Antenin zeminden toplam yüksekliğini hesapla.
        double antennaHeightAgl =
            pop.MeasuredBuildingHeightMeters.Value +
            pop.AntennaHeightMeters.Value;

        // 6. DTM mevcutsa antenin deniz seviyesinden
        // yüksekliğini hesapla.
        double? antennaElevationAmsl = null;

        if (pop.GroundElevationMeters.HasValue &&
            double.IsFinite(pop.GroundElevationMeters.Value))
        {
            antennaElevationAmsl =
                pop.GroundElevationMeters.Value +
                antennaHeightAgl;
        }

        // 7. Seçilen POP'un çevresindeki binaları getir.
        var buildings =
            await _repository.GetNearbyBuildingsAsync(
                request.PopCandidateId,
                radiusMeters,
                cancellationToken);

        // 8. Optimizasyon için hazırlanan verileri döndür.
        return new PopOptimizationContextDto(
            Pop: pop,
            PopAntennaHeightAglMeters:
                antennaHeightAgl,
            PopAntennaElevationAmsl:
                antennaElevationAmsl,
            SubscriberGainDbi:
                request.SubscriberGainDbi,
            SearchRadiusMeters:
                radiusMeters,
            BuildingCount:
                buildings.Count,
            Buildings:
                buildings
        );
    }

    private static void ValidateRequest(
        PopOptimizationRequest request,
        double radiusMeters)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (request.PopCandidateId == Guid.Empty)
        {
            throw new ArgumentException(
                "Geçerli bir POP noktası seçilmelidir.");
        }

        if (!double.IsFinite(request.SubscriberGainDbi))
        {
            throw new ArgumentException(
                "Abone anten kazancı geçersiz.");
        }

        if (!double.IsFinite(radiusMeters) ||
            radiusMeters <= 0 ||
            radiusMeters > 30000)
        {
            throw new ArgumentException(
                "Arama yarıçapı 0 ile 30000 metre arasında olmalıdır.");
        }
    }
}
