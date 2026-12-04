using FestivalManagement.Application.Enums;
using FestivalManagement.Application.Requests;
using FestivalManagement.Application.Services;
using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Models;
using FestivalManagement.Tests.Fakes;

namespace FestivalManagement.Tests.Services;

public sealed class PersonServiceTests
{
    [Fact]
    public async Task CreateAsync_WithValidPerformer_PersistsPerson()
    {
        var repository = new FakePersonRepository();
        var service = new PersonService(repository, new FakeLookupRepository());
        var request = new PerformerRequest(
            "Maya Collins",
            "07700 900101",
            "maya@example.com",
            2500m,
            [1, 2]);

        var result = await service.CreateAsync(request);

        Assert.True(result.IsSuccess);
        Assert.Single(repository.People);
        Assert.IsType<Performer>(repository.People[0]);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateEmail_ReturnsFailure()
    {
        var existing = new CrewMember(
            1,
            "Existing Person",
            "07700 900200",
            "duplicate@example.com",
            15m,
            EmploymentType.PartTime,
            12);
        var repository = new FakePersonRepository([existing]);
        var service = new PersonService(repository, new FakeLookupRepository());

        var result = await service.CreateAsync(new PerformerRequest(
            "New Performer",
            "07700 900100",
            "DUPLICATE@example.com",
            900m,
            [1, 2]));

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        Assert.Single(repository.People);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidGenreCount_ReturnsFailure()
    {
        var service = new PersonService(new FakePersonRepository(), new FakeLookupRepository());

        var result = await service.CreateAsync(new PerformerRequest(
            "Maya Collins",
            "07700 900101",
            "maya@example.com",
            2500m,
            [1]));

        Assert.False(result.IsSuccess);
        Assert.Contains("exactly two", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateAsync_WithValidVendor_PersistsThreeCategories()
    {
        var repository = new FakePersonRepository();
        var service = new PersonService(repository, new FakeLookupRepository());

        var result = await service.CreateAsync(new VendorRequest(
            "Sofia Bennett",
            "07700 900301",
            "sofia@example.com",
            "Festival Bites",
            [1, 2, 3]));

        var vendor = Assert.IsType<Vendor>(Assert.Single(repository.People));
        Assert.True(result.IsSuccess);
        Assert.Equal(3, vendor.Categories.Count);
    }

    [Fact]
    public async Task UpdateAsync_WhenRoleChanges_ReturnsFailure()
    {
        var existing = new CrewMember(
            1,
            "Aisha Patel",
            "07700 900201",
            "aisha@example.com",
            18m,
            EmploymentType.FullTime,
            35);
        var service = new PersonService(new FakePersonRepository([existing]), new FakeLookupRepository());

        var result = await service.UpdateAsync(1, new VendorRequest(
            "Aisha Patel",
            "07700 900201",
            "aisha@example.com",
            "New Business",
            [1, 2, 3]));

        Assert.False(result.IsSuccess);
        Assert.Contains("role cannot be changed", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DeleteAsync_WhenIdDoesNotExist_ReturnsFailure()
    {
        var service = new PersonService(new FakePersonRepository(), new FakeLookupRepository());

        var result = await service.DeleteAsync(999);

        Assert.False(result.IsSuccess);
        Assert.Contains("not found", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SearchAsync_IsCaseInsensitiveAndSortsByName()
    {
        var people = new Person[]
        {
            new CrewMember(1, "Zara", "07001", "zara@example.com", 15m, EmploymentType.PartTime, 10),
            new CrewMember(2, "Alice", "07002", "alice@example.com", 15m, EmploymentType.PartTime, 10)
        };
        var service = new PersonService(new FakePersonRepository(people), new FakeLookupRepository());

        var result = await service.SearchAsync("EXAMPLE", PersonSortOption.NameAscending);

        Assert.True(result.IsSuccess);
        Assert.Equal(["Alice", "Zara"], result.Value!.Select(person => person.Name));
    }
}
