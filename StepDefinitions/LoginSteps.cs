using SeleniumBDDFramework.Pages;

namespace SeleniumBDDFramework.StepDefinitions;

[Binding]
public class LoginSteps
{
    private readonly LoginPage _loginPage;
    private readonly HomePage _homePage;

    public LoginSteps(IWebDriver driver)
    {
        _loginPage = new LoginPage(driver);
        _homePage = new HomePage(driver);
    }

    [Given("the user is on the login page")]
    public void GivenTheUserIsOnTheLoginPage() => _loginPage.Open();

    [Given("the user is logged in as a valid user")]
    public void GivenTheUserIsLoggedInAsAValidUser()
    {
        var user = TestDataReader.GetUser("validUser");
        _loginPage.Open();
        _loginPage.Login(user.Username, user.Password);
        Assert.That(_homePage.IsLoaded(), Is.True, "Products page was not displayed after login");
    }

    [When("the user logs in with {string} credentials from test data")]
    public void WhenTheUserLogsInWithCredentialsFromTestData(string userKey)
    {
        var user = TestDataReader.GetUser(userKey);
        _loginPage.Login(user.Username, user.Password);
    }

    [Then("the products page should be displayed")]
    public void ThenTheProductsPageShouldBeDisplayed() =>
        Assert.That(_homePage.IsLoaded(), Is.True);

    [Then("the error message {string} should be displayed")]
    public void ThenTheErrorMessageShouldBeDisplayed(string expected) =>
        Assert.That(_loginPage.GetErrorMessage(), Is.EqualTo(expected));
}
