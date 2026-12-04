
using NUnit.Framework;
using Reqnroll;
using Reqnroll.Assist;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.Support;
using System.Globalization;

namespace SauceDemo.Tests.StepDefinitions;

[Binding]
public sealed class InventorySteps
{
    private readonly PlaywrightContext _playwrightContext;
    private IReadOnlyList<ProductDetails>? _productDetails;

    // Receives the scenario browser context for inventory and login page interactions.
    public InventorySteps(PlaywrightContext playwrightContext)
    {
        _playwrightContext = playwrightContext;
    }

    // Creates the inventory page object using the active scenario page.
    private InventoryPage InventoryPage =>
        new(_playwrightContext.Page
            ?? throw new InvalidOperationException("Browser page has not been initialized."));

    // Creates the login page object for verifying redirects to the login screen.
    private LoginPage LoginPage =>
        new(_playwrightContext.Page
            ?? throw new InvalidOperationException("Browser page has not been initialized."));

    [Then("the inventory page should be displayed")]
    public async Task ThenTheInventoryPageShouldBeDisplayed()
    {
        Assert.That(await InventoryPage.GetPageTitleAsync(), Is.EqualTo("Products"));
        Assert.That(await InventoryPage.IsInventoryDisplayedAsync(), Is.True);
    }

    [Then("the inventory should display {int} products")]
    public async Task ThenTheInventoryShouldDisplayProducts(int expectedCount)
    {
        Assert.That(await InventoryPage.GetProductCountAsync(), Is.EqualTo(expectedCount));
    }

    [When("I retrieve all inventory product details")]
    public async Task WhenIRetrieveAllInventoryProductDetails()
    {
        _productDetails = await InventoryPage.GetAllProductDetailsAsync();
    }

    [Then("all products should have a name, description, price and image")]
    public Task ThenAllProductsShouldHaveTheirDetails()
    {
        Assert.That(_productDetails, Is.Not.Null);
        Assert.That(_productDetails, Is.Not.Empty);

        foreach (var product in _productDetails!)
        {
            Assert.Multiple(() =>
            {
                Assert.That(product.Name, Is.Not.Empty, "Product name should not be empty.");
                Assert.That(product.Description, Is.Not.Empty, $"Description is missing for {product.Name}.");
                Assert.That(product.Price, Is.Not.Empty, $"Price is missing for {product.Name}.");
                Assert.That(product.ImageSource, Is.Not.Empty, $"Image source is missing for {product.Name}.");
                Assert.That(product.IsImageLoaded, Is.True, $"Image failed to load for {product.Name}.");
            });
        }

        return Task.CompletedTask;
    }

    [When("I sort products by {string}")]
    public async Task WhenISortProductsBy(string sortOption)
    {
        await InventoryPage.SortProductsAsync(sortOption);
    }

    [Then("the products should be sorted by {string}")]
    public async Task ThenTheProductsShouldBeSortedBy(string sortOption)
    {
        if (sortOption == "Name (A to Z)" || sortOption == "Name (Z to A)")
        {
            var actualNames = await InventoryPage.GetProductNamesAsync();

            var expectedNames = sortOption == "Name (A to Z)"
                ? actualNames.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToArray()
                : actualNames.OrderByDescending(x => x, StringComparer.OrdinalIgnoreCase).ToArray();

            Assert.That(actualNames, Is.EqualTo(expectedNames));
        }
        else
        {
            var actualPrices = await InventoryPage.GetProductPricesAsync();

            var numericPrices = actualPrices
                .Select(price => decimal.Parse(
                    price.Replace("$", "").Trim(),
                    CultureInfo.InvariantCulture))
                .ToArray();

            var expectedPrices = sortOption == "Price (low to high)"
                ? numericPrices.OrderBy(price => price).ToArray()
                : numericPrices.OrderByDescending(price => price).ToArray();

            Assert.That(numericPrices, Is.EqualTo(expectedPrices));
        }
    }

    [When("I add {string} to the cart")]
    public async Task WhenIAddProductToCart(string productName)
    {
        await InventoryPage.AddProductToCartAsync(productName);
    }

    [When("I remove {string} from the cart")]
    public async Task WhenIRemoveProductFromCart(string productName)
    {
        await InventoryPage.RemoveProductFromCartAsync(productName);
    }

    [When("I add multiple products to the cart")]
    public async Task WhenIAddMultipleProductsToTheCart(DataTable dataTable)
    {
        var products = dataTable.CreateSet<ProductData>();

        foreach (var product in products)
        {
            await InventoryPage.AddProductToCartAsync(product.ProductName);
        }
    }

    [When("I remove multiple products from the cart")]
    public async Task WhenIRemoveMultipleProductsFromTheCart(DataTable dataTable)
    {
        var products = dataTable.CreateSet<ProductData>();

        foreach (var product in products)
        {
            await InventoryPage.RemoveProductFromCartAsync(product.ProductName);
        }
    }

    [Then("the cart badge should display {string}")]
    public async Task ThenTheCartBadgeShouldDisplay(string expectedCount)
    {
        Assert.That(await InventoryPage.GetCartBadgeCountAsync(), Is.EqualTo(expectedCount));
    }

    [Then("the cart badge should not be displayed")]
    public async Task ThenTheCartBadgeShouldNotBeDisplayed()
    {
        Assert.That(await InventoryPage.IsCartBadgeDisplayedAsync(), Is.False);
    }

    [When("I open the inventory menu")]
    public async Task WhenIOpenTheInventoryMenu()
    {
        await InventoryPage.OpenMenuAsync();
    }

    [Then("the inventory menu should display the standard options")]
    public async Task ThenTheInventoryMenuShouldDisplayStandardOptions()
    {
        var actualOptions = await InventoryPage.GetMenuOptionsAsync();

        var expectedOptions = new[]
        {
            "All Items",
            "Dynamic Catalog",
            "About",
            "Logout",
            "Reset App State"
        };

        Assert.That(
            actualOptions,
            Is.EqualTo(expectedOptions),
            "The inventory menu should display all standard options in order.");
    }

    [When("I close the inventory menu")]
    public async Task WhenICloseTheInventoryMenu()
    {
        await InventoryPage.CloseMenuAsync();
    }

  
    [Then("the inventory menu should be closed")]
    public async Task ThenTheInventoryMenuShouldBeClosed()
    {
        Assert.That(await InventoryPage.IsMenuDisplayedAsync(), Is.False);
    }

    [Given("I am not logged in")]
    public void GivenIAmNotLoggedIn()
    {
    }

    [When("I navigate directly to the inventory page")]
    public async Task WhenINavigateDirectlyToTheInventoryPage()
    {
        await InventoryPage.NavigateDirectlyToInventoryAsync();
    }

    [Then("I should be redirected to the login page")]
    public async Task ThenIShouldBeRedirectedToTheLoginPage()
    {
        var page = _playwrightContext.Page!;

        await Microsoft.Playwright.Assertions.Expect(page).ToHaveURLAsync(
            new System.Text.RegularExpressions.Regex(".*saucedemo.com/?$"));
    }

    [Then("the login page should be displayed")]
    public async Task ThenTheLoginPageShouldBeDisplayed()
    {
        Assert.That(await LoginPage.IsLoginFormDisplayedAsync(), Is.True);
    }

    [When("I select the Spinner page")]
    public async Task WhenISelectTheSpinnerPage()
    {
        await InventoryPage.SelectSpinnerPageAsync();
    }

    [Then("the page heading should be {string}")]
    public async Task ThenThePageHeadingShouldBe(string expectedHeading)
    {
        var actualHeading = await InventoryPage.GetPageTitleAsync();

        Assert.That(actualHeading, Is.EqualTo(expectedHeading));
    }

    [Then("the current URL should contain {string}")]
    public void ThenTheCurrentUrlShouldContain(string expectedUrl)
    {
        Assert.That(InventoryPage.GetCurrentUrl(), Does.Contain(expectedUrl));
    }
}

// Represents a product name supplied through an inventory feature data table.
public class ProductData
{
    // Stores the product name used by the inventory data-table steps.
    public string ProductName { get; set; } = string.Empty;
}
