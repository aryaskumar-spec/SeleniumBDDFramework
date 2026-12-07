namespace SeleniumBDDFramework.Pages;

/// <summary>Products / inventory page shown after login.</summary>
public class HomePage
{
    private readonly IWebDriver _driver;
    private readonly WaitHelper _wait;

    private static readonly By PageTitle     = By.ClassName("title");
    private static readonly By ProductNames  = By.ClassName("inventory_item_name");
    private static readonly By SortDropdown  = By.CssSelector("[data-test='product-sort-container']");
    private static readonly By CartBadge     = By.ClassName("shopping_cart_badge");

    public HomePage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WaitHelper(driver, ConfigurationReader.Settings.ExplicitWaitSeconds);
    }

    public bool IsLoaded() =>
        _wait.WaitForUrlContains("inventory") &&
        _wait.WaitForVisible(PageTitle).Text.Equals("Products", StringComparison.OrdinalIgnoreCase);

    public List<string> GetProductNames() =>
        _wait.WaitForAllVisible(ProductNames).Select(e => e.Text).ToList();

    public bool IsProductListed(string productName) =>
        GetProductNames().Any(n => n.Equals(productName, StringComparison.OrdinalIgnoreCase));

    public void SortBy(string optionText)
    {
        var select = new SelectElement(_wait.WaitForClickable(SortDropdown));
        select.SelectByText(optionText);
    }

    public void AddToCart(string productName)
    {
        var id = "add-to-cart-" + productName.ToLowerInvariant().Replace(' ', '-');
        _wait.WaitForClickable(By.Id(id)).Click();
    }

    public int GetCartCount() =>
        int.Parse(_wait.WaitForVisible(CartBadge).Text);
}
