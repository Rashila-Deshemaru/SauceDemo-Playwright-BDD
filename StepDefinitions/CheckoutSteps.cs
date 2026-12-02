
using NUnit.Framework;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.Support;

namespace SauceDemo.Tests.StepDefinitions;

[Binding]
public class CheckoutSteps
{
    private readonly PlaywrightContext _context;

    private CheckoutPage CheckoutPage =>
        new CheckoutPage(_context.Page!);

    public CheckoutSteps(PlaywrightContext context)
    {
        _context = context;
    }

    [When("I proceed to checkout")]
    public async Task WhenIProceedToCheckout()
    {
        await CheckoutPage.ProceedToCheckoutAsync();
    }

    [Then("the checkout information page should be displayed")]
    public async Task ThenCheckoutInformationPageShouldBeDisplayed()
    {
        Assert.That(
            await CheckoutPage.IsCheckoutInformationDisplayedAsync(),
            Is.True);
    }

    [When("I enter checkout information {string} {string} {string}")]
    public async Task WhenIEnterCheckoutInformation(
        string firstName,
        string lastName,
        string postalCode)
    {
        await CheckoutPage.EnterCheckoutInformationAsync(
            firstName,
            lastName,
            postalCode);
    }

    [When("I continue to the order overview")]
    public async Task WhenIContinueToTheOrderOverview()
    {
        await CheckoutPage.ContinueToOverviewAsync();
    }

    [Then("the order overview page should be displayed")]
    public async Task ThenOrderOverviewPageShouldBeDisplayed()
    {
        Assert.That(
            await CheckoutPage.IsOrderOverviewDisplayedAsync(),
            Is.True);
    }

    [Then("the order overview should contain {string}")]
    public async Task ThenOrderOverviewShouldContain(string productName)
    {
        var products = await CheckoutPage.GetOverviewProductNamesAsync();

        Assert.That(products, Does.Contain(productName));
    }

    [Then("the order overview should contain {int} products")]
    public async Task ThenOrderOverviewShouldContainProducts(int expectedCount)
    {
        var actualCount = await CheckoutPage.GetOverviewProductCountAsync();

        Assert.That(actualCount, Is.EqualTo(expectedCount));
    }

    [Then("the order summary should display item total, tax and total")]
    public async Task ThenOrderSummaryShouldDisplayAllAmounts()
    {
        Assert.That(
            await CheckoutPage.IsOrderSummaryDisplayedAsync(),
            Is.True);
    }

    [When("I finish the checkout")]
    public async Task WhenIFinishTheCheckout()
    {
        await CheckoutPage.FinishCheckoutAsync();
    }

    [Then("the order confirmation should be displayed")]
    public async Task ThenOrderConfirmationShouldBeDisplayed()
    {
        Assert.That(
            await CheckoutPage.IsOrderConfirmationDisplayedAsync(),
            Is.True);

        Assert.That(
            await CheckoutPage.GetConfirmationMessageAsync(),
            Is.EqualTo("Thank you for your order!"));
    }

    [Then("the checkout error message should be {string}")]
    public async Task ThenCheckoutErrorMessageShouldBe(string expectedError)
    {
        var actualError =
            await CheckoutPage.GetCheckoutErrorMessageAsync();

        Assert.That(actualError, Is.EqualTo(expectedError));
    }

    [When("I cancel checkout information")]
    public async Task WhenICancelCheckoutInformation()
    {
        await CheckoutPage.CancelCheckoutInformationAsync();
    }

    [When("I cancel the order overview")]
    public async Task WhenICancelTheOrderOverview()
    {
        await CheckoutPage.CancelOrderOverviewAsync();
    }

    [Then("I should be redirected to the cart page")]
    public void ThenIShouldBeRedirectedToTheCartPage()
    {
        Assert.That(
            CheckoutPage.GetCurrentUrl(),
            Does.Contain("/cart.html"));
    }

    [Then("the order summary should display zero amounts")]
    public async Task ThenOrderSummaryShouldDisplayZeroAmounts()
    {
        var itemTotal = await CheckoutPage.GetItemTotalAsync();
        var tax = await CheckoutPage.GetTaxAsync();
        var total = await CheckoutPage.GetTotalAsync();

        Assert.Multiple(() =>
        {
            Assert.That(itemTotal, Does.Contain("$0"));
            Assert.That(tax, Does.Contain("$0.00"));
            Assert.That(total, Does.Contain("$0.00"));
        });
    }

    [Then("the finish checkout button should be enabled")]
    public async Task ThenFinishCheckoutButtonShouldBeEnabled()
    {
        Assert.That(
            await CheckoutPage.IsFinishButtonEnabledAsync(),
            Is.True);
    }
}
