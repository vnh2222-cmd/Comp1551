using FestivalManagement.Application.Contracts;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Exceptions;
using FestivalManagement.Application.Interfaces;
using FestivalManagement.Domain.Interfaces;
using FestivalManagement.Domain.Models;

namespace FestivalManagement.Application.Services;

/// <summary>
/// Builds read-only operational reports from persisted participant data.
/// </summary>
public sealed class ReportService : IReportService
{
    private readonly IPersonRepository _personRepository;

    public ReportService(IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }

    /// <summary>
    /// Builds the performer and crew cost groups from the active participant list.
    /// </summary>
    public async Task<OperationResult<CostReportDto>> BuildCostReportAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var people = (await _personRepository.GetAllAsync(cancellationToken))
                .OrderBy(person => person.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(person => person.PersonId)
                .ToArray();

            // Both roles calculate their own costs through the shared domain contract.
            var performers = people.OfType<Performer>().Select(person => new PerformerCostRow(
                person.PersonId, person.Name, ((IEventCostContributor)person).CalculateCost())).ToArray();
            var crew = people.OfType<CrewMember>().Select(person => new CrewCostRow(
                person.PersonId, person.Name, person.HourlyRate, person.WeeklyHours,
                ((IEventCostContributor)person).CalculateCost())).ToArray();
            return OperationResult<CostReportDto>.Success(new CostReportDto(performers, crew));
        }
        catch (RepositoryException exception)
        {
            return OperationResult<CostReportDto>.Failure(exception.Message);
        }
    }
}
