using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Interfaces;
using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Models;

namespace FestivalManagement.Tests.Fakes;

/// <summary>
/// Stores people in memory so Application services can be unit-tested in isolation.
/// </summary>
internal sealed class FakePersonRepository : IPersonRepository
{
    private readonly List<Person> _people;
    private readonly Dictionary<int, DateTime> _deletedAt = [];
    private int _nextId;

    public FakePersonRepository(IEnumerable<Person>? people = null)
    {
        _people = people?.ToList() ?? [];
        _nextId = _people.Count == 0 ? 1 : _people.Max(person => person.PersonId) + 1;
    }

    public IReadOnlyList<Person> People => _people;

    public Task<Person?> GetByIdAsync(int personId, CancellationToken cancellationToken = default) =>
        Task.FromResult(ActivePeople.SingleOrDefault(person => person.PersonId == personId));

    public Task<IReadOnlyList<Person>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Person>>(ActivePeople.ToList());

    public Task<IReadOnlyList<Person>> GetByRoleAsync(
        PersonRole role,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Person>>(ActivePeople.Where(person => person.Role == role).ToList());

    public Task<IReadOnlyList<Person>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Person>>(
            ActivePeople.Where(person =>
                    person.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    person.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                .ToList());

    public Task<bool> EmailExistsAsync(
        string email,
        int? excludedPersonId = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_people.Any(person =>
            person.PersonId != excludedPersonId &&
            string.Equals(person.Email, email, StringComparison.OrdinalIgnoreCase)));

    public Task<int> AddAsync(Person person, CancellationToken cancellationToken = default)
    {
        var id = _nextId++;
        _people.Add(CopyWithId(person, id));
        return Task.FromResult(id);
    }

    public Task UpdateAsync(Person person, CancellationToken cancellationToken = default)
    {
        var index = _people.FindIndex(existing => existing.PersonId == person.PersonId);
        if (index < 0 || _deletedAt.ContainsKey(person.PersonId))
        {
            throw new InvalidOperationException("Person not found.");
        }

        _people[index] = person;
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(int personId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_people.Any(person => person.PersonId == personId) && _deletedAt.TryAdd(personId, DateTime.UtcNow));

    public Task<bool> RestoreAsync(int personId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_deletedAt.Remove(personId));

    public Task<IReadOnlyList<DeletedPersonDto>> GetDeletedAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<DeletedPersonDto>>(_people
            .Where(person => _deletedAt.ContainsKey(person.PersonId))
            .OrderByDescending(person => _deletedAt[person.PersonId])
            .ThenBy(person => person.PersonId)
            .Select(person => new DeletedPersonDto(person.PersonId, person.Name, person.Email,
                person.Role, _deletedAt[person.PersonId]))
            .ToList());

    private IEnumerable<Person> ActivePeople => _people.Where(person => !_deletedAt.ContainsKey(person.PersonId));

    private static Person CopyWithId(Person person, int id) => person switch
    {
        Performer performer => new Performer(
            id,
            performer.Name,
            performer.Telephone,
            performer.Email,
            performer.Fee,
            performer.Genres),
        CrewMember crew => new CrewMember(
            id,
            crew.Name,
            crew.Telephone,
            crew.Email,
            crew.HourlyRate,
            crew.EmploymentType,
            crew.WeeklyHours),
        Vendor vendor => new Vendor(
            id,
            vendor.Name,
            vendor.Telephone,
            vendor.Email,
            vendor.BusinessName,
            vendor.Categories),
        _ => throw new InvalidOperationException("Unsupported person subtype.")
    };
}
