using FestivalManagement.Application.Exceptions;
using FestivalManagement.Application.Interfaces;
using FestivalManagement.Domain.Models;
using FestivalManagement.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace FestivalManagement.Infrastructure.Repositories;

/// <summary>
/// Loads valid genre and product-category choices from SQL Server.
/// </summary>
public sealed class SqlServerLookupRepository : ILookupRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SqlServerLookupRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <summary>Loads valid performer genres in deterministic display order.</summary>
    public async Task<IReadOnlyList<Genre>> GetGenresAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT GenreID, Name FROM Genres ORDER BY Name;";

        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var genres = new List<Genre>();
            while (await reader.ReadAsync(cancellationToken))
            {
                genres.Add(new Genre(reader.GetInt32(reader.GetOrdinal("GenreID")), reader.GetString(reader.GetOrdinal("Name"))));
            }

            return genres;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new RepositoryException("Unable to load genres from the database.", exception);
        }
    }

    /// <summary>Loads valid vendor product categories in deterministic display order.</summary>
    public async Task<IReadOnlyList<ProductCategory>> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT CategoryID, Name FROM ProductCategories ORDER BY Name;";

        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var categories = new List<ProductCategory>();
            while (await reader.ReadAsync(cancellationToken))
            {
                categories.Add(new ProductCategory(
                    reader.GetInt32(reader.GetOrdinal("CategoryID")),
                    reader.GetString(reader.GetOrdinal("Name"))));
            }

            return categories;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new RepositoryException("Unable to load product categories from the database.", exception);
        }
    }
}
