using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Enums;
using FestivalManagement.Domain.Enums;

namespace FestivalManagement.WinForms.Views;

/// <summary>
/// Defines the main-window behaviour required by MainController.
/// </summary>
public interface IMainView
{
    // Events keep the form passive: the controller decides what each action means.
    event EventHandler? ViewLoaded;
    event EventHandler? AddRequested;
    event EventHandler? EditRequested;
    event EventHandler? DeleteRequested;
    event EventHandler? RecycleBinRequested;
    event EventHandler? RefreshRequested;
    event EventHandler? FilterChanged;
    event EventHandler? SearchRequested;
    event EventHandler? ReportRequested;
    event EventHandler? ExportExcelRequested;

    // Read-only view state gives the controller only the values needed by a use case.
    int? SelectedPersonId { get; }
    string SearchText { get; }
    PersonRole? SelectedRoleFilter { get; }
    PersonSortOption SelectedSortOption { get; }

    /// <summary>Replaces the grid binding with a presenter-friendly DTO list.</summary>
    void ShowPeople(IReadOnlyList<PersonSummaryDto> people);
    /// <summary>Displays a recoverable error without leaking technical details.</summary>
    void ShowError(string message);
    /// <summary>Confirms a completed command to the festival user.</summary>
    void ShowSuccess(string message);
    /// <summary>Requires an explicit Yes before moving a record to the recycle bin.</summary>
    bool ConfirmDelete(string message);
    /// <summary>Returns the ID chosen for restore, or null if the dialog was closed.</summary>
    int? ChoosePersonToRestore(IReadOnlyList<DeletedPersonDto> people);
    /// <summary>Displays the report produced through domain polymorphism.</summary>
    void ShowCostReport(CostReportDto report);
    /// <summary>Asks the user where to save an Excel workbook; null means cancelled.</summary>
    string? ChooseExcelExportPath();
    /// <summary>Prevents duplicate commands while an asynchronous operation is running.</summary>
    void SetBusy(bool isBusy);
}
