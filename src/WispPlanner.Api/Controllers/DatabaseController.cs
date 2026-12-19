
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using WispPlanner.Infrastructure.Persistence;

namespace WispPlanner.Api.Controllers;

/// <summary>
/// Provides a diagnostic HTTP endpoint for verifying
/// PostgreSQL connectivity and PostGIS availability.
/// </summary>
/// <remarks>
/// <para>
/// DATABASE CONNECTIVITY DIAGNOSTICS
/// </para>
/// Establishes an asynchronous PostgreSQL connection
/// through the DatabaseConnection infrastructure component.
///
/// Executes a lightweight SQL query to retrieve the active
/// database name and installed PostGIS version.
///
/// Verifies database connectivity and the availability
/// of PostGIS spatial functionality.
///
/// <para>
/// RESOURCE AND MEMORY MANAGEMENT
/// </para>
/// Uses asynchronous disposal through await using
/// declarations to manage database connections,
/// SQL commands, and data readers.
///
/// Ensures proper resource cleanup during both
/// successful execution and exception handling.
///
/// Retrieves a single diagnostic result without loading
/// large datasets into application memory.
///
/// <para>
/// HTTP RESPONSE AND ERROR HANDLING
/// </para>
/// Returns HTTP 200 (OK) with database connectivity
/// information when the diagnostic query succeeds.
///
/// Returns HTTP 500 (Internal Server Error) when
/// the query fails or produces no result.
///
/// Writes detailed exception information to the server
/// console without exposing internal exception details
/// in the HTTP response.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Uses constructor-based dependency injection to access
/// the DatabaseConnection infrastructure component.
///
/// Executes read-only diagnostic SQL through Npgsql.
///
/// Does not modify database records, perform spatial
/// analysis, or execute application business logic.
///
/// Serves as a lightweight database connectivity
/// diagnostic endpoint rather than a comprehensive
/// database health monitoring system.
/// </remarks>

[ApiController]
[Route("api/database")]
public class DatabaseController : ControllerBase
{
    private readonly DatabaseConnection _database;

    public DatabaseController(DatabaseConnection database)
    {
        _database = database;
    }

    [HttpGet("test")]
    public async Task<IActionResult> Test()
    {
        try
        {
            await using var connection =
                await _database.OpenAsync();

            await using var command = new NpgsqlCommand(
                "SELECT current_database(), PostGIS_Version()",
                connection);

            await using var reader =
                await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return StatusCode(500, new
                {
                    Connected = false,
                    Message = "Veritabanından sonuç alınamadı."
                });
            }

            return Ok(new
            {
                Connected = true,
                Database = reader.GetString(0),
                PostGIS = reader.GetString(1)
            });
        }

        catch (Exception ex)
        {
            Console.WriteLine("PostgreSQL HATASI:");
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new
            {
                Connected = false,
                Message = "Veritabanı testi başarısız. Ayrıntılar Visual Studio Output penceresine yazıldı."
            });
        }

    }
}
