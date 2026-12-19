
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Api.Controllers;

[ApiController]
[Route("api/geo-test")]
public class GeoTestController : ControllerBase
{
    private readonly WispPlannerDbContext _context;

    public GeoTestController(WispPlannerDbContext context)
    {
        _context = context;
    }

    [HttpGet("kepez-mahalle-sayisi")]
    public async Task<IActionResult> GetKepezMahalleSayisi()
    {
        var sonuc = await _context.Ilceler
            .AsNoTracking()
            .Where(i => i.Name == "Kepez")
            .Select(i => new
            {
                IlceAdi = i.Name,
                MahalleSayisi = i.Mahalleler.Count()
            })
            .FirstOrDefaultAsync();

        if (sonuc is null)
            return NotFound("Kepez ilçesi bulunamadı.");

        return Ok(sonuc);
    }
}

