namespace FestivalManagement.Infrastructure.Configuration;

/// <summary>
/// Contains the connection string used by the SQL Server connection factory.
/// </summary>
public sealed record DatabaseOptions(string ConnectionString);
