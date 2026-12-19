using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations
{
    /// <summary>
    /// Defines the Entity Framework Core persistence configuration
    /// for the Pop_adaylari domain entity.
    /// </summary>
    /// <remarks>
    /// Establishes the relational mapping of Point of Presence (POP)
    /// candidates within the PostgreSQL/PostGIS database.
    ///
    /// Configures the persistence representation of candidate
    /// identification, administrative relationships, geographical
    /// coordinates, structural classifications, field survey
    /// information, and infrastructure feasibility attributes.
    ///
    /// Supports the storage of legacy elevation values, GEM-15
    /// elevation measurements, GDAL viewshed results, C# line-of-sight
    /// analysis results, candidate rankings, and execution metrics.
    ///
    /// Provides the persistence foundation for retaining analysis
    /// parameters, sampling information, parallel execution settings,
    /// and analysis run metadata.
    ///
    /// Supports the integration of automated POP candidate discovery,
    /// spatial optimization, field assessment, and candidate management.
    ///
    /// Centralizes database-specific mapping rules within the
    /// Infrastructure layer, maintaining separation between
    /// domain entities and relational persistence concerns.
    /// </remarks>
    public class PopAdayConfiguration
        : IEntityTypeConfiguration<Pop_adaylari>
    {
        public void Configure(
            EntityTypeBuilder<Pop_adaylari> builder)
        {
            // ==========================================
            // 1. Table and constraints 
            // ==========================================

            builder.ToTable("pop_adaylari", "public", table =>
            {
                table.HasCheckConstraint(
                    "chk_pop_adaylari_hane",
                    "tahmini_hane_sayisi IS NULL OR tahmini_hane_sayisi >= 0");

                table.HasCheckConstraint(
                    "chk_pop_adaylari_yol_mahalle",
                    "yol_id IS NULL OR mahalle_id IS NOT NULL");

                table.HasCheckConstraint(
                    "chk_pop_adaylari_target_buildings",
                    "target_buildings >= 0");
            });


            // ==========================================
            // 2. PRIMARY KEY
            // ==========================================

            builder.HasKey(x => x.Id)
                .HasName("pop_adaylari_pkey");

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();


           

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.KonumTarifi)
                .HasColumnName("konum_tarifi")
                .HasMaxLength(1000)
                .IsRequired(false);


            // ==========================================
            // 4. ENUMS
            // ==========================================

            builder.Property(x => x.AdayTuru)
                .HasColumnName("aday_turu")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.YapiTuru)
                .HasColumnName("yapi_turu")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ElektrikDurumu)
                .HasColumnName("elektrik_durumu")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.MulkIzniDurumu)
                .HasColumnName("mulk_izni_durumu")
                .HasConversion<int>()
                .IsRequired();


          

            builder.Property(x => x.YolId)
                .HasColumnName("yol_id");

            builder.Property(x => x.MahalleId)
                .HasColumnName("mahalle_id");

            builder.Property(x => x.IlceAdi)
                .HasColumnName("ilce_adi")
                .HasMaxLength(150);

            builder.Property(x => x.MahalleAdi)
                .HasColumnName("mahalle_adi")
                .HasMaxLength(300);

            builder.Property(x => x.YolAdi)
                .HasColumnName("yol_adi")
                .HasMaxLength(300);


          

            builder.Property(x => x.Geometry)
                .HasColumnName("geometry")
                .HasColumnType("geometry(Point,4326)")
                .IsRequired();

            builder.Property(x => x.GeometryUtm)
                .HasColumnName("geometry_utm")
                .HasColumnType("geometry(Point,32636)");

            builder.Property(x => x.Gem15SampleGeometry)
                .HasColumnName("gem15_sample_geometry")
                .HasColumnType("geometry(Point,4326)");


          

            builder.Property(x => x.DsmYukseklik)
                .HasColumnName("dsm_yukseklik");

            builder.Property(x => x.DtmYukseklik)
                .HasColumnName("dtm_yukseklik");

            builder.Property(x => x.TahminiBinaYuksekligi)
                .HasColumnName("tahmini_bina_yuksekligi");

            builder.Property(x => x.OlculenYapiYuksekligi)
                .HasColumnName("olculen_yapi_yuksekligi");

            builder.Property(x => x.AntenYuksekligi)
                .HasColumnName("anten_yuksekligi");


        

            builder.Property(x => x.TahminiHaneSayisi)
                .HasColumnName("tahmini_hane_sayisi");

            builder.Property(x => x.MulkSahibiGorusmeNotu)
                .HasColumnName("mulk_sahibi_gorusme_notu")
                .HasMaxLength(2000);

            builder.Property(x => x.BackhaulAciklamasi)
                .HasColumnName("backhaul_aciklamasi")
                .HasMaxLength(2000);

            builder.Property(x => x.SahaGozlemNotu)
                .HasColumnName("saha_gozlem_notu")
                .HasMaxLength(5000)
                .IsRequired(false);

            builder.Property(x => x.RakipPazarNotu)
                .HasColumnName("rakip_pazar_notu")
                .HasMaxLength(5000)
                .IsRequired(false);


      

            builder.Property(x => x.Properties)
                .HasColumnName("properties")
                .HasColumnType("jsonb");

            builder.Property(x => x.RawGeometry)
                .HasColumnName("raw_geometry")
                .HasColumnType("jsonb");


    

            builder.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");


     

            builder.Property(x => x.Gem15Dsm)
                .HasColumnName("gem15_dsm");

            builder.Property(x => x.Gem15Dtm)
                .HasColumnName("gem15_dtm");

            builder.Property(x => x.Gem15DsmP05)
                .HasColumnName("gem15_dsm_p05");

            builder.Property(x => x.Gem15DsmP50)
                .HasColumnName("gem15_dsm_p50");

            builder.Property(x => x.Gem15DsmP95)
                .HasColumnName("gem15_dsm_p95");

            builder.Property(x => x.Gem15DsmStd)
                .HasColumnName("gem15_dsm_std");

            builder.Property(x => x.Gem15Ndsm)
                .HasColumnName("gem15_ndsm");

            builder.Property(x => x.Gem15NdsmP05)
                .HasColumnName("gem15_ndsm_p05");

            builder.Property(x => x.Gem15NdsmP50)
                .HasColumnName("gem15_ndsm_p50");

            builder.Property(x => x.Gem15NdsmP95)
                .HasColumnName("gem15_ndsm_p95");

            builder.Property(x => x.Gem15PercentileSpread)
                .HasColumnName("gem15_percentile_spread");

            builder.Property(x => x.Gem15UpperDeviation)
                .HasColumnName("gem15_upper_deviation");

            builder.Property(x => x.Gem15LowerDeviation)
                .HasColumnName("gem15_lower_deviation");

            builder.Property(x => x.Gem15OffsetX)
                .HasColumnName("gem15_offset_x")
                .HasColumnType("smallint");

            builder.Property(x => x.Gem15OffsetY)
                .HasColumnName("gem15_offset_y")
                .HasColumnType("smallint");

            builder.Property(x => x.Gem15CenterNdsmP95)
                .HasColumnName("gem15_center_ndsm_p95");

            builder.Property(x => x.Gem15HeightGain)
                .HasColumnName("gem15_height_gain");


            // ==========================================
            // 12. GDAL VIEWSHED 
            // ==========================================

            builder.Property(x => x.PopRank)
                .HasColumnName("pop_rank");

            builder.Property(x => x.GdalTotalBuildings)
                .HasColumnName("gdal_total_buildings");

            builder.Property(x => x.GdalVisibleBuildings)
                .HasColumnName("gdal_visible_buildings");

            builder.Property(x => x.GdalInvisibleBuildings)
                .HasColumnName("gdal_invisible_buildings");

            builder.Property(x => x.GdalUnknownBuildings)
                .HasColumnName("gdal_unknown_buildings");

            builder.Property(x => x.GdalVisibilityRatio)
                .HasColumnName("gdal_visibility_ratio");

            builder.Property(x => x.GdalVisibleAreaKm2)
                .HasColumnName("gdal_visible_area_km2");


            // ==========================================
            // 13.  LOS 
            // ==========================================

            builder.Property(x => x.LosAnalyzedBuildings)
                .HasColumnName("los_analyzed_buildings");

            builder.Property(x => x.LosVisibleBuildings)
                .HasColumnName("los_visible_buildings");

            builder.Property(x => x.LosBlockedBuildings)
                .HasColumnName("los_blocked_buildings");

            builder.Property(x => x.LosUnknownBuildings)
                .HasColumnName("los_unknown_buildings");

            builder.Property(x => x.LosVisibilityRatio)
                .HasColumnName("los_visibility_ratio");

            builder.Property(x => x.LosAnalysisTimeMs)
                .HasColumnName("los_analysis_time_ms");


   

            builder.Property(x => x.OptimizationRank)
                .HasColumnName("optimization_rank");

            builder.Property(x => x.LosTotalSamplesChecked)
                .HasColumnName("los_total_samples_checked")
                .HasColumnType("bigint");

            builder.Property(x => x.SpatialQueryMs)
                .HasColumnName("spatial_query_ms");

            builder.Property(x => x.RasterViewCreationMs)
                .HasColumnName("raster_view_creation_ms");

            builder.Property(x => x.TotalAnalysisTimeMs)
                .HasColumnName("total_analysis_time_ms");

            builder.Property(x => x.LosCountValidation)
                .HasColumnName("los_count_validation");


          

            builder.Property(x => x.AnalysisRadius)
                .HasColumnName("analysis_radius");

            builder.Property(x => x.SamplingStep)
                .HasColumnName("sampling_step");

            builder.Property(x => x.MaxDegreeOfParallelism)
                .HasColumnName("max_degree_of_parallelism");

            builder.Property(x => x.ExecutionMode)
                .HasColumnName("execution_mode")
                .HasMaxLength(30);

            builder.Property(x => x.CandidateLimit)
                .HasColumnName("candidate_limit");

            builder.Property(x => x.MinimumSpacing)
                .HasColumnName("minimum_spacing");

            builder.Property(x => x.MinimumHeight)
                .HasColumnName("minimum_height");

            builder.Property(x => x.AnalysisRunId)
                .HasColumnName("analysis_run_id");

            builder.Property(x => x.AnalyzedAt)
                .HasColumnName("analyzed_at")
                .HasColumnType("timestamp with time zone");


            
          

            builder.Property(x => x.TargetBuildings)
                .HasColumnName("target_buildings");


          

            builder.HasIndex(x => x.Geometry)
                .HasMethod("gist")
                .HasDatabaseName("idx_pop_adaylari_geometry");

            builder.HasIndex(x => x.MahalleId)
                .HasDatabaseName("idx_pop_adaylari_mahalle_id");

            builder.HasIndex(x => x.AdayTuru)
                .HasDatabaseName("idx_pop_adaylari_aday_turu");

            builder.HasIndex(x => new
            {
                x.YolId,
                x.MahalleId
            })
                .HasDatabaseName("idx_pop_adaylari_yol_mahalle");


          

            builder.HasIndex(x => x.Gem15SampleGeometry)
                .HasMethod("gist")
                .HasFilter("gem15_sample_geometry IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_gem15_sample_geometry");

            builder.HasIndex(x => x.GeometryUtm)
                .HasMethod("gist")
                .HasFilter("geometry_utm IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_geometry_utm");


           

            builder.HasIndex(x => x.Gem15NdsmP95)
                .IsDescending(true)
                .HasFilter("gem15_ndsm_p95 IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_gem15_ndsm_p95");

            builder.HasIndex(x => x.Gem15DsmP95)
                .IsDescending(true)
                .HasFilter("gem15_dsm_p95 IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_gem15_dsm_p95");

            builder.HasIndex(x => x.Gem15Dtm)
                .IsDescending(true)
                .HasFilter("gem15_dtm IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_gem15_dtm");



            builder.HasIndex(x => x.GdalVisibleBuildings)
                .IsDescending(true)
                .HasFilter("gdal_visible_buildings IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_gdal_visible_buildings");

            builder.HasIndex(x => x.GdalVisibilityRatio)
                .IsDescending(true)
                .HasFilter("gdal_visibility_ratio IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_gdal_visibility_ratio");


        

            builder.HasIndex(x => x.LosVisibleBuildings)
                .IsDescending(true)
                .HasFilter("los_visible_buildings IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_los_visible_buildings");

            builder.HasIndex(x => x.LosVisibilityRatio)
                .IsDescending(true)
                .HasFilter("los_visibility_ratio IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_los_visibility_ratio");

            builder.HasIndex(x => x.TargetBuildings)
                .IsDescending(true)
                .HasFilter("target_buildings IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_target_buildings");




            builder.HasIndex(x => new
            {
                x.AnalysisRunId,
                x.OptimizationRank
            })
                .IsDescending(false, false)
                .HasFilter("analysis_run_id IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_analysis_run_rank");

            builder.HasIndex(x => new
            {
                x.MahalleId,
                x.LosVisibleBuildings
            })
                .IsDescending(false, true)
                .HasFilter("los_visible_buildings IS NOT NULL")
                .HasDatabaseName(
                    "idx_pop_adaylari_mahalle_los_visible");



            builder.HasOne(x => x.Mahalle)
                .WithMany()
                .HasForeignKey(x => x.MahalleId)
                .HasConstraintName("fk_pop_adaylari_mahalle")
                .OnDelete(DeleteBehavior.Restrict);


          

            builder.HasOne(x => x.Yol)
                .WithMany()
                .HasForeignKey(x => new
                {
                    x.YolId,
                    x.MahalleId
                })
                .HasPrincipalKey(x => new
                {
                    x.Id,
                    x.MahalleId
                })
                .HasConstraintName("fk_pop_adaylari_yol")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}