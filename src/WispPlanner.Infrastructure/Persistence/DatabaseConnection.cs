
using Npgsql;

namespace WispPlanner.Infrastructure.Persistence;
/// <summary>
/// Provides asynchronous PostgreSQL connection creation and
/// initialization through the Npgsql data provider.
/// </summary>
/// <remarks>
/// Encapsulates the database connection string and centralizes
/// connection creation within the Infrastructure layer.
///
/// Each invocation creates and asynchronously opens a new
/// NpgsqlConnection instance, allowing independent database
/// operations without sharing an active connection.
///
/// Supports Npgsql connection pooling when enabled in the
/// connection configuration, reducing the overhead associated
/// with establishing physical database connections.
///
/// Ensures proper asynchronous disposal of the connection
/// if an exception occurs during initialization, while
/// preserving the original exception through rethrowing.
///
/// Successfully opened connections are returned to the caller,
/// which assumes responsibility for their proper disposal.
///
/// The class does not maintain a persistent open connection
/// or manage database transactions.
///
/// Promotes separation of concerns by isolating connection
/// initialization from repository implementations and
/// application-level business logic.
/// </remarks>
public class DatabaseConnection
{
    private readonly string _connectionString;

    public DatabaseConnection(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<NpgsqlConnection> OpenAsync()
    {
        var connection = new NpgsqlConnection(_connectionString);

        try
        {
            await connection.OpenAsync();
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
