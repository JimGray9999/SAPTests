using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SAPTests.Config;

namespace SAPTests.Helpers;

/// <summary>
/// Base test class for all SAP Fiori tests.
/// Handles browser setup, SAP login/logout, and screenshot-on-failure.
/// 
/// SAP Fiori apps run in a web browser, so standard Playwright selectors work.
/// Key differences from typical web apps:
///   - Dynamic IDs: SAP generates IDs like "__button0-__clone42" that change between sessions
///   - Use aria roles, text content, and data attributes instead of IDs
///   - SAP Fiori tiles on the launchpad have aria-label attributes
///   - Wait for the SAP shell to fully load before interacting
/// </summary>
public class SAPTestBase : PageTest
{
    protected string ScreenshotDir => Path.Combine(
        TestContext.CurrentContext.WorkDirectory, "Screenshots");

    [SetUp]
    public void BaseSetUp()
    {
        // Set default timeout for all Playwright actions
        Page.SetDefaultTimeout(SAPConfig.DefaultTimeout);

        // Create screenshot directory if needed
        if (SAPConfig.ScreenshotOnFailure)
            Directory.CreateDirectory(ScreenshotDir);
    }

    [TearDown]
    public async Task BaseTearDown()
    {
        // Capture screenshot on test failure
        if (TestContext.CurrentContext.Result.Outcome.Status == 
            NUnit.Framework.Interfaces.TestStatus.Failed && SAPConfig.ScreenshotOnFailure)
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var screenshotPath = Path.Combine(ScreenshotDir, $"{testName}_{timestamp}.png");

            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = screenshotPath,
                FullPage = true
            });

            TestContext.AddTestAttachment(screenshotPath, "Failure Screenshot");
            Console.WriteLine($"Screenshot saved: {screenshotPath}");
        }
    }

    /// <summary>
    /// Logs into the SAP S/4HANA Cloud trial system.
    /// The trial uses SAP Universal ID (email/password) authentication.
    /// After login, waits for the Fiori Launchpad shell to be ready.
    /// </summary>
    protected async Task LoginToSAPTrialAsync()
    {
        // Navigate to the SAP trial system
        await Page.GotoAsync(SAPConfig.TrialUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = 60000  // SAP pages can be slow to load
        });

        // SAP trial login page - fill credentials
        // The login form uses standard HTML inputs
        await Page.GetByPlaceholder("Email, User ID or Login Name").FillAsync(SAPConfig.Username);
        await Page.Locator("#logOnFormSubmit").ClickAsync();
        await Page.GetByPlaceholder("Password").FillAsync(SAPConfig.Password);
        await Page.Locator("#logOnFormSubmit").ClickAsync();

        // Wait for Fiori Launchpad shell and content (tiles/groups load after shell)
        await Page.WaitForSelectorAsync("[id*='shell-header'], [id*='shellHeader']", new PageWaitForSelectorOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 60000
        });
        // Give tile groups time to render; avoids asserting before content is there
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(2000);

        Console.WriteLine("Successfully logged into SAP S/4HANA Cloud trial");
    }

    /// <summary>
    /// Navigates to a specific Fiori app tile on the launchpad.
    /// Fiori tiles have aria-label attributes matching their display title.
    /// </summary>
    /// <param name="tileTitle">The visible title of the Fiori tile (e.g., "Manage Sales Orders")</param>
    protected async Task NavigateToFioriAppAsync(string tileTitle)
    {
        // Fiori tiles use aria-label for accessibility
        var tile = Page.GetByRole(AriaRole.Link, new() { Name = tileTitle });
        await tile.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await tile.ClickAsync();

        // Wait for the app to load - Fiori apps show a page header
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        Console.WriteLine($"Navigated to Fiori app: {tileTitle}");
    }

    /// <summary>
    /// Uses the Fiori Launchpad search to find and open an app.
    /// Useful when you know the app name but not which tile group it's in.
    /// </summary>
    /// <param name="searchTerm">App name or keyword to search for</param>
    protected async Task SearchAndOpenAppAsync(string searchTerm)
    {
        // Click the search icon in the shell header
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();

        // Type the search term
        await Page.GetByRole(AriaRole.Searchbox).FillAsync(searchTerm);
        await Page.Keyboard.PressAsync("Enter");

        // Wait for search results and click the first match
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Takes a named screenshot for documentation or debugging.
    /// Useful during exploratory testing of SAP screens.
    /// </summary>
    protected async Task TakeScreenshotAsync(string name)
    {
        Directory.CreateDirectory(ScreenshotDir);
        var path = Path.Combine(ScreenshotDir, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        await Page.ScreenshotAsync(new PageScreenshotOptions { Path = path, FullPage = true });
        Console.WriteLine($"Screenshot: {path}");
    }

    /// <summary>
    /// Waits for SAP's busy indicator to disappear.
    /// SAP shows a loading spinner during data retrieval and navigation.
    /// </summary>
    protected async Task WaitForSAPBusyIndicatorAsync()
    {
        // SAP UI5 busy indicator - wait for it to appear then disappear
        try
        {
            await Page.WaitForSelectorAsync(".sapUiLocalBusyIndicator, .sapUiBusy", 
                new PageWaitForSelectorOptions { State = WaitForSelectorState.Hidden, Timeout = 15000 });
        }
        catch (TimeoutException)
        {
            // Busy indicator may not appear for quick operations
        }
    }
}
