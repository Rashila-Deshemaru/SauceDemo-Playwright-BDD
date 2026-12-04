using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class InventoryPage : BasePage
{
    // Initializes the inventory page with the active browser page.
    public InventoryPage(IPage page) : base(page)
    {
    }

    // Locators for the inventory page elements
    private ILocator PageTitle => Page.Locator(".title");
    private ILocator InventoryContainer => Page.Locator(".inventory_list");
    private ILocator ProductItems => Page.Locator(".inventory_item");
    private ILocator SortDropdown => Page.Locator("[data-test='product-sort-container']");
    private ILocator CartBadge => Page.Locator(".shopping_cart_badge");
    private ILocator MenuButton => Page.GetByRole(AriaRole.Button, new() { Name = "Open Menu" });
    private ILocator MenuContainer => Page.Locator(".bm-menu");
    private ILocator MenuCloseButton => Page.GetByRole(AriaRole.Button, new() { Name = "Close Menu" });
    private ILocator MenuOptions => Page.Locator(".bm-item-list a");
    private ILocator DynamicCatalogLink =>Page.Locator("[data-test='dynamic-catalog-sidebar-link']");
    private ILocator SpinnerLink =>Page.Locator("[data-test='dynamic-catalog-spinner-link']");
    // Waits until the inventory container and at least one product are visible before interacting with them.
    public async Task WaitForInventoryToLoadAsync()
    {
        await InventoryContainer.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

        await ProductItems.First.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });
    }

    // Returns the inventory page heading for page verification.
    public async Task<string> GetPageTitleAsync()
    {
        return await PageTitle.InnerTextAsync();
    }

    // Waits for the inventory to load and checks whether the product container is displayed.
    public async Task<bool> IsInventoryDisplayedAsync()
    {
        await WaitForInventoryToLoadAsync();
        return await InventoryContainer.IsVisibleAsync();
    }

    // Returns the total number of product cards displayed in the inventory.
    public async Task<int> GetProductCountAsync()
    {
        await WaitForInventoryToLoadAsync();
        return await ProductItems.CountAsync();
    }

    // Navigates directly to the inventory URL to test direct page access and authentication redirects.
    public async Task NavigateDirectlyToInventoryAsync()
    {
        await Page.GotoAsync($"{BaseUrl}/inventory.html");
    }

    // Opens the Dynamic Catalog menu and navigates to the Spinner page.
    public async Task SelectSpinnerPageAsync()
    {
        await OpenMenuAsync();
        await DynamicCatalogLink.ClickAsync();
        await SpinnerLink.ClickAsync();

        await Page.WaitForURLAsync("**/dynamic-catalog-spinner.html");
    }

    // Collects each product's name, description, price, image URL, and image loading status.
    public async Task<IReadOnlyList<ProductDetails>> GetAllProductDetailsAsync()
    {
        await WaitForInventoryToLoadAsync();

        var products = new List<ProductDetails>();
        var productCount = await ProductItems.CountAsync();

        for (int i = 0; i < productCount; i++)
        {
            var product = ProductItems.Nth(i);

            // Uses CSS selectors scoped to the current product card to avoid matching another product.
            var name = product.Locator(".inventory_item_name");
            var description = product.Locator(".inventory_item_desc");
            var price = product.Locator(".inventory_item_price");
            var image = product.Locator(".inventory_item_img img");

            var imageSource = await image.GetAttributeAsync("src");

            // Waits until the image is decoded and confirms that it loaded successfully.
            var imageLoaded = await image.EvaluateAsync<bool>(
                "async img => { try { await img.decode(); return img.naturalWidth > 0; } catch { return false; } }");

            products.Add(new ProductDetails
            {
                Name = await name.InnerTextAsync(),
                Description = await description.InnerTextAsync(),
                Price = await price.InnerTextAsync(),
                ImageSource = imageSource ?? string.Empty,
                IsImageLoaded = imageLoaded
            });
        }

        return products;
    }

    // Converts readable sorting options into the values expected by the application's dropdown.
    public async Task SortProductsAsync(string sortOption)
    {
        var optionValue = sortOption switch
        {
            "Name (A to Z)" => "az",
            "Name (Z to A)" => "za",
            "Price (low to high)" => "lohi",
            "Price (high to low)" => "hilo",
            _ => throw new ArgumentException(
                $"Unsupported sorting option: {sortOption}")
        };

        await SortDropdown.SelectOptionAsync(optionValue);
    }

    // Returns all product names in their current displayed order.
    public async Task<IReadOnlyList<string>> GetProductNamesAsync()
    {
        return await ProductItems
            .Locator(".inventory_item_name")
            .AllInnerTextsAsync();
    }

    // Returns all displayed product prices in their current order for sorting and comparison checks.
    public async Task<IReadOnlyList<string>> GetProductPricesAsync()
    {
        return await ProductItems
            .Locator(".inventory_item_price")
            .AllInnerTextsAsync();
    }

    // Finds a product card by matching its exact visible product name using Playwright's text locator.
    private ILocator GetProductContainer(string productName)
    {
        return ProductItems.Filter(
            new LocatorFilterOptions
            {
                Has = Page.GetByText(
                    productName,
                    new PageGetByTextOptions { Exact = true })
            });
    }

    // Finds the requested product and clicks its Add to cart button by accessible role and name.
    public async Task AddProductToCartAsync(string productName)
    {
        var product = GetProductContainer(productName);

        await product.GetByRole(
            AriaRole.Button,
            new LocatorGetByRoleOptions
            {
                Name = "Add to cart",
                Exact = true
            }).ClickAsync();
    }

    // Finds the requested product and clicks its Remove button to remove it from the cart.
    public async Task RemoveProductFromCartAsync(string productName)
    {
        var product = GetProductContainer(productName);

        await product.GetByRole(
            AriaRole.Button,
            new LocatorGetByRoleOptions
            {
                Name = "Remove",
                Exact = true
            }).ClickAsync();
    }

    // Returns the cart badge count, or null when the badge is not displayed because the cart is empty.
    public async Task<string?> GetCartBadgeCountAsync()
    {
        if (!await CartBadge.IsVisibleAsync())
            return null;

        return await CartBadge.InnerTextAsync();
    }

    // Checks whether the cart badge is visible after adding a product.
    public async Task<bool> IsCartBadgeDisplayedAsync()
    {
        return await CartBadge.IsVisibleAsync();
    }

    // Opens the side navigation menu and waits until its contents become visible.
    public async Task OpenMenuAsync()
    {
        await MenuButton.ClickAsync();

        await MenuContainer.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
    }

    // Returns the visible navigation menu options after confirming that the menu is open.
    public async Task<IReadOnlyList<string>> GetMenuOptionsAsync()
    {
        await MenuContainer.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });

        return await MenuOptions.AllInnerTextsAsync();
    }

    // Closes the side navigation menu and waits until the menu container is hidden.
    public async Task CloseMenuAsync()
    {
        await MenuCloseButton.ClickAsync();

        await MenuContainer.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden
            });
    }

    // Checks whether the side navigation menu is currently visible.
    public async Task<bool> IsMenuDisplayedAsync()
    {
        return await MenuContainer.IsVisibleAsync();
    }
}
// Holds the product information collected from the inventory page for validation in test scenarios.
public class ProductDetails
{
    // Stores the product's displayed name.
    public string Name { get; set; } = string.Empty;

    // Stores the product's displayed description.
    public string Description { get; set; } = string.Empty;

    // Stores the product's displayed price.
    public string Price { get; set; } = string.Empty;

    // Stores the source URL of the product image.
    public string ImageSource { get; set; } = string.Empty;

    // Indicates whether the product image has successfully loaded in the browser.
    public bool IsImageLoaded { get; set; }
}