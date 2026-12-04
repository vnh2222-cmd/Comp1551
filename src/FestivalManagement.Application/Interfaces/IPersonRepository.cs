using FestivalManagement.Application.DTOs;
using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Models;

namespace FestivalManagement.Application.Interfaces;

/// <summary>
/// Defines persistent person operations without exposing a database technology.
/// </summary>
public interface IPersonRepository
{
    /// <summary>
    /// Retrieves one complete domain object, including its subtype and lookup links.
    /// </summary>
    Task<Person?> GetByIdAsync(int personId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves every persisted participant as a polymorphic Person collection.
    /// </summary>
    Task<IReadOnlyList<Person>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves only people whose discriminator matches the requested role.
    /// </summary>
    Task<IReadOnlyList<Person>> GetByRoleAsync(
        PersonRole role,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches the common name and email columns using a partial match.
    /// </summary>
    Task<IReadOnlyList<Person>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks the cross-role email constraint and can exclude the record being edited.
    /// </summary>
    Task<bool> EmailExistsAsync(
        string email,
        int? excludedPersonId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new parent row, subtype row and any required link rows atomically.
    /// </summary>
    Task<int> AddAsync(Person person, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the mutable state of an existing person without changing its role.
    /// </summary>
    Task UpdateAsync(Person person, CancellationToken cancellationToken = default);

    /// <summary>
    /// Archives an active record and preserves its subtype and links. Returns false when nothing changes.
    /// </summary>
    Task<bool> DeleteAsync(int personId, CancellationToken cancellationToken = default);

    /// <summary>Lists only the records currently in the recycle bin.</summary>
    Task<IReadOnlyList<DeletedPersonDto>> GetDeletedAsync(CancellationToken cancellationToken = default);

    /// <summary>Restores an archived record. Returns false when nothing changes.</summary>
    Task<bool> RestoreAsync(int personId, CancellationToken cancellationToken = default);
}
