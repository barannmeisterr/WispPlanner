using WispPlanner.Application.DataStructures.Raster;
using Microsoft.EntityFrameworkCore;
using WispPlanner.Api.Converters;
using WispPlanner.Application.Interfaces;
using WispPlanner.Application.Services;
using WispPlanner.Infrastructure.Persistence;
using WispPlanner.Infrastructure.Repositories;
using WispPlanner.Application.Algorithms;
using WispPlanner.Application.Services.PopDiscovery;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// 1. PostgreSQL / PostGIS bağlantısı
// ========================================

var connectionString = builder.Configuration
    .GetConnectionString("WispPlannerDatabase")
    ?? throw new InvalidOperationException(
        "WispPlanner veritabanı bağlantı bilgisi bulunamadı.");

builder.Services.AddSingleton(
    new DatabaseConnection(connectionString));

// ========================================
// 2. Entity Framework Core yapılandırması
// ========================================

builder.Services.AddDbContext<WispPlannerDbContext>(options =>
{
    options.UseNpgsql(
        connectionString,
        npgsqlOptions =>
        {
            npgsqlOptions.UseNetTopologySuite();
        });
});

// ========================================
// 3. Repository kayıtları
// ========================================

// Mevcut adres repository
builder.Services.AddScoped<
    IAdresRepository,
    AdresRepository>();

// POP adayları repository
builder.Services.AddScoped<
    IPopCandidateRepository,
    PopCandidateRepository>();

// YENİ: Anten kütüphanesi repository
builder.Services.AddScoped<
    IAntennaPatternRepository,
    AntennaPatternRepository>();

builder.Services.AddScoped<
    IPopOptimizationRepository,
    PopOptimizationRepository>();

builder.Services.AddScoped<
    IPopDiscoveryRepository,
    PopDiscoveryRepository>();

// ========================================
// 4. Application servisleri
// ========================================

builder.Services.AddScoped<CreatePopCandidateService>();

builder.Services.AddScoped<FindPopCandidateAlgorithm>();

builder.Services.AddScoped<PopDiscoveryService>();

// YENİ: Anten kütüphanesi servisi
builder.Services.AddScoped<AntennaLibraryService>();

builder.Services.AddScoped<PopOptimizationService>();

builder.Services.AddScoped<AutomaticSectorOptimizer>();


builder.Services.AddScoped<AntennaPatternEvaluator>();

builder.Services.AddScoped<RadioLinkBudgetCalculator>();

builder.Services.AddScoped<AutomaticAntennaOptimizer>();
builder.Services.AddSingleton<RasterGridBuilder>();
builder.Services.AddScoped<PopAnalysisContextBuilder>();
// ========================================
// 5. Controller servisleri
// ========================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new GeometryJsonConverter());
    });

// ========================================
// 6. Swagger / OpenAPI
// ========================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ========================================
// 7. Uygulamayı oluştur
// ========================================

var app = builder.Build();

// ========================================
// 8. HTTP Middleware
// ========================================

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// ========================================
// 9. API endpoint'leri
// ========================================

app.MapControllers();

// ========================================
// 10. Uygulamayı başlat
// ========================================

app.Run();
