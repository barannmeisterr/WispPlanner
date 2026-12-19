
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the Mahalle domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping of neighborhood-level
/// administrative data within the PostgreSQL/PostGIS database.
///
/// Configures the persistence representation of neighborhood
/// identifiers, district associations, spatial boundaries,
/// source metadata, and related administrative entities.
///
/// Supports neighborhood-based building retrieval, geographical
/// buffering, spatial filtering, raster elevation analysis,
/// and POP candidate discovery.
///
/// Provides the relational and spatial mapping foundation
/// for neighborhood-level wireless infrastructure planning.
///
/// Separates database-specific configuration from the
/// neighborhood domain model.
/// </remarks>
public class MahalleConfiguration : IEntityTypeConfiguration<Mahalle>
{
    public void Configure(EntityTypeBuilder<Mahalle> builder)
    {
        // PostgreSQL tablosu
        builder.ToTable("mahalleler", "public");

        // Primary Key
        builder.HasKey(x => x.Id);

        // Sütun eşlemeleri
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired();

        builder.Property(x => x.IlceId)
            .HasColumnName("ilce_id")
            .IsRequired();

        builder.Property(x => x.Geometry)
            .HasColumnName("geometry")
            .HasColumnType("geometry");

        builder.Property(x => x.Properties)
            .HasColumnName("properties")
            .HasColumnType("jsonb");

        builder.Property(x => x.RawGeometry)
            .HasColumnName("raw_geometry")
            .HasColumnType("jsonb");

        // Mahalle → Yollar (1:N)
        builder.HasMany(x => x.Yollar)
            .WithOne(x => x.Mahalle)
            .HasForeignKey(x => x.MahalleId)
            .OnDelete(DeleteBehavior.NoAction);

        // Hesaplanan özellik, veritabanı sütunu değil
        builder.Ignore(x => x.IlceAdi);
    }
}

