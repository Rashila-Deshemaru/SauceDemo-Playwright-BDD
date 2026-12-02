
using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class LoginPage : BasePage
{
    public LoginPage(IPage page) : base(page)
    {
    }

    private ILocator UsernameInput => Page.Locator("#user-name");
    private ILocator PasswordInput => Page.Locator("#password");
    private ILocator LoginButton => Page.Locator("#login-button");
    private ILocator ErrorMessage => Page.Locator("[data-test='error']");

    public async Task NavigateAsync()
    {
        await Page.GotoAsync("https://www.saucedemo.com/");
    }

    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task<string> GetPageTitleAsync()
    {
        return await Page.TitleAsync();
    }

    public async Task<bool> IsLoginFormDisplayedAsync()
    {
        return await UsernameInput.IsVisibleAsync()
            && await PasswordInput.IsVisibleAsync()
            && await LoginButton.IsVisibleAsync();
    }

    public async Task<string> GetErrorMessageAsync()
    {
        return await ErrorMessage.InnerTextAsync();
    }

    public async Task<bool> IsErrorMessageVisibleAsync()
    {
        return await ErrorMessage.IsVisibleAsync();
    }

    public async Task<string> GetCurrentUrlAsync()
    {
        return Page.Url;
    }
}
