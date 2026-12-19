
using Microsoft.EntityFrameworkCore;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Infrastructure.Persistence;
/// <summary>
/// Represents the primary Entity Framework Core database context
/// responsible for managing relational and spatial data persistence
/// within the WispPlanner system.
/// </summary>
/// <remarks>
/// Provides centralized access to PostgreSQL/PostGIS entities through
/// strongly typed DbSet collections.
///
/// Manages the persistence representation of administrative geographical
/// data, building address records, internet performance measurements,
/// POP candidates, and antenna radiation patterns.
///
/// Supports spatial data operations through the integration of
/// Entity Framework Core, Npgsql, NetTopologySuite, and PostGIS.
///
/// Provides access to aggregated neighborhood-level internet performance
/// statistics through a PostgreSQL materialized view.
///
/// Inherits Entity Framework Core capabilities for change tracking,
/// LINQ query translation, asynchronous database operations,
/// transaction management, and entity relationship handling.
///
/// Database context options are supplied through constructor injection,
/// allowing database provider configuration and connection settings
/// to remain independent of the context implementation.
///
/// Automatically discovers and applies entity configurations from
/// the Infrastructure assembly during model creation, centralizing
/// relational mapping rules without requiring explicit registration
/// of individual configuration classes.
///
/// Follows the Unit of Work pattern by coordinating entity changes
/// within a database context instance.
///
/// Registered with a scoped lifetime in the dependency injection
/// container, allowing each HTTP request to operate within its
/// own database context scope.
///
/// DbContext instances are not thread-safe and must not be shared
/// across concurrent database operations.
///
/// Maintains separation between domain models, persistence configuration,
/// repository implementations, and application-level business logic.
/// </remarks>
public class WispPlannerDbContext : DbContext
{
    public WispPlannerDbContext(
        DbContextOptions<WispPlannerDbContext> options)
        : base(options)
    {
    }

    // ==========================================
    // COĞRAFİ VE İDARİ VERİLER
    // ==========================================

    public DbSet<Il> Iller => Set<Il>();

    public DbSet<Ilce> Ilceler => Set<Ilce>();

    public DbSet<Mahalle> Mahalleler => Set<Mahalle>();

    public DbSet<Yol> Yollar => Set<Yol>();

    public DbSet<Bina> Binalar => Set<Bina>();

    // ==========================================
    // İNTERNET PERFORMANS VERİLERİ
    // ==========================================

    public DbSet<InternetPerformansAnalizVerileri>
        InternetPerformansAnalizVerileri
        => Set<InternetPerformansAnalizVerileri>();

    // Mahalle bazlı hesaplanmış internet performansı
    // PostgreSQL Materialized View üzerinden okunur
    public DbSet<MahalleInternetPerformansi>
        MahalleInternetPerformanslari
        => Set<MahalleInternetPerformansi>();


    // ==========================================
    // POP ADAYLARI
    // ==========================================

    public DbSet<Pop_adaylari> PopAdaylari
        => Set<Pop_adaylari>();

    // ==========================================
    // ANTEN KÜTÜPHANESİ
    // ==========================================
    public DbSet<AntennaPattern> AntennaPatterns
    => Set<AntennaPattern>();

    // ==========================================
    // ENTITY CONFIGURATIONS
    // ==========================================

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(WispPlannerDbContext).Assembly);
    }
}
