using FestivalManagement.Application.DTOs;

namespace FestivalManagement.Application.Interfaces;

/// <summary>
/// Writes a snapshot of the people currently shown by the presentation layer to Excel.
/// </summary>
public interface IPersonExcelExporter
{
    Task ExportAsync(
        IReadOnlyList<PersonSummaryDto> people,
        string filePath,
        CancellationToken cancellationToken = default);
}
