
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the Il domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping of province-level
/// administrative data within the PostgreSQL/PostGIS database.
///
/// Configures the persistence representation of province
/// identifiers, names, spatial geometry, source metadata,
/// and associated administrative relationships.
///
/// Supports hierarchical address retrieval, geographical
/// filtering, and province-level spatial operations.
///
/// Separates relational persistence concerns from the
/// province domain model.
/// </remarks>
public class IlConfiguration : IEntityTypeConfiguration<Il>
{
    public void Configure(EntityTypeBuilder<Il> builder)
    {
        
        builder.ToTable("iller", "public");

        // Primary Key
        builder.HasKey(x => x.Id);

       
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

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

        // Il → Ilceler relation
        builder.HasMany(x => x.Ilceler)
            .WithOne(x => x.Il)
            .HasForeignKey(x => x.IlId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
