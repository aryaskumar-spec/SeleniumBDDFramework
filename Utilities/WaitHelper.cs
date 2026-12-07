namespace SeleniumBDDFramework.Utilities;

public class WaitHelper
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public WaitHelper(IWebDriver driver, int timeoutSeconds = 10)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds))
        {
            PollingInterval = TimeSpan.FromMilliseconds(250)
        };
        _wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    public IWebElement WaitForVisible(By locator) =>
        _wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null;
        })!;

    public IWebElement WaitForClickable(By locator) =>
        _wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed && el.Enabled ? el : null;
        })!;

    public bool WaitForUrlContains(string fragment) =>
        _wait.Until(d => d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));

    public bool WaitForTextPresent(By locator, string text) =>
        _wait.Until(d => d.FindElement(locator).Text.Contains(text, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<IWebElement> WaitForAllVisible(By locator) =>
        _wait.Until(d =>
        {
            var els = d.FindElements(locator);
            return els.Count > 0 && els.All(e => e.Displayed) ? els : null;
        })!;
}
