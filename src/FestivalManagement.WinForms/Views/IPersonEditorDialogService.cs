namespace FestivalManagement.WinForms.Views;

/// <summary>
/// Opens the person editor without coupling MainController to a concrete Form.
/// </summary>
public interface IPersonEditorDialogService
{
    Task<bool> ShowAsync(int? personId);
}
