using SeleniumBDDFramework.Drivers;

namespace SeleniumBDDFramework;

/// <summary>Plain NUnit smoke test (no Gherkin) to confirm the browser, driver and config work.</summary>
[TestFixture]
[Category("Sanity")]
public class BasicTests
{
    private IWebDriver _driver = null!;

    [SetUp]
    public void SetUp()
    {
        var s = ConfigurationReader.Settings;
        _driver = DriverFactory.Create(s.Browser, s.Headless, s.PageLoadTimeoutSeconds);
    }

    [Test]
    public void Application_HomePage_ShouldHaveExpectedTitle()
    {
        _driver.Navigate().GoToUrl(ConfigurationReader.Settings.BaseUrl);
        Assert.That(_driver.Title, Is.EqualTo("Swag Labs"));
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
