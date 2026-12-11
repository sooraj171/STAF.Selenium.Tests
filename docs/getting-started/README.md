# Getting started

Clone the repo, run the sample tests, and open the HTML report. Return to the [project README](../../README.md) for the AI workflow.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 or later, or VS Code with the C# Dev Kit
- Chrome or Edge for UI tests

## Run the samples

```bash
git clone https://github.com/sooraj171/STAF.Selenium.Tests
cd STAF.Selenium.Tests
dotnet test --settings STAFTests/testrunsetting.runsettings
```

`dotnet test` restores and builds first. The project file points at `STAFTests/testrunsetting.runsettings`. In Visual Studio, choose **Test → Configure Run Settings → Select Solution Wide runsettings File** when a run does not pick that file up.

Run one sample class:

```bash
dotnet test --filter "ClassName~ParaTests" --settings STAFTests/testrunsetting.runsettings
```

URLs, browser, and sample account values are in `STAFTests/testrunsetting.runsettings` (`purl`, `userName`, `password`, and related keys). Database and optional mail settings are in `STAFTests/appsettings.json`.

After a run, open `STAFTests/TestResults`. Each test has an HTML report, and the assembly summary is `ResultTemplateFinal.html`.

## What the samples cover

| Area | Examples |
|------|----------|
| UI tests | `ParaTests`, `GoogleSearchTest`, `ReportingSamplesTests`, `WebDriverExtensionsSamplesTests` |
| API and data | `APITests`, `ExcelTests`, `DatabaseSamplesTests` |
| Pages | `LoginPage`, `AboutUsPage`, `AccountsOverviewPage` |
| Actions | `Login`, `AboutUs`, `AccountsOverview` |
| Reporting | `ReportResult`, `ReportElement*`, `ReportResultAPI` |
| Accessibility | Axe scan in `ParaTests.LoginToApp` |

Release history for the .NET 10 upgrade is in [RELEASE_NOTES.md](../../RELEASE_NOTES.md).

## Layout

```
STAF.Selenium.Tests/
├── STAFTests/          Pages, Actions, Tests, Requests, APIData
├── docs/               Guides, including this page
├── MCPAgent/           selenium-staf and azure-devops MCP servers
├── .cursor/skills/     Cursor skills
└── .github/            Copilot instructions and Visual Studio agents
```

| Folder | Role |
|--------|------|
| `STAFTests/Pages/` | Locators |
| `STAFTests/Actions/` | Flows that report each step |
| `STAFTests/Tests/` | Test methods |
| `STAFTests/Tests/Draft/` | Tests generated from Azure DevOps or Jira, waiting for your review |
| `STAFTests/Requests/` | REST helpers |
| `STAFTests/APIData/` | Response DTOs |

After you add or rename a page, action, or test, refresh the symbol index:

```bash
pwsh tools/UpdateAiIndex.ps1
```

`powershell -File tools/UpdateAiIndex.ps1` works in Windows PowerShell. Add `-Discover` to list classes under Pages, Actions, Tests, Requests, and APIData.

## Packages

`STAFTests/STAF.Selenium.Tests.csproj` targets **net10.0**.

| Package | Version |
|---------|---------|
| STAF.UI.API | 4.4.4 |
| Microsoft.NET.Test.Sdk | 18.10.1 |
| MSTest.TestAdapter | 4.4.1 |
| MSTest.TestFramework | 4.4.1 |
| RestSharp | 114.0.0 |
| HtmlAgilityPack | 1.13.0 |

STAF.UI.API 4.4.4 opens a page with `driver.Navigate().GoToUrl(...)` on the test base `driver`.
