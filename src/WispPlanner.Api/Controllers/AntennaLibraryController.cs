
using Microsoft.AspNetCore.Mvc;
using WispPlanner.Application.Services;

namespace WispPlanner.Api.Controllers;

/// <summary>
/// Provides RESTful HTTP endpoints for accessing antenna
/// manufacturers, model metadata, technical specifications,
/// and radiation pattern samples.
/// </summary>
/// <remarks>
/// <para>
/// ANTENNA LIBRARY ACCESS
/// </para>
/// Supports manufacturer retrieval, optional manufacturer-based
/// model filtering, and individual antenna pattern retrieval
/// through SHA-256 identifiers.
///
/// Separates antenna metadata, technical specifications,
/// and radiation pattern samples into dedicated endpoints.
///
/// <para>
/// REQUEST VALIDATION
/// </para>
/// Validates antenna pattern identifiers as 64-character
/// hexadecimal SHA-256 strings.
///
/// Normalizes valid identifiers to lowercase before retrieval.
///
/// Restricts radiation sample responses to patterns with
/// the supported CSV source format.
///
/// <para>
/// RESPONSE PAYLOAD AND MEMORY EFFICIENCY
/// </para>
/// Uses LINQ projection to expose only the required antenna
/// metadata in model listing responses.
///
/// Excludes detailed radiation samples from model listings
/// and individual antenna metadata responses.
///
/// Allows clients to retrieve radiation samples separately
/// when required, reducing unnecessary JSON serialization,
/// network transfer, and client-side memory consumption.
///
/// Clones the radiation sample JsonElement to provide
/// an independent JSON representation for serialization.
///
/// <para>
/// HTTP RESPONSE MANAGEMENT
/// </para>
/// Returns the following HTTP status codes:
///
/// - 200 (OK): Successful data retrieval.
/// - 400 (Bad Request): Invalid SHA-256 identifier.
/// - 404 (Not Found): Antenna pattern does not exist.
/// - 422 (Unprocessable Entity): Unsupported sample format.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// AntennaLibraryService.
///
/// Provides asynchronous, read-only HTTP operations and
/// propagates cancellation tokens to the application layer.
///
/// Separates HTTP request handling, response projection,
/// and input validation from antenna data retrieval.
///
/// Does not directly execute database queries, evaluate
/// radiation patterns, calculate radio link budgets,
/// or perform antenna optimization.
/// </remarks>

[ApiController]
[Route("api/antenna-library")]
public sealed class AntennaLibraryController
    : ControllerBase
{
    private readonly AntennaLibraryService _service;

    public AntennaLibraryController(
        AntennaLibraryService service)
    {
        _service = service;
    }

    [HttpGet("manufacturers")]
    public async Task<IActionResult> GetManufacturers(
        CancellationToken cancellationToken)
    {
        var result = await _service
            .GetManufacturersAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("models")]
    public async Task<IActionResult> GetModels(
        [FromQuery] string? manufacturer,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetModelsAsync(
            manufacturer,
            cancellationToken);

        var response = result.Select(x => new
        {
            x.PatternSha256,
            x.Manufacturer,
            x.ModelName,
            x.AntennaCategory,
            x.Polarization,
            x.SourceFormat,
            x.SampleCount,
            x.QualityStatus,
            x.AngleMapping,
            x.ValueSemantics
        });

        return Ok(response);
    }


    [HttpGet("patterns/{sha256}/samples")]
    public async Task<IActionResult> GetSamples(
        string sha256,
        CancellationToken cancellationToken)
    {
        if (sha256.Length != 64 ||
            !sha256.All(Uri.IsHexDigit))
        {
            return BadRequest("Geçersiz SHA-256 değeri.");
        }

        var pattern = await _service.GetPatternAsync(
            sha256.ToLowerInvariant(),
            cancellationToken);

        if (pattern is null)
            return NotFound();

        if (pattern.SourceFormat != ".csv")
        {
            return UnprocessableEntity(new
            {
                message = "Bu patern formatı henüz doğrulanmadı.",
                pattern.AngleMapping,
                pattern.ValueSemantics
            });
        }

        return Ok(new
        {
            pattern.PatternSha256,
            pattern.ModelName,
            pattern.Polarization,
            pattern.SampleCount,
            pattern.AngleMapping,
            pattern.ValueSemantics,
            Samples = pattern.Samples.RootElement.Clone()
        });
    }


    [HttpGet("patterns/{sha256}")]
    public async Task<IActionResult> GetPattern(
        string sha256,
        CancellationToken cancellationToken)
    {
        if (sha256.Length != 64 ||
            !sha256.All(Uri.IsHexDigit))
        {
            return BadRequest(
                "Geçersiz SHA-256 değeri.");
        }

        var result = await _service.GetPatternAsync(
            sha256.ToLowerInvariant(),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(new
        {
            result.PatternSha256,
            result.Manufacturer,
            result.ModelName,
            result.AntennaCategory,
            result.Polarization,
            result.SourceFormat,
            result.SampleCount,
            result.QualityStatus,
            result.AngleMapping,
            result.ValueSemantics,
            result.TechnicalSpecs
        });
    }
}
