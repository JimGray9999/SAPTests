# SAP S/4HANA Cloud - Playwright .NET Test Framework

A .NET 8 test automation framework using Playwright and NUnit for testing SAP Fiori applications
in the SAP S/4HANA Cloud trial system. Built as a learning project to demonstrate SAP testing
capabilities with modern automation tools.

## Why This Exists

This framework was created to:
1. **Learn SAP Fiori** by automating interactions with the S/4HANA Cloud trial
2. **Practice Playwright with C#/.NET** (Publix is a .NET shop using Playwright and Selenium)
3. **Build a portfolio piece** demonstrating SAP + automation skills for QA interviews

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PowerShell](https://github.com/PowerShell/PowerShell) (for Playwright browser installation)
- [SAP S/4HANA Cloud trial account](https://www.sap.com/products/erp/s4hana/trial.html) (free, 30 days)
- Visual Studio 2022 or VS Code with C# extension

## Quick Start

### 1. Clone and Build

```bash
cd SAPTests
dotnet restore
dotnet build
```

### 2. Install Playwright Browsers

```bash
pwsh bin/Debug/net8.0/playwright.ps1 install
```

If `pwsh` is not recognized:
```bash
dotnet tool update --global PowerShell
```

### 3. Configure SAP Trial Credentials

**Option A — User Secrets (recommended, keeps secrets out of the repo)**

From the project directory:

```bash
dotnet user-secrets set "SAP:TrialUrl" "https://myXXXXXX.s4hana.cloud.sap/ui"
dotnet user-secrets set "SAP:Username" "your-email@example.com"
dotnet user-secrets set "SAP:Password" "your-password"
```

**Option B — Local config file**

Copy the example and edit (do not commit `appsettings.json` if it contains real credentials):

```bash
cp appsettings.Example.json appsettings.json
# Edit appsettings.json with your trial URL, username, and password
```

**Option C — Environment variables (e.g. for CI)**

Use double underscore for nested keys:

```bash
export SAP__Username="your-email@example.com"
export SAP__Password="your-password"
export SAP__TrialUrl="https://myXXXXXX.s4hana.cloud.sap/ui"
```

**Finding your trial URL:** After signing up at sap.com/products/erp/s4hana/trial.html,
SAP will email you the tenant URL. It looks like: `https://myXXXXXX.s4hana.cloud.sap`

### 4. Run Tests

```bash
# Run all tests (headed mode - you'll see the browser)
dotnet test --settings .runsettings

# Run a specific test category
dotnet test --filter "Category=Smoke" --settings .runsettings

# Run a single test
dotnet test --filter "Name=Launchpad_ShouldLoad_AfterSuccessfulLogin" --settings .runsettings
```

## Project Structure

```
SAPTests/
  appsettings.Example.json # Template; copy to appsettings.json (gitignored) or use User Secrets
  Config/
    SAPConfig.cs           # Loads appsettings, User Secrets, env vars
  Helpers/
    SAPTestBase.cs         # Base test class (login, screenshots, SAP waits)
  Pages/
    FioriLaunchpadPage.cs  # Page Object for the Fiori home screen
  Tests/
    FioriLaunchpadTests.cs     # Smoke tests for launchpad navigation
    FinanceModuleTests.cs      # Finance module exploration tests
    ProcurementSalesTests.cs   # Procurement and cross-module tests
  .runsettings             # Playwright browser config (headed, slow-mo)
  SAPTests.csproj          # Project file with NuGet dependencies
```

## Key Concepts

### Page Object Model (POM)
Each SAP Fiori screen gets its own Page class under `/Pages`. This keeps selectors
organized and tests readable. When SAP updates its UI, you fix one Page class instead
of every test.

### SAP Fiori Selectors
SAP generates dynamic IDs that change between sessions. Instead of:
```csharp
// BAD - this ID will change next time you load the page
Page.Locator("#__button0-__clone42")
```

Use accessible selectors:
```csharp
// GOOD - aria roles and text content are stable
Page.GetByRole(AriaRole.Button, new() { Name = "Save" })
Page.GetByText("Journal Entry")
Page.Locator("[class*='sapMTile']")
```

### Screenshots on Failure
The base test class automatically captures a screenshot when any test fails.
Screenshots are saved to `/Screenshots` with the test name and timestamp.

## SAP Trial Tips

- **30-day trial** with 14-day extension available
- **Shared tenant** means you can't customize settings, but all guided tours work
- **35 guided tours** built in - start with Finance and Quality Inspection
- **Sample data** is pre-loaded, so apps will show real-looking data
- **Reset monthly** - the sandbox refreshes, so don't rely on data persistence

## What to Explore in the Trial

For the Publix QA role, focus on these areas:

1. **Finance Apps**: Journal entries, AP/AR, general ledger (Publix SAP team covers these)
2. **Quality Inspection**: Directly relevant to QA domain knowledge
3. **Procurement**: Purchase orders, supplier management
4. **Cross-Module Navigation**: How changes in one module affect others

## Adapting for Publix Interview

During the interview, you can reference:
- "I set up a Playwright .NET framework to automate SAP Fiori testing in the trial system"
- "I used the Page Object Model pattern to handle SAP's dynamic element IDs"
- "I tested cross-module flows between Finance and Procurement to understand integration points"
- "The framework captures screenshots on failure, which helps with defect documentation"

## Next Steps

- [ ] Add more Page Objects as you explore new SAP apps
- [ ] Write tests that follow the guided tour scenarios step by step
- [ ] Add data validation tests using the sample data
- [ ] Experiment with Playwright's trace viewer for debugging
- [ ] Try running tests in CI (GitHub Actions has free .NET support)
