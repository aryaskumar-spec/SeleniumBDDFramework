using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumBDDFramework.Drivers;

public static class DriverFactory
{
    public static IWebDriver Create(string browser, bool headless, int pageLoadTimeoutSeconds = 30)
    {
        IWebDriver driver = browser.Trim().ToLowerInvariant() switch
        {
            "firefox" => CreateFirefox(headless),
            "edge"    => CreateEdge(headless),
            _         => CreateChrome(headless)
        };

        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(pageLoadTimeoutSeconds);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero; // use explicit waits only
        if (!headless) driver.Manage().Window.Maximize();

        return driver;
    }

    private static IWebDriver CreateChrome(bool headless)
    {
        var options = new ChromeOptions();
        options.AddArgument("--incognito");
        options.AddArgument("--disable-notifications");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-gpu");
        }
        return new ChromeDriver(options);   // Selenium Manager downloads the driver automatically
    }

    private static IWebDriver CreateFirefox(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless)
        {
            options.AddArgument("-headless");
            options.AddArgument("--width=1920");
            options.AddArgument("--height=1080");
        }
        return new FirefoxDriver(options);
    }

    private static IWebDriver CreateEdge(bool headless)
    {
        var options = new EdgeOptions();
        options.AddArgument("--inprivate");
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        return new EdgeDriver(options);
    }
}
