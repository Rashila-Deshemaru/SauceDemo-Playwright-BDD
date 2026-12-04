
using NUnit.Framework;
using Reqnroll;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.Support;
using System.IO;
using System.Text;

namespace SauceDemo.Tests.StepDefinitions;

[Binding]
public sealed class CheckoutSteps
{
    private readonly PlaywrightContext _context;
    private string? _downloadedPdfPath;

    // Receives the scenario browser context for checkout page interactions.
    public CheckoutSteps(PlaywrightContext context)
    {
        _context = context;
    }

    // Creates the checkout page object using the active scenario page.
    private CheckoutPage CheckoutPage =>
        new(_context.Page
            ?? throw new InvalidOperationException("Browser page has not been initialized."));

    [When("I proceed to checkout")]
    public async Task WhenIProceedToCheckout()
    {
        await CheckoutPage.ProceedToCheckoutAsync();
    }

    [Then("the checkout information page should be displayed")]
    public async Task ThenCheckoutInformationPageShouldBeDisplayed()
    {
        Assert.That(await CheckoutPage.IsCheckoutInformationDisplayedAsync(), Is.True);
    }

    [When("I enter checkout information {string} {string} {string}")]
    public async Task WhenIEnterCheckoutInformation(string firstName, string lastName, string postalCode)
    {
        await CheckoutPage.EnterCheckoutInformationAsync(firstName, lastName, postalCode);
    }

    [When("I continue to the order overview")]
    public async Task WhenIContinueToTheOrderOverview()
    {
        await CheckoutPage.ContinueToOverviewAsync();
    }

    [Then("the order overview page should be displayed")]
    public async Task ThenOrderOverviewPageShouldBeDisplayed()
    {
        Assert.That(await CheckoutPage.IsOrderOverviewDisplayedAsync(), Is.True);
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
        Assert.That(await CheckoutPage.IsOrderSummaryDisplayedAsync(), Is.True);
    }

    [Then("the order calculations should be correct")]
    public async Task ThenTheOrderCalculationsShouldBeCorrect()
    {
        var productPrices = await CheckoutPage.GetOverviewProductPricesAsync();
        var amounts = await CheckoutPage.GetOrderAmountsAsync();

        var expectedItemTotal = productPrices.Sum();

        // SauceDemo calculates tax at 8% and rounds the result to two decimal places.
        var expectedTax = Math.Round(
            expectedItemTotal * 0.08m,
            2,
            MidpointRounding.AwayFromZero);

        var expectedTotal = expectedItemTotal + expectedTax;

        Assert.Multiple(() =>
        {
            Assert.That(
                amounts.ItemTotal,
                Is.EqualTo(expectedItemTotal),
                "Displayed item total should equal the sum of product prices.");

            Assert.That(
                amounts.Tax,
                Is.EqualTo(expectedTax),
                "Displayed tax should equal 8% of the item total.");

            Assert.That(
                amounts.Total,
                Is.EqualTo(expectedTotal),
                "Displayed final total should equal item total plus tax.");
        });
    }

    [When("I finish the checkout")]
    public async Task WhenIFinishTheCheckout()
    {
        await CheckoutPage.FinishCheckoutAsync();
    }

    [Then("the order confirmation should be displayed")]
    public async Task ThenOrderConfirmationShouldBeDisplayed()
    {
        Assert.That(await CheckoutPage.IsOrderConfirmationDisplayedAsync(), Is.True);

        Assert.That(
            await CheckoutPage.GetConfirmationMessageAsync(),
            Is.EqualTo("Thank you for your order!"));
    }

    [Then("the checkout error message should be {string}")]
    public async Task ThenCheckoutErrorMessageShouldBe(string expectedError)
    {
        var actualError = await CheckoutPage.GetCheckoutErrorMessageAsync();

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
        Assert.That(CheckoutPage.GetCurrentUrl(), Does.Contain("/cart.html"));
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
        Assert.That(await CheckoutPage.IsFinishButtonEnabledAsync(), Is.True);
    }

    [When("I download the order confirmation PDF")]
    public async Task WhenIDownloadTheOrderConfirmationPdf()
    {
        // Saves the downloaded PDF in the project's Downloads folder.
        var downloadDirectory = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../Downloads"));

        _downloadedPdfPath =
            await CheckoutPage.DownloadOrderConfirmationPdfAsync(downloadDirectory);

        Console.WriteLine($"PDF saved at: {_downloadedPdfPath}");
    }
    
    // Verifies that the downloaded PDF exists and is not empty.
    [Then("the order confirmation PDF should be downloaded successfully")]
    public void ThenTheOrderConfirmationPdfShouldBeDownloadedSuccessfully()
    {
     
        Assert.That(_downloadedPdfPath, Is.Not.Null.And.Not.Empty,
            "PDF download path was not recorded.");   // Ensures the download method returned a valid file path.
        var filePath = _downloadedPdfPath!;        // Stores the validated file path for verification.     
        Assert.That(File.Exists(filePath), Is.True,
            "PDF file was not found in the Downloads folder.");  // Verifies that the downloaded file exists.    
        Assert.That(new FileInfo(filePath).Length, Is.GreaterThan(0),
            "Downloaded PDF file is empty.");  // Verifies that the downloaded file contains data.
    }

}
