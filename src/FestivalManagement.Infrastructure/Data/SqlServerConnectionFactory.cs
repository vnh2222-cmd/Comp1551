using FestivalManagement.Infrastructure.Configuration;
using Microsoft.Data.SqlClient;

namespace FestivalManagement.Infrastructure.Data;

/// <summary>
/// Creates a new open connection for each repository operation.
/// </summary>
public sealed class SqlServerConnectionFactory : IDbConnectionFactory
{
    private readonly DatabaseOptions _options;

    public SqlServerConnectionFactory(DatabaseOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            throw new ArgumentException("A database connection string is required.", nameof(options));
        }

        _options = options;
    }

    /// <summary>
    /// Creates a short-lived open connection; callers own disposal through await using.
    /// Connection pooling is handled by Microsoft.Data.SqlClient behind this factory.
    /// </summary>
    public async Task<SqlConnection> CreateOpenConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
