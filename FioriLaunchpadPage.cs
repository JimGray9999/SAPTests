using Microsoft.Playwright;

namespace SAPTests.Pages;

/// <summary>
/// Page Object Model for the SAP Fiori Launchpad.
/// The Fiori Launchpad is the home screen of SAP S/4HANA Cloud.
/// It displays app tiles organized into groups (Finance, Procurement, etc.).
/// 
/// SAP Fiori UI patterns:
///   - Tiles: Clickable cards that launch apps (have aria-label matching title)
///   - Shell Header: Top bar with logo, search, notifications, user menu
///   - Tile Groups: Sections like "Finance", "Purchasing", "Sales"
///   - Me Area: User profile and settings (click avatar in top-right)
/// </summary>
public class FioriLaunchpadPage
{
    private readonly IPage _page;
    private readonly string? _baseUrl;

    /// <param name="page">The Playwright page instance.</param>
    /// <param name="baseUrl">
    /// The root URL of the SAP trial (e.g. SAPConfig.TrialUrl).
    /// When provided, NavigateHomeAsync uses a direct GotoAsync instead of
    /// trying to find a "Home" button, which is unreliable due to SAP's
    /// dynamic IDs matching unrelated elements like CSS theme link tags.
    /// </param>
    public FioriLaunchpadPage(IPage page, string? baseUrl = null)
    {
        _page = page;
        _baseUrl = baseUrl;
    }

    // Shell Header Elements (SAP uses dynamic IDs; multiple selectors improve resilience)
    private ILocator ShellHeader => _page.Locator("[id*='shell-header'], [id*='shellHeader']");
    private ILocator SearchButton => _page.GetByRole(AriaRole.Button, new() { Name = "Search" });
    private ILocator UserAvatar => _page.Locator("[id*='meAreaHeaderButton'], [id*='userMenu'], [data-id*='user']").First;
    private ILocator NotificationButton => _page.GetByRole(AriaRole.Button, new() { Name = "Notifications" });

    // Navigation (Home may be button or link; Back same)
    private ILocator HomeButton => _page.GetByRole(AriaRole.Button, new() { Name = "Home" }).Or(_page.GetByRole(AriaRole.Link, new() { Name = "Home" }));
    private ILocator BackButton => _page.GetByRole(AriaRole.Button, new() { Name = "Back" });

    /// <summary>
    /// Verifies the Fiori Launchpad has loaded successfully.
    /// Checks for shell header OR tile content — either confirms the launchpad rendered.
    /// The shell-header element may be in the DOM before it becomes "visible" per Playwright,
    /// so tile presence is used as a reliable fallback.
    /// </summary>
    public async Task<bool> IsLaunchpadLoadedAsync()
    {
        try
        {
            await _page.Locator(
                ".sapUShellShell, .sapUshellTile, .sapMTile, [id*='shell-header'], [id*='shellHeader']")
                .First
                .WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 30000
                });
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Clicks a Fiori tile by its visible title text.
    /// Tiles are the primary way users launch SAP apps.
    /// </summary>
    public async Task ClickTileAsync(string tileTitle)
    {
        var tile = _page.GetByRole(AriaRole.Link, new() { Name = tileTitle });
        await tile.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await tile.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Searches for an app or tile using the Fiori search.
    /// </summary>
    public async Task SearchForAppAsync(string searchTerm)
    {
        await SearchButton.ClickAsync();
        var searchBox = _page.GetByRole(AriaRole.Searchbox);
        await searchBox.FillAsync(searchTerm);
        await _page.Keyboard.PressAsync("Enter");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Gets a list of visible tile group names on the launchpad.
    /// Groups organize tiles into categories like Finance, Sales, etc.
    /// SAP UI5 class names can vary by version; multiple selectors used.
    /// </summary>
    public async Task<IReadOnlyList<string>> GetTileGroupNamesAsync()
    {
        var headers = _page.Locator(
            ".sapUshellTileContainerHeader, [class*='tileContainerHeader'], [class*='ShellTileContainer'] .sapMTitle, [role='heading']");
        var texts = await headers.AllTextContentsAsync();
        return texts.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).ToList();
    }

    /// <summary>
    /// Gets all visible tile titles within a specific group.
    /// </summary>
    public async Task<IReadOnlyList<string>> GetTilesInGroupAsync(string groupName)
    {
        // Find the group header, then get tiles within that section
        var tiles = _page.Locator($"text='{groupName}' >> .. >> .sapUshellTile");
        return await tiles.AllTextContentsAsync();
    }

    /// <summary>
    /// Opens the user menu (Me Area) by clicking the avatar.
    /// SAP tenants vary in how the user button is labelled and IDed,
    /// so we try ID selectors first, then a range of role-based names.
    /// </summary>
    public async Task OpenUserMenuAsync()
    {
        // Try ID-based selectors first (fastest when they match)
        var byId = _page.Locator(
            "[id*='meAreaHeaderButton'], [id*='userMenu'], [id*='UserActionMenu']").First;
        if (await byId.IsVisibleAsync())
        {
            await byId.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            return;
        }

        // Try title/aria-label attributes (SAP sometimes uses these instead of role names)
        var byAttr = _page.Locator(
            "[title*='Me Area'], [title*='User'], [aria-label*='Me Area'], [aria-label*='User Actions']").First;
        if (await byAttr.IsVisibleAsync())
        {
            await byAttr.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            return;
        }

        // Role-based fallback covering common SAP label variations
        var byRole = _page.GetByRole(AriaRole.Button, new() { Name = "Me Area" })
            .Or(_page.GetByRole(AriaRole.Button, new() { Name = "User Settings" }))
            .Or(_page.GetByRole(AriaRole.Button, new() { Name = "User Actions" }))
            .Or(_page.GetByRole(AriaRole.Button, new() { Name = "My Account" }));
        await byRole.First.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Navigates back to the Fiori Launchpad home screen.
    /// Uses direct URL navigation when a base URL is available — this is the most
    /// reliable approach because SAP's dynamic IDs cause wildcard selectors like
    /// [id*='home'] to match unrelated elements (e.g. CSS theme link tags or
    /// buttons whose IDs contain "home" as a substring like "myhome--recapBtn").
    /// </summary>
    public async Task NavigateHomeAsync()
    {
        if (!string.IsNullOrEmpty(_baseUrl))
        {
            await _page.GotoAsync(_baseUrl, new PageGotoOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle,
                Timeout = 60000
            });
            return;
        }

        // Fallback when no base URL was provided — role-based only, no ID wildcards
        var home = _page.GetByRole(AriaRole.Button, new() { Name = "Home" })
            .Or(_page.GetByRole(AriaRole.Link, new() { Name = "Home" }));
        await home.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Navigates back to the previous page/app.
    /// </summary>
    public async Task NavigateBackAsync()
    {
        await BackButton.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
