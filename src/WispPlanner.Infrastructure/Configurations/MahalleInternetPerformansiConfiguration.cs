
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the MahalleInternetPerformansi domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping of aggregated neighborhood-level
/// internet performance statistics within the PostgreSQL/PostGIS database.
///
/// Configures the persistence representation of neighborhood
/// identification, district associations, spatial geometry,
/// download and upload speeds, latency, contributing spatial
/// cell counts, and estimated test weights.
///
/// Supports geographical visualization, regional performance
/// comparisons, and integration with wireless network planning data.
///
/// Encapsulates database-specific mapping rules independently
/// of the internet performance domain model.
/// </remarks>
internal sealed class MahalleInternetPerformansiConfiguration
    : IEntityTypeConfiguration<MahalleInternetPerformansi>
{
    public void Configure(
        EntityTypeBuilder<MahalleInternetPerformansi> builder)
    {
        builder.ToView("mahalle_internet_performansi");

        builder.HasKey(x => x.MahalleId);

        builder.Property(x => x.MahalleId)
            .HasColumnName("mahalle_id");

        builder.Property(x => x.MahalleAdi)
            .HasColumnName("mahalle_adi");

        builder.Property(x => x.IlceId)
            .HasColumnName("ilce_id");

        builder.Property(x => x.Geometry)
            .HasColumnName("geometry")
            .HasColumnType("geometry");

        builder.Property(x => x.DownloadMbps)
            .HasColumnName("download_mbps");

        builder.Property(x => x.UploadMbps)
            .HasColumnName("upload_mbps");

        builder.Property(x => x.LatencyMs)
            .HasColumnName("latency_ms");

        builder.Property(x => x.HucreSayisi)
            .HasColumnName("hucre_sayisi");

        builder.Property(x => x.TahminiTestAgirligi)
            .HasColumnName("tahmini_test_agirligi");
    }
}
