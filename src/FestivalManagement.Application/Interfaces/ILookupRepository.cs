using FestivalManagement.Domain.Models;

namespace FestivalManagement.Application.Interfaces;

/// <summary>
/// Provides valid genre and product-category values.
/// </summary>
public interface ILookupRepository
{
    Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductCategory>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);
}
