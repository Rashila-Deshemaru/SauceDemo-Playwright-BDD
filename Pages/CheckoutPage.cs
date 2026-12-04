using Microsoft.Playwright;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage : BasePage
{
    // Initializes the checkout page with the active browser page.
    public CheckoutPage(IPage page) : base(page)
    {
    }

    // Checkout information page locators
    private ILocator FirstNameInput => Page.Locator("[data-test='firstName']");
    private ILocator LastNameInput => Page.Locator("[data-test='lastName']");
    private ILocator PostalCodeInput => Page.Locator("[data-test='postalCode']");
    private ILocator ContinueButton => Page.GetByRole(AriaRole.Button, new() { Name = "Continue" });
    private ILocator InformationCancelButton => Page.Locator("[data-test='cancel']");
    private ILocator ErrorMessage => Page.Locator("[data-test='error']");

    // Order overview page locators
    private ILocator OverviewTitle => Page.GetByText("Checkout: Overview", new() { Exact = true });
    private ILocator OverviewItems => Page.Locator(".cart_item");
    private ILocator ItemTotal => Page.Locator(".summary_subtotal_label");
    private ILocator Tax => Page.Locator(".summary_tax_label");
    private ILocator Total => Page.Locator(".summary_total_label");
    private ILocator FinishButton => Page.GetByRole(AriaRole.Button, new() { Name = "Finish" });
    private ILocator OverviewCancelButton => Page.Locator("[data-test='cancel']");

    // Order confirmation page locators
    private ILocator ConfirmationHeader => Page.Locator(".complete-header");
    private ILocator ConfirmationText => Page.Locator(".complete-text");
    private ILocator GeneratePdfButton => Page.Locator("[data-test='generate-pdf-order']");

    // Opens checkout from the cart and waits until the checkout information form is ready.
    public async Task ProceedToCheckoutAsync()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Checkout" }).ClickAsync();

        await Page.WaitForURLAsync("**/checkout-step-one.html");

        await FirstNameInput.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
    }

    // Checks that all required checkout information fields and the Continue button are visible.
    public async Task<bool> IsCheckoutInformationDisplayedAsync()
    {
        return await FirstNameInput.IsVisibleAsync()
            && await LastNameInput.IsVisibleAsync()
            && await PostalCodeInput.IsVisibleAsync()
            && await ContinueButton.IsVisibleAsync();
    }

    // Enters the customer's first name, last name, and postal code without submitting the form.
    public async Task EnterCheckoutInformationAsync(
        string firstName,
        string lastName,
        string postalCode)
    {
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await PostalCodeInput.FillAsync(postalCode);
    }

    // Clicks Continue without waiting for navigation because invalid submissions remain on the information page.
    public async Task ContinueToOverviewAsync()
    {
        await ContinueButton.ClickAsync();
    }

    // Waits for the order overview URL and heading before accessing order details.
    private async Task WaitForOverviewAsync()
    {
        await Page.WaitForURLAsync("**/checkout-step-two.html");

        await OverviewTitle.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
    }

    // Waits for the overview page and checks whether its heading is visible.
    public async Task<bool> IsOrderOverviewDisplayedAsync()
    {
        await WaitForOverviewAsync();

        return await OverviewTitle.IsVisibleAsync();
    }

    // Returns the names of all products included in the order overview.
    public async Task<IReadOnlyList<string>> GetOverviewProductNamesAsync()
    {
        await WaitForOverviewAsync();

        return await OverviewItems
            .Locator(".inventory_item_name")
            .AllInnerTextsAsync();
    }

    // Returns the number of products included in the order overview.
    public async Task<int> GetOverviewProductCountAsync()
    {
        await WaitForOverviewAsync();

        return await OverviewItems.CountAsync();
    }

    // Checks that the subtotal, tax, and final total are all displayed in the order summary.
    public async Task<bool> IsOrderSummaryDisplayedAsync()
    {
        await WaitForOverviewAsync();

        return await ItemTotal.IsVisibleAsync()
            && await Tax.IsVisibleAsync()
            && await Total.IsVisibleAsync();
    }

    // Completes the order by clicking Finish and waiting for the confirmation page.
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

    // Checks whether the order confirmation heading is visible after a successful purchase.
    public async Task<bool> IsOrderConfirmationDisplayedAsync()
    {
        return await ConfirmationHeader.IsVisibleAsync();
    }

    // Returns the confirmation heading text displayed after a successful purchase.
    public async Task<string> GetConfirmationMessageAsync()
    {
        return await ConfirmationHeader.InnerTextAsync();
    }

    // Waits for the validation message and returns its text when checkout information is invalid.
    public async Task<string> GetCheckoutErrorMessageAsync()
    {
        await ErrorMessage.WaitForAsync(
            new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });

        return await ErrorMessage.InnerTextAsync();
    }

    // Cancels checkout information and waits for the user to return to the shopping cart.
    public async Task CancelCheckoutInformationAsync()
    {
        await InformationCancelButton.ClickAsync();

        await Page.WaitForURLAsync("**/cart.html");
    }

    // Cancels the order overview and waits for navigation back to the inventory page.
    public async Task CancelOrderOverviewAsync()
    {
        await OverviewCancelButton.ClickAsync();

        await Page.WaitForURLAsync("**/inventory.html");
    }

    // Returns the current browser URL for navigation assertions.
    public string GetCurrentUrl()
    {
        return Page.Url;
    }

    // Returns the displayed item subtotal after confirming that the order overview has loaded.
    public async Task<string> GetItemTotalAsync()
    {
        await WaitForOverviewAsync();
        return await ItemTotal.InnerTextAsync();
    }

    // Returns the displayed tax amount after confirming that the order overview has loaded.
    public async Task<string> GetTaxAsync()
    {
        await WaitForOverviewAsync();
        return await Tax.InnerTextAsync();
    }

    // Returns the displayed final total after confirming that the order overview has loaded.
    public async Task<string> GetTotalAsync()
    {
        await WaitForOverviewAsync();
        return await Total.InnerTextAsync();
    }

    // Checks whether the Finish button is enabled on the order overview page.
    public async Task<bool> IsFinishButtonEnabledAsync()
    {
        await WaitForOverviewAsync();
        return await FinishButton.IsEnabledAsync();
    }

    // Reads all product prices from the overview and converts them into decimal values for calculations.
    public async Task<IReadOnlyList<decimal>> GetOverviewProductPricesAsync()
    {
        await WaitForOverviewAsync();

        var prices = await OverviewItems
            .Locator(".inventory_item_price")
            .AllInnerTextsAsync();

        return prices
            .Select(ParsePrice)
            .ToList();
    }

    // Removes currency symbols and other non-numeric characters before parsing a price using invariant culture.
    private static decimal ParsePrice(string price)
    {
        var numericPrice = Regex.Replace(price, @"[^0-9.]", "");

        return decimal.Parse(
            numericPrice,
            CultureInfo.InvariantCulture);
    }

    // Reads the subtotal, tax, and final total and returns them together for order calculation verification.
    public async Task<(decimal ItemTotal, decimal Tax, decimal Total)> GetOrderAmountsAsync()
    {
        await WaitForOverviewAsync();

        var itemTotal = ParsePrice(await ItemTotal.InnerTextAsync());
        var tax = ParsePrice(await Tax.InnerTextAsync());
        var total = ParsePrice(await Total.InnerTextAsync());

        return (itemTotal, tax, total);
    }

    // Downloads the order confirmation PDF, replacing any previous copy in the Downloads folder.
    public async Task<string> DownloadOrderConfirmationPdfAsync(string downloadDirectory)
    {
        // Defines the consistent destination filename outside the try block for error reporting.
        var filePath = Path.Combine(downloadDirectory, "OrderConfirmation.pdf");

        try
        {
            // Creates the Downloads directory if it does not already exist.
            Directory.CreateDirectory(downloadDirectory);

            // Deletes the previous PDF so an old file cannot be mistaken for a new download.
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Waits for the browser to trigger a download after clicking the PDF button.
            var download = await Page.RunAndWaitForDownloadAsync(async () =>
            {
                await GeneratePdfButton.ClickAsync();
            });

            // Saves the newly downloaded PDF using the consistent filename.
            await download.SaveAsAsync(filePath);

            // Returns the saved file path so the step definition can verify the PDF.
            return filePath;
        }
        catch (TimeoutException ex)
        {
            // Reports when Playwright does not detect the download within the expected time.
            throw new InvalidOperationException(
                "The order confirmation PDF download timed out.", ex);
        }
        catch (PlaywrightException ex)
        {
            // Reports browser-related failures during the download operation.
            throw new InvalidOperationException(
                "Playwright failed while downloading the order confirmation PDF.", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Reports when the test does not have permission to save or replace the PDF.
            throw new InvalidOperationException(
                $"Permission denied when saving the PDF to: {filePath}", ex);
        }
        catch (IOException ex)
        {
            // Reports file-system errors when deleting or saving the PDF.
            throw new InvalidOperationException(
                $"Could not replace or save the PDF at: {filePath}", ex);
        }
    }

}