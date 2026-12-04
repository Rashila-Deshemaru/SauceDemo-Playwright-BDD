using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class CartPage : BasePage
{
    // Initializes the cart page with the active browser page.
    public CartPage(IPage page) : base(page)
    {
    }

   //locators for the cart page elements
    private ILocator ShoppingCartIcon => Page.Locator(".shopping_cart_link");
    private ILocator PageTitle => Page.Locator(".title");
    private ILocator CartContainer => Page.Locator(".cart_list");
    private ILocator CartItems => Page.Locator(".cart_item");
    private ILocator ContinueShoppingButton => Page.Locator("[data-test='continue-shopping']");
    private ILocator CheckoutButton => Page.GetByRole(AriaRole.Button, new() { Name = "Checkout" });

    // Opens the shopping cart and waits for the cart URL and contents to load.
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

    // Waits until the cart page heading and cart contents are visible before performing cart operations.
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

    // Waits for the cart page and returns its heading text.
    public async Task<string> GetPageTitleAsync()
    {
        await WaitForCartPageAsync();
        return await PageTitle.InnerTextAsync();
    }

    // Checks whether the cart contents container is displayed.
    public async Task<bool> IsCartDisplayedAsync()
    {
        await WaitForCartPageAsync();
        return await CartContainer.IsVisibleAsync();
    }

    // Returns the number of product entries currently present in the cart.
    public async Task<int> GetCartProductCountAsync()
    {
        await WaitForCartPageAsync();
        return await CartItems.CountAsync();
    }

    // Returns the names of all products currently displayed in the cart.
    public async Task<IReadOnlyList<string>> GetCartProductNamesAsync()
    {
        await WaitForCartPageAsync();

        return await CartItems
            .Locator(".inventory_item_name")
            .AllInnerTextsAsync();
    }

    // Collects the name, description, price, and quantity of a specific product in the cart.
    public async Task<CartProductDetails> GetProductDetailsAsync(string productName)
    {
        await WaitForCartPageAsync();

        var product = GetCartProductContainer(productName);

        return new CartProductDetails
        {
            Name = await product.Locator(".inventory_item_name").InnerTextAsync(),
            Description = await product.Locator(".inventory_item_desc").InnerTextAsync(),
            Price = await product.Locator(".inventory_item_price").InnerTextAsync(),
            Quantity = await product.Locator(".cart_quantity").InnerTextAsync()
        };
    }

    // Finds a cart product by matching its exact visible name within the cart item collection.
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

    // Finds the requested cart product and clicks its Remove button using its accessible role.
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

    // Returns to the inventory page and waits for the expected URL after clicking Continue Shopping.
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

    // Checks whether the Checkout button is visible on the cart page.
    public async Task<bool> IsCheckoutButtonDisplayedAsync()
    {
        return await CheckoutButton.IsVisibleAsync();
    }

    // Checks whether the Checkout button is enabled and can be clicked.
    public async Task<bool> IsCheckoutButtonEnabledAsync()
    {
        return await CheckoutButton.IsEnabledAsync();
    }
}

// Holds the details of an individual product displayed in the shopping cart.
public class CartProductDetails
{
    // Stores the product's displayed name.
    public string Name { get; set; } = string.Empty;

    // Stores the product's displayed description.
    public string Description { get; set; } = string.Empty;

    // Stores the product's displayed price.
    public string Price { get; set; } = string.Empty;

    // Stores the quantity of the product in the cart.
    public string Quantity { get; set; } = string.Empty;
}