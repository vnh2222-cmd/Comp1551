namespace FestivalManagement.Application.DTOs;

/// <summary>
/// Represents one row displayed in the main people grid.
/// </summary>
public sealed record PersonSummaryDto(
    int PersonId,
    string Name,
    string Telephone,
    string Email,
    string Role,
    string RoleDetails);
