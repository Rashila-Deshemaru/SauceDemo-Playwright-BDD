
using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage : BasePage
{
    public CheckoutPage(IPage page) : base(page)
    {
    }

    // Checkout information page
    private ILocator FirstNameInput => Page.Locator("[data-test='firstName']");
    private ILocator LastNameInput => Page.Locator("[data-test='lastName']");
    private ILocator PostalCodeInput => Page.Locator("[data-test='postalCode']");
    private ILocator ContinueButton => Page.Locator("[data-test='continue']");
    private ILocator InformationCancelButton => Page.Locator("[data-test='cancel']");
    private ILocator ErrorMessage => Page.Locator("[data-test='error']");

    // Order overview page
    private ILocator OverviewTitle => Page.Locator(".title");
    private ILocator OverviewItems => Page.Locator(".cart_item");
    private ILocator ItemTotal => Page.Locator(".summary_subtotal_label");
    private ILocator Tax => Page.Locator(".summary_tax_label");
    private ILocator Total => Page.Locator(".summary_total_label");
    private ILocator FinishButton => Page.Locator("[data-test='finish']");
    private ILocator OverviewCancelButton => Page.Locator("[data-test='cancel']");

    // Order confirmation page
    private ILocator ConfirmationHeader => Page.Locator(".complete-header");
    private ILocator ConfirmationText => Page.Locator(".complete-text");

    public async Task ProceedToCheckoutAsync()
    {
        await Page.Locator("[data-test='checkout']").ClickAsync();

        await Page.WaitForURLAsync("**/checkout-step-one.html");

        await FirstNameInput.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
    }

    public async Task<bool> IsCheckoutInformationDisplayedAsync()
    {
        return await FirstNameInput.IsVisibleAsync()
            && await LastNameInput.IsVisibleAsync()
            && await PostalCodeInput.IsVisibleAsync()
            && await ContinueButton.IsVisibleAsync();
    }

    public async Task EnterCheckoutInformationAsync(
        string firstName,
        string lastName,
        string postalCode)
    {
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await PostalCodeInput.FillAsync(postalCode);
    }

    // Do not wait for the overview here:
    // invalid form submissions remain on the information page.
    public async Task ContinueToOverviewAsync()
    {
        await ContinueButton.ClickAsync();
    }

    private async Task WaitForOverviewAsync()
    {
        await Page.WaitForURLAsync("**/checkout-step-two.html");

        await OverviewTitle.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
    }

    public async Task<bool> IsOrderOverviewDisplayedAsync()
    {
        await WaitForOverviewAsync();

        return await OverviewTitle.IsVisibleAsync();
    }

    public async Task<IReadOnlyList<string>> GetOverviewProductNamesAsync()
    {
        await WaitForOverviewAsync();

        return await OverviewItems
            .Locator(".inventory_item_name")
            .AllInnerTextsAsync();
    }

    public async Task<int> GetOverviewProductCountAsync()
    {
        await WaitForOverviewAsync();

        return await OverviewItems.CountAsync();
    }

    public async Task<bool> IsOrderSummaryDisplayedAsync()
    {
        await WaitForOverviewAsync();

        return await ItemTotal.IsVisibleAsync()
            && await Tax.IsVisibleAsync()
            && await Total.IsVisibleAsync();
    }

    public async Task FinishCheckoutAsync()
    {
        await FinishButton.ClickAsync();

        await Page.WaitForURLAsync("**/checkout-complete.html");

        await ConfirmationHeader.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
    }

    public async Task<bool> IsOrderConfirmationDisplayedAsync()
    {
        return await ConfirmationHeader.IsVisibleAsync();
    }

    public async Task<string> GetConfirmationMessageAsync()
    {
        return await ConfirmationHeader.InnerTextAsync();
    }

    public async Task<string> GetCheckoutErrorMessageAsync()
    {
        await ErrorMessage.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });

        return await ErrorMessage.InnerTextAsync();
    }

    public async Task CancelCheckoutInformationAsync()
    {
        await InformationCancelButton.ClickAsync();

        await Page.WaitForURLAsync("**/cart.html");
    }

    public async Task CancelOrderOverviewAsync()
    {
        await OverviewCancelButton.ClickAsync();

        await Page.WaitForURLAsync("**/inventory.html");
    }

    public string GetCurrentUrl()
    {
        return Page.Url;
    }

    public async Task<string> GetItemTotalAsync()
    {
        await WaitForOverviewAsync();
        return await ItemTotal.InnerTextAsync();
    }

    public async Task<string> GetTaxAsync()
    {
        await WaitForOverviewAsync();
        return await Tax.InnerTextAsync();
    }

    public async Task<string> GetTotalAsync()
    {
        await WaitForOverviewAsync();
        return await Total.InnerTextAsync();
    }

    public async Task<bool> IsFinishButtonEnabledAsync()
    {
        await WaitForOverviewAsync();
        return await FinishButton.IsEnabledAsync();
    }
}
