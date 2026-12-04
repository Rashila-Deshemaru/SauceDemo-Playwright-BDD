using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class LoginPage : BasePage
{
    // Initializes the login page with the browser page provided by the scenario.
    public LoginPage(IPage page) : base(page)
    {
    }

    // Locators for the login form elements and error message.
    private ILocator UsernameInput => Page.GetByPlaceholder("Username");
    private ILocator PasswordInput => Page.GetByPlaceholder("Password");
    private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    private ILocator ErrorMessage => Page.Locator("[data-test='error']");
    private ILocator LogoutButton => Page.Locator("[data-test='logout-sidebar-link']");

    // Opens the SauceDemo application login page.
    public async Task NavigateAsync()
    {
        try
        {
            await Page.GotoAsync(BaseUrl);
        }
        catch (TimeoutException ex)
        {
            throw new InvalidOperationException(
                "The SauceDemo login page did not load within the expected time.", ex);
        }
    }

    // Enters the supplied credentials and submits the login form.
    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    // Returns the current browser page title for title verification.
    public async Task<string> GetPageTitleAsync()
    {
        return await Page.TitleAsync();
    }

    // Checks that all three essential login form elements are visible.
    public async Task<bool> IsLoginFormDisplayedAsync()
    {
        return await UsernameInput.IsVisibleAsync()
            && await PasswordInput.IsVisibleAsync()
            && await LoginButton.IsVisibleAsync();
    }

    // Returns the text displayed in the login error message.
    public async Task<string> GetErrorMessageAsync()
    {
        return await ErrorMessage.InnerTextAsync();
    }

    // Checks whether the login error message is currently visible.
    public async Task<bool> IsErrorMessageVisibleAsync()
    {
        return await ErrorMessage.IsVisibleAsync();
    }

    // Returns the current URL to verify navigation and redirects.
    public async Task<string> GetCurrentUrlAsync()
    {
        return Page.Url;
    }

    // Logs out of the application through the navigation menu.
    public async Task LogoutAsync()
    {
        await Page.GetByRole(
            AriaRole.Button, new() { Name = "Open Menu" }).ClickAsync();

        await LogoutButton.ClickAsync();

        await Page.WaitForURLAsync("**/");
    }
}