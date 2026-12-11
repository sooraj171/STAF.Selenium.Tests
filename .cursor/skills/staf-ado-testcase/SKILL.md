---
name: staf-ado-testcase
description: >-
  Reads an Azure DevOps or Jira test case, plays every step in the application
  with the Playwright MCP, then saves a STAF Selenium test under
  STAFTests/Tests/Draft that inherits TestBaseClass. Use when the user gives an
  Azure DevOps work item, a Jira issue or site, a test-case URL, or asks to
  automate a test case from Azure DevOps or Jira with the STAF framework.
---

# Azure DevOps or Jira test case → draft STAF test

Playwright MCP performs the case. The saved code is the Selenium framework (`TestBaseClass`, `PageBaseClass`, Actions). The new test stays in `STAFTests/Tests/Draft/` until the user moves it into `STAFTests/Tests/`.

Follow **staf-page-action** for the page and action, and **staf-ui-test** for the test method. Tool names and the work-item REST shape are in [reference.md](reference.md).

## Ask before any tracker call

Stop and confirm the tracker. Do not call Azure DevOps or Jira until the user has chosen sign-in.

**Azure DevOps**

1. **Integrated sign-in** — Azure DevOps MCP with `-a interactive`. Organization comes from the user (example: `soorajram`). They complete the Microsoft prompt.
2. **PAT** — read `STAFTests/ado.local.json` (gitignored). If that file is missing, ask the user to copy `STAFTests/ado.local.example.json` and fill `pat`, or to paste a token this turn.

**Jira Cloud**

Read `STAFTests/jira.local.json` (gitignored). Jira Cloud needs the site, the Atlassian account email, and an API token. A token alone is not enough. If the file is missing, ask the user to copy `STAFTests/jira.local.example.json` and fill `email` and `token`. Default site for this user is `https://sooraj171.atlassian.net`.

If they paste a token in chat, write it only to the matching `*.local.json` and do not repeat it. Never commit that file, never put the token in source, runsettings, or the chat reply.

## Checklist

```
- [ ] Tracker and auth recorded (Azure interactive, Azure PAT, or Jira email + API token)
- [ ] Test case loaded (title, steps, expected results)
- [ ] App URL known; app is running if it is local
- [ ] Playwright played every step and the expected result matched
- [ ] Page, Action, and Draft test saved
- [ ] dotnet test for that method passed
- [ ] User told the draft path; file left in Draft
```

## 1. Load the test case

Need the work item id and project. From a URL such as `https://dev.azure.com/soorajram/NUnitTestProject/_workitems/edit/31`, the org is `soorajram`, the project is `NUnitTestProject`, and the id is `31`.

**Interactive:** MCP `wit_work_item` with `action: get`, `id`, `project`, `expand: all`.

**PAT:** same MCP tool when `azure-devops` is connected with `-a pat` (`PERSONAL_ACCESS_TOKEN`) or `-a envvar` (`ADO_MCP_AUTH_TOKEN`). When that server is not connected, GET the work item with the REST call in [reference.md](reference.md).

Read `System.Title`, `System.WorkItemType`, `System.Description`, and `Microsoft.VSTS.TCM.Steps`. Parse each step into action text and expected text. If the type is not Test Case, or there are no steps, show what you found and ask how to proceed.

**Jira:** confirm the account with `GET /rest/api/3/myself` (Basic auth, `email:token`). Search with the JQL call in [reference.md](reference.md). Read `summary`, `issuetype`, and `description`. Turn the description into steps. If the issue has Xray or Zephyr step fields, use those steps instead. If the search returns nothing, show that and ask before creating an issue. The ParaBank login case already automated from Azure DevOps work item 31 is the same scenario: open `https://parabank.parasoft.com/`, sign in, and confirm Accounts Overview.

Take the application URL from the steps. If they do not name one, ask. Do not assume a product URL.

## 2. Play the steps with Playwright MCP

Use the `playwright-csharp` server (`browser_navigate`, `browser_snapshot`, `browser_click`, `browser_type`, and the other tools in [reference.md](reference.md)). Cursor config is `.cursor/mcp.json`. The command is the sibling exe `../STAF.Playwright.Tests/MCPAgent/PlaywrightCSharpMcp.exe`. If that server is not connected, play the steps with the IDE browser and say so in the result.

For a local URL, start the app when nothing is listening. Agile Standup, when that is the app in the case, is `dotnet run --project src/STAF.AgileStandup` from `C:/repo/cursor/STAF.AgileStandup` and listens on `http://127.0.0.1:5088`.

For each step:

1. `browser_snapshot`
2. Perform the action
3. Snapshot again and check the expected result
4. Record the locator you used (role, accessible name, id, or stable attribute)

On a mismatch, fix the action once from the new snapshot. If it still fails, stop and report the step number, what the page showed, and what the case expected. Do not write the test for a flow that did not pass.

## 3. Save framework code

| Piece | Where | Rule |
|-------|--------|------|
| Page | `STAFTests/Pages/{Screen}Page.cs` | `PageBaseClass`, locators in `#region ObjectIdentifierValues`, `FindAppElement` |
| Action | `STAFTests/Actions/{Screen}.cs` | Inherits the page. One method per case step group. `ReportResult` on every step. Return `this` or the next action |
| Test | `STAFTests/Tests/Draft/{Feature}Tests.cs` | Inherits `TestBaseClass`. Namespace `STAFTests`. Thin method: open the URL, then the action chain |

Reuse an existing page or action when the screen is already there. Prefer `By.Id` or `By.CssSelector` from the recorded snapshot. Add a runsettings parameter for the application URL when `url` / `purl` are the wrong product. No secrets in runsettings.

STAF.UI.API 4.4.4 has no `NavigateTo` method. Open the page with `driver.Navigate().GoToUrl(...)` on the base `driver`. `FindAppElement` waits for elements.

```csharp
namespace STAFTests
{
    [TestClass]
    public class FeatureDraftTests : TestBaseClass
    {
        [TestMethod]
        public void Feature_Scenario_Expected()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["purl"].ToString());
            new Feature(driver, TestContext)
                .CompleteTheCase()
                .VerifyExpectedResult();
        }
    }
}
```

After new page or action types, run `pwsh tools/UpdateAiIndex.ps1`.

## 4. Run locally

```powershell
dotnet test --filter "FullyQualifiedName~STAFTests.FeatureDraftTests.Feature_Scenario_Expected" --settings STAFTests/testrunsetting.runsettings
```

If it fails, fix the page or action from the failure and run that filter again. Leave the test in `STAFTests/Tests/Draft/`. Tell the user the path and that they can move the file to `STAFTests/Tests/` after they accept it. Do not move it yourself.
