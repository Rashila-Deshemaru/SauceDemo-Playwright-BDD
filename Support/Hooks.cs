
using Microsoft.Playwright;

namespace SauceDemo.Tests.Support;

[Binding]
public sealed class Hooks
{
    // Receives the shared scenario context through Reqnroll dependency injection.
    private readonly PlaywrightContext _playwrightContext;

    // Initializes the hooks with the scenario's Playwright context.
    public Hooks(PlaywrightContext playwrightContext)
    {
        _playwrightContext = playwrightContext;
    }

    // Starts the browser before each scenario.
    [BeforeScenario]
    public async Task LaunchBrowser()
    {
        // Reads the browser from the environment variable; Chromium is the default.
        var browserName = Environment.GetEnvironmentVariable("BROWSER")?
            .Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(browserName))
            browserName = "chromium";

        try
        {
            // Creates the Playwright instance used to control the browser.
            _playwrightContext.Playwright = await Playwright.CreateAsync();

            // Runs the browser in headed mode so the test execution is visible.
            var options = new BrowserTypeLaunchOptions
            {
                Headless = false
            };

            // Opens Chromium maximized; this argument is specific to Chromium.
            if (browserName == "chromium")
                options.Args = new[] { "--start-maximized" };

            // Launches the browser selected through the BROWSER variable.
            _playwrightContext.Browser = browserName switch
            {
                "chromium" => await _playwrightContext.Playwright.Chromium.LaunchAsync(options),
                "firefox" => await _playwrightContext.Playwright.Firefox.LaunchAsync(options),
                "webkit" => await _playwrightContext.Playwright.Webkit.LaunchAsync(options),
                _ => throw new ArgumentException(
                    $"Unsupported browser: {browserName}. Use chromium, firefox or webkit.")
            };

            // Uses the browser's available viewport instead of a fixed test size.
            _playwrightContext.BrowserContext =
                await _playwrightContext.Browser.NewContextAsync(
                    new BrowserNewContextOptions { ViewportSize = null });

            // Creates a new page for the scenario.
            _playwrightContext.Page =
                await _playwrightContext.BrowserContext.NewPageAsync();
        }
        catch (Exception ex)
        {
            // Releases Playwright if browser setup fails partway through.
            _playwrightContext.Playwright?.Dispose();

            throw new InvalidOperationException(
                $"Failed to launch the {browserName} browser.", ex);
        }
    }

    // Closes the scenario's browser resources after the test finishes.
    [AfterScenario]
    public async Task CloseBrowser()
    {
        try
        {
            // Closes the context, including its pages and browser session data.
            if (_playwrightContext.BrowserContext is not null)
                await _playwrightContext.BrowserContext.CloseAsync();
        }
        finally
        {
            // Ensures the browser and Playwright are released even if context cleanup fails.
            if (_playwrightContext.Browser is not null)
                await _playwrightContext.Browser.CloseAsync();

            _playwrightContext.Playwright?.Dispose();
        }
    }
}
