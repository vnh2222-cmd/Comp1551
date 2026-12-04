namespace FestivalManagement.Application.DTOs;

/// <summary>
/// Contains the recorded performer and crew costs for active participants.
/// </summary>
public sealed record CostReportDto(
    IReadOnlyList<PerformerCostRow> Performers,
    IReadOnlyList<CrewCostRow> Crew)
{
    public decimal PerformerCost => Performers.Sum(person => person.Fee);
    public decimal CrewCost => Crew.Sum(person => person.WeeklyCost);

    // The estimate combines one-time performer fees and one week of crew costs.
    public decimal TotalCost => PerformerCost + CrewCost;
}

public sealed record PerformerCostRow(int PersonId, string Name, decimal Fee);

public sealed record CrewCostRow(int PersonId, string Name, decimal HourlyRate, int WeeklyHours, decimal WeeklyCost);
