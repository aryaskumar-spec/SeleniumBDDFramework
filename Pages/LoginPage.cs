namespace SeleniumBDDFramework.Pages;

public class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly WaitHelper _wait;

    private static readonly By UsernameInput = By.Id("user-name");
    private static readonly By PasswordInput = By.Id("password");
    private static readonly By LoginButton   = By.Id("login-button");
    private static readonly By ErrorMessage  = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WaitHelper(driver, ConfigurationReader.Settings.ExplicitWaitSeconds);
    }

    public void Open() => _driver.Navigate().GoToUrl(ConfigurationReader.Settings.BaseUrl);

    public void Login(string username, string password)
    {
        _wait.WaitForVisible(UsernameInput).SendKeys(username);
        _driver.FindElement(PasswordInput).SendKeys(password);
        _wait.WaitForClickable(LoginButton).Click();
    }

    public string GetErrorMessage() => _wait.WaitForVisible(ErrorMessage).Text;
}
