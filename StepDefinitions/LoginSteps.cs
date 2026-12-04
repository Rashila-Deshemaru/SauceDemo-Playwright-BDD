
using NUnit.Framework;
using Reqnroll;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.Support;

namespace SauceDemo.Tests.StepDefinitions;

[Binding]
public sealed class SauceDemoLoginSteps
{
    private readonly PlaywrightContext _playwrightContext;

    // Receives the scenario browser context so login steps can access the shared page.
    public SauceDemoLoginSteps(PlaywrightContext playwrightContext)
    {
        _playwrightContext = playwrightContext;
    }

    // Creates the login page object using the active scenario page.
    private LoginPage LoginPage =>
        new(_playwrightContext.Page
            ?? throw new InvalidOperationException("Browser page has not been initialized."));

    [Given("I open the SauceDemo login page")]
    public async Task GivenIOpenTheSauceDemoLoginPage()
    {
        await LoginPage.NavigateAsync();
    }

    [Given("I am logged in as {string} with password {string}")]
    public async Task GivenIAmLoggedInAsWithPassword(string username, string password)
    {
        await LoginPage.NavigateAsync();
        await LoginPage.LoginAsync(username, password);
    }

    [Then("the page title should be {string}")]
    public async Task ThenThePageTitleShouldBe(string expectedTitle)
    {
        var actualTitle = await LoginPage.GetPageTitleAsync();

        Assert.That(actualTitle, Is.EqualTo(expectedTitle));
    }

    [Then("the login form should be displayed")]
    public async Task ThenTheLoginFormShouldBeDisplayed()
    {
        Assert.That(
            await LoginPage.IsLoginFormDisplayedAsync(),
            Is.True,
            "The login form should display username, password and login button.");
    }

    [When("I login with username {string} and password {string}")]
    public async Task WhenILoginWithUsernameAndPassword(string username, string password)
    {
        await LoginPage.LoginAsync(username, password);
    }

    [Then("the login error message should be {string}")]
    public async Task ThenTheLoginErrorMessageShouldBe(string expectedMessage)
    {
        var actualMessage = await LoginPage.GetErrorMessageAsync();

        Assert.That(actualMessage, Is.EqualTo(expectedMessage));
    }

    [Then("I should be redirected to the inventory page")]
    public async Task ThenIShouldBeRedirectedToTheInventoryPage()
    {
        var currentUrl = await LoginPage.GetCurrentUrlAsync();

        Assert.That(
            currentUrl,
            Does.Contain("/inventory.html"),
            "User should be redirected to the inventory page after successful login.");
    }

    [When("I log out of the application")]
    public async Task WhenILogOutOfTheApplication()
    {
        await LoginPage.LogoutAsync();
    }
}
