namespace SeleniumBDDFramework.Pages;

public class CheckoutPage
{
    private readonly IWebDriver _driver;
    private readonly WaitHelper _wait;

    private static readonly By CartLink        = By.ClassName("shopping_cart_link");
    private static readonly By CheckoutButton  = By.Id("checkout");
    private static readonly By FirstName       = By.Id("first-name");
    private static readonly By LastName        = By.Id("last-name");
    private static readonly By PostalCode      = By.Id("postal-code");
    private static readonly By ContinueButton  = By.Id("continue");
    private static readonly By FinishButton    = By.Id("finish");
    private static readonly By CompleteHeader  = By.ClassName("complete-header");

    public CheckoutPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WaitHelper(driver, ConfigurationReader.Settings.ExplicitWaitSeconds);
    }

    public void OpenCart() => _wait.WaitForClickable(CartLink).Click();

    public void StartCheckout() => _wait.WaitForClickable(CheckoutButton).Click();

    public void EnterCustomerInfo(string first, string last, string postalCode)
    {
        _wait.WaitForVisible(FirstName).SendKeys(first);
        _driver.FindElement(LastName).SendKeys(last);
        _driver.FindElement(PostalCode).SendKeys(postalCode);
        _wait.WaitForClickable(ContinueButton).Click();
    }

    public void FinishOrder() => _wait.WaitForClickable(FinishButton).Click();

    public string GetConfirmationMessage() => _wait.WaitForVisible(CompleteHeader).Text;
}
