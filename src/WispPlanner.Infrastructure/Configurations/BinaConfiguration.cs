
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the Bina domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping between georeferenced
/// building address records and the PostgreSQL/PostGIS database.
///
/// Configures the persistence representation of building identifiers,
/// administrative relationships, spatial geometry, source metadata,
/// legacy elevation values, and GEM-15 elevation attributes.
///
/// Supports the spatial data infrastructure required for building
/// retrieval, POP candidate discovery, line-of-sight analysis,
/// and wireless network coverage planning.
///
/// Centralizes database-specific mapping rules independently
/// of the building domain model.
/// </remarks>
public class BinaConfiguration : IEntityTypeConfiguration<Bina>
{
    public void Configure(EntityTypeBuilder<Bina> builder)
    {
       
        builder.ToTable("binalar", "public");

        // composite primary key
        builder.HasKey(b => new
        {
            b.Id,
            b.YolId,
            b.MahalleId
        });

        
        builder.Property(b => b.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(b => b.YolId)
            .HasColumnName("yol_id");

        builder.Property(b => b.MahalleId)
            .HasColumnName("mahalle_id");

        builder.Property(b => b.Name)
            .HasColumnName("name")
            .IsRequired();

        builder.Property(b => b.Geometry)
            .HasColumnName("geometry")
            .HasColumnType("geometry");

        builder.Property(b => b.Properties)
            .HasColumnName("properties")
            .HasColumnType("jsonb");

        builder.Property(b => b.RawGeometry)
            .HasColumnName("raw_geometry")
            .HasColumnType("jsonb");

        builder.Property(b => b.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(b => b.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(b => b.DsmYukseklik)
            .HasColumnName("dsm_yukseklik");

        builder.Property(b => b.DtmYukseklik)
            .HasColumnName("dtm_yukseklik");

        builder.Property(b => b.TahminiBinaYuksekligi)
            .HasColumnName("tahmini_bina_yuksekligi");

        builder.Property(b => b.gem15_dsm)
            .HasColumnName("gem15_dsm");

        builder.Property(b => b.gem15_dtm)
           .HasColumnName("gem15_dtm");

        builder.Property(b => b.gem15_dsm_p05)
            .HasColumnName("gem15_dsm_p05");

        builder.Property(b => b.gem15_dsm_p50)
           .HasColumnName("gem15_dsm_p50");

        builder.Property(b => b.gem15_dsm_p95)
           .HasColumnName("gem15_dsm_p95");

        builder.Property(b => b.gem15_dsm_std)
            .HasColumnName("gem15_dsm_std");

        builder.Property(b => b.gem15_ndsm)
            .HasColumnName("gem15_ndsm");

        builder.Property(b => b.gem15_ndsm_p05)
           .HasColumnName("gem15_ndsm_p05");

        builder.Property(b => b.gem15_ndsm_p50)
           .HasColumnName("gem15_ndsm_p50");

        builder.Property(b => b.gem15_ndsm_p95)
           .HasColumnName("gem15_ndsm_p95");

        builder.Property(b => b.gem15_percentile_spread)
           .HasColumnName("gem15_percentile_spread");

        builder.Property(b => b.gem15_upper_deviation)
          .HasColumnName("gem15_upper_deviation");

        builder.Property(b => b.gem15_lower_deviation)
        .HasColumnName("gem15_lower_deviation");

        builder.Property(b => b.gem15_offset_x)
      .HasColumnName("gem15_offset_x");

        builder.Property(b => b.gem15_offset_y)
      .HasColumnName("gem15_offset_y");

        builder.Property(b => b.gem15_sample_geometry)
             .HasColumnName("gem15_sample_geometry")
             .HasColumnType("geometry");

        builder.Property(b => b.gem15_center_ndsm_p95)
          .HasColumnName("gem15_center_ndsm_p95");

       

        builder.Property(b => b.gem15_height_gain)
          .HasColumnName("gem15_height_gain");



        // Bina → Yol: composite foreign key
        builder.HasOne(b => b.Yol)
            .WithMany(y => y.Binalar)
            .HasForeignKey(b => new
            {
                b.YolId,
                b.MahalleId
            })
            .OnDelete(DeleteBehavior.NoAction);




        // Bina → Mahalle: direct EF Core relation
        builder.HasOne(b => b.Mahalle)
            .WithMany(m => m.Binalar)
            .HasForeignKey(b => b.MahalleId)
            .OnDelete(DeleteBehavior.NoAction);

        // calculated features
        builder.Ignore(b => b.YolAdi);
        builder.Ignore(b => b.MahalleAdi);
        builder.Ignore(b => b.IlceAdi);
        builder.Ignore(b => b.IlAdi);
    
    
    }
}
