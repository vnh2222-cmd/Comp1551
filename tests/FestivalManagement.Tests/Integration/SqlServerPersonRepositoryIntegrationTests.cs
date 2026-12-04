using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Models;
using FestivalManagement.Infrastructure.Configuration;
using FestivalManagement.Infrastructure.Data;
using FestivalManagement.Infrastructure.Repositories;
using Microsoft.Data.SqlClient;

namespace FestivalManagement.Tests.Integration;

/// <summary>
/// Exercises the real SQL Server repository when a disposable test database is supplied.
/// The normal unit-test run remains portable because the test exits when the
/// FESTIVAL_TEST_DB_CONNECTION environment variable has not been configured.
/// </summary>
public sealed class SqlServerPersonRepositoryIntegrationTests
{
    [Fact]
    [Trait("Category", "Integration")]
    /// <summary>
    /// Verifies a transaction spanning Persons, Performers and PerformerGenres, including an
    /// update that replaces both genre links before the aggregate is archived and restored.
    /// </summary>
    public async Task Repository_CanCreateReadUpdateAndDeletePerformer()
    {
        var connectionString = Environment.GetEnvironmentVariable("FESTIVAL_TEST_DB_CONNECTION");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // A lecturer can still run the portable test suite without installing SQL Server.
            return;
        }

        var connectionFactory = new SqlServerConnectionFactory(new DatabaseOptions(connectionString));
        var repository = new SqlServerPersonRepository(connectionFactory);
        var uniqueEmail = $"integration.{Guid.NewGuid():N}@example.com";

        var performer = new Performer(
            0,
            "Integration Test Artist",
            "07000000000",
            uniqueEmail,
            900m,
            [new Genre(1, "Electronic"), new Genre(3, "Rock")]);

        var insertedId = await repository.AddAsync(performer);

        try
        {
            var inserted = Assert.IsType<Performer>(await repository.GetByIdAsync(insertedId));
            Assert.Equal(900m, inserted.Fee);
            Assert.Equal(2, inserted.Genres.Count);
            Assert.True(await repository.EmailExistsAsync(uniqueEmail));

            inserted.UpdateContactDetails(
                "Updated Integration Artist",
                "07111111111",
                uniqueEmail);
            inserted.UpdatePerformanceDetails(
                1250m,
                [new Genre(2, "House"), new Genre(4, "Indie")]);

            await repository.UpdateAsync(inserted);

            var updated = Assert.IsType<Performer>(await repository.GetByIdAsync(insertedId));
            Assert.Equal("Updated Integration Artist", updated.Name);
            Assert.Equal(1250m, updated.Fee);
            Assert.Equal([2, 4], updated.Genres.Select(genre => genre.GenreId).Order());
            var restored = Assert.IsType<Performer>(await VerifyRecycleBinAsync(repository, updated));
            Assert.Equal(1250m, restored.Fee);
            Assert.Equal([2, 4], restored.Genres.Select(genre => genre.GenreId).Order());
        }
        finally
        {
            // Always remove the temporary record, even if an assertion fails.
            await RemoveFixtureAsync(insertedId);
        }

        Assert.Null(await repository.GetByIdAsync(insertedId));
    }

    [Fact]
    [Trait("Category", "Integration")]
    /// <summary>
    /// Verifies create, mapping, subtype update, archive and restore for CrewMembers while
    /// changing the employment type and its coupled weekly-hours value.
    /// </summary>
    public async Task Repository_CanCreateReadUpdateAndDeleteCrewMember()
    {
        var repository = CreateRepositoryOrNull();
        if (repository is null)
        {
            return;
        }

        var uniqueEmail = $"integration.crew.{Guid.NewGuid():N}@example.com";
        var crewMember = new CrewMember(
            0,
            "Integration Test Crew",
            "07000000001",
            uniqueEmail,
            19.75m,
            EmploymentType.FullTime,
            35);

        var insertedId = await repository.AddAsync(crewMember);

        try
        {
            var inserted = Assert.IsType<CrewMember>(await repository.GetByIdAsync(insertedId));
            Assert.Equal(EmploymentType.FullTime, inserted.EmploymentType);
            Assert.Equal(35, inserted.WeeklyHours);

            inserted.UpdateContactDetails("Updated Integration Crew", "07111111112", uniqueEmail);
            inserted.UpdateEmploymentDetails(21.50m, EmploymentType.PartTime, 20);
            await repository.UpdateAsync(inserted);

            var updated = Assert.IsType<CrewMember>(await repository.GetByIdAsync(insertedId));
            Assert.Equal("Updated Integration Crew", updated.Name);
            Assert.Equal(21.50m, updated.HourlyRate);
            Assert.Equal(EmploymentType.PartTime, updated.EmploymentType);
            Assert.Equal(20, updated.WeeklyHours);
            var restored = Assert.IsType<CrewMember>(await VerifyRecycleBinAsync(repository, updated));
            Assert.Equal(EmploymentType.PartTime, restored.EmploymentType);
            Assert.Equal(20, restored.WeeklyHours);
        }
        finally
        {
            await RemoveFixtureAsync(insertedId);
        }

        Assert.Null(await repository.GetByIdAsync(insertedId));
    }

    [Fact]
    [Trait("Category", "Integration")]
    /// <summary>
    /// Verifies create, mapping and replacement of all three VendorCategories links before
    /// archiving and restoring the vendor without losing its links.
    /// </summary>
    public async Task Repository_CanCreateReadUpdateAndDeleteVendor()
    {
        var repository = CreateRepositoryOrNull();
        if (repository is null)
        {
            return;
        }

        var uniqueEmail = $"integration.vendor.{Guid.NewGuid():N}@example.com";
        var vendor = new Vendor(
            0,
            "Integration Test Vendor",
            "07000000002",
            uniqueEmail,
            "Integration Foods",
            [
                new ProductCategory(1, "Hot Food"),
                new ProductCategory(2, "Cold Drinks"),
                new ProductCategory(3, "Desserts")
            ]);

        var insertedId = await repository.AddAsync(vendor);

        try
        {
            var inserted = Assert.IsType<Vendor>(await repository.GetByIdAsync(insertedId));
            Assert.Equal("Integration Foods", inserted.BusinessName);
            Assert.Equal(3, inserted.Categories.Count);

            inserted.UpdateContactDetails("Updated Integration Vendor", "07111111113", uniqueEmail);
            inserted.UpdateVendorDetails(
                "Updated Integration Goods",
                [
                    new ProductCategory(4, "Clothing"),
                    new ProductCategory(5, "Accessories"),
                    new ProductCategory(6, "Souvenirs")
                ]);
            await repository.UpdateAsync(inserted);

            var updated = Assert.IsType<Vendor>(await repository.GetByIdAsync(insertedId));
            Assert.Equal("Updated Integration Vendor", updated.Name);
            Assert.Equal("Updated Integration Goods", updated.BusinessName);
            Assert.Equal([4, 5, 6], updated.Categories.Select(category => category.CategoryId).Order());
            var restored = Assert.IsType<Vendor>(await VerifyRecycleBinAsync(repository, updated));
            Assert.Equal("Updated Integration Goods", restored.BusinessName);
            Assert.Equal([4, 5, 6], restored.Categories.Select(category => category.CategoryId).Order());
        }
        finally
        {
            await RemoveFixtureAsync(insertedId);
        }

        Assert.Null(await repository.GetByIdAsync(insertedId));
    }

    private static async Task<Person?> VerifyRecycleBinAsync(SqlServerPersonRepository repository, Person person)
    {
        var id = person.PersonId;
        Assert.False(await repository.RestoreAsync(id));
        Assert.True(await repository.DeleteAsync(id));
        Assert.False(await repository.DeleteAsync(id));
        Assert.Null(await repository.GetByIdAsync(id));
        Assert.DoesNotContain(await repository.GetAllAsync(), item => item.PersonId == id);
        Assert.DoesNotContain(await repository.GetByRoleAsync(person.Role), item => item.PersonId == id);
        Assert.Empty(await repository.SearchAsync(person.Email));
        Assert.True(await repository.EmailExistsAsync(person.Email));

        var archived = Assert.Single(await repository.GetDeletedAsync(), item => item.PersonId == id);
        Assert.Equal(person.Role, archived.Role);
        Assert.Equal(person.Email, archived.Email);
        Assert.Equal(DateTimeKind.Utc, archived.DeletedAtUtc.Kind);

        Assert.True(await repository.RestoreAsync(id));
        Assert.False(await repository.RestoreAsync(id));
        Assert.DoesNotContain(await repository.GetDeletedAsync(), item => item.PersonId == id);
        Assert.Equal(id, Assert.Single(await repository.SearchAsync(person.Email)).PersonId);
        return await repository.GetByIdAsync(id);
    }

    // The disposable test fixture is removed physically so reruns leave no recycle-bin rows.
    private static async Task RemoveFixtureAsync(int id)
    {
        var connectionString = Environment.GetEnvironmentVariable("FESTIVAL_TEST_DB_CONNECTION");
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("DELETE FROM dbo.Persons WHERE PersonID = @PersonID;", connection);
        command.Parameters.AddWithValue("@PersonID", id);
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Builds the real repository only when the caller has explicitly supplied a disposable
    /// integration database. Returning null keeps ordinary classroom builds portable.
    /// </summary>
    private static SqlServerPersonRepository? CreateRepositoryOrNull()
    {
        var connectionString = Environment.GetEnvironmentVariable("FESTIVAL_TEST_DB_CONNECTION");
        return string.IsNullOrWhiteSpace(connectionString)
            ? null
            : new SqlServerPersonRepository(
                new SqlServerConnectionFactory(new DatabaseOptions(connectionString)));
    }
}
