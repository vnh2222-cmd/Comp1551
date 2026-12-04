using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Exceptions;
using FestivalManagement.Domain.Interfaces;
using FestivalManagement.Domain.Models;

namespace FestivalManagement.Tests.Domain;

public sealed class PersonDomainTests
{
    private static readonly Genre Electronic = new(1, "Electronic");
    private static readonly Genre House = new(2, "House");
    private static readonly ProductCategory Food = new(1, "Food");
    private static readonly ProductCategory Drinks = new(2, "Drinks");
    private static readonly ProductCategory Desserts = new(3, "Desserts");

    [Fact]
    public void Performer_WithTwoDifferentGenres_IsCreated()
    {
        var performer = new Performer(
            1,
            "Maya Collins",
            "07700 900101",
            "MAYA.COLLINS@example.com",
            2500m,
            [Electronic, House]);

        Assert.Equal(2, performer.Genres.Count);
        Assert.Equal("maya.collins@example.com", performer.Email);
        Assert.Equal(2500m, ((IEventCostContributor)performer).CalculateCost());
    }

    [Fact]
    public void Performer_WithOnlyOneGenre_IsRejected()
    {
        var exception = Assert.Throws<DomainValidationException>(() => new Performer(
            0,
            "Maya Collins",
            "07700 900101",
            "maya@example.com",
            1000m,
            [Electronic]));

        Assert.Contains("exactly two", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(EmploymentType.FullTime, 24)]
    [InlineData(EmploymentType.FullTime, 41)]
    [InlineData(EmploymentType.PartTime, 0)]
    [InlineData(EmploymentType.PartTime, 25)]
    public void CrewMember_WithHoursOutsideRoleRange_IsRejected(
        EmploymentType employmentType,
        int weeklyHours)
    {
        Assert.Throws<DomainValidationException>(() => new CrewMember(
            0,
            "Aisha Patel",
            "07700 900201",
            "aisha@example.com",
            18m,
            employmentType,
            weeklyHours));
    }

    [Theory]
    [InlineData(EmploymentType.FullTime, 25)]
    [InlineData(EmploymentType.FullTime, 40)]
    [InlineData(EmploymentType.PartTime, 1)]
    [InlineData(EmploymentType.PartTime, 24)]
    public void CrewMember_WithBoundaryHours_IsAccepted(
        EmploymentType employmentType,
        int weeklyHours)
    {
        var crew = new CrewMember(
            1,
            "Aisha Patel",
            "07700 900201",
            "aisha@example.com",
            18m,
            employmentType,
            weeklyHours);

        Assert.Equal(weeklyHours, crew.WeeklyHours);
        Assert.Equal(18m * weeklyHours, crew.CalculateCost());
    }

    [Fact]
    public void Vendor_WithThreeDifferentCategories_IsCreated()
    {
        var vendor = new Vendor(
            1,
            "Sofia Bennett",
            "07700 900301",
            "sofia@example.com",
            "Festival Bites",
            [Food, Drinks, Desserts]);

        Assert.Equal(3, vendor.Categories.Count);
        Assert.Contains("Festival Bites", vendor.GetOperationalSummary());
    }

    [Fact]
    public void MixedPersonList_UsesRuntimePolymorphism()
    {
        IReadOnlyList<Person> people =
        [
            new Performer(1, "Maya", "07001", "maya@example.com", 500m, [Electronic, House]),
            new CrewMember(2, "Aisha", "07002", "aisha@example.com", 20m, EmploymentType.PartTime, 10),
            new Vendor(3, "Sofia", "07003", "sofia@example.com", "Festival Bites", [Food, Drinks, Desserts])
        ];

        var summaries = people.Select(person => person.GetOperationalSummary()).ToList();

        Assert.Contains(summaries, summary => summary.Contains("Genres"));
        Assert.Contains(summaries, summary => summary.Contains("hours/week"));
        Assert.Contains(summaries, summary => summary.Contains("Business"));
    }
}
