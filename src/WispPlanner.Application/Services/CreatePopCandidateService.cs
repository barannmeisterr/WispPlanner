using System.ComponentModel.DataAnnotations;
using NetTopologySuite.Geometries;
using WispPlanner.Application.DTOs.PopCandidates;
using WispPlanner.Application.Interfaces;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Application.Services;
/// <summary>
/// Orchestrates the validation, creation, and persistence
/// of Point of Presence (POP) candidates, including manually
/// registered and automatically discovered sites.
/// </summary>
/// <remarks>
/// <para>
/// REQUEST VALIDATION
/// </para>
/// Performs Data Annotations validation and additional
/// application-level business rule checks.
///
/// Validates candidate identity, geographical coordinates,
/// enumeration values, and administrative address associations.
///
/// Requires neighborhood information when a road is specified.
///
/// <para>
/// DUPLICATE LOCATION DETECTION
/// </para>
/// Uses the repository abstraction to check whether a POP
/// candidate already exists at the supplied coordinates.
///
/// Rejects duplicate locations before attempting persistence.
///
/// <para>
/// GEOSPATIAL DATA HANDLING
/// </para>
/// Constructs the primary POP location as a Point geometry
/// using EPSG:4326 (WGS 84).
///
/// Validates the geometry type and spatial reference system
/// of optional GEM-15 sampling coordinates.
///
/// Validates projected UTM coordinate ranges and assigns
/// EPSG:32636 (UTM Zone 36N) to the supplied UTM geometry.
///
/// Assumes that supplied UTM coordinates are already projected
/// correctly and does not perform coordinate transformation.
///
/// <para>
/// DTO-TO-ENTITY MAPPING
/// </para>
/// Maps CreatePopCandidateRequest and its optional analytical
/// data into the Pop_adaylari domain entity.
///
/// Preserves geographical information, physical site
/// characteristics, infrastructure availability, property
/// permissions, and field observation details.
///
/// Transfers GEM-15 elevation measurements, GDAL viewshed
/// results, LOS statistics, optimization rankings,
/// computational performance metrics, and analysis parameters.
///
/// Supports manual candidate registration without requiring
/// automated discovery results.
///
/// Stores the analyzed target building count rather than
/// individual target building records.
///
/// <para>
/// IDENTITY AND TIMESTAMP MANAGEMENT
/// </para>
/// Preserves the supplied candidate identifier or generates
/// a new GUID when no identifier is provided.
///
/// Initializes creation and modification timestamps in UTC
/// and normalizes the optional analysis timestamp to UTC.
///
/// <para>
/// ENTITY VALIDATION AND PERSISTENCE
/// </para>
/// Validates the constructed domain entity before persistence.
///
/// Delegates asynchronous database operations to
/// IPopCandidateRepository and propagates cancellation tokens.
///
/// Returns a lightweight CreatePopCandidateResult containing
/// the persisted candidate's identity, name, geographical
/// coordinates, and creation timestamp.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Implements the application-level POP candidate creation
/// use case through constructor-based dependency injection.
///
/// Separates request validation, business rules, entity
/// mapping, and persistence responsibilities.
///
/// Does not independently execute raster processing,
/// GDAL viewshed analysis, LOS calculations, or candidate
/// optimization algorithms.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// DTO-to-entity mapping: O(1).
/// Additional mapping space: O(1).
///
/// Maps a fixed number of properties without iterating
/// over target building collections or raster datasets.
///
/// Overall execution time depends primarily on repository
/// operations and validation costs.
/// </remarks>
public sealed class CreatePopCandidateService
{
    private readonly IPopCandidateRepository _repository;

    public CreatePopCandidateService(
        IPopCandidateRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreatePopCandidateResult> ExecuteAsync(
        CreatePopCandidateRequest request,
        CancellationToken cancellationToken = default)
    {
        // ==========================================
        // 1. VALIDATION
        // ==========================================

        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            validateAllProperties: true);

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException(
                "POP aday adı zorunludur.");

        if (request.Id == Guid.Empty)
            throw new ValidationException(
                "Geçersiz POP aday kimliği.");

        if (request.Latitude is null ||
            request.Longitude is null)
            throw new ValidationException(
                "POP koordinatları zorunludur.");

        if (!double.IsFinite(request.Latitude.Value) ||
            !double.IsFinite(request.Longitude.Value) ||
            request.Latitude.Value < -90 ||
            request.Latitude.Value > 90 ||
            request.Longitude.Value < -180 ||
            request.Longitude.Value > 180)
            throw new ValidationException(
                "Geçersiz POP koordinatları.");

        if (request.AdayTuru is null ||
            !Enum.IsDefined(request.AdayTuru.Value))
            throw new ValidationException(
                "Geçerli bir POP aday türü seçilmelidir.");

        if (request.YapiTuru is null ||
            !Enum.IsDefined(request.YapiTuru.Value))
            throw new ValidationException(
                "Geçerli bir yapı türü seçilmelidir.");

        if (!Enum.IsDefined(request.ElektrikDurumu) ||
            !Enum.IsDefined(request.MulkIzniDurumu))
            throw new ValidationException(
                "Elektrik veya mülk izni durumu geçersiz.");

        if (request.YolId.HasValue &&
            !request.MahalleId.HasValue)
            throw new ValidationException(
                "Yol seçildiğinde mahalle bilgisi zorunludur.");


        // ==========================================
        // 2. MÜKERRER KONUM KONTROLÜ
        // ==========================================

        var alreadyExists =
            await _repository.ExistsAtLocationAsync(
                request.Longitude.Value,
                request.Latitude.Value,
                cancellationToken);

        if (alreadyExists)
            throw new InvalidOperationException(
                "Bu koordinatta kayıtlı bir POP adayı zaten var.");


        // ==========================================
        // 3. ANALİZ VERİLERİ
        // ==========================================

        var analysis = request.Analysis;

        var now = DateTimeOffset.UtcNow;

        if (analysis?.Gem15SampleGeometry is not null &&
            (analysis.Gem15SampleGeometry is not Point ||
             analysis.Gem15SampleGeometry.SRID != 4326))
        {
            throw new ValidationException(
                "GEM-15 örnekleme geometrisi Point ve SRID 4326 olmalıdır.");
        }

        if (analysis?.GeometryUtm is not null)
        {
            if (analysis.GeometryUtm is not Point utmPoint)
            {
                throw new ValidationException(
                    "UTM geometrisi Point olmalıdır.");
            }

            if (utmPoint.IsEmpty ||
                !double.IsFinite(utmPoint.X) ||
                !double.IsFinite(utmPoint.Y) ||
                utmPoint.X < 100000 ||
                utmPoint.X > 900000 ||
                utmPoint.Y < 0 ||
                utmPoint.Y > 10000000)
            {
                throw new ValidationException(
                    "Geçersiz UTM koordinatları.");
            }

            utmPoint.SRID = 32636;
        }


        // ==========================================
        // 4. DTO -> ENTITY MAPPING
        // ==========================================

        var candidate = new Pop_adaylari
        {
            // Kimlik bilgileri

            Id = request.Id ?? Guid.NewGuid(),

            Name = request.Name.Trim(),

            KonumTarifi = request.KonumTarifi,


            // POP sınıflandırması

            AdayTuru = request.AdayTuru.Value,

            YapiTuru = request.YapiTuru.Value,


            // İdari bilgiler

            MahalleId = request.MahalleId,

            YolId = request.YolId,

            IlceAdi = request.IlceAdi,

            MahalleAdi = request.MahalleAdi,

            YolAdi = request.YolAdi,


            // Coğrafi bilgiler

            Geometry = new Point(
                request.Longitude.Value,
                request.Latitude.Value)
            {
                SRID = 4326
            },

            GeometryUtm = analysis?.GeometryUtm,

            Gem15SampleGeometry =
                analysis?.Gem15SampleGeometry,


            // Mevcut yükseklik bilgileri

            DtmYukseklik = request.DtmYukseklik,

            DsmYukseklik = request.DsmYukseklik,

            TahminiBinaYuksekligi =
                request.TahminiBinaYuksekligi,

            OlculenYapiYuksekligi =
                request.OlculenYapiYuksekligi,

            AntenYuksekligi =
                request.AntenYuksekligi,


            // Saha ve altyapı bilgileri

            TahminiHaneSayisi =
                request.TahminiHaneSayisi,

            ElektrikDurumu =
                request.ElektrikDurumu,

            MulkIzniDurumu =
                request.MulkIzniDurumu,

            MulkSahibiGorusmeNotu =
                request.MulkSahibiGorusmeNotu,

            BackhaulAciklamasi =
                request.BackhaulAciklamasi,

            SahaGozlemNotu =
                request.SahaGozlemNotu,

            RakipPazarNotu =
                request.RakipPazarNotu,


            // GEM-15 yükseklik verileri

            Gem15Dsm = analysis?.Gem15Dsm,

            Gem15Dtm = analysis?.Gem15Dtm,

            Gem15DsmP05 = analysis?.Gem15DsmP05,

            Gem15DsmP50 = analysis?.Gem15DsmP50,

            Gem15DsmP95 = analysis?.Gem15DsmP95,

            Gem15DsmStd = analysis?.Gem15DsmStd,

            Gem15Ndsm = analysis?.Gem15Ndsm,

            Gem15NdsmP05 = analysis?.Gem15NdsmP05,

            Gem15NdsmP50 = analysis?.Gem15NdsmP50,

            Gem15NdsmP95 = analysis?.Gem15NdsmP95,

            Gem15PercentileSpread =
                analysis?.Gem15PercentileSpread,

            Gem15UpperDeviation =
                analysis?.Gem15UpperDeviation,

            Gem15LowerDeviation =
                analysis?.Gem15LowerDeviation,

            Gem15OffsetX = analysis?.Gem15OffsetX,

            Gem15OffsetY = analysis?.Gem15OffsetY,

            Gem15CenterNdsmP95 =
                analysis?.Gem15CenterNdsmP95,

            Gem15HeightGain =
                analysis?.Gem15HeightGain,


            // GDAL Viewshed sonuçları

            PopRank = analysis?.PopRank,

            GdalTotalBuildings =
                analysis?.GdalTotalBuildings,

            GdalVisibleBuildings =
                analysis?.GdalVisibleBuildings,

            GdalInvisibleBuildings =
                analysis?.GdalInvisibleBuildings,

            GdalUnknownBuildings =
                analysis?.GdalUnknownBuildings,

            GdalVisibilityRatio =
                analysis?.GdalVisibilityRatio,

            GdalVisibleAreaKm2 =
                analysis?.GdalVisibleAreaKm2,


            // LOS analiz sonuçları

            LosAnalyzedBuildings =
                analysis?.LosAnalyzedBuildings,

            LosVisibleBuildings =
                analysis?.LosVisibleBuildings,

            LosBlockedBuildings =
                analysis?.LosBlockedBuildings,

            LosUnknownBuildings =
                analysis?.LosUnknownBuildings,

            LosVisibilityRatio =
                analysis?.LosVisibilityRatio,

            LosAnalysisTimeMs =
                analysis?.LosAnalysisTimeMs,


            // Optimizasyon ve performans

            OptimizationRank =
                analysis?.OptimizationRank,

            LosTotalSamplesChecked =
                analysis?.LosTotalSamplesChecked,

            SpatialQueryMs =
                analysis?.SpatialQueryMs,

            RasterViewCreationMs =
                analysis?.RasterViewCreationMs,

            TotalAnalysisTimeMs =
                analysis?.TotalAnalysisTimeMs,

            LosCountValidation =
                analysis?.LosCountValidation,


            // Analiz parametreleri

            AnalysisRadius =
                analysis?.AnalysisRadius,

            SamplingStep =
                analysis?.SamplingStep,

            MaxDegreeOfParallelism =
                analysis?.MaxDegreeOfParallelism,

            ExecutionMode =
                analysis?.ExecutionMode,

            CandidateLimit =
                analysis?.CandidateLimit,

            MinimumSpacing =
                analysis?.MinimumSpacing,

            MinimumHeight =
                analysis?.MinimumHeight,

            AnalysisRunId =
                analysis?.AnalysisRunId,

            AnalyzedAt =
                analysis?.AnalyzedAt?.ToUniversalTime(),


            // Hedef bina sayısı

            TargetBuildings =
                analysis?.LosAnalyzedBuildings,


            // Kayıt tarihleri

            CreatedAt = now,

            UpdatedAt = now
        };


        // ==========================================
        // 5. ENTITY VALIDATION
        // ==========================================

        Validator.ValidateObject(
            candidate,
            new ValidationContext(candidate),
            validateAllProperties: true);


        // ==========================================
        // 6. POSTGRESQL'E KAYDET
        // ==========================================

        await _repository.AddAsync(
            candidate,
            cancellationToken);


        // ==========================================
        // 7. SONUÇ DTO'SU
        // ==========================================

        return new CreatePopCandidateResult
        {
            Id = candidate.Id,

            Name = candidate.Name,

            Longitude = candidate.Geometry!.Coordinate.X,

            Latitude = candidate.Geometry!.Coordinate.Y,

            CreatedAt = candidate.CreatedAt
        };
    }
}