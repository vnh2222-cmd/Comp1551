using FestivalManagement.Application.Interfaces;
using FestivalManagement.WinForms.Controllers;

namespace FestivalManagement.WinForms.Views;

/// <summary>
/// Creates the person editor and its controller for each modal editing session.
/// </summary>
public sealed class PersonEditorDialogService : IPersonEditorDialogService
{
    private readonly IPersonService _personService;

    public PersonEditorDialogService(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<bool> ShowAsync(int? personId)
    {
        using var form = new PersonEditorForm();
        using var controller = new PersonEditorController(form, _personService);

        if (!await controller.InitialiseAsync(personId))
        {
            return false;
        }

        return form.ShowDialog() == DialogResult.OK;
    }
}
