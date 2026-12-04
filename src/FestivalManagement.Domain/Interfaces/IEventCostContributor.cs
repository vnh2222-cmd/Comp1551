namespace FestivalManagement.Domain.Interfaces;

/// <summary>
/// Represents a festival participant whose operational cost can be calculated.
/// </summary>
public interface IEventCostContributor
{
    /// <summary>
    /// Calculates the participant's estimated cost to the festival.
    /// </summary>
    decimal CalculateCost();
}
