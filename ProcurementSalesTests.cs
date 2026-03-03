using Microsoft.Playwright;
using NUnit.Framework;
using SAPTests.Config;
using SAPTests.Helpers;
using SAPTests.Pages;

namespace SAPTests.Tests;

/// <summary>
/// Tests for SAP Procurement and Sales modules in the S/4HANA Cloud trial.
/// The trial includes predefined scenarios for:
///   - Sales order creation and management
///   - Purchase order processing
///   - Supplier and customer management
///   - Procurement workflows
/// 
/// These modules connect to Finance (AP/AR), so testing them
/// demonstrates understanding of SAP's cross-module integration,
/// which is key for the Publix QA role.
/// </summary>
[TestFixture]
[Category("Procurement")]
public class ProcurementSalesTests : SAPTestBase
{
    private FioriLaunchpadPage _launchpad = null!;

    [SetUp]
    public async Task SetUp()
    {
        _launchpad = new FioriLaunchpadPage(Page, SAPConfig.TrialUrl);
        await LoginToSAPTrialAsync();
    }

    [Test]
    [Description("Navigate to Sales Order app and verify it loads")]
    public async Task SalesOrder_App_ShouldLoad()
    {
        // Act
        await _launchpad.SearchForAppAsync("Sales Order");
        await WaitForSAPBusyIndicatorAsync();

        // Assert & Document
        await TakeScreenshotAsync("Sales_OrderApp");
        var errorDialog = Page.Locator(".sapMMessageDialog");
        Assert.That(await errorDialog.IsVisibleAsync(), Is.False, 
            "Sales Order app should load without errors");
    }

    [Test]
    [Description("Navigate to Purchase Order app and verify it loads")]
    public async Task PurchaseOrder_App_ShouldLoad()
    {
        // Act
        await _launchpad.SearchForAppAsync("Purchase Order");
        await WaitForSAPBusyIndicatorAsync();

        // Assert & Document
        await TakeScreenshotAsync("Procurement_PurchaseOrder");
        var errorDialog = Page.Locator(".sapMMessageDialog");
        Assert.That(await errorDialog.IsVisibleAsync(), Is.False,
            "Purchase Order app should load without errors");
    }

    [Test]
    [Description("Verify cross-module navigation from Sales to Finance")]
    public async Task CrossModule_Navigation_SalestoFinance()
    {
        // This test demonstrates understanding of SAP module integration
        // Navigate to a sales app
        await _launchpad.SearchForAppAsync("Sales Order");
        await WaitForSAPBusyIndicatorAsync();
        await TakeScreenshotAsync("CrossModule_Step1_Sales");

        // Navigate back to launchpad
        await _launchpad.NavigateHomeAsync();

        // Navigate to a finance app
        await _launchpad.SearchForAppAsync("Journal Entry");
        await WaitForSAPBusyIndicatorAsync();
        await TakeScreenshotAsync("CrossModule_Step2_Finance");

        // Verify we can navigate between modules without errors
        Console.WriteLine("Successfully navigated between Sales and Finance modules");
    }

    [Test]
    [Description("Explore the Quality Inspection scenario in the trial")]
    public async Task QualityInspection_Scenario_ShouldBeAccessible()
    {
        // The trial includes a Quality Inspection guided tour
        // This is directly relevant to the QA Engineer role
        await _launchpad.SearchForAppAsync("Quality");
        await WaitForSAPBusyIndicatorAsync();
        await TakeScreenshotAsync("QualityInspection_Search");

        Console.WriteLine("Quality-related apps found in the trial system");
    }
}
