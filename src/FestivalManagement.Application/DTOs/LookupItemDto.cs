namespace FestivalManagement.Application.DTOs;

/// <summary>
/// Provides a display-friendly identifier and name for a lookup value.
/// </summary>
public sealed record LookupItemDto(int Id, string Name)
{
    public override string ToString() => Name;
}
