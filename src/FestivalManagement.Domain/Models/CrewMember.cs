using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Exceptions;
using FestivalManagement.Domain.Interfaces;

namespace FestivalManagement.Domain.Models;

/// <summary>
/// Represents a stage, sound, lighting, security, or volunteer crew member.
/// </summary>
public sealed class CrewMember : Person, IEventCostContributor
{
    /// <summary>Creates a crew member and validates employment values as one unit.</summary>
    public CrewMember(
        int personId,
        string name,
        string telephone,
        string email,
        decimal hourlyRate,
        EmploymentType employmentType,
        int weeklyHours)
        : base(personId, name, telephone, email)
    {
        UpdateEmploymentDetails(hourlyRate, employmentType, weeklyHours);
    }

    /// <summary>Identifies the entity when accessed through a Person reference.</summary>
    public override PersonRole Role => PersonRole.Crew;

    /// <summary>Gets the non-negative hourly pay rate.</summary>
    public decimal HourlyRate { get; private set; }

    /// <summary>Gets the employment category that determines the valid hour range.</summary>
    public EmploymentType EmploymentType { get; private set; }

    /// <summary>Gets the contracted number of weekly hours.</summary>
    public int WeeklyHours { get; private set; }

    /// <summary>
    /// Updates employment information while enforcing role-specific hour ranges.
    /// </summary>
    public void UpdateEmploymentDetails(
        decimal hourlyRate,
        EmploymentType employmentType,
        int weeklyHours)
    {
        if (!Enum.IsDefined(employmentType))
        {
            throw new DomainValidationException("Employment type is invalid.");
        }

        // The type and hours must be checked together so contradictory state is impossible.
        var validHours = employmentType switch
        {
            EmploymentType.FullTime => weeklyHours is >= 25 and <= 40,
            EmploymentType.PartTime => weeklyHours is >= 1 and <= 24,
            _ => false
        };

        if (!validHours)
        {
            throw new DomainValidationException(
                employmentType == EmploymentType.FullTime
                    ? "Full-time weekly hours must be between 25 and 40."
                    : "Part-time weekly hours must be between 1 and 24.");
        }

        HourlyRate = RequireNonNegative(hourlyRate, "Hourly rate");
        EmploymentType = employmentType;
        WeeklyHours = weeklyHours;
    }

    /// <summary>Returns estimated weekly labour cost for the operational report.</summary>
    public decimal CalculateCost() => HourlyRate * WeeklyHours;

    /// <summary>Formats role details through an override used by polymorphic lists.</summary>
    public override string GetOperationalSummary() =>
        $"{EmploymentType}; {WeeklyHours} hours/week; Rate: {HourlyRate:C}";
}
