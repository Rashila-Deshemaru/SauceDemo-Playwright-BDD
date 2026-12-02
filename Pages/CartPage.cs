
using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class CartPage : BasePage
{
    public CartPage(IPage page) : base(page)
    {
    }

    // Locators
    private ILocator ShoppingCartIcon =>
        Page.Locator(".shopping_cart_link");

    private ILocator PageTitle =>
        Page.Locator(".title");

    private ILocator CartContainer =>
        Page.Locator(".cart_list");

    private ILocator CartItems =>
        Page.Locator(".cart_item");

    private ILocator ContinueShoppingButton =>
        Page.Locator("[data-test='continue-shopping']");

    private ILocator CheckoutButton =>
        Page.Locator("[data-test='checkout']");

    // Navigate to cart
    public async Task OpenCartAsync()
    {
        await ShoppingCartIcon.ClickAsync();

        await Page.WaitForURLAsync(
            "**/cart.html",
            new PageWaitForURLOptions
            {
                Timeout = 15000
            });

        await CartContainer.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });
    }

    // Wait for cart page
    public async Task WaitForCartPageAsync()
    {
        await PageTitle.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

        await CartContainer.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });
    }

    // Cart page validation
    public async Task<string> GetPageTitleAsync()
    {
        await WaitForCartPageAsync();
        return await PageTitle.InnerTextAsync();
    }

    public async Task<bool> IsCartDisplayedAsync()
    {
        await WaitForCartPageAsync();
        return await CartContainer.IsVisibleAsync();
    }

    // Cart product count
    public async Task<int> GetCartProductCountAsync()
    {
        await WaitForCartPageAsync();
        return await CartItems.CountAsync();
    }

    // Get all cart product names
    public async Task<IReadOnlyList<string>> GetCartProductNamesAsync()
    {
        await WaitForCartPageAsync();

        return await CartItems
            .Locator(".inventory_item_name")
            .AllInnerTextsAsync();
    }

    // Get details of a cart product
    public async Task<CartProductDetails> GetProductDetailsAsync(
        string productName)
    {
        var product = GetCartProductContainer(productName);

        return new CartProductDetails
        {
            Name = await product.Locator(".inventory_item_name").InnerTextAsync(),
            Description = await product.Locator(".inventory_item_desc").InnerTextAsync(),
            Price = await product.Locator(".inventory_item_price").InnerTextAsync(),
            Quantity = await product.Locator(".cart_quantity").InnerTextAsync()
        };
    }

    // Find a product in the cart
    private ILocator GetCartProductContainer(string productName)
    {
        return CartItems.Filter(
            new LocatorFilterOptions
            {
                Has = Page.GetByText(
                    productName,
                    new PageGetByTextOptions
                    {
                        Exact = true
                    })
            });
    }

    // Remove one product
    public async Task RemoveProductAsync(string productName)
    {
        var product = GetCartProductContainer(productName);

        await product.GetByRole(
            AriaRole.Button,
            new LocatorGetByRoleOptions
            {
                Name = "Remove",
                Exact = true
            }).ClickAsync();
    }

    // Continue shopping
    public async Task ContinueShoppingAsync()
    {
        await ContinueShoppingButton.ClickAsync();

        await Page.WaitForURLAsync(
            "**/inventory.html",
            new PageWaitForURLOptions
            {
                Timeout = 15000
            });
    }

    // Checkout button
    public async Task<bool> IsCheckoutButtonDisplayedAsync()
    {
        return await CheckoutButton.IsVisibleAsync();
    }

    public async Task<bool> IsCheckoutButtonEnabledAsync()
    {
        return await CheckoutButton.IsEnabledAsync();
    }
}

// Cart product model
public class CartProductDetails
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Quantity { get; set; } = string.Empty;
}
