using FestivalManagement.WinForms.Styling;

namespace FestivalManagement.WinForms.Configuration;

/// <summary>Stores the WinForms colour preference locally for the current Windows user.</summary>
internal sealed class ThemePreferences(string path)
{
    public static ThemePreferences ForCurrentUser() => new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FestivalManagement", "theme.txt"));

    public ThemeMode Load()
    {
        try
        {
            return File.Exists(path) && File.ReadAllText(path).Trim() == nameof(ThemeMode.Dark)
                ? ThemeMode.Dark : ThemeMode.Light;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return ThemeMode.Light;
        }
    }

    /// <summary>Leaves the current window usable if its preference cannot be written.</summary>
    public bool TrySave(ThemeMode mode)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, mode.ToString());
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
