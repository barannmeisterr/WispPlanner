using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using WispPlanner.Application.DTOs.PopCandidates;
using WispPlanner.Application.Interfaces;
using WispPlanner.Domain.Entities;
using WispPlanner.Domain.Enums;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Infrastructure.Repositories;
/// <summary>
/// Provides persistence and retrieval operations for Point of Presence
/// (POP) candidates within the wireless network planning system.
/// </summary>
/// <remarks>
/// Manages the creation, retrieval, updating, and deletion of
/// POP candidate records in the PostgreSQL/PostGIS database.
///
/// Handles candidate identification, administrative relationships,
/// geographical coordinates, structural classifications,
/// field survey information, and infrastructure feasibility data.
///
/// Supports the persistence of GEM-15 elevation measurements,
/// GDAL viewshed results, C# line-of-sight analysis results,
/// candidate rankings, execution metrics, and analysis parameters.
///
/// Provides spatial location existence checks to support
/// duplicate candidate detection.
///
/// Connects automatically discovered candidate locations with
/// persistent candidate management and field assessment workflows.
///
/// Encapsulates relational and spatial database operations within
/// the Infrastructure layer while maintaining separation between
/// persistence logic and application-level business rules.
/// </remarks>
public sealed class PopCandidateRepository
    : IPopCandidateRepository
{
    private readonly WispPlannerDbContext _context;

    public PopCandidateRepository(
        WispPlannerDbContext context)
    {
        _context = context;
    }


    // ==========================================
    // 1. POP ADAYI EKLEME
    // ==========================================

    public async Task AddAsync(
        Pop_adaylari candidate,
        CancellationToken cancellationToken = default)
    {
        _context.PopAdaylari.Add(candidate);

        await _context.SaveChangesAsync(
            cancellationToken);
    }


    // ==========================================
    // 2. TÜM POP ADAYLARINI GETİRME
    // ==========================================

    public async Task<IReadOnlyList<PopCandidateListItem>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        // ==========================================
        // 2.1. POP ADAYLARI + ADRES TABLOLARI
        // ==========================================

        var query =
            from p in _context.Set<Pop_adaylari>()
                .AsNoTracking()

                // MAHALLE LEFT JOIN
            join m in _context.Set<Mahalle>()
                .AsNoTracking()
                on p.MahalleId equals m.Id
                into mahalleGroup

            from m in mahalleGroup.DefaultIfEmpty()

                // YOL LEFT JOIN
            join y in _context.Set<Yol>()
                .AsNoTracking()
                on new
                {
                    YolId = p.YolId,
                    MahalleId = p.MahalleId
                }
                equals new
                {
                    YolId = (Guid?)y.Id,
                    MahalleId = (Guid?)y.MahalleId
                }
                into yolGroup

            from y in yolGroup.DefaultIfEmpty()

                // İLÇE LEFT JOIN
            join i in _context.Set<Ilce>()
                .AsNoTracking()
                on m.IlceId equals i.Id
                into ilceGroup

            from i in ilceGroup.DefaultIfEmpty()

            orderby p.CreatedAt descending

            select new
            {
                Pop = p,

                MahalleAdi = p.MahalleAdi ??
                    (m != null ? m.Name : null),

                YolAdi = p.YolAdi ??
                    (y != null ? y.Name : null),

                IlceAdi = p.IlceAdi ??
                    (i != null ? i.Name : null)
            };


        // ==========================================
        // 2.2. POSTGRESQL SORGUSUNU ÇALIŞTIR
        // ==========================================

        var results = await query.ToListAsync(
            cancellationToken);


        // ==========================================
        // 2.3. ENTITY -> DTO MAPPING
        // ==========================================

        var candidates = results.Select(x =>
        {
            var p = x.Pop;

            return new PopCandidateListItem
            {
                // ==========================================
                // KİMLİK BİLGİLERİ
                // ==========================================

                Id = p.Id,

                Name = p.Name,


                // ==========================================
                // COĞRAFİ KONUM
                // ==========================================

                Latitude = p.Geometry?.Coordinate.Y,

                Longitude = p.Geometry?.Coordinate.X,


                // ==========================================
                // İDARİ BİLGİLER
                // ==========================================

                MahalleId = p.MahalleId,

                YolId = p.YolId,

                IlceAdi = x.IlceAdi,

                MahalleAdi = x.MahalleAdi,

                YolAdi = x.YolAdi,

                KonumTarifi = p.KonumTarifi ?? "",


                // ==========================================
                // POP SINIFLANDIRMASI
                // ==========================================

                AdayTuru = p.AdayTuru.ToString(),

                YapiTuru = p.YapiTuru.ToString(),

                ElektrikDurumu =
                    p.ElektrikDurumu.ToString(),

                MulkIzniDurumu =
                    p.MulkIzniDurumu.ToString(),


                // ==========================================
                // MEVCUT YÜKSEKLİK BİLGİLERİ
                // ==========================================

                DsmYukseklik =
                    p.DsmYukseklik,

                DtmYukseklik =
                    p.DtmYukseklik,

                TahminiBinaYuksekligi =
                    p.TahminiBinaYuksekligi,

                OlculenYapiYuksekligi =
                    p.OlculenYapiYuksekligi,

                AntenYuksekligi =
                    p.AntenYuksekligi,


                // ==========================================
                // SAHA VE ALTYAPI BİLGİLERİ
                // ==========================================

                TahminiHaneSayisi =
                    p.TahminiHaneSayisi,

                MulkSahibiGorusmeNotu =
                    p.MulkSahibiGorusmeNotu,

                BackhaulAciklamasi =
                    p.BackhaulAciklamasi,

                SahaGozlemNotu =
                    p.SahaGozlemNotu,

                RakipPazarNotu =
                    p.RakipPazarNotu,


                // ==========================================
                // ANALİZ SONUÇLARI
                // ==========================================

                Analysis = new PopCandidateAnalysisDto
                {
                    // GEM-15 YÜKSEKLİK VERİLERİ

                    Gem15Dsm =
                        p.Gem15Dsm,

                    Gem15Dtm =
                        p.Gem15Dtm,

                    Gem15DsmP05 =
                        p.Gem15DsmP05,

                    Gem15DsmP50 =
                        p.Gem15DsmP50,

                    Gem15DsmP95 =
                        p.Gem15DsmP95,

                    Gem15DsmStd =
                        p.Gem15DsmStd,

                    Gem15Ndsm =
                        p.Gem15Ndsm,

                    Gem15NdsmP05 =
                        p.Gem15NdsmP05,

                    Gem15NdsmP50 =
                        p.Gem15NdsmP50,

                    Gem15NdsmP95 =
                        p.Gem15NdsmP95,

                    Gem15PercentileSpread =
                        p.Gem15PercentileSpread,

                    Gem15UpperDeviation =
                        p.Gem15UpperDeviation,

                    Gem15LowerDeviation =
                        p.Gem15LowerDeviation,

                    Gem15OffsetX =
                        p.Gem15OffsetX,

                    Gem15OffsetY =
                        p.Gem15OffsetY,

                    Gem15SampleGeometry =
                        p.Gem15SampleGeometry,

                    Gem15CenterNdsmP95 =
                        p.Gem15CenterNdsmP95,

                    Gem15HeightGain =
                        p.Gem15HeightGain,


                    // UTM GEOMETRİSİ

                    GeometryUtm =
                        p.GeometryUtm,


                    // GDAL VIEWSHED SONUÇLARI

                    PopRank =
                        p.PopRank,

                    GdalTotalBuildings =
                        p.GdalTotalBuildings,

                    GdalVisibleBuildings =
                        p.GdalVisibleBuildings,

                    GdalInvisibleBuildings =
                        p.GdalInvisibleBuildings,

                    GdalUnknownBuildings =
                        p.GdalUnknownBuildings,

                    GdalVisibilityRatio =
                        p.GdalVisibilityRatio,

                    GdalVisibleAreaKm2 =
                        p.GdalVisibleAreaKm2,


                    // C# LOS ANALİZ SONUÇLARI

                    LosAnalyzedBuildings =
                        p.LosAnalyzedBuildings,

                    LosVisibleBuildings =
                        p.LosVisibleBuildings,

                    LosBlockedBuildings =
                        p.LosBlockedBuildings,

                    LosUnknownBuildings =
                        p.LosUnknownBuildings,

                    LosVisibilityRatio =
                        p.LosVisibilityRatio,

                    LosAnalysisTimeMs =
                        p.LosAnalysisTimeMs,


                    // OPTİMİZASYON VE PERFORMANS

                    OptimizationRank =
                        p.OptimizationRank,

                    LosTotalSamplesChecked =
                        p.LosTotalSamplesChecked,

                    SpatialQueryMs =
                        p.SpatialQueryMs,

                    RasterViewCreationMs =
                        p.RasterViewCreationMs,

                    TotalAnalysisTimeMs =
                        p.TotalAnalysisTimeMs,

                    LosCountValidation =
                        p.LosCountValidation,


                    // ANALİZ PARAMETRELERİ

                    AnalysisRadius =
                        p.AnalysisRadius,

                    SamplingStep =
                        p.SamplingStep,

                    MaxDegreeOfParallelism =
                        p.MaxDegreeOfParallelism,

                    ExecutionMode =
                        p.ExecutionMode,

                    CandidateLimit =
                        p.CandidateLimit,

                    MinimumSpacing =
                        p.MinimumSpacing,

                    MinimumHeight =
                        p.MinimumHeight,

                    AnalysisRunId =
                        p.AnalysisRunId,

                    AnalyzedAt =
                        p.AnalyzedAt,


                    // HEDEF BİNA SAYISI

                    TargetBuildings =
                        p.TargetBuildings
                },


                // ==========================================
                // TARİH BİLGİLERİ
                // ==========================================

                CreatedAt = p.CreatedAt,

                UpdatedAt = p.UpdatedAt
            };

        }).ToList();

        return candidates;
    }


    // ==========================================
    // 3. POP ADAYI GÜNCELLEME
    // ==========================================

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdatePopCandidateRequest request,
        CancellationToken cancellationToken = default)
    {
        // ==========================================
        // 3.1. REQUEST VALIDATION
        // ==========================================

        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            validateAllProperties: true);

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ValidationException(
                "POP aday adı zorunludur.");
        }

        if (!Enum.IsDefined(
                typeof(PopAdayTuru),
                request.AdayTuru))
        {
            throw new ValidationException(
                "Geçersiz POP aday türü.");
        }

        if (!Enum.IsDefined(
                typeof(PopYapiTuru),
                request.YapiTuru))
        {
            throw new ValidationException(
                "Geçersiz POP yapı türü.");
        }

        if (!Enum.IsDefined(
                typeof(ElektrikDurumu),
                request.ElektrikDurumu))
        {
            throw new ValidationException(
                "Geçersiz elektrik durumu.");
        }

        if (!Enum.IsDefined(
                typeof(MulkIzniDurumu),
                request.MulkIzniDurumu))
        {
            throw new ValidationException(
                "Geçersiz mülk izni durumu.");
        }


        // ==========================================
        // 3.2. MEVCUT POP ADAYINI BUL
        // ==========================================

        var candidate = await _context
            .Set<Pop_adaylari>()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (candidate is null)
            return false;


        // ==========================================
        // 3.3. TEMEL BİLGİLERİ GÜNCELLE
        // ==========================================

        candidate.Name =
            request.Name.Trim();

        candidate.KonumTarifi =
            request.KonumTarifi;


        // ==========================================
        // 3.4. POP SINIFLANDIRMASINI GÜNCELLE
        // ==========================================

        candidate.AdayTuru =
            (PopAdayTuru)request.AdayTuru;

        candidate.YapiTuru =
            (PopYapiTuru)request.YapiTuru;


        // ==========================================
        // 3.5. SAHA YÜKSEKLİK BİLGİLERİ
        // ==========================================

        candidate.OlculenYapiYuksekligi =
            request.OlculenYapiYuksekligi;

        candidate.AntenYuksekligi =
            request.AntenYuksekligi;


        // ==========================================
        // 3.6. SAHA VE ALTYAPI BİLGİLERİ
        // ==========================================

        candidate.TahminiHaneSayisi =
            request.TahminiHaneSayisi;

        candidate.ElektrikDurumu =
            (ElektrikDurumu)request.ElektrikDurumu;

        candidate.MulkIzniDurumu =
            (MulkIzniDurumu)request.MulkIzniDurumu;

        candidate.MulkSahibiGorusmeNotu =
            request.MulkSahibiGorusmeNotu;

        candidate.BackhaulAciklamasi =
            request.BackhaulAciklamasi;

        candidate.SahaGozlemNotu =
            request.SahaGozlemNotu;

        candidate.RakipPazarNotu =
            request.RakipPazarNotu;


        // ==========================================
        // 3.7. SABİT ALANLAR
        // ==========================================

        // Geometry değiştirilmez.
        // GeometryUtm değiştirilmez.
        // Gem15SampleGeometry değiştirilmez.
        //
        // Id, YolId ve MahalleId değiştirilmez.
        // Adres isimleri değiştirilmez.
        //
        // GEM-15 verileri değiştirilmez.
        // GDAL sonuçları değiştirilmez.
        // LOS sonuçları değiştirilmez.
        // Optimizasyon sonuçları değiştirilmez.
        // Analiz parametreleri değiştirilmez.
        //
        // CreatedAt ve AnalyzedAt değiştirilmez.


        // ==========================================
        // 3.8. GÜNCELLEME TARİHİ
        // ==========================================

        candidate.UpdatedAt =
            DateTimeOffset.UtcNow;


        // ==========================================
        // 3.9. POSTGRESQL'E KAYDET
        // ==========================================

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }


    // ==========================================
    // 4. POP ADAYI SİLME
    // ==========================================

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var candidate = await _context.PopAdaylari
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (candidate is null)
            return false;

        _context.PopAdaylari.Remove(candidate);

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }


    // ==========================================
    // 5. AYNI KONUMDA POP ADAYI VAR MI?
    // ==========================================

    public Task<bool> ExistsAtLocationAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default)
    {
        var point = new Point(
            longitude,
            latitude)
        {
            SRID = 4326
        };

        return _context.PopAdaylari
            .AsNoTracking()
            .AnyAsync(
                x => x.Geometry != null &&
                     x.Geometry.EqualsTopologically(point),
                cancellationToken);
    }
}