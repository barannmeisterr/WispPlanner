
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the Yol domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping of road and street
/// address records within the PostgreSQL/PostGIS database.
///
/// Configures the persistence representation of road identifiers,
/// neighborhood associations, spatial geometry, source metadata,
/// and related building address records.
///
/// Supports hierarchical address retrieval, administrative
/// relationships, geographical filtering, and building-level
/// spatial queries.
///
/// Provides the relational mapping foundation connecting
/// neighborhood-level administrative data with individual
/// building address records.
///
/// Encapsulates database-specific configuration independently
/// of the road domain model.
/// </remarks>
public class YolConfiguration : IEntityTypeConfiguration<Yol>
{
    public void Configure(EntityTypeBuilder<Yol> builder)
    {
        
        builder.ToTable("yollar", "public");

        // Primary Key
        builder.HasKey(x => new
        {
            x.Id,
            x.MahalleId
        });

        // alternate key for Bina → Yol relation
        builder.HasAlternateKey(x => new
        {
            x.Id,
            x.MahalleId
        });

        
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.MahalleId)
            .HasColumnName("mahalle_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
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

       
        builder.Ignore(x => x.MahalleAdi);
        builder.Ignore(x => x.IlceAdi);
        builder.Ignore(x => x.IlAdi);
    }
}
