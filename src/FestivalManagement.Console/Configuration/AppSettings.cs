using System.Text.Json;

namespace FestivalManagement.ConsoleApp.Configuration;

/// <summary>
/// Loads database configuration for the console presentation without embedding credentials
/// in the composition root. The environment variable is useful for demonstrations and tests.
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
