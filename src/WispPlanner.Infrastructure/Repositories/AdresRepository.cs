using Microsoft.EntityFrameworkCore;
using WispPlanner.Application.DTOs.Adres;
using WispPlanner.Application.Interfaces;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Infrastructure.Repositories;
/// <summary>
/// Provides data access operations for hierarchical administrative
/// address records and associated geographical information.
/// </summary>
/// <remarks>
/// Retrieves province, district, neighborhood, road, and building
/// records from the PostgreSQL/PostGIS database.
///
/// Supports hierarchical address navigation, geographical filtering,
/// building retrieval, and spatial data access required by
/// wireless network planning components.
///
/// Encapsulates database access and query execution within the
/// Infrastructure layer, separating persistence concerns from
/// application-level business logic.
///
/// Provides the geographical data foundation for location selection,
/// administrative boundary visualization, and spatial analysis.
/// </remarks>
public class AdresRepository : IAdresRepository
{
    private readonly WispPlannerDbContext _context;

    public AdresRepository(WispPlannerDbContext context)
    {
        _context = context;
    }

    public async Task<List<IlDto>> GetIllerAsync()
    {
        return await _context.Iller
            .AsNoTracking()
            .OrderBy(i => i.Name)
            .Select(i => new IlDto
            {
                Id = i.Id,
                Name = i.Name,
                Geometry = i.Geometry,
                Properties = i.Properties,
                RawGeometry = i.RawGeometry
            })
            .ToListAsync();
    }

    public async Task<List<IlceDto>> GetIlcelerAsync(Guid ilId)
    {
        return await _context.Ilceler
            .AsNoTracking()
            .Where(i => i.IlId == ilId)
            .OrderBy(i => i.Name)
            .Select(i => new IlceDto
            {
                Id = i.Id,
                IlId = i.IlId,
                Name = i.Name,
                Geometry = i.Geometry,
                Properties = i.Properties,
                RawGeometry = i.RawGeometry
            })
            .ToListAsync();
    }

    public async Task<List<MahalleDto>> GetMahallelerAsync(Guid ilceId)
    {
        return await _context.Mahalleler
            .AsNoTracking()
            .Where(m => m.IlceId == ilceId)
            .OrderBy(m => m.Name)
            .Select(m => new MahalleDto
            {
                Id = m.Id,
                IlceId = m.IlceId,
                Name = m.Name,
                Geometry = m.Geometry,
                Properties = m.Properties,
                RawGeometry = m.RawGeometry
            })
            .ToListAsync();
    }

    public async Task<List<YolDto>> GetYollarAsync(Guid mahalleId)
    {
        return await _context.Yollar
            .AsNoTracking()
            .Where(y => y.MahalleId == mahalleId)
            .OrderBy(y => y.Name)
            .Select(y => new YolDto
            {
                Id = y.Id,
                MahalleId = y.MahalleId,
                Name = y.Name,
                Geometry = y.Geometry,
                Properties = y.Properties,
                RawGeometry = y.RawGeometry
            })
            .ToListAsync();
    }

    public async Task<List<BinaDto>> GetBinalarAsync(
        Guid mahalleId,
        Guid yolId,
        int page,
        int pageSize)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1 || pageSize > 500)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        int skip = checked((page - 1) * pageSize);

        return await _context.Binalar
            .AsNoTracking()
            .Where(b =>
                b.MahalleId == mahalleId &&
                b.YolId == yolId)
            .OrderBy(b => b.Id)
            .Skip(skip)
            .Take(pageSize)
            .Select(b => new BinaDto
            {
                Id = b.Id,
                YolId = b.YolId,
                MahalleId = b.MahalleId,
                Name = b.Name,
                Geometry = b.Geometry,
                Properties = b.Properties,
                RawGeometry = b.RawGeometry,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt,
                DsmYukseklikGem15Dsmp95 = b.gem15_dsm_p95,
                DtmYukseklikGem15Dtm = b.gem15_dtm,
                TahminiBinaYuksekligi = b.gem15_ndsm_p95
                   
            })
            .ToListAsync();
    }
}