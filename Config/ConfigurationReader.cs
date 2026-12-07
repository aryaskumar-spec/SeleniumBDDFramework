using Microsoft.Extensions.Configuration;

namespace SeleniumBDDFramework.Config;

public static class ConfigurationReader
{
    private static readonly Lazy<AppSettings> _settings = new(Load);

    public static AppSettings Settings => _settings.Value;

    private static AppSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("Config/appSettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = config.Get<AppSettings>() ?? new AppSettings();

        // Optional overrides for CI, e.g.  BROWSER=firefox HEADLESS=true dotnet test
        var browser = Environment.GetEnvironmentVariable("BROWSER");
        if (!string.IsNullOrWhiteSpace(browser)) settings.Browser = browser;

        var headless = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(headless, out var h)) settings.Headless = h;

        return settings;
    }

    /// <summary>Walks up from the bin folder to the folder containing the .csproj,
    /// so Reports/ and Logs/ land in the project root instead of bin/.</summary>
    public static string GetProjectRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && dir.GetFiles("*.csproj").Length == 0)
            dir = dir.Parent;

        return dir?.FullName ?? AppContext.BaseDirectory;
    }

    public static string ResolvePath(string relative) =>
        Path.Combine(GetProjectRoot(), relative);
}
