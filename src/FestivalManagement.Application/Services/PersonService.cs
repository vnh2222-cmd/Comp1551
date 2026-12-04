using FestivalManagement.Application.Contracts;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Enums;
using FestivalManagement.Application.Exceptions;
using FestivalManagement.Application.Interfaces;
using FestivalManagement.Application.Requests;
using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Exceptions;
using FestivalManagement.Domain.Models;

namespace FestivalManagement.Application.Services;

/// <summary>
/// Coordinates person-management use cases and enforces cross-entity business rules.
/// </summary>
public sealed class PersonService : IPersonService
{
    private readonly IPersonRepository _personRepository;
    private readonly ILookupRepository _lookupRepository;

    public PersonService(IPersonRepository personRepository, ILookupRepository lookupRepository)
    {
        _personRepository = personRepository;
        _lookupRepository = lookupRepository;
    }

    /// <summary>
    /// Loads all participants and maps domain objects to presentation-safe summaries.
    /// </summary>
    public async Task<OperationResult<IReadOnlyList<PersonSummaryDto>>> GetAllAsync(
        PersonSortOption sortOption,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var people = await _personRepository.GetAllAsync(cancellationToken);
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Success(MapAndSort(people, sortOption));
        }
        catch (RepositoryException exception)
        {
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Loads one role from the repository and applies UI-selected ordering in memory.
    /// </summary>
    public async Task<OperationResult<IReadOnlyList<PersonSummaryDto>>> GetByRoleAsync(
        PersonRole role,
        PersonSortOption sortOption,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(role))
        {
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Failure("The selected role is invalid.");
        }

        try
        {
            var people = await _personRepository.GetByRoleAsync(role, cancellationToken);
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Success(MapAndSort(people, sortOption));
        }
        catch (RepositoryException exception)
        {
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Validates the search term before delegating the partial match to persistence.
    /// </summary>
    public async Task<OperationResult<IReadOnlyList<PersonSummaryDto>>> SearchAsync(
        string searchText,
        PersonSortOption sortOption,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Failure(
                "Enter a name or email to search for.");
        }

        try
        {
            var people = await _personRepository.SearchAsync(searchText.Trim(), cancellationToken);
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Success(MapAndSort(people, sortOption));
        }
        catch (RepositoryException exception)
        {
            return OperationResult<IReadOnlyList<PersonSummaryDto>>.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Retrieves one person and flattens subtype values for the edit dialog.
    /// </summary>
    public async Task<OperationResult<PersonDetailsDto>> GetByIdAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        if (personId <= 0)
        {
            return OperationResult<PersonDetailsDto>.Failure("Select a valid person record.");
        }

        try
        {
            var person = await _personRepository.GetByIdAsync(personId, cancellationToken);
            return person is null
                ? OperationResult<PersonDetailsDto>.Failure($"Person ID {personId} was not found.")
                : OperationResult<PersonDetailsDto>.Success(MapDetails(person));
        }
        catch (RepositoryException exception)
        {
            return OperationResult<PersonDetailsDto>.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Loads authoritative lookup rows so the UI cannot invent invalid identifiers.
    /// </summary>
    public async Task<OperationResult<LookupDataDto>> GetLookupDataAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var genres = await _lookupRepository.GetGenresAsync(cancellationToken);
            var categories = await _lookupRepository.GetCategoriesAsync(cancellationToken);

            return OperationResult<LookupDataDto>.Success(
                new LookupDataDto(
                    genres.Select(item => new LookupItemDto(item.GenreId, item.Name)).ToList(),
                    categories.Select(item => new LookupItemDto(item.CategoryId, item.Name)).ToList()));
        }
        catch (RepositoryException exception)
        {
            return OperationResult<LookupDataDto>.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Runs the create use case: uniqueness check, entity construction and persistence.
    /// </summary>
    public async Task<OperationResult<int>> CreateAsync(
        PersonRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            // Checking before construction gives a clear message; the database unique key remains
            // the final defence against a race between two concurrent create operations.
            if (await _personRepository.EmailExistsAsync(request.Email, null, cancellationToken))
            {
                return OperationResult<int>.Failure("The email address already exists.");
            }

            var person = await BuildPersonAsync(0, request, cancellationToken);
            var personId = await _personRepository.AddAsync(person, cancellationToken);
            return OperationResult<int>.Success(personId);
        }
        catch (DomainValidationException exception)
        {
            return OperationResult<int>.Failure(exception.Message);
        }
        catch (RepositoryException exception)
        {
            return OperationResult<int>.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Rebuilds a validated entity for update while preserving the persisted subtype.
    /// </summary>
    public async Task<OperationResult> UpdateAsync(
        int personId,
        PersonRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            var existingPerson = await _personRepository.GetByIdAsync(personId, cancellationToken);
            if (existingPerson is null)
            {
                return OperationResult.Failure($"Person ID {personId} was not found.");
            }

            // Normal editing preserves the original role so subtype tables cannot become inconsistent.
            if (existingPerson.Role != request.Role)
            {
                return OperationResult.Failure("A person's role cannot be changed during editing.");
            }

            if (await _personRepository.EmailExistsAsync(request.Email, personId, cancellationToken))
            {
                return OperationResult.Failure("The email address already exists.");
            }

            var updatedPerson = await BuildPersonAsync(personId, request, cancellationToken);
            await _personRepository.UpdateAsync(updatedPerson, cancellationToken);
            return OperationResult.Success();
        }
        catch (DomainValidationException exception)
        {
            return OperationResult.Failure(exception.Message);
        }
        catch (RepositoryException exception)
        {
            return OperationResult.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Asks the repository to archive the record only if it is still active.
    /// </summary>
    public async Task<OperationResult> DeleteAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _personRepository.DeleteAsync(personId, cancellationToken)
                ? OperationResult.Success()
                : OperationResult.Failure($"Person ID {personId} was not found in the active list.");
        }
        catch (RepositoryException exception)
        {
            return OperationResult.Failure(exception.Message);
        }
    }

    /// <summary>Loads the recycle bin without exposing mutable entities to the presentation.</summary>
    public async Task<OperationResult<IReadOnlyList<DeletedPersonDto>>> GetDeletedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var people = await _personRepository.GetDeletedAsync(cancellationToken);
            return OperationResult<IReadOnlyList<DeletedPersonDto>>.Success(people);
        }
        catch (RepositoryException exception)
        {
            return OperationResult<IReadOnlyList<DeletedPersonDto>>.Failure(exception.Message);
        }
    }

    /// <summary>Restores a record by its original ID only while it is in the recycle bin.</summary>
    public async Task<OperationResult> RestoreAsync(int personId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _personRepository.RestoreAsync(personId, cancellationToken)
                ? OperationResult.Success()
                : OperationResult.Failure($"Person ID {personId} was not found in the recycle bin.");
        }
        catch (RepositoryException exception)
        {
            return OperationResult.Failure(exception.Message);
        }
    }

    /// <summary>
    /// Uses request polymorphism to construct the matching domain subtype.
    /// Constructors are the final application-level validation boundary.
    /// </summary>
    private async Task<Person> BuildPersonAsync(
        int personId,
        PersonRequest request,
        CancellationToken cancellationToken)
    {
        return request switch
        {
            PerformerRequest performer => new Performer(
                personId,
                performer.Name,
                performer.Telephone,
                performer.Email,
                performer.Fee,
                await ResolveGenresAsync(performer.GenreIds, cancellationToken)),

            CrewRequest crew => new CrewMember(
                personId,
                crew.Name,
                crew.Telephone,
                crew.Email,
                crew.HourlyRate,
                crew.EmploymentType,
                crew.WeeklyHours),

            VendorRequest vendor => new Vendor(
                personId,
                vendor.Name,
                vendor.Telephone,
                vendor.Email,
                vendor.BusinessName,
                await ResolveCategoriesAsync(vendor.CategoryIds, cancellationToken)),

            _ => throw new DomainValidationException("The selected person role is not supported.")
        };
    }

    /// <summary>
    /// Resolves selected genre IDs to immutable lookup objects and rejects unknown IDs.
    /// </summary>
    private async Task<IReadOnlyList<Genre>> ResolveGenresAsync(
        IReadOnlyCollection<int> selectedIds,
        CancellationToken cancellationToken)
    {
        // Distinct protects against a caller submitting the same identifier twice.
        var ids = selectedIds.Distinct().ToHashSet();
        var genres = (await _lookupRepository.GetGenresAsync(cancellationToken))
            .Where(genre => ids.Contains(genre.GenreId))
            .ToList();

        if (genres.Count != ids.Count)
        {
            throw new DomainValidationException("One or more selected genres are invalid.");
        }

        return genres;
    }

    /// <summary>
    /// Resolves selected category IDs to immutable lookup objects and rejects unknown IDs.
    /// </summary>
    private async Task<IReadOnlyList<ProductCategory>> ResolveCategoriesAsync(
        IReadOnlyCollection<int> selectedIds,
        CancellationToken cancellationToken)
    {
        var ids = selectedIds.Distinct().ToHashSet();
        var categories = (await _lookupRepository.GetCategoriesAsync(cancellationToken))
            .Where(category => ids.Contains(category.CategoryId))
            .ToList();

        if (categories.Count != ids.Count)
        {
            throw new DomainValidationException("One or more selected categories are invalid.");
        }

        return categories;
    }

    /// <summary>
    /// Maps through the Person base type, deliberately invoking each subtype override.
    /// </summary>
    private static IReadOnlyList<PersonSummaryDto> MapAndSort(
        IEnumerable<Person> people,
        PersonSortOption sortOption)
    {
        // Calling GetOperationalSummary through Person is the main runtime-polymorphism evidence.
        var summaries = people.Select(person => new PersonSummaryDto(
            person.PersonId,
            person.Name,
            person.Telephone,
            person.Email,
            person.Role.ToString(),
            person.GetOperationalSummary()));

        return sortOption switch
        {
            PersonSortOption.NameDescending => summaries
                .OrderByDescending(person => person.Name, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            PersonSortOption.RoleThenName => summaries
                .OrderBy(person => person.Role)
                .ThenBy(person => person.Name, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            _ => summaries
                .OrderBy(person => person.Name, StringComparer.OrdinalIgnoreCase)
                .ToList()
        };
    }

    /// <summary>
    /// Flattens one subtype to a role-neutral DTO understood by the edit form.
    /// </summary>
    private static PersonDetailsDto MapDetails(Person person) => person switch
    {
        Performer performer => new PersonDetailsDto(
            performer.PersonId,
            performer.Name,
            performer.Telephone,
            performer.Email,
            performer.Role,
            performer.Fee,
            performer.Genres.Select(genre => genre.GenreId).ToList(),
            null,
            null,
            null,
            null,
            []),

        CrewMember crew => new PersonDetailsDto(
            crew.PersonId,
            crew.Name,
            crew.Telephone,
            crew.Email,
            crew.Role,
            null,
            [],
            crew.HourlyRate,
            crew.EmploymentType,
            crew.WeeklyHours,
            null,
            []),

        Vendor vendor => new PersonDetailsDto(
            vendor.PersonId,
            vendor.Name,
            vendor.Telephone,
            vendor.Email,
            vendor.Role,
            null,
            [],
            null,
            null,
            null,
            vendor.BusinessName,
            vendor.Categories.Select(category => category.CategoryId).ToList()),

        _ => throw new DomainValidationException("The person subtype is not supported.")
    };
}
