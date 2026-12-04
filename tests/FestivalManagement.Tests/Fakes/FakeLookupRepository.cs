using FestivalManagement.Application.Interfaces;
using FestivalManagement.Domain.Models;

namespace FestivalManagement.Tests.Fakes;

/// <summary>
/// Supplies deterministic lookup data without requiring SQL Server.
/// </summary>
internal sealed class FakeLookupRepository : ILookupRepository
{
    private readonly IReadOnlyList<Genre> _genres =
    [
        new Genre(1, "Electronic"),
        new Genre(2, "House"),
        new Genre(3, "Rock"),
        new Genre(4, "Indie")
    ];

    private readonly IReadOnlyList<ProductCategory> _categories =
    [
        new ProductCategory(1, "Hot Food"),
        new ProductCategory(2, "Cold Drinks"),
        new ProductCategory(3, "Desserts"),
        new ProductCategory(4, "Clothing")
    ];

    public Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_genres);

    public Task<IReadOnlyList<ProductCategory>> GetCategoriesAsync(
        CancellationToken cancellationToken = default) => Task.FromResult(_categories);
}
