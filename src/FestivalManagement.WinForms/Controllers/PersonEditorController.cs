using FestivalManagement.Application.Interfaces;
using FestivalManagement.Application.Requests;
using FestivalManagement.Domain.Enums;
using FestivalManagement.WinForms.Views;

namespace FestivalManagement.WinForms.Controllers;

/// <summary>
/// Coordinates add/edit actions for PersonEditorForm.
/// </summary>
public sealed class PersonEditorController : IDisposable
{
    private readonly IPersonEditorView _view;
    private readonly IPersonService _personService;
    private int? _personId;

    public PersonEditorController(IPersonEditorView view, IPersonService personService)
    {
        _view = view;
        _personService = personService;
        _view.SaveRequested += OnSaveRequested;
    }

    /// <summary>
    /// Loads lookup values for every dialog and existing details only in edit mode.
    /// </summary>
    public async Task<bool> InitialiseAsync(int? personId)
    {
        _personId = personId;
        _view.SetBusy(true);

        try
        {
            var lookupResult = await _personService.GetLookupDataAsync();
            if (!lookupResult.IsSuccess || lookupResult.Value is null)
            {
                _view.ShowError(lookupResult.ErrorMessage ?? "Lookup data could not be loaded.");
                return false;
            }

            // Lookups must be populated before LoadPerson checks the saved selections.
            _view.SetLookupData(lookupResult.Value);

            if (personId is int existingId)
            {
                var personResult = await _personService.GetByIdAsync(existingId);
                if (!personResult.IsSuccess || personResult.Value is null)
                {
                    _view.ShowError(personResult.ErrorMessage ?? "The person could not be loaded.");
                    return false;
                }

                _view.LoadPerson(personResult.Value);
                _view.LockRoleSelection();
            }

            return true;
        }
        finally
        {
            _view.SetBusy(false);
        }
    }

    /// <summary>Releases the view subscription when the modal session ends.</summary>
    public void Dispose() => _view.SaveRequested -= OnSaveRequested;

    /// <summary>Builds a role-specific request and chooses create or update.</summary>
    private async void OnSaveRequested(object? sender, EventArgs e)
    {
        _view.SetBusy(true);
        try
        {
            var request = BuildRequest();
            if (_personId is int existingId)
            {
                var updateResult = await _personService.UpdateAsync(existingId, request);
                if (!updateResult.IsSuccess)
                {
                    _view.ShowError(updateResult.ErrorMessage ?? "The person could not be updated.");
                    return;
                }
            }
            else
            {
                var createResult = await _personService.CreateAsync(request);
                if (!createResult.IsSuccess)
                {
                    _view.ShowError(createResult.ErrorMessage ?? "The person could not be created.");
                    return;
                }
            }

            _view.CloseWithSuccess();
        }
        catch (Exception)
        {
            _view.ShowError("An unexpected error occurred while saving the person.");
        }
        finally
        {
            _view.SetBusy(false);
        }
    }

    /// <summary>
    /// Converts passive control values to the request subtype understood by PersonService.
    /// </summary>
    private PersonRequest BuildRequest() => _view.SelectedRole switch
    {
        PersonRole.Performer => new PerformerRequest(
            _view.PersonName,
            _view.Telephone,
            _view.Email,
            _view.Fee,
            _view.SelectedGenreIds),

        PersonRole.Crew => new CrewRequest(
            _view.PersonName,
            _view.Telephone,
            _view.Email,
            _view.HourlyRate,
            _view.EmploymentType,
            _view.WeeklyHours),

        PersonRole.Vendor => new VendorRequest(
            _view.PersonName,
            _view.Telephone,
            _view.Email,
            _view.BusinessName,
            _view.SelectedCategoryIds),

        _ => throw new InvalidOperationException("The selected role is not supported.")
    };
}
