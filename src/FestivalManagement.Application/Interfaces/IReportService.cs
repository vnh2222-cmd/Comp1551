using FestivalManagement.Application.Contracts;
using FestivalManagement.Application.DTOs;

namespace FestivalManagement.Application.Interfaces;

/// <summary>
/// Defines operational reporting use cases.
/// </summary>
public interface IReportService
{
    Task<OperationResult<CostReportDto>> BuildCostReportAsync(
        CancellationToken cancellationToken = default);
}
