using FestivalManagement.Application.Contracts;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Enums;
using FestivalManagement.Application.Interfaces;
using FestivalManagement.Application.Requests;
using FestivalManagement.ConsoleApp.Views;
using FestivalManagement.Domain.Enums;

namespace FestivalManagement.ConsoleApp.Controllers;

/// <summary>
/// Coordinates menu actions. It contains no SQL and no domain validation; every operation
/// crosses an application-service boundary and returns a safe user-facing result.
/// </summary>
public sealed class ConsoleController
{
    private readonly IConsoleView _view;
    private readonly IPersonService _personService;
    private readonly IReportService _reportService;
    private PersonSortOption _sortOption = PersonSortOption.NameAscending;

    public ConsoleController(
        IConsoleView view,
        IPersonService personService,
        IReportService reportService)
    {
        _view = view;
        _personService = personService;
        _reportService = reportService;
    }

    /// <summary>Runs the menu loop until the user selects Exit.</summary>
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var running = true;
            while (running && !cancellationToken.IsCancellationRequested)
            {
                _view.ShowMainMenu();
                var choice = _view.ReadMenuChoice("Choose an option: ", 0, 9);

                try
                {
                    running = await ExecuteChoiceAsync(choice, cancellationToken);
                }
                catch (Exception exception) when (exception is not EndOfStreamException and not OperationCanceledException)
                {
                    // The service normally returns failures; this catches unexpected errors at the menu boundary.
                    _view.ShowError("The operation could not be completed. Check the database and try again.");
                }

                if (running)
                {
                    _view.Pause();
                }
            }
        }
        catch (EndOfStreamException)
        {
            // Redirected input can end even while a command is waiting for a field.
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // A caller can cancel database work and end the menu session.
        }

        _view.ShowMessage("Festival Management has closed.");
    }

    /// <summary>
    /// Maps one validated menu number to a use case and reports whether the loop should continue.
    /// Keeping the dispatch here prevents the text view from knowing about application services.
    /// </summary>
    private async Task<bool> ExecuteChoiceAsync(int choice, CancellationToken cancellationToken)
    {
        switch (choice)
        {
            case 1:
                await AddAsync(cancellationToken);
                break;
            case 2:
                await ListAllAsync(cancellationToken);
                break;
            case 3:
                await ListByRoleAsync(cancellationToken);
                break;
            case 4:
                await EditAsync(cancellationToken);
                break;
            case 5:
                await DeleteAsync(cancellationToken);
                break;
            case 6:
                await SearchAsync(cancellationToken);
                break;
            case 7:
                await ChooseSortAndListAsync(cancellationToken);
                break;
            case 8:
                await ShowCostReportAsync(cancellationToken);
                break;
            case 9:
                await OpenRecycleBinAsync(cancellationToken);
                break;
            case 0:
                return false;
        }

        return true;
    }

    /// <summary>
    /// Collects role-specific input, delegates validation and persistence to PersonService,
    /// and displays the generated database identifier only after a successful transaction.
    /// </summary>
    private async Task AddAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Add a new record");
        var role = ReadRole();
        var request = await ReadRequestAsync(role, null, cancellationToken);
        if (request is null)
        {
            return;
        }

        var result = await _personService.CreateAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            _view.ShowMessage($"Record created with PersonID {result.Value}.");
        }
        else
        {
            _view.ShowError(result.ErrorMessage ?? "The record could not be created.");
        }
    }

    /// <summary>
    /// Requests every participant using the current sort option and renders presentation DTOs.
    /// </summary>
    private async Task ListAllAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("All records");
        var result = await _personService.GetAllAsync(_sortOption, cancellationToken);
        DisplayPeopleResult(result);
    }

    /// <summary>
    /// Converts the user's role choice to PersonRole and invokes the typed filtering use case.
    /// </summary>
    private async Task ListByRoleAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Records by role");
        var role = ReadRole();
        var result = await _personService.GetByRoleAsync(role, _sortOption, cancellationToken);
        DisplayPeopleResult(result);
    }

    /// <summary>
    /// Loads the authoritative stored subtype before asking for replacement values. The existing
    /// role is reused deliberately, so editing cannot move a person between subtype tables.
    /// </summary>
    private async Task EditAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Edit an existing record");
        var personId = _view.ReadPositiveInt("PersonID: ");
        var existingResult = await _personService.GetByIdAsync(personId, cancellationToken);
        if (!existingResult.IsSuccess || existingResult.Value is null)
        {
            _view.ShowError(existingResult.ErrorMessage ?? "The record was not found.");
            return;
        }

        _view.ShowPerson(existingResult.Value);
        _view.ShowMessage("Re-enter all values. The role cannot be changed.");
        var request = await ReadRequestAsync(existingResult.Value.Role, existingResult.Value, cancellationToken);
        if (request is null)
        {
            return;
        }

        var result = await _personService.UpdateAsync(personId, request, cancellationToken);
        ShowCommandResult(result, "Record updated.");
    }

    /// <summary>
    /// Displays the record and confirms the move to the recycle bin.
    /// </summary>
    private async Task DeleteAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Move a record to the recycle bin");
        var personId = _view.ReadPositiveInt("PersonID: ");
        var existingResult = await _personService.GetByIdAsync(personId, cancellationToken);
        if (!existingResult.IsSuccess || existingResult.Value is null)
        {
            _view.ShowError(existingResult.ErrorMessage ?? "The record was not found.");
            return;
        }

        _view.ShowPerson(existingResult.Value);
        if (!_view.Confirm("Move this record to the recycle bin"))
        {
            _view.ShowMessage("Deletion cancelled.");
            return;
        }

        var result = await _personService.DeleteAsync(personId, cancellationToken);
        ShowCommandResult(result, "Record moved to the recycle bin. Use option 9 to restore it.");
    }

    /// <summary>Lists deleted records and restores a confirmed selection by PersonID.</summary>
    private async Task OpenRecycleBinAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Recycle bin");
        var result = await _personService.GetDeletedAsync(cancellationToken);
        if (!result.IsSuccess || result.Value is null)
        {
            _view.ShowError(result.ErrorMessage ?? "The recycle bin could not be loaded.");
            return;
        }

        _view.ShowDeletedPeople(result.Value);
        if (result.Value.Count == 0 || !_view.Confirm("Restore a record"))
        {
            return;
        }

        var personId = _view.ReadPositiveInt("PersonID to restore: ");
        var restore = await _personService.RestoreAsync(personId, cancellationToken);
        ShowCommandResult(restore, "Record restored.");
    }

    /// <summary>
    /// Sends a partial name or email to the parameterised repository search through PersonService.
    /// </summary>
    private async Task SearchAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Search records");
        var query = _view.ReadRequiredText("Partial name or email: ");
        var result = await _personService.SearchAsync(query, _sortOption, cancellationToken);
        DisplayPeopleResult(result);
    }

    /// <summary>
    /// Stores a presentation-only ordering preference, then reuses the normal list operation.
    /// </summary>
    private async Task ChooseSortAndListAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Sort records");
        _view.ShowMessage("1. Name ascending | 2. Name descending | 3. Role then name");
        _sortOption = (PersonSortOption)_view.ReadMenuChoice("Sort option: ", 1, 3);
        await ListAllAsync(cancellationToken);
    }

    /// <summary>
    /// Displays totals calculated polymorphically by ReportService rather than by menu code.
    /// </summary>
    private async Task ShowCostReportAsync(CancellationToken cancellationToken)
    {
        _view.ShowHeading("Operational cost report");
        var result = await _reportService.BuildCostReportAsync(cancellationToken);
        if (result.IsSuccess && result.Value is not null)
        {
            _view.ShowCostReport(result.Value);
        }
        else
        {
            _view.ShowError(result.ErrorMessage ?? "The report could not be produced.");
        }
    }

    /// <summary>
    /// Builds the correct request record for the selected role. Only syntactic input handling is
    /// performed here; domain constructors and services remain the authoritative rule boundary.
    /// </summary>
    private async Task<PersonRequest?> ReadRequestAsync(
        PersonRole role,
        PersonDetailsDto? existing,
        CancellationToken cancellationToken)
    {
        var name = _view.ReadRequiredText($"Name{Current(existing?.Name)}: ");
        var telephone = _view.ReadRequiredText($"Telephone{Current(existing?.Telephone)}: ");
        var email = _view.ReadRequiredText($"Email{Current(existing?.Email)}: ");

        if (role == PersonRole.Crew)
        {
            var hourlyRate = _view.ReadNonNegativeDecimal(
                $"Hourly rate{Current(existing?.HourlyRate)}: ");
            _view.ShowMessage("1. FullTime (25-40 hours) | 2. PartTime (1-24 hours)");
            var employmentType = (EmploymentType)_view.ReadMenuChoice("Employment type: ", 1, 2);
            var weeklyHours = _view.ReadPositiveInt($"Weekly hours{Current(existing?.WeeklyHours)}: ");
            return new CrewRequest(name, telephone, email, hourlyRate, employmentType, weeklyHours);
        }

        var lookupResult = await _personService.GetLookupDataAsync(cancellationToken);
        if (!lookupResult.IsSuccess || lookupResult.Value is null)
        {
            _view.ShowError(lookupResult.ErrorMessage ?? "Lookup values could not be loaded.");
            return null;
        }

        if (role == PersonRole.Performer)
        {
            var fee = _view.ReadNonNegativeDecimal($"Fee{Current(existing?.Fee)}: ");
            _view.ShowLookupOptions("Available genres:", lookupResult.Value.Genres);
            var genres = _view.ReadDistinctIds(
                $"Exactly two genre IDs{CurrentIds(existing?.GenreIds)}: ",
                2);
            return new PerformerRequest(name, telephone, email, fee, genres);
        }

        var businessName = _view.ReadRequiredText($"Business name{Current(existing?.BusinessName)}: ");
        _view.ShowLookupOptions("Available product categories:", lookupResult.Value.Categories);
        var categories = _view.ReadDistinctIds(
            $"Exactly three category IDs{CurrentIds(existing?.CategoryIds)}: ",
            3);
        return new VendorRequest(name, telephone, email, businessName, categories);
    }

    /// <summary>Reads a valid PersonRole value without exposing enum conversion to the view.</summary>
    private PersonRole ReadRole()
    {
        _view.ShowMessage("1. Performer | 2. Crew | 3. Vendor");
        return (PersonRole)_view.ReadMenuChoice("Role: ", 1, 3);
    }

    /// <summary>Renders successful query data or the safe error carried by OperationResult.</summary>
    private void DisplayPeopleResult(OperationResult<IReadOnlyList<PersonSummaryDto>> result)
    {
        if (result.IsSuccess && result.Value is not null)
        {
            _view.ShowPeople(result.Value);
        }
        else
        {
            _view.ShowError(result.ErrorMessage ?? "Records could not be loaded.");
        }
    }

    /// <summary>Uses one consistent success/failure branch for update and delete commands.</summary>
    private void ShowCommandResult(OperationResult result, string successMessage)
    {
        if (result.IsSuccess)
        {
            _view.ShowMessage(successMessage);
        }
        else
        {
            _view.ShowError(result.ErrorMessage ?? "The operation could not be completed.");
        }
    }

    /// <summary>Formats an existing scalar value as an editing hint without treating it as input.</summary>
    private static string Current(object? value) => value is null ? string.Empty : $" [current: {value}]";

    /// <summary>Formats current lookup identifiers so the user can re-enter a valid selection.</summary>
    private static string CurrentIds(IReadOnlyList<int>? values) =>
        values is null || values.Count == 0 ? string.Empty : $" [current: {string.Join(',', values)}]";
}
