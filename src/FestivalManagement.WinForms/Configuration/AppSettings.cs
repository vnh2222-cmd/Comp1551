using System.Text.Json;

namespace FestivalManagement.WinForms.Configuration;

/// <summary>
/// Loads runtime configuration without hard-coding database credentials in source code.
/// </summary>
public sealed record AppSettings(string ConnectionString)
{
    private const string ConnectionEnvironmentVariable = "FESTIVAL_DB_CONNECTION";

    public static AppSettings Load()
    {
        var environmentConnection = Environment.GetEnvironmentVariable(ConnectionEnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(environmentConnection))
        {
            return new AppSettings(environmentConnection);
        }

        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(settingsPath))
        {
            throw new InvalidOperationException(
                $"Configuration file was not found at '{settingsPath}'. " +
                $"Create appsettings.json or set {ConnectionEnvironmentVariable}.");
        }

        var json = File.ReadAllText(settingsPath);
        var settings = JsonSerializer.Deserialize<AppSettings>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (settings is null || string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            throw new InvalidOperationException("The database connection string is missing.");
        }

        return settings;
    }
}
