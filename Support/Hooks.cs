
using Microsoft.Playwright;

namespace SauceDemo.Tests.Support;

[Binding]
public sealed class Hooks
{
    private readonly PlaywrightContext _playwrightContext;

    public Hooks(PlaywrightContext playwrightContext)
    {
        _playwrightContext = playwrightContext;
    }

    [BeforeScenario]
    public async Task LaunchBrowser()
    {
        // Initialize Playwright
        _playwrightContext.Playwright = await Playwright.CreateAsync();

        // Launch Chromium
        _playwrightContext.Browser =
            await _playwrightContext.Playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

        // Create an isolated browser session
        _playwrightContext.BrowserContext =
            await _playwrightContext.Browser.NewContextAsync();

        // Open a new browser tab
        _playwrightContext.Page =
            await _playwrightContext.BrowserContext.NewPageAsync();
    }

    [AfterScenario]
    public async Task CloseBrowser()
    {
        if (_playwrightContext.BrowserContext is not null)
        {
            await _playwrightContext.BrowserContext.CloseAsync();
        }

        if (_playwrightContext.Browser is not null)
        {
            await _playwrightContext.Browser.CloseAsync();
        }

        _playwrightContext.Playwright?.Dispose();
    }
}
