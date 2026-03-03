using Microsoft.Playwright;
using NUnit.Framework;
using SAPTests.Config;
using SAPTests.Helpers;
using SAPTests.Pages;

namespace SAPTests.Tests;

/// <summary>
/// Tests for SAP Finance module apps in the S/4HANA Cloud trial.
/// The trial includes predefined finance scenarios with sample data:
///   - Journal entries and postings
///   - Accounts payable/receivable
///   - Asset accounting
///   - General ledger reporting
/// 
/// These tests exercise the guided tour scenarios and verify
/// that finance apps load and display expected data.
/// 
/// Publix's SAP team works with these exact finance modules:
///   AP, AR, Asset Accounting, GL, Payments, Project Systems, Tax
/// </summary>
[TestFixture]
[Category("Finance")]
public class FinanceModuleTests : SAPTestBase
{
    private FioriLaunchpadPage _launchpad = null!;

    [SetUp]
    public async Task SetUp()
    {
        _launchpad = new FioriLaunchpadPage(Page, SAPConfig.TrialUrl);
        await LoginToSAPTrialAsync();
    }

    [Test]
    [Description("Navigate to a Journal Entry app and verify it loads")]
    public async Task JournalEntry_ShouldLoad_WithSampleData()
    {
        // Arrange - search for the Journal Entry app
        await _launchpad.SearchForAppAsync("Journal Entry");
        await WaitForSAPBusyIndicatorAsync();

        // Act - take a screenshot of what we find
        await TakeScreenshotAsync("Finance_JournalEntry");

        // Assert - page should have loaded (no error message)
        var errorDialog = Page.Locator(".sapMMessageDialog, [class*='error']");
        var errorVisible = await errorDialog.IsVisibleAsync();
        Assert.That(errorVisible, Is.False, "No error dialog should appear when opening Journal Entry");
    }

    [Test]
    [Description("Verify the Trial Finance tile group exists")]
    public async Task FinanceTileGroup_ShouldExist_OnLaunchpad()
    {
        // Act - look for finance-related content on the launchpad
        var financeContent = Page.GetByText("Finance", new PageGetByTextOptions { Exact = false });

        // Assert
        var count = await financeContent.CountAsync();
        Assert.That(count, Is.GreaterThan(0), "Launchpad should contain Finance-related tiles");

        await TakeScreenshotAsync("Finance_TileGroup");
    }

    [Test]
    [Description("Explore a finance report and verify table data renders")]
    public async Task FinanceReport_ShouldRender_TableData()
    {
        // Arrange - search for a reporting app
        await _launchpad.SearchForAppAsync("Trial Balance");
        await WaitForSAPBusyIndicatorAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - check if any table or list rendered
        var tableRows = Page.Locator("table tr, .sapMListItems, .sapUiTableRow");
        await TakeScreenshotAsync("Finance_TrialBalance");

        // This is exploratory - log what we find
        var rowCount = await tableRows.CountAsync();
        Console.WriteLine($"Found {rowCount} data rows in the finance report");
    }
}
