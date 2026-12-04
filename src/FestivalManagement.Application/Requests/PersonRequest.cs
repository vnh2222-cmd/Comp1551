using FestivalManagement.Domain.Enums;

namespace FestivalManagement.Application.Requests;

/// <summary>
/// Provides the common input fields used when creating or updating a person.
/// </summary>
public abstract record PersonRequest(string Name, string Telephone, string Email)
{
    /// <summary>
    /// Identifies which concrete domain subtype must be constructed by PersonService.
    /// </summary>
    public abstract PersonRole Role { get; }
}

/// <summary>
/// Carries performer input across the Presentation/Application boundary.
/// Identifiers are resolved against database lookup rows before entity creation.
/// </summary>
public sealed record PerformerRequest(
    string Name,
    string Telephone,
    string Email,
    decimal Fee,
    IReadOnlyCollection<int> GenreIds)
    : PersonRequest(Name, Telephone, Email)
{
    public override PersonRole Role => PersonRole.Performer;
}

/// <summary>
/// Carries crew employment values; the CrewMember entity owns the hour-range rules.
/// </summary>
public sealed record CrewRequest(
    string Name,
    string Telephone,
    string Email,
    decimal HourlyRate,
    EmploymentType EmploymentType,
    int WeeklyHours)
    : PersonRequest(Name, Telephone, Email)
{
    public override PersonRole Role => PersonRole.Crew;
}

/// <summary>
/// Carries vendor input and the selected product-category identifiers.
/// </summary>
public sealed record VendorRequest(
    string Name,
    string Telephone,
    string Email,
    string BusinessName,
    IReadOnlyCollection<int> CategoryIds)
    : PersonRequest(Name, Telephone, Email)
{
    public override PersonRole Role => PersonRole.Vendor;
}
