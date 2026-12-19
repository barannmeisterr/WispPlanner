using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WispPlanner.Application.Interfaces;
using WispPlanner.Domain.Entities;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Infrastructure.Repositories;
/// <summary>
/// Provides data access operations for antenna radiation patterns
/// and their associated technical specifications.
/// </summary>
/// <remarks>
/// Retrieves antenna manufacturer information, model specifications,
/// polarization characteristics, radiation samples, source metadata,
/// and data quality attributes from the PostgreSQL database.
///
/// Supports antenna selection and the retrieval of radiation pattern
/// data required by directional gain evaluation, RF link budget
/// calculations, and automatic antenna optimization algorithms.
///
/// Provides access to antenna technical specifications and radiation
/// samples represented as JSON documents.
///
/// Separates antenna data persistence from radio propagation
/// calculations and application-level optimization logic.
///
/// Serves as the data access component connecting the antenna
/// pattern library with wireless infrastructure planning algorithms.
/// </remarks>
public sealed class AntennaPatternRepository
    : IAntennaPatternRepository
{
    private readonly WispPlannerDbContext _context;

    public AntennaPatternRepository(
        WispPlannerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<string>>
        GetManufacturersAsync(
            CancellationToken cancellationToken = default)
    {
        return await _context.AntennaPatterns
            .AsNoTracking()
            .Select(x => x.Manufacturer)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AntennaPattern>>
        GetAllAsync(
            string? manufacturer = null,
            CancellationToken cancellationToken = default)
    {
        var query = _context.AntennaPatterns
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(manufacturer))
        {
            query = query.Where(
                x => x.Manufacturer == manufacturer);
        }

        return await query
            .OrderBy(x => x.Manufacturer)
            .ThenBy(x => x.ModelName)
            .ThenBy(x => x.Polarization)
            .ToListAsync(cancellationToken);
    }

    public async Task<AntennaPattern?>
        GetBySha256Async(
            string sha256,
            CancellationToken cancellationToken = default)
    {
        return await _context.AntennaPatterns
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.PatternSha256 == sha256,
                cancellationToken);
    }

    public async Task<IReadOnlyList<AntennaPattern>>
        GetOptimizationAntennasAsync(
            double frequencyMHz,
            CancellationToken cancellationToken = default)
    {
        if (!double.IsFinite(frequencyMHz) ||
            frequencyMHz <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(frequencyMHz),
                "Frekans pozitif ve sonlu olmalıdır.");
        }

        // İlk filtreleme PostgreSQL tarafında yapılır.
        var candidates = await _context.AntennaPatterns
     .AsNoTracking()
     .Where(x =>
         x.QualityStatus == "EXPLICIT_ANGLE_DATA" &&
         (
             x.AngleMapping == "EXPLICIT_CSV_ANGLES" ||
             x.AngleMapping == "MSI_EXPLICIT_ANGLES"
         ) &&
         x.SampleCount == 360)
     .OrderBy(x => x.Manufacturer)
     .ThenBy(x => x.ModelName)
     .ThenBy(x => x.Polarization)
     .ToListAsync(cancellationToken);

        var compatibleAntennas = new List<AntennaPattern>();

        foreach (var antenna in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var specs = antenna.TechnicalSpecs.RootElement;

            if (specs.ValueKind != JsonValueKind.Object)
                continue;

            if (!TryReadDouble(
                    specs,
                    "Frequency Start (MHz)",
                    out double startMHz))
                continue;

            if (!TryReadDouble(
                    specs,
                    "Frequency End (MHz)",
                    out double endMHz))
                continue;

            if (!TryReadDouble(
                    specs,
                    "Nominal Gain (dBi)",
                    out double gainDbi))
                continue;

            if (!TryReadDouble(
                    specs,
                    "Beamwidth (Degrees)",
                    out double beamwidth))
                continue;

            if (startMHz <= 0 ||
                endMHz < startMHz ||
                beamwidth <= 0 ||
                beamwidth > 360 ||
                !double.IsFinite(gainDbi))
                continue;

            if (frequencyMHz < startMHz ||
                frequencyMHz > endMHz)
                continue;

            if (antenna.Samples.RootElement.ValueKind
                != JsonValueKind.Array)
                continue;

            if (antenna.Samples.RootElement.GetArrayLength()
                != antenna.SampleCount)
                continue;

            compatibleAntennas.Add(antenna);
        }

        return compatibleAntennas;
    }

    private static bool TryReadDouble(
        JsonElement json,
        string propertyName,
        out double value)
    {
        value = default;

        if (!json.TryGetProperty(
                propertyName,
                out JsonElement property))
        {
            return false;
        }

        if (property.ValueKind == JsonValueKind.Number)
        {
            return property.TryGetDouble(out value) &&
                   double.IsFinite(value);
        }

        if (property.ValueKind == JsonValueKind.String)
        {
            return double.TryParse(
                property.GetString(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value) &&
                double.IsFinite(value);
        }

        return false;
    }
}