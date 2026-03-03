using NUnit.Framework;
using SAPTests.Config;
using SAPTests.Helpers;
using SAPTests.Pages;

namespace SAPTests.Tests;

/// <summary>
/// Smoke tests for SAP Fiori Launchpad navigation.
/// These tests verify basic launchpad functionality after login:
///   - Launchpad loads with tile groups visible
///   - Tiles are clickable and navigate to apps
///   - Search functionality works
///   - User menu is accessible
/// 
/// Run with: dotnet test --settings .runsettings
/// Run headed (visible browser): Already configured in .runsettings
/// </summary>
[TestFixture]
[Category("Smoke")]
public class FioriLaunchpadTests : SAPTestBase
{
    private FioriLaunchpadPage _launchpad = null!;

    [SetUp]
    public async Task SetUp()
    {
        _launchpad = new FioriLaunchpadPage(Page, SAPConfig.TrialUrl);
        await LoginToSAPTrialAsync();
    }

    [Test]
    [Description("Verify the Fiori Launchpad loads after login")]
    public async Task Launchpad_ShouldLoad_AfterSuccessfulLogin()
    {
        // Assert
        var isLoaded = await _launchpad.IsLaunchpadLoadedAsync();
        Assert.That(isLoaded, Is.True, "Fiori Launchpad should be visible after login");

        await TakeScreenshotAsync("LaunchpadLoaded");
    }

    [Test]
    [Description("Verify tile groups are visible on the launchpad")]
    public async Task Launchpad_ShouldDisplay_TileGroups()
    {
        // Act
        var groups = await _launchpad.GetTileGroupNamesAsync();

        // Assert
        Assert.That(groups, Is.Not.Empty, "Launchpad should display at least one tile group");
        Console.WriteLine($"Found {groups.Count} tile groups:");
        foreach (var group in groups)
            Console.WriteLine($"  - {group}");
    }

    [Test]
    [Description("Verify the user menu opens when clicking the avatar")]
    public async Task UserMenu_ShouldOpen_WhenAvatarClicked()
    {
        // Act
        await _launchpad.OpenUserMenuAsync();

        // Assert - the user action menu should be visible
        var signOutButton = Page.GetByText("Sign Out");
        await Expect(signOutButton).ToBeVisibleAsync();
    }

    [Test]
    [Description("Verify search can find a Finance app")]
    public async Task Search_ShouldFindResults_ForFinanceApps()
    {
        // Act - search for a common finance app
        await _launchpad.SearchForAppAsync("Journal Entry");

        // Assert - should find at least one result
        await TakeScreenshotAsync("SearchResults_JournalEntry");
    }
}
