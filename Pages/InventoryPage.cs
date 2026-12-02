
using Microsoft.Playwright;
using System.Globalization;

namespace SauceDemo.Tests.Pages;

public class InventoryPage : BasePage
{
    public InventoryPage(IPage page) : base(page)
    {
    }

    // Locators
    private ILocator PageTitle => Page.Locator(".title");
    private ILocator InventoryContainer => Page.Locator(".inventory_list");
    private ILocator ProductItems => Page.Locator(".inventory_item");
    private ILocator SortDropdown =>
        Page.Locator("[data-test='product-sort-container']");
    private ILocator CartBadge => Page.Locator(".shopping_cart_badge");

    // Wait for inventory products to load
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

    // Inventory page validation
    public async Task<string> GetPageTitleAsync()
    {
        return await PageTitle.InnerTextAsync();
    }

    public async Task<bool> IsInventoryDisplayedAsync()
    {
        await WaitForInventoryToLoadAsync();
        return await InventoryContainer.IsVisibleAsync();
    }

    public async Task<int> GetProductCountAsync()
    {
        await WaitForInventoryToLoadAsync();
        return await ProductItems.CountAsync();
    }

    // Product details
    public async Task<IReadOnlyList<ProductDetails>> GetAllProductDetailsAsync()
    {
        await WaitForInventoryToLoadAsync();

        var products = new List<ProductDetails>();
        var productCount = await ProductItems.CountAsync();

        for (int i = 0; i < productCount; i++)
        {
            var product = ProductItems.Nth(i);

            var name = product.Locator(".inventory_item_name");
            var description = product.Locator(".inventory_item_desc");
            var price = product.Locator(".inventory_item_price");
            var image = product.Locator(".inventory_item_img img");

            var imageSource = await image.GetAttributeAsync("src");
            var imageLoaded = await image.EvaluateAsync<bool>(
                "(img) => img.complete && img.naturalWidth > 0");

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

    // Sorting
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

    public async Task<IReadOnlyList<string>> GetProductNamesAsync()
    {
        return await ProductItems
            .Locator(".inventory_item_name")
            .AllInnerTextsAsync();
    }

    public async Task<IReadOnlyList<string>> GetProductPricesAsync()
    {
        return await ProductItems
            .Locator(".inventory_item_price")
            .AllInnerTextsAsync();
    }

    // Locate product card by product name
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

    // Add product to cart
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

    // Remove product from cart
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

    // Cart badge
    public async Task<string?> GetCartBadgeCountAsync()
    {
        if (!await CartBadge.IsVisibleAsync())
            return null;

        return await CartBadge.InnerTextAsync();
    }

    public async Task<bool> IsCartBadgeDisplayedAsync()
    {
        return await CartBadge.IsVisibleAsync();
    }
}

// Product details model
public class ProductDetails
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string ImageSource { get; set; } = string.Empty;
    public bool IsImageLoaded { get; set; }
}
