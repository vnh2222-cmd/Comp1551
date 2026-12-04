using System.Globalization;
using FestivalManagement.Application.DTOs;

namespace FestivalManagement.ConsoleApp.Views;

/// <summary>
/// Implements the text-only view. It performs syntactic input parsing, while domain and
/// application services remain responsible for business validation.
/// </summary>
public sealed class ConsoleView : IConsoleView
{
    /// <summary>Prints every required core action and the optional extension actions.</summary>
    public void ShowMainMenu()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("============================================================");
        System.Console.WriteLine(" FESTIVAL MANAGEMENT SYSTEM");
        System.Console.WriteLine("============================================================");
        System.Console.WriteLine(" 1. Add a new record");
        System.Console.WriteLine(" 2. View all records");
        System.Console.WriteLine(" 3. View records by role");
        System.Console.WriteLine(" 4. Edit an existing record");
        System.Console.WriteLine(" 5. Move a record to the recycle bin");
        System.Console.WriteLine(" 6. Search by name or email");
        System.Console.WriteLine(" 7. Choose sort order and list records");
        System.Console.WriteLine(" 8. View operational cost report");
        System.Console.WriteLine(" 9. Open the recycle bin and restore a record");
        System.Console.WriteLine(" 0. Exit");
        System.Console.WriteLine("============================================================");
    }

    /// <summary>Separates the current operation from the surrounding menu output.</summary>
    public void ShowHeading(string heading)
    {
        System.Console.WriteLine();
        System.Console.WriteLine($"--- {heading} ---");
    }

    /// <summary>Uses green text for successful commands while preserving plain text content.</summary>
    public void ShowMessage(string message)
    {
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine(message);
        System.Console.ResetColor();
    }

    /// <summary>Shows safe user-facing failures without exposing exceptions or connection details.</summary>
    public void ShowError(string message)
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine($"Error: {message}");
        System.Console.ResetColor();
    }

    /// <summary>
    /// Renders the role-neutral PersonSummaryDto list in fixed columns. The view does not receive
    /// mutable domain entities and therefore cannot bypass their encapsulation.
    /// </summary>
    public void ShowPeople(IReadOnlyList<PersonSummaryDto> people)
    {
        if (people.Count == 0)
        {
            ShowMessage("No records were found.");
            return;
        }

        System.Console.WriteLine();
        System.Console.WriteLine(
            $"{"ID",-5} {"Name",-22} {"Role",-11} {"Telephone",-16} {"Email",-30} Details");
        System.Console.WriteLine(new string('-', 118));

        foreach (var person in people)
        {
            System.Console.WriteLine(
                $"{person.PersonId,-5} {Fit(person.Name, 22),-22} {person.Role,-11} " +
                $"{Fit(person.Telephone, 16),-16} {Fit(person.Email, 30),-30} {person.RoleDetails}");
        }

        System.Console.WriteLine();
        System.Console.WriteLine($"Records: {people.Count}");
    }

    /// <summary>Shows the ID and deletion time for each record available to restore.</summary>
    public void ShowDeletedPeople(IReadOnlyList<DeletedPersonDto> people)
    {
        if (people.Count == 0)
        {
            ShowMessage("The recycle bin is empty.");
            return;
        }

        foreach (var person in people)
        {
            System.Console.WriteLine(
                $"ID {person.PersonId}: {person.Name} | {person.Role} | {person.Email} | {person.DeletedAtUtc:u}");
        }
    }

    /// <summary>Displays the stored record that is about to be edited or deleted.</summary>
    public void ShowPerson(PersonDetailsDto person)
    {
        System.Console.WriteLine(
            $"ID {person.PersonId}: {person.Name} | {person.Role} | " +
            $"{person.Telephone} | {person.Email}");
    }

    /// <summary>Lists database-backed lookup identifiers before genre/category selection.</summary>
    public void ShowLookupOptions(string heading, IReadOnlyList<LookupItemDto> options)
    {
        System.Console.WriteLine(heading);
        foreach (var item in options)
        {
            System.Console.WriteLine($"  {item.Id}. {item.Name}");
        }
    }

    /// <summary>Formats the report DTO; all cost calculations have already occurred in Application.</summary>
    public void ShowCostReport(CostReportDto report)
    {
        ShowHeading($"Performers ({report.Performers.Count})");
        foreach (var person in report.Performers)
        {
            System.Console.WriteLine($"ID {person.PersonId} | {person.Name} | Fee: {person.Fee:C2}");
        }
        System.Console.WriteLine($"Total performer fees: {report.PerformerCost:C2}");

        ShowHeading($"Crew members ({report.Crew.Count})");
        foreach (var person in report.Crew)
        {
            System.Console.WriteLine($"ID {person.PersonId} | {person.Name} | " +
                $"{person.HourlyRate:C2}/hour x {person.WeeklyHours} hours/week = {person.WeeklyCost:C2}/week");
        }
        System.Console.WriteLine($"Total weekly crew cost: {report.CrewCost:C2}");

        System.Console.WriteLine();
        System.Console.WriteLine($"Combined estimate (performer fees + one week of crew): {report.TotalCost:C2}");
    }

    /// <summary>
    /// Repeats until the input is an integer inside the supplied menu range, preventing an invalid
    /// choice from terminating the application.
    /// </summary>
    public int ReadMenuChoice(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            System.Console.Write(prompt);
            var input = ReadInput();
            if (int.TryParse(input, out var choice) && choice >= minimum && choice <= maximum)
            {
                return choice;
            }

            ShowError($"Enter a whole number from {minimum} to {maximum}.");
        }
    }

    /// <summary>Reads a database identifier or another whole-number value greater than zero.</summary>
    public int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            System.Console.Write(prompt);
            var input = ReadInput();
            if (int.TryParse(input, out var value) && value > 0)
            {
                return value;
            }

            ShowError("Enter a positive whole number.");
        }
    }

    /// <summary>
    /// Accepts the local or invariant decimal separator. Group separators are excluded so a
    /// value such as 18.50 cannot silently be interpreted as 1850 in another locale.
    /// </summary>
    public decimal ReadNonNegativeDecimal(string prompt)
    {
        while (true)
        {
            System.Console.Write(prompt);
            var input = ReadInput().Trim();
            const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            var parsed = decimal.TryParse(input, styles, CultureInfo.CurrentCulture, out var value)
                || decimal.TryParse(input, styles, CultureInfo.InvariantCulture, out value);

            if (parsed && value >= 0)
            {
                return value;
            }

            ShowError("Enter a valid non-negative number.");
        }
    }

    /// <summary>Prevents an empty console entry while leaving semantic validation to the domain.</summary>
    public string ReadRequiredText(string prompt)
    {
        while (true)
        {
            System.Console.Write(prompt);
            var value = ReadInput().Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            ShowError("This value is required.");
        }
    }

    /// <summary>
    /// Parses comma-separated positive identifiers and requires the requested number of distinct
    /// values. PersonService subsequently verifies that every identifier exists in the database.
    /// </summary>
    public IReadOnlyList<int> ReadDistinctIds(string prompt, int requiredCount)
    {
        while (true)
        {
            System.Console.Write(prompt);
            var tokens = ReadInput().Split(',', StringSplitOptions.TrimEntries);
            var ids = new HashSet<int>();
            if (tokens.Length == requiredCount &&
                tokens.All(token => int.TryParse(token, out var id) && id > 0 && ids.Add(id)))
            {
                return ids.ToArray();
            }

            ShowError($"Enter exactly {requiredCount} different IDs separated by commas.");
        }
    }

    /// <summary>Requires an unambiguous Y or N response before an irreversible operation.</summary>
    public bool Confirm(string prompt)
    {
        while (true)
        {
            System.Console.Write($"{prompt} (Y/N): ");
            var response = ReadInput().Trim();
            if (string.Equals(response, "Y", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(response, "N", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            ShowError("Enter Y for yes or N for no.");
        }
    }

    /// <summary>Keeps the result visible until the user deliberately returns to the menu.</summary>
    public void Pause()
    {
        System.Console.WriteLine();
        System.Console.Write("Press Enter to return to the main menu...");
        ReadInput();
    }

    // A closed input stream ends the session instead of repeating the current prompt forever.
    private static string ReadInput() => System.Console.ReadLine() ?? throw new EndOfStreamException();

    /// <summary>Truncates only display text so unusually long values do not break the table layout.</summary>
    private static string Fit(string value, int width) =>
        value.Length <= width ? value : $"{value[..(width - 3)]}...";
}
