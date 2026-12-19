
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the Ilce domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping of district-level
/// administrative data within the PostgreSQL/PostGIS database.
///
/// Configures the persistence representation of district
/// identifiers, province associations, spatial geometry,
/// and original source metadata.
///
/// Supports administrative hierarchy navigation, district-level
/// geographical filtering, and relational address queries.
///
/// Encapsulates database-specific configuration within the
/// Infrastructure layer independently of the domain entity.
/// </remarks>
public class IlceConfiguration : IEntityTypeConfiguration<Ilce>
{
    public void Configure(EntityTypeBuilder<Ilce> builder)
    {
       
        builder.ToTable("ilceler", "public");

        // Primary Key
        builder.HasKey(x => x.Id);

      
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired();

        builder.Property(x => x.IlId)
            .HasColumnName("il_id")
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

        // Ilce → Mahalleler (1:N)
        builder.HasMany(x => x.Mahalleler)
            .WithOne(x => x.Ilce)
            .HasForeignKey(x => x.IlceId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

