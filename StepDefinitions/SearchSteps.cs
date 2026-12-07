using SeleniumBDDFramework.Pages;

namespace SeleniumBDDFramework.StepDefinitions;

[Binding]
public class SearchSteps
{
    private readonly HomePage _homePage;

    public SearchSteps(IWebDriver driver) => _homePage = new HomePage(driver);

    [Then("the product {string} should be listed")]
    public void ThenTheProductShouldBeListed(string product) =>
        Assert.That(_homePage.IsProductListed(product), Is.True, $"'{product}' was not found");

    [When("the user sorts products by {string}")]
    public void WhenTheUserSortsProductsBy(string option) => _homePage.SortBy(option);

    [Then("the first product should be {string}")]
    public void ThenTheFirstProductShouldBe(string expected) =>
        Assert.That(_homePage.GetProductNames().First(), Is.EqualTo(expected));
}
