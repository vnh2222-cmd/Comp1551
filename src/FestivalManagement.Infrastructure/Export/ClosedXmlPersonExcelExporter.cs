using ClosedXML.Excel;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Interfaces;

namespace FestivalManagement.Infrastructure.Export;

/// <summary>
/// Creates a real .xlsx workbook without requiring Microsoft Excel to be installed.
/// </summary>
public sealed class ClosedXmlPersonExcelExporter : IPersonExcelExporter
{
    private static readonly string[] Headers =
        ["ID", "Name", "Telephone", "Email", "Role", "Role details"];

    public Task ExportAsync(
        IReadOnlyList<PersonSummaryDto> people,
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(people);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (!string.Equals(Path.GetExtension(filePath), ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The export file must have an .xlsx extension.", nameof(filePath));
        }

        // Copy the displayed rows before background work so the exported order is stable.
        var snapshot = people.ToArray();
        return Task.Run(() => WriteWorkbook(snapshot, filePath, cancellationToken), cancellationToken);
    }

    private static void WriteWorkbook(
        IReadOnlyList<PersonSummaryDto> people,
        string filePath,
        CancellationToken cancellationToken)
    {
        var fullPath = Path.GetFullPath(filePath);
        var directory = Path.GetDirectoryName(fullPath)!;
        var temporaryPath = Path.Combine(
            directory,
            $".{Path.GetFileNameWithoutExtension(fullPath)}.{Guid.NewGuid():N}.tmp.xlsx");

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("People");
            worksheet.Style.Font.FontName = "Segoe UI";
            worksheet.Style.Font.FontSize = 10;

            for (var column = 1; column <= Headers.Length; column++)
            {
                worksheet.Cell(1, column).Value = Headers[column - 1];
            }

            var header = worksheet.Range(1, 1, 1, Headers.Length);
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#A3BDF9");
            header.Style.Font.Bold = true;
            header.Style.Font.FontColor = XLColor.FromHtml("#233040");
            worksheet.Row(1).Height = 26;

            for (var index = 0; index < people.Count; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var person = people[index];
                var row = index + 2;
                worksheet.Cell(row, 1).Value = person.PersonId;
                worksheet.Cell(row, 2).Value = person.Name;
                // Telephone is text so Excel preserves leading zeroes.
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "@";
                worksheet.Cell(row, 3).Value = person.Telephone;
                worksheet.Cell(row, 4).Value = person.Email;
                worksheet.Cell(row, 5).Value = person.Role;
                worksheet.Cell(row, 6).Value = person.RoleDetails;

                if (index % 2 == 1)
                {
                    worksheet.Range(row, 1, row, Headers.Length)
                        .Style.Fill.BackgroundColor = XLColor.FromHtml("#F7F9FC");
                }
            }

            worksheet.Column(1).Width = 8;
            worksheet.Column(2).Width = 25;
            worksheet.Column(3).Width = 19;
            worksheet.Column(4).Width = 36;
            worksheet.Column(5).Width = 17;
            worksheet.Column(6).Width = 70;
            worksheet.Column(6).Style.Alignment.WrapText = true;
            worksheet.SheetView.FreezeRows(1);
            worksheet.Range(1, 1, people.Count + 1, Headers.Length).SetAutoFilter();

            // Replace the destination only after the workbook has been written successfully.
            workbook.SaveAs(temporaryPath);
            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
