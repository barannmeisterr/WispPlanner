
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Configurations;
/// <summary>
/// Defines the Entity Framework Core persistence configuration
/// for the InternetPerformansAnalizVerileri domain entity.
/// </summary>
/// <remarks>
/// Establishes the relational mapping of geospatial internet
/// performance measurements within the PostgreSQL/PostGIS database.
///
/// Configures the persistence representation of spatial geometry,
/// Quadkey identifiers, tile coordinates, download and upload
/// speeds, latency measurements, test counts, and device counts.
///
/// Supports spatial aggregation, regional network performance
/// analysis, and integration with administrative geographical data.
///
/// Provides the persistence foundation for identifying potential
/// wireless broadband service opportunities based on aggregated
/// internet performance measurements.
///
/// Keeps database-specific mapping concerns within the
/// Infrastructure layer.
/// </remarks>
internal sealed class InternetPerformansAnalizVerileriConfiguration
    : IEntityTypeConfiguration<InternetPerformansAnalizVerileri>
{
    public void Configure(
        EntityTypeBuilder<InternetPerformansAnalizVerileri> builder)
    {
        builder.ToTable("internet_performans_analizi");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Geom)
            .HasColumnName("geom")
            .HasColumnType("geometry(MultiPolygon,4326)");

        builder.Property(x => x.Fid)
            .HasColumnName("fid");

        builder.Property(x => x.Quadkey)
            .HasColumnName("quadkey");

        builder.Property(x => x.TileX)
            .HasColumnName("tile_x");

        builder.Property(x => x.TileY)
            .HasColumnName("tile_y");

        builder.Property(x => x.AvgDKbps)
            .HasColumnName("avg_d_kbps");

        builder.Property(x => x.AvgUKbps)
            .HasColumnName("avg_u_kbps");

        builder.Property(x => x.AvgLatMs)
            .HasColumnName("avg_lat_ms");

        builder.Property(x => x.AvgLatDo)
            .HasColumnName("avg_lat_do");

        builder.Property(x => x.AvgLatUp)
            .HasColumnName("avg_lat_up");

        builder.Property(x => x.Tests)
            .HasColumnName("tests");

        builder.Property(x => x.Devices)
            .HasColumnName("devices");
    }
}
