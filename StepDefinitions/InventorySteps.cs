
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

    public InventorySteps(PlaywrightContext playwrightContext)
    {
        _playwrightContext = playwrightContext;
    }

    private InventoryPage InventoryPage =>
        new(_playwrightContext.Page
            ?? throw new InvalidOperationException(
                "Browser page has not been initialized."));

    private IReadOnlyList<ProductDetails>? _productDetails;

    // Inventory page
    [Then("the inventory page should be displayed")]
    public async Task ThenTheInventoryPageShouldBeDisplayed()
    {
        Assert.That(
            await InventoryPage.GetPageTitleAsync(),
            Is.EqualTo("Products"));

        Assert.That(
            await InventoryPage.IsInventoryDisplayedAsync(),
            Is.True);
    }

    // Product count
    [Then("the inventory should display {int} products")]
    public async Task ThenTheInventoryShouldDisplayProducts(int expectedCount)
    {
        Assert.That(
            await InventoryPage.GetProductCountAsync(),
            Is.EqualTo(expectedCount));
    }

    // Retrieve all product details
    [When("I retrieve all inventory product details")]
    public async Task WhenIRetrieveAllInventoryProductDetails()
    {
        _productDetails = await InventoryPage.GetAllProductDetailsAsync();
    }

    // Validate all product details
    [Then("all products should have a name, description, price and image")]
    public Task ThenAllProductsShouldHaveTheirDetails()
    {
        Assert.That(_productDetails, Is.Not.Null);
        Assert.That(_productDetails, Is.Not.Empty);

        foreach (var product in _productDetails!)
        {
            Assert.Multiple(() =>
            {
                Assert.That(
                    product.Name,
                    Is.Not.Empty,
                    "Product name should not be empty.");

                Assert.That(
                    product.Description,
                    Is.Not.Empty,
                    $"Description is missing for {product.Name}.");

                Assert.That(
                    product.Price,
                    Is.Not.Empty,
                    $"Price is missing for {product.Name}.");

                Assert.That(
                    product.ImageSource,
                    Is.Not.Empty,
                    $"Image source is missing for {product.Name}.");

                Assert.That(
                    product.IsImageLoaded,
                    Is.True,
                    $"Image failed to load for {product.Name}.");
            });
        }

        return Task.CompletedTask;
    }

    // Sorting
    [When("I sort products by {string}")]
    public async Task WhenISortProductsBy(string sortOption)
    {
        await InventoryPage.SortProductsAsync(sortOption);
    }

    [Then("the products should be sorted by {string}")]
    public async Task ThenTheProductsShouldBeSortedBy(string sortOption)
    {
        if (sortOption == "Name (A to Z)" ||
            sortOption == "Name (Z to A)")
        {
            var actualNames = await InventoryPage.GetProductNamesAsync();

            var expectedNames = sortOption == "Name (A to Z)"
                ? actualNames.OrderBy(
                    x => x,
                    StringComparer.OrdinalIgnoreCase).ToArray()
                : actualNames.OrderByDescending(
                    x => x,
                    StringComparer.OrdinalIgnoreCase).ToArray();

            Assert.That(actualNames, Is.EqualTo(expectedNames));
        }
        else
        {
            var actualPrices = await InventoryPage.GetProductPricesAsync();

            var numericPrices = actualPrices
                .Select(x => decimal.Parse(
                    x.Replace("$", "").Trim(),
                    CultureInfo.InvariantCulture))
                .ToArray();

            var expectedPrices = sortOption == "Price (low to high)"
                ? numericPrices.OrderBy(x => x).ToArray()
                : numericPrices.OrderByDescending(x => x).ToArray();

            Assert.That(numericPrices, Is.EqualTo(expectedPrices));
        }
    }

    // Add one product
    [When("I add {string} to the cart")]
    public async Task WhenIAddProductToCart(string productName)
    {
        await InventoryPage.AddProductToCartAsync(productName);
    }

    // Remove one product
    [When("I remove {string} from the cart")]
    public async Task WhenIRemoveProductFromCart(string productName)
    {
        await InventoryPage.RemoveProductFromCartAsync(productName);
    }

    // Add multiple products using data table
    [When("I add multiple products to the cart")]
    public async Task WhenIAddMultipleProductsToTheCart(DataTable dataTable)
    {
        var products = dataTable.CreateSet<ProductData>();

        foreach (var product in products)
        {
            await InventoryPage.AddProductToCartAsync(product.ProductName);
        }
    }

    // Remove multiple products using data table
    [When("I remove multiple products from the cart")]
    public async Task WhenIRemoveMultipleProductsFromTheCart(DataTable dataTable)
    {
        var products = dataTable.CreateSet<ProductData>();

        foreach (var product in products)
        {
            await InventoryPage.RemoveProductFromCartAsync(product.ProductName);
        }
    }

    // Cart badge
    [Then("the cart badge should display {string}")]
    public async Task ThenTheCartBadgeShouldDisplay(string expectedCount)
    {
        Assert.That(
            await InventoryPage.GetCartBadgeCountAsync(),
            Is.EqualTo(expectedCount));
    }

    [Then("the cart badge should not be displayed")]
    public async Task ThenTheCartBadgeShouldNotBeDisplayed()
    {
        Assert.That(
            await InventoryPage.IsCartBadgeDisplayedAsync(),
            Is.False);
    }
}

public class ProductData
{
    public string ProductName { get; set; } = string.Empty;
}
