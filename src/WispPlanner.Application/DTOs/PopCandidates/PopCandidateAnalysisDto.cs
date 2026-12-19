using NetTopologySuite.Geometries;

namespace WispPlanner.Application.DTOs.PopCandidates;
/// <summary>
/// Represents the geographical, analytical, and computational
/// results associated with an automatically discovered POP candidate.
/// </summary>
/// <remarks>
/// <para>
/// GEOSPATIAL DATA
/// </para>
/// Contains GEM-15 elevation measurements, normalized surface
/// heights, statistical elevation indicators, raster sampling
/// offsets, and projected geographical coordinates.
///
/// <para>
/// VISIBILITY ANALYSIS
/// </para>
/// Stores GDAL viewshed results, geometric LOS statistics,
/// visible and blocked building counts, visibility ratios,
/// and candidate optimization rankings.
///
/// <para>
/// PERFORMANCE METRICS
/// </para>
/// Contains LOS sampling counts, spatial query execution times,
/// raster view creation times, and total analysis durations.
///
/// <para>
/// ANALYSIS CONFIGURATION
/// </para>
/// Preserves the analysis radius, sampling interval,
/// parallelism configuration, execution mode, candidate limit,
/// minimum spacing, and minimum height requirements.
///
/// Associates analytical results with an analysis run
/// identifier and analysis timestamp to support traceability.
///
/// <para>
/// DATA REPRESENTATION
/// </para>
/// Uses nullable analytical properties to support both
/// manually registered and automatically discovered candidates.
///
/// Transfers calculated results without independently
/// performing geographical or visibility calculations.
/// </remarks>
public sealed class PopCandidateAnalysisDto
{
    // ==========================================
    // 1. GEM-15 YÜKSEKLİK VERİLERİ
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
    // 2. UTM GEOMETRİSİ
    // ==========================================

    public Geometry? GeometryUtm { get; set; }


    // ==========================================
    // 3. GDAL VIEWSHED SONUÇLARI
    // ==========================================

    public int? PopRank { get; set; }

    public int? GdalTotalBuildings { get; set; }

    public int? GdalVisibleBuildings { get; set; }

    public int? GdalInvisibleBuildings { get; set; }

    public int? GdalUnknownBuildings { get; set; }

    public double? GdalVisibilityRatio { get; set; }

    public double? GdalVisibleAreaKm2 { get; set; }


    // ==========================================
    // 4. C# LOS ANALİZ SONUÇLARI
    // ==========================================

    public int? LosAnalyzedBuildings { get; set; }

    public int? LosVisibleBuildings { get; set; }

    public int? LosBlockedBuildings { get; set; }

    public int? LosUnknownBuildings { get; set; }

    public double? LosVisibilityRatio { get; set; }

    public double? LosAnalysisTimeMs { get; set; }


    // ==========================================
    // 5. OPTİMİZASYON VE PERFORMANS
    // ==========================================

    public int? OptimizationRank { get; set; }

    public long? LosTotalSamplesChecked { get; set; }

    public double? SpatialQueryMs { get; set; }

    public double? RasterViewCreationMs { get; set; }

    public double? TotalAnalysisTimeMs { get; set; }

    public bool? LosCountValidation { get; set; }


    // ==========================================
    // 6. ANALİZ PARAMETRELERİ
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
    // 7. HEDEF BİNA SAYISI
    // ==========================================

    public int? TargetBuildings { get; set; }
}