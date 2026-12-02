
using Microsoft.Playwright;

namespace SauceDemo.Tests.Support;

public sealed class PlaywrightContext
{
    public IPlaywright? Playwright { get; set; }

    public IBrowser? Browser { get; set; }

    public IBrowserContext? BrowserContext { get; set; }

    public IPage? Page { get; set; }
}
