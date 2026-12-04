namespace FestivalManagement.Application.DTOs;

/// <summary>
/// Contains lookup values needed by the person editor.
/// </summary>
public sealed record LookupDataDto(
    IReadOnlyList<LookupItemDto> Genres,
    IReadOnlyList<LookupItemDto> Categories);
