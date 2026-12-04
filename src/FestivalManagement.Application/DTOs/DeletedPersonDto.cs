using FestivalManagement.Domain.Enums;

namespace FestivalManagement.Application.DTOs;

/// <summary>Read-only information for selecting a record to restore.</summary>
public sealed record DeletedPersonDto(int PersonId, string Name, string Email, PersonRole Role, DateTime DeletedAtUtc);
