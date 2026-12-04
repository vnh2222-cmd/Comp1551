using FestivalManagement.Application.Contracts;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Enums;
using FestivalManagement.Application.Requests;
using FestivalManagement.Domain.Enums;

namespace FestivalManagement.Application.Interfaces;

/// <summary>
/// Defines the person-management use cases exposed to presentation code.
/// </summary>
public interface IPersonService
{
    /// <summary>Returns all participants in the requested presentation order.</summary>
    Task<OperationResult<IReadOnlyList<PersonSummaryDto>>> GetAllAsync(
        PersonSortOption sortOption,
        CancellationToken cancellationToken = default);

    /// <summary>Returns a role-specific list without exposing domain objects to the UI.</summary>
    Task<OperationResult<IReadOnlyList<PersonSummaryDto>>> GetByRoleAsync(
        PersonRole role,
        PersonSortOption sortOption,
        CancellationToken cancellationToken = default);

    /// <summary>Searches names and emails, then applies the selected sort order.</summary>
    Task<OperationResult<IReadOnlyList<PersonSummaryDto>>> SearchAsync(
        string searchText,
        PersonSortOption sortOption,
        CancellationToken cancellationToken = default);

    /// <summary>Returns all values required to populate the editing form.</summary>
    Task<OperationResult<PersonDetailsDto>> GetByIdAsync(
        int personId,
        CancellationToken cancellationToken = default);

    /// <summary>Returns valid genre and category choices from persistent lookup tables.</summary>
    Task<OperationResult<LookupDataDto>> GetLookupDataAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Validates and creates the subtype represented by the request.</summary>
    Task<OperationResult<int>> CreateAsync(
        PersonRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Validates and updates a record while preserving its original role.</summary>
    Task<OperationResult> UpdateAsync(
        int personId,
        PersonRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Moves an active record to the recycle bin after the user confirms.</summary>
    Task<OperationResult> DeleteAsync(
        int personId,
        CancellationToken cancellationToken = default);

    /// <summary>Returns records that can be restored.</summary>
    Task<OperationResult<IReadOnlyList<DeletedPersonDto>>> GetDeletedAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns an archived record to the active list.</summary>
    Task<OperationResult> RestoreAsync(int personId, CancellationToken cancellationToken = default);
}
