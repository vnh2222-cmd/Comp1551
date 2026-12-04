using FestivalManagement.Application.DTOs;

namespace FestivalManagement.ConsoleApp.Views;

/// <summary>
/// Defines console input and output operations. The controller depends on this abstraction,
/// which keeps menu rendering and keyboard parsing outside use-case coordination.
/// </summary>
public interface IConsoleView
{
    void ShowMainMenu();
    void ShowHeading(string heading);
    void ShowMessage(string message);
    void ShowError(string message);
    void ShowPeople(IReadOnlyList<PersonSummaryDto> people);
    void ShowDeletedPeople(IReadOnlyList<DeletedPersonDto> people);
    void ShowPerson(PersonDetailsDto person);
    void ShowLookupOptions(string heading, IReadOnlyList<LookupItemDto> options);
    void ShowCostReport(CostReportDto report);

    int ReadMenuChoice(string prompt, int minimum, int maximum);
    int ReadPositiveInt(string prompt);
    decimal ReadNonNegativeDecimal(string prompt);
    string ReadRequiredText(string prompt);
    IReadOnlyList<int> ReadDistinctIds(string prompt, int requiredCount);
    bool Confirm(string prompt);
    void Pause();
}
