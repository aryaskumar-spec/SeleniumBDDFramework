namespace SeleniumBDDFramework.Config;

public class AppSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com";
    public string Browser { get; set; } = "chrome";          // chrome | firefox | edge
    public bool Headless { get; set; }
    public int ExplicitWaitSeconds { get; set; } = 10;
    public int PageLoadTimeoutSeconds { get; set; } = 30;
    public string ReportsFolder { get; set; } = "Reports";
    public string LogsFolder { get; set; } = "Logs";
    public string ScreenshotsFolder { get; set; } = "Reports/Screenshots";
}
