
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the AntennaPattern domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping between antenna radiation
/// pattern entities and the PostgreSQL database.
///
/// Configures the persistence representation of antenna identification,
/// manufacturer information, technical specifications, radiation
/// samples, source metadata, and data quality attributes.
///
/// Separates database-specific mapping concerns from the domain
/// model, supporting the architectural boundaries between the
/// Domain and Infrastructure layers.
/// </remarks>
public class AntennaPatternConfiguration
    : IEntityTypeConfiguration<AntennaPattern>
{
    public void Configure(
        EntityTypeBuilder<AntennaPattern> builder)
    {
        builder.ToTable("patterns", "antenna_library");

        builder.HasKey(x => x.PatternSha256);

        builder.Property(x => x.PatternSha256)
            .HasColumnName("pattern_sha256")
            .HasColumnType("character(64)");

        builder.Property(x => x.Manufacturer)
            .HasColumnName("manufacturer");

        builder.Property(x => x.ModelName)
            .HasColumnName("model_name");

        builder.Property(x => x.AntennaCategory)
            .HasColumnName("antenna_category");

        builder.Property(x => x.Polarization)
            .HasColumnName("polarization");

        builder.Property(x => x.SourceArchive)
            .HasColumnName("source_archive");

        builder.Property(x => x.SourceMember)
            .HasColumnName("source_member");

        builder.Property(x => x.SourceFormat)
            .HasColumnName("source_format");

        builder.Property(x => x.SampleCount)
            .HasColumnName("sample_count");

        builder.Property(x => x.QualityStatus)
            .HasColumnName("quality_status");

        builder.Property(x => x.AngleMapping)
            .HasColumnName("angle_mapping");

        builder.Property(x => x.ValueSemantics)
            .HasColumnName("value_semantics");

        builder.Property(x => x.TechnicalSpecs)
            .HasColumnName("technical_specs")
            .HasColumnType("jsonb");

        builder.Property(x => x.Samples)
            .HasColumnName("samples")
            .HasColumnType("jsonb");

        builder.Property(x => x.ImportedAt)
            .HasColumnName("imported_at")
            .HasColumnType("timestamp with time zone");
    }
}
