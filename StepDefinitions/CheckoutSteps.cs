using SeleniumBDDFramework.Pages;

namespace SeleniumBDDFramework.StepDefinitions;

[Binding]
public class CheckoutSteps
{
    private readonly HomePage _homePage;
    private readonly CheckoutPage _checkoutPage;

    public CheckoutSteps(IWebDriver driver)
    {
        _homePage = new HomePage(driver);
        _checkoutPage = new CheckoutPage(driver);
    }

    [When("the user adds {string} to the cart")]
    public void WhenTheUserAddsToTheCart(string product)
    {
        _homePage.AddToCart(product);
        Assert.That(_homePage.GetCartCount(), Is.GreaterThan(0));
    }

    [When("the user proceeds to checkout with first name {string}, last name {string} and postal code {string}")]
    public void WhenTheUserProceedsToCheckout(string first, string last, string postalCode)
    {
        _checkoutPage.OpenCart();
        _checkoutPage.StartCheckout();
        _checkoutPage.EnterCustomerInfo(first, last, postalCode);
    }

    [When("the user finishes the order")]
    public void WhenTheUserFinishesTheOrder() => _checkoutPage.FinishOrder();

    [Then("the order confirmation {string} should be displayed")]
    public void ThenTheOrderConfirmationShouldBeDisplayed(string expected) =>
        Assert.That(_checkoutPage.GetConfirmationMessage(), Is.EqualTo(expected));
}
