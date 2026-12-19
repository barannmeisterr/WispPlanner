using NetTopologySuite.Geometries;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using WispPlanner.Domain.Enums;

namespace WispPlanner.Domain.Entities
{
    /// <summary>
    /// Represents a Point of Presence (POP) candidate within the
    /// wireless network planning and infrastructure management system.
    /// </summary>
    /// <remarks>
    /// Consolidates candidate identification, administrative relationships,
    /// geographical coordinates, structural characteristics, field survey
    /// information, elevation measurements, and spatial analysis results.
    ///
    /// Supports both manually identified POP locations and candidates
    /// generated through automated POP discovery and optimization algorithms.
    ///
    /// Spatial locations are represented using the WGS 84 geographic
    /// coordinate reference system (EPSG:4326) and the WGS 84 / UTM
    /// Zone 36N projected coordinate reference system (EPSG:32636).
    ///
    /// Stores legacy elevation values alongside GEM-15 elevation data
    /// with a spatial resolution of 15 meters, including DSM, DTM,
    /// normalized surface heights, elevation percentiles, statistical
    /// dispersion metrics, and raster sampling offsets.
    ///
    /// GEM-15 building height estimates are derived from the maximum
    /// nDSM P95 value within a 3x3 raster neighborhood surrounding
    /// the original building location.
    ///
    /// Preserves GDAL viewshed results and C# line-of-sight (LOS)
    /// analysis results independently, enabling visibility comparisons,
    /// candidate ranking, and spatial coverage evaluation.
    ///
    /// Stores algorithm execution metrics, spatial query durations,
    /// raster view creation times, sampling counts, parallel execution
    /// settings, and analysis parameters to support performance
    /// evaluation, traceability, and reproducibility.
    ///
    /// Field survey information includes measured structure height,
    /// antenna mounting height, electricity availability, property
    /// permissions, estimated household count, backhaul feasibility,
    /// and market observations.
    ///
    /// The absolute POP antenna elevation is determined by combining
    /// the GEM-15 terrain elevation, measured structure height,
    /// and antenna mounting height during site optimization.
    ///
    /// Serves as the persistent domain representation connecting
    /// automated candidate discovery, spatial analysis, field
    /// assessment, and wireless infrastructure deployment planning.
    ///
    /// Estimated elevations and visibility results support engineering
    /// decisions but do not replace field measurements, RF propagation
    /// analysis, or physical site feasibility assessments.
    /// </remarks>
    public class Pop_adaylari
    {
        // ==========================================
        // 1. Identity and fundamental information
        // ==========================================

        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string? KonumTarifi { get; set; }


        // ==========================================
        // 2. POP Candidate classification
        // ==========================================

        public PopAdayTuru AdayTuru { get; set; }
            = PopAdayTuru.PopNoktasi;

        public PopYapiTuru YapiTuru { get; set; }
            = PopYapiTuru.BinaCatisi;


        // ==========================================
        // 3. Location and administrative relationship
        // ==========================================

        public Guid? YolId { get; set; }

        public Guid? MahalleId { get; set; }

        public Mahalle? Mahalle { get; set; }

        public Yol? Yol { get; set; }

        public string? YolAdi { get; set; }

        public string? MahalleAdi { get; set; }

        public string? IlceAdi { get; set; }

        [NotMapped]
        public string? IlAdi => Mahalle?.Ilce?.Il?.Name;


        // ==========================================
        // 4. GIS data
        // ==========================================

        public Geometry? Geometry { get; set; }

        public Geometry? GeometryUtm { get; set; }

        public JsonDocument? Properties { get; set; }

        public JsonDocument? RawGeometry { get; set; }


        // =============================================================================================
        // 5. height informations 
        // =============================================================================================

        public double? DsmYukseklik { get; set; }

        public double? DtmYukseklik { get; set; }

        public double? TahminiBinaYuksekligi { get; set; }

        public double? OlculenYapiYuksekligi { get; set; }

        public double? AntenYuksekligi { get; set; }


        // ==========================================
        // 6. SITE AND INFRASTRUCTURE INFORMATION
        // ==========================================

        public ElektrikDurumu ElektrikDurumu { get; set; }
            = ElektrikDurumu.Bilinmiyor;

        public MulkIzniDurumu MulkIzniDurumu { get; set; }
            = MulkIzniDurumu.Gorusulmedi;

        public int? TahminiHaneSayisi { get; set; }

        public string? MulkSahibiGorusmeNotu { get; set; }

        public string? BackhaulAciklamasi { get; set; }

        public string? SahaGozlemNotu { get; set; }

        public string? RakipPazarNotu { get; set; }


        // ==========================================
        // 7. date informations
        // ==========================================

        public DateTimeOffset CreatedAt { get; set; }
            = DateTimeOffset.UtcNow;

        public DateTimeOffset UpdatedAt { get; set; }
            = DateTimeOffset.UtcNow;


        // ==========================================
        // 8. GEM-15 datas
        // ==========================================

        public double? Gem15Dsm { get; set; }

        public double? Gem15Dtm { get; set; }

        public double? Gem15DsmP05 { get; set; }

        public double? Gem15DsmP50 { get; set; }

        public double? Gem15DsmP95 { get; set; }

        public double? Gem15DsmStd { get; set; }

        public double? Gem15Ndsm { get; set; }

        public double? Gem15NdsmP05 { get; set; }

        public double? Gem15NdsmP50 { get; set; }

        public double? Gem15NdsmP95 { get; set; }

        public double? Gem15PercentileSpread { get; set; }

        public double? Gem15UpperDeviation { get; set; }

        public double? Gem15LowerDeviation { get; set; }

        public short? Gem15OffsetX { get; set; }

        public short? Gem15OffsetY { get; set; }

        public Geometry? Gem15SampleGeometry { get; set; }

        public double? Gem15CenterNdsmP95 { get; set; }

        public double? Gem15HeightGain { get; set; }


        // ==========================================
        // 9. GDAL VIEWSHED results
        // ==========================================

        public int? PopRank { get; set; }

        public int? GdalTotalBuildings { get; set; }

        public int? GdalVisibleBuildings { get; set; }

        public int? GdalInvisibleBuildings { get; set; }

        public int? GdalUnknownBuildings { get; set; }

        public double? GdalVisibilityRatio { get; set; }

        public double? GdalVisibleAreaKm2 { get; set; }


        // ==========================================
        // 10. C# LOS Analysis results
        // ==========================================

        public int? LosAnalyzedBuildings { get; set; }

        public int? LosVisibleBuildings { get; set; }

        public int? LosBlockedBuildings { get; set; }

        public int? LosUnknownBuildings { get; set; }

        public double? LosVisibilityRatio { get; set; }

        public double? LosAnalysisTimeMs { get; set; }


        // ==========================================
        // 11. optimization and performance informations
        // ==========================================

        public int? OptimizationRank { get; set; }

        public long? LosTotalSamplesChecked { get; set; }

        public double? SpatialQueryMs { get; set; }

        public double? RasterViewCreationMs { get; set; }

        public double? TotalAnalysisTimeMs { get; set; }

        public bool? LosCountValidation { get; set; }


        // ==========================================
        // 12. Analysis parameters
        // ==========================================

        public double? AnalysisRadius { get; set; }

        public double? SamplingStep { get; set; }

        public int? MaxDegreeOfParallelism { get; set; }

        public string? ExecutionMode { get; set; }

        public int? CandidateLimit { get; set; }

        public double? MinimumSpacing { get; set; }

        public double? MinimumHeight { get; set; }

        public Guid? AnalysisRunId { get; set; }

        public DateTimeOffset? AnalyzedAt { get; set; }


        // ==========================================
        // 13. number of target buildings 
        // ==========================================

        public int? TargetBuildings { get; set; }
    }
}