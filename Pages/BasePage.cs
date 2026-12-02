using Microsoft.Playwright;

namespace SauceDemo.Tests.Pages;

public class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }
}