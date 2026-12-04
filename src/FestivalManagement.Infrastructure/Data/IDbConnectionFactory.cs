using Microsoft.Data.SqlClient;

namespace FestivalManagement.Infrastructure.Data;

/// <summary>
/// Creates open SQL Server connections for repository operations.
/// </summary>
public interface IDbConnectionFactory
{
    Task<SqlConnection> CreateOpenConnectionAsync(
        CancellationToken cancellationToken = default);
}
