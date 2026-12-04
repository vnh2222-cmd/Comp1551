using FestivalManagement.Application.DTOs;
using FestivalManagement.Domain.Enums;

namespace FestivalManagement.WinForms.Views;

/// <summary>
/// Defines the values and actions exposed by the add/edit person dialog.
/// </summary>
public interface IPersonEditorView
{
    // The view reports intent; the controller constructs and submits requests.
    event EventHandler? SaveRequested;
    event EventHandler? RoleChanged;

    // Common and role-specific values are exposed as read-only properties.
    PersonRole SelectedRole { get; }
    string PersonName { get; }
    string Telephone { get; }
    string Email { get; }
    decimal Fee { get; }
    IReadOnlyCollection<int> SelectedGenreIds { get; }
    decimal HourlyRate { get; }
    EmploymentType EmploymentType { get; }
    int WeeklyHours { get; }
    string BusinessName { get; }
    IReadOnlyCollection<int> SelectedCategoryIds { get; }

    /// <summary>Loads database-backed lookup choices before the dialog is shown.</summary>
    void SetLookupData(LookupDataDto lookupData);
    /// <summary>Populates controls from an existing immutable details DTO.</summary>
    void LoadPerson(PersonDetailsDto person);
    /// <summary>Prevents changing the subtype during a normal edit.</summary>
    void LockRoleSelection();
    /// <summary>Keeps the dialog open and explains why save was rejected.</summary>
    void ShowError(string message);
    /// <summary>Returns DialogResult.OK after persistence succeeds.</summary>
    void CloseWithSuccess();
    /// <summary>Disables editing controls during asynchronous service calls.</summary>
    void SetBusy(bool isBusy);
}
