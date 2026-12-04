namespace FestivalManagement.WinForms.Models;

/// <summary>
/// Associates a display label with a strongly typed value for ComboBox controls.
/// </summary>
public sealed record SelectionItem<T>(string Label, T Value)
{
    public override string ToString() => Label;
}
