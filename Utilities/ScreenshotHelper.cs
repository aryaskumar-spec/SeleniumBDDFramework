namespace SeleniumBDDFramework.Utilities;

public static class ScreenshotHelper
{
    /// <summary>Takes a screenshot and returns its full file path.</summary>
    public static string Capture(IWebDriver driver, string name)
    {
        var folder = ConfigurationReader.ResolvePath(ConfigurationReader.Settings.ScreenshotsFolder);
        Directory.CreateDirectory(folder);

        var safeName = string.Concat(name.Where(c => char.IsLetterOrDigit(c) || c is '_' or '-'));
        var path = Path.Combine(folder, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(path);
        return path;
    }
}
