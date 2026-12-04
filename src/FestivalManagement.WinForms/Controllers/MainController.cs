using FestivalManagement.Application.Contracts;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Interfaces;
using FestivalManagement.WinForms.Views;

namespace FestivalManagement.WinForms.Controllers;

/// <summary>
/// Coordinates main-window actions without containing SQL or domain rules.
/// </summary>
public sealed class MainController : IDisposable
{
    private readonly IMainView _view;
    private readonly IPersonService _personService;
    private readonly IReportService _reportService;
    private readonly IPersonEditorDialogService _editorDialogService;
    private readonly IPersonExcelExporter _excelExporter;
    private IReadOnlyList<PersonSummaryDto> _displayedPeople = [];

    public MainController(
        IMainView view,
        IPersonService personService,
        IReportService reportService,
        IPersonEditorDialogService editorDialogService,
        IPersonExcelExporter excelExporter)
    {
        _view = view;
        _personService = personService;
        _reportService = reportService;
        _editorDialogService = editorDialogService;
        _excelExporter = excelExporter;

        // Subscribing through IMainView keeps this controller independent of WinForms controls.
        _view.ViewLoaded += OnViewLoaded;
        _view.AddRequested += OnAddRequested;
        _view.EditRequested += OnEditRequested;
        _view.DeleteRequested += OnDeleteRequested;
        _view.RecycleBinRequested += OnRecycleBinRequested;
        _view.RefreshRequested += OnRefreshRequested;
        _view.FilterChanged += OnFilterChanged;
        _view.SearchRequested += OnSearchRequested;
        _view.ReportRequested += OnReportRequested;
        _view.ExportExcelRequested += OnExportExcelRequested;
    }

    /// <summary>Unsubscribes events so the controller cannot keep a disposed form alive.</summary>
    public void Dispose()
    {
        _view.ViewLoaded -= OnViewLoaded;
        _view.AddRequested -= OnAddRequested;
        _view.EditRequested -= OnEditRequested;
        _view.DeleteRequested -= OnDeleteRequested;
        _view.RecycleBinRequested -= OnRecycleBinRequested;
        _view.RefreshRequested -= OnRefreshRequested;
        _view.FilterChanged -= OnFilterChanged;
        _view.SearchRequested -= OnSearchRequested;
        _view.ReportRequested -= OnReportRequested;
        _view.ExportExcelRequested -= OnExportExcelRequested;
    }

    // WinForms requires event handlers to return void; each handler immediately awaits a Task
    // and centralises busy-state/error handling in RunBusyAsync.
    private async void OnViewLoaded(object? sender, EventArgs e) => await LoadPeopleAsync();

    /// <summary>Opens an empty editor and refreshes only after a successful save.</summary>
    private async void OnAddRequested(object? sender, EventArgs e)
    {
        if (await _editorDialogService.ShowAsync(null))
        {
            await LoadPeopleAsync();
        }
    }

    /// <summary>Requires a grid selection before opening an existing record.</summary>
    private async void OnEditRequested(object? sender, EventArgs e)
    {
        if (_view.SelectedPersonId is not int personId)
        {
            _view.ShowError("Select a person to edit.");
            return;
        }

        if (await _editorDialogService.ShowAsync(personId))
        {
            await LoadPeopleAsync();
        }
    }

    /// <summary>Requires selection and explicit confirmation before deletion.</summary>
    private async void OnDeleteRequested(object? sender, EventArgs e)
    {
        if (_view.SelectedPersonId is not int personId)
        {
            _view.ShowError("Select a person to delete.");
            return;
        }

        if (!_view.ConfirmDelete($"Move Person ID {personId} to the Recycle Bin? You can restore the record later."))
        {
            return;
        }

        await RunBusyAsync(async () =>
        {
            var result = await _personService.DeleteAsync(personId);
            if (!result.IsSuccess)
            {
                _view.ShowError(result.ErrorMessage ?? "The person could not be moved to the Recycle Bin.");
                return;
            }

            _view.ShowSuccess("The person was moved to the Recycle Bin.");
            await LoadPeopleCoreAsync();
        });
    }

    /// <summary>Lets the view select a deleted record, then restores it through Application.</summary>
    private async void OnRecycleBinRequested(object? sender, EventArgs e)
    {
        await RunBusyAsync(async () =>
        {
            var result = await _personService.GetDeletedAsync();
            if (!result.IsSuccess || result.Value is null)
            {
                _view.ShowError(result.ErrorMessage ?? "The Recycle Bin could not be loaded.");
                return;
            }

            if (_view.ChoosePersonToRestore(result.Value) is not int personId)
            {
                return;
            }

            var restore = await _personService.RestoreAsync(personId);
            if (!restore.IsSuccess)
            {
                _view.ShowError(restore.ErrorMessage ?? "The person could not be restored.");
                return;
            }

            await LoadPeopleCoreAsync();
            _view.ShowSuccess("The person was restored.");
        });
    }

    /// <summary>Reloads current data and reapplies the selected role/sort state.</summary>
    private async void OnRefreshRequested(object? sender, EventArgs e) => await LoadPeopleAsync();

    /// <summary>Responds to either filter or sort changes with one shared query path.</summary>
    private async void OnFilterChanged(object? sender, EventArgs e) => await LoadPeopleAsync();

    /// <summary>Runs a partial search; an empty search behaves like Refresh.</summary>
    private async void OnSearchRequested(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_view.SearchText))
        {
            await LoadPeopleAsync();
            return;
        }

        await RunBusyAsync(async () =>
        {
            var result = await _personService.SearchAsync(
                _view.SearchText,
                _view.SelectedSortOption);
            DisplayPeopleResult(result);
        });
    }

    /// <summary>Displays a read-only report returned by the application service.</summary>
    private async void OnReportRequested(object? sender, EventArgs e)
    {
        await RunBusyAsync(async () =>
        {
            var result = await _reportService.BuildCostReportAsync();
            if (result.IsSuccess && result.Value is not null)
            {
                _view.ShowCostReport(result.Value);
            }
            else
            {
                _view.ShowError(result.ErrorMessage ?? "The cost report could not be created.");
            }
        });
    }

    /// <summary>Exports the exact rows and order last bound to the visible grid.</summary>
    private async void OnExportExcelRequested(object? sender, EventArgs e)
    {
        if (_displayedPeople.Count == 0)
        {
            _view.ShowError("There are no displayed people to export.");
            return;
        }

        var filePath = _view.ChooseExcelExportPath();
        if (filePath is null)
        {
            return;
        }

        // Freeze the displayed rows after the file picker closes, before background export.
        var snapshot = _displayedPeople.ToArray();
        await RunBusyAsync(async () =>
        {
            // The other interface may have archived a record since this grid last loaded.
            var active = await _personService.GetAllAsync(_view.SelectedSortOption);
            if (!active.IsSuccess || active.Value is null)
            {
                _view.ShowError(active.ErrorMessage ?? "The people list could not be checked before exporting.");
                return;
            }

            var activeIds = active.Value.Select(person => person.PersonId).ToHashSet();
            var exportRows = snapshot.Where(person => activeIds.Contains(person.PersonId)).ToArray();
            if (exportRows.Length != snapshot.Length)
            {
                DisplayPeopleResult(OperationResult<IReadOnlyList<PersonSummaryDto>>.Success(exportRows));
            }

            if (exportRows.Length == 0)
            {
                _view.ShowError("There are no active people to export.");
                return;
            }

            await _excelExporter.ExportAsync(exportRows, filePath);
            _view.ShowSuccess($"Exported {exportRows.Length} people to Excel.");
        }, "The Excel file could not be saved. Check the location and close any open copy of the file.");
    }

    private Task LoadPeopleAsync() => RunBusyAsync(LoadPeopleCoreAsync);

    /// <summary>Selects the correct Application use case from the current filter.</summary>
    private async Task LoadPeopleCoreAsync()
    {
        OperationResult<IReadOnlyList<PersonSummaryDto>> result;
        if (_view.SelectedRoleFilter is { } role)
        {
            result = await _personService.GetByRoleAsync(role, _view.SelectedSortOption);
        }
        else
        {
            result = await _personService.GetAllAsync(_view.SelectedSortOption);
        }

        DisplayPeopleResult(result);
    }

    /// <summary>Maps an OperationResult to either grid data or a safe message.</summary>
    private void DisplayPeopleResult(OperationResult<IReadOnlyList<PersonSummaryDto>> result)
    {
        if (result.IsSuccess && result.Value is not null)
        {
            _displayedPeople = result.Value.ToArray();
            _view.ShowPeople(result.Value);
        }
        else
        {
            _view.ShowError(result.ErrorMessage ?? "People could not be loaded.");
        }
    }

    /// <summary>
    /// Disables interactive controls during asynchronous work and restores them reliably.
    /// </summary>
    private async Task RunBusyAsync(Func<Task> action, string? unexpectedErrorMessage = null)
    {
        _view.SetBusy(true);
        try
        {
            await action();
        }
        catch (Exception)
        {
            // Controllers translate unexpected failures into a safe message for the user.
            _view.ShowError(unexpectedErrorMessage ??
                "An unexpected error occurred. Check the database connection and try again.");
        }
        finally
        {
            _view.SetBusy(false);
        }
    }
}
