
using NUnit.Framework;
using Reqnroll;
using Reqnroll.Assist;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.Support;

namespace SauceDemo.Tests.StepDefinitions;

[Binding]
public sealed class CartSteps
{
    private readonly PlaywrightContext _playwrightContext;

    public CartSteps(PlaywrightContext playwrightContext)
    {
        _playwrightContext = playwrightContext;
    }

    private CartPage CartPage =>
        new(_playwrightContext.Page
            ?? throw new InvalidOperationException(
                "Browser page has not been initialized."));

    // Open shopping cart
    [When("I open the shopping cart")]
    public async Task WhenIOpenTheShoppingCart()
    {
        await CartPage.OpenCartAsync();
    }

    // Verify cart page
    [Then("the cart page should be displayed")]
    public async Task ThenTheCartPageShouldBeDisplayed()
    {
        Assert.That(
            await CartPage.GetPageTitleAsync(),
            Is.EqualTo("Your Cart"));

        Assert.That(
            await CartPage.IsCartDisplayedAsync(),
            Is.True);
    }

    // Verify a product exists in cart
    [Then("the cart should contain {string}")]
    public async Task ThenTheCartShouldContain(string productName)
    {
        var productNames = await CartPage.GetCartProductNamesAsync();

        Assert.That(
            productNames,
            Does.Contain(productName));
    }

    // Verify product details
    [Then("the cart product should display its name, description, price and quantity")]
    public async Task ThenTheCartProductShouldDisplayItsDetails()
    {
        var products = await CartPage.GetCartProductNamesAsync();

        Assert.That(products, Is.Not.Empty);

        foreach (var productName in products)
        {
            var details = await CartPage.GetProductDetailsAsync(productName);

            Assert.Multiple(() =>
            {
                Assert.That(details.Name, Is.Not.Empty);
                Assert.That(details.Description, Is.Not.Empty);
                Assert.That(details.Price, Is.Not.Empty);
                Assert.That(details.Quantity, Is.EqualTo("1"));
            });
        }
    }

    // Verify multiple products
    [Then("the cart should contain the following products")]
    public async Task ThenTheCartShouldContainTheFollowingProducts(
        DataTable dataTable)
    {
        var expectedProducts = dataTable
            .CreateSet<CartProductData>()
            .Select(x => x.ProductName)
            .ToArray();

        var actualProducts = await CartPage.GetCartProductNamesAsync();

        Assert.That(
            actualProducts,
            Is.EquivalentTo(expectedProducts));
    }

    // Remove one product
    [When("I remove {string} from the shopping cart")]
    public async Task WhenIRemoveProductFromShoppingCart(string productName)
    {
        await CartPage.RemoveProductAsync(productName);
    }

    // Remove multiple products
    [When("I remove multiple products from the shopping cart")]
    public async Task WhenIRemoveMultipleProductsFromShoppingCart(
        DataTable dataTable)
    {
        var products = dataTable.CreateSet<CartProductData>();

        foreach (var product in products)
        {
            await CartPage.RemoveProductAsync(product.ProductName);
        }
    }

    // Verify empty cart
    [Then("the cart should be empty")]
    public async Task ThenTheCartShouldBeEmpty()
    {
        Assert.That(
            await CartPage.GetCartProductCountAsync(),
            Is.Zero);
    }

    // Continue shopping
    [When("I continue shopping")]
    public async Task WhenIContinueShopping()
    {
        await CartPage.ContinueShoppingAsync();
    }

    // Checkout button

    [Then("the checkout button should be displayed and enabled")]
    public async Task ThenTheCheckoutButtonShouldBeDisplayedAndEnabled()
    {
        var isDisplayed = await CartPage.IsCheckoutButtonDisplayedAsync();
        var isEnabled = await CartPage.IsCheckoutButtonEnabledAsync();

        Assert.Multiple(() =>
        {
            Assert.That(isDisplayed, Is.True);
            Assert.That(isEnabled, Is.True);
        });
    }
}

// Data table model
public class CartProductData
{
    public string ProductName { get; set; } = string.Empty;
}
