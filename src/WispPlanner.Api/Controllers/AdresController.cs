
using Microsoft.AspNetCore.Mvc;
using WispPlanner.Application.Interfaces;

namespace WispPlanner.Api.Controllers;

/// <summary>
/// Provides RESTful HTTP endpoints for hierarchical
/// administrative address retrieval and paginated
/// building data access.
/// </summary>
/// <remarks>
/// <para>
/// HIERARCHICAL ADDRESS STRUCTURE
/// </para>
/// Supports hierarchical navigation through:
///
/// Province -> District -> Neighborhood -> Road -> Building.
///
/// Uses GUID-based route parameters to retrieve address
/// records associated with the selected parent entity.
///
/// <para>
/// PAGINATION AND MEMORY EFFICIENCY
/// </para>
/// Supports server-side pagination for building retrieval
/// to avoid returning large building collections
/// in a single HTTP response.
///
/// Uses a default page number of 1 and page size of 100,
/// with a maximum permitted page size of 500.
///
/// Pagination limits response payload size, application
/// memory consumption, JSON serialization overhead,
/// network transfer costs, and client-side memory usage.
///
/// <para>
/// REQUEST VALIDATION AND HTTP RESPONSES
/// </para>
/// Uses ASP.NET Core API controller conventions,
/// GUID route constraints, and query parameter binding.
///
/// Returns HTTP 200 (OK) for successful data retrieval
/// and HTTP 400 (Bad Request) for invalid pagination
/// parameters or pagination-related arithmetic overflow.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// the IAdresRepository abstraction.
///
/// Implements asynchronous, read-only HTTP endpoints
/// and delegates data retrieval to the repository layer.
///
/// Follows the Thin Controller approach by separating
/// HTTP request handling from database query execution.
///
/// Does not directly execute SQL queries, maintain
/// an in-memory address cache, or perform spatial analysis.
/// </remarks>


[ApiController]
[Route("api")]
public class AdresController : ControllerBase
{
    private readonly IAdresRepository _adresRepository;

    public AdresController(IAdresRepository adresRepository)
    {
        _adresRepository = adresRepository;
    }

    // Bütün illeri getir
    [HttpGet("iller")]
    public async Task<IActionResult> GetIller()
    {
        var iller = await _adresRepository.GetIllerAsync();

        return Ok(iller);
    }

    // Seçilen ilin ilçelerini getir
    [HttpGet("iller/{ilId:guid}/ilceler")]
    public async Task<IActionResult> GetIlceler(Guid ilId)
    {
        var ilceler = await _adresRepository.GetIlcelerAsync(ilId);

        return Ok(ilceler);
    }

    // Seçilen ilçenin mahallelerini getir
    [HttpGet("ilceler/{ilceId:guid}/mahalleler")]
    public async Task<IActionResult> GetMahalleler(Guid ilceId)
    {
        var mahalleler =
            await _adresRepository.GetMahallelerAsync(ilceId);

        return Ok(mahalleler);
    }

    // Seçilen mahallenin yollarını getir
    [HttpGet("mahalleler/{mahalleId:guid}/yollar")]
    public async Task<IActionResult> GetYollar(Guid mahalleId)
    {
        var yollar =
            await _adresRepository.GetYollarAsync(mahalleId);

        return Ok(yollar);
    }

    // Seçilen yolun binalarını sayfalı getir
    [HttpGet("mahalleler/{mahalleId:guid}/yollar/{yolId:guid}/binalar")]
    public async Task<IActionResult> GetBinalar(
        Guid mahalleId,
        Guid yolId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100)
    {
        if (page < 1 || pageSize < 1 || pageSize > 500)
        {
            return BadRequest(
                "page en az 1, pageSize ise 1-500 arasında olmalıdır.");
        }

        try
        {
            var binalar = await _adresRepository.GetBinalarAsync(
                mahalleId,
                yolId,
                page,
                pageSize);

            return Ok(binalar);
        }
        catch (OverflowException)
        {
            return BadRequest("Sayfalama değerleri çok büyük.");
        }
    }
}
