using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Exceptions;
using FestivalManagement.Domain.Interfaces;

namespace FestivalManagement.Domain.Models;

/// <summary>
/// Represents an artist or DJ performing at the festival.
/// </summary>
public sealed class Performer : Person, IEventCostContributor
{
    // A private mutable list plus a read-only projection prevents callers changing invariants.
    private readonly List<Genre> _genres = [];

    /// <summary>Creates a performer and validates all common and role-specific state.</summary>
    public Performer(
        int personId,
        string name,
        string telephone,
        string email,
        decimal fee,
        IEnumerable<Genre> genres)
        : base(personId, name, telephone, email)
    {
        UpdatePerformanceDetails(fee, genres);
    }

    /// <summary>Identifies the entity when accessed through a Person reference.</summary>
    public override PersonRole Role => PersonRole.Performer;

    /// <summary>Gets the agreed appearance fee.</summary>
    public decimal Fee { get; private set; }

    /// <summary>Exposes genres without exposing the mutable backing collection.</summary>
    public IReadOnlyCollection<Genre> Genres => _genres.AsReadOnly();

    /// <summary>
    /// Updates performer-specific values and enforces the two-genre coursework rule.
    /// </summary>
    public void UpdatePerformanceDetails(decimal fee, IEnumerable<Genre> genres)
    {
        ArgumentNullException.ThrowIfNull(genres);

        // Materialising once prevents a lazy enumerable changing between validation and storage.
        var selectedGenres = genres.ToList();
        if (selectedGenres.Count != 2 || selectedGenres.Select(g => g.GenreId).Distinct().Count() != 2)
        {
            throw new DomainValidationException("A performer must have exactly two different genres.");
        }

        Fee = RequireNonNegative(fee, "Fee");
        _genres.Clear();
        _genres.AddRange(selectedGenres);
    }

    /// <summary>Returns the performer contribution used by the cost report.</summary>
    public decimal CalculateCost() => Fee;

    /// <summary>Formats role details through an override used by polymorphic lists.</summary>
    public override string GetOperationalSummary() =>
        $"Fee: {Fee:C}; Genres: {string.Join(", ", _genres.Select(genre => genre.Name))}";
}
