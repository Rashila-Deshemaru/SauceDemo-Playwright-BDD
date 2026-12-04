using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class BasePage
{
     // Base URL shared by all page objects.
    protected const string BaseUrl = "https://www.saucedemo.com";

    // Shared Playwright page used by all page objects to interact with the browser.
    protected readonly IPage Page;

    // Receives the active browser page from the scenario and makes it available to child pages.
    protected BasePage(IPage page)
    {
        Page = page;
    }

        // Returns the current browser URL.
    public string GetCurrentUrl()
    {
        return Page.Url;
    }
}