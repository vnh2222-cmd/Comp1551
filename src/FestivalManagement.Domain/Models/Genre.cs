using FestivalManagement.Domain.Exceptions;

namespace FestivalManagement.Domain.Models;

/// <summary>
/// Represents a musical genre that can be assigned to a performer.
/// </summary>
public sealed class Genre
{
    /// <summary>Creates an immutable genre loaded from a trusted lookup row.</summary>
    public Genre(int genreId, string name)
    {
        if (genreId <= 0)
        {
            throw new DomainValidationException("Genre ID must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("Genre name is required.");
        }

        GenreId = genreId;
        Name = name.Trim();
    }

    /// <summary>Gets the persistent lookup identifier.</summary>
    public int GenreId { get; }

    /// <summary>Gets the validated display label.</summary>
    public string Name { get; }

    /// <summary>Allows controls and diagnostics to display the genre naturally.</summary>
    public override string ToString() => Name;
}
