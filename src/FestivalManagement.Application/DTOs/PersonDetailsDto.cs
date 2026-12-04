using FestivalManagement.Domain.Enums;

namespace FestivalManagement.Application.DTOs;

/// <summary>
/// Contains all values required to edit any supported person role.
/// </summary>
public sealed record PersonDetailsDto(
    int PersonId,
    string Name,
    string Telephone,
    string Email,
    PersonRole Role,
    decimal? Fee,
    IReadOnlyList<int> GenreIds,
    decimal? HourlyRate,
    EmploymentType? EmploymentType,
    int? WeeklyHours,
    string? BusinessName,
    IReadOnlyList<int> CategoryIds);
