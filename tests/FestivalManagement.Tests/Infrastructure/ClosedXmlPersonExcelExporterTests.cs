using ClosedXML.Excel;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Infrastructure.Export;

namespace FestivalManagement.Tests.Infrastructure;

public sealed class ClosedXmlPersonExcelExporterTests
{
    [Fact]
    public async Task ExportAsync_PreservesDisplayedOrderTextAndRoleDetails()
    {
        var path = Path.Combine(Path.GetTempPath(), $"festival-export-{Guid.NewGuid():N}.xlsx");
        var people = new[]
        {
            new PersonSummaryDto(4, "Daniel Reed", "07700 900202", "daniel@example.com", "Crew", "Part time"),
            new PersonSummaryDto(1, "Maya Collins", "07700 900101", "maya@example.com", "Performer", "Fee: 2500")
        };

        try
        {
            await new ClosedXmlPersonExcelExporter().ExportAsync(people, path);

            using var workbook = new XLWorkbook(path);
            var sheet = workbook.Worksheet("People");
            Assert.Equal("Telephone", sheet.Cell(1, 3).GetString());
            Assert.Equal(4, sheet.Cell(2, 1).GetValue<int>());
            Assert.Equal("07700 900202", sheet.Cell(2, 3).GetString());
            Assert.Equal("Part time", sheet.Cell(2, 6).GetString());
            Assert.Equal(1, sheet.Cell(3, 1).GetValue<int>());
            Assert.Equal("07700 900101", sheet.Cell(3, 3).GetString());
            Assert.Equal(3, sheet.LastRowUsed()!.RowNumber());
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
