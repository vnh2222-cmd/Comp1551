using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Services;
using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Models;
using FestivalManagement.Tests.Fakes;

namespace FestivalManagement.Tests.Services;

public sealed class ReportServiceTests
{
    [Fact]
    public async Task BuildCostReportAsync_UsesPolymorphicCostCalculations()
    {
        var genres = new[] { new Genre(1, "Electronic"), new Genre(2, "House") };
        var categories = new[] { new ProductCategory(1, "Food"), new ProductCategory(2, "Clothing"), new ProductCategory(3, "Art") };
        var people = new Person[]
        {
            new Performer(1, "Maya", "07001", "maya@example.com", 1000m, genres),
            new CrewMember(2, "Aisha", "07002", "aisha@example.com", 20m, EmploymentType.PartTime, 10),
            new Vendor(3, "Chen", "07003", "chen@example.com", "Festival Goods", categories),
            new Performer(4, "Alex", "07004", "alex@example.com", 25m, genres),
            new CrewMember(5, "Ravi", "07005", "ravi@example.com", 18.50m, EmploymentType.PartTime, 15)
        };
        var service = new ReportService(new FakePersonRepository(people));

        var result = await service.BuildCostReportAsync();

        Assert.True(result.IsSuccess);
        var report = Assert.IsType<CostReportDto>(result.Value);
        Assert.Equal([4, 1], report.Performers.Select(person => person.PersonId));
        Assert.Equal([25m, 1000m], report.Performers.Select(person => person.Fee));
        Assert.Equal(1025m, report.PerformerCost);

        Assert.Equal([2, 5], report.Crew.Select(person => person.PersonId));
        Assert.Equal([200m, 277.50m], report.Crew.Select(person => person.WeeklyCost));
        var lastCrewMember = report.Crew[1];
        Assert.Equal(18.50m, lastCrewMember.HourlyRate);
        Assert.Equal(15, lastCrewMember.WeeklyHours);
        Assert.Equal(477.50m, report.CrewCost);

        Assert.Equal(1502.50m, report.TotalCost);
    }

    [Fact]
    public async Task BuildCostReportAsync_ExcludesArchivedContributorsAndActiveVendors()
    {
        var categories = new[] { new ProductCategory(1, "Food"), new ProductCategory(2, "Clothing"), new ProductCategory(3, "Art") };
        var repository = new FakePersonRepository(new Person[]
        {
            new Performer(1, "Maya", "07001", "maya@example.com", 1000m, [new Genre(1, "Electronic"), new Genre(2, "House")]),
            new CrewMember(2, "Aisha", "07002", "aisha@example.com", 20m, EmploymentType.PartTime, 10),
            new Vendor(3, "Chen", "07003", "chen@example.com", "Festival Goods", categories)
        });
        await repository.DeleteAsync(1);
        await repository.DeleteAsync(2);

        var result = await new ReportService(repository).BuildCostReportAsync();

        Assert.True(result.IsSuccess);
        var report = result.Value!;
        Assert.Empty(report.Performers);
        Assert.Empty(report.Crew);
        Assert.Equal(0m, report.TotalCost);
    }
}
