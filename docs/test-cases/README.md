# Test cases from Azure DevOps or Jira

Ask the agent to turn a test case into a STAF UI test. Setup for clone and `dotnet test` is in [Getting started](../getting-started/README.md). The short AI overview is the [project README](../../README.md).

## What happens

1. You paste an Azure DevOps work item or a Jira issue.
2. The agent reads the title, the steps, and the expected results.
3. It plays those steps in the browser.
4. It saves a draft test that inherits `TestBaseClass` and calls page actions.
5. You run that test. When you accept it, move the file from `STAFTests/Tests/Draft/` to `STAFTests/Tests/`.

The Cursor skill is [staf-ado-testcase](../../.cursor/skills/staf-ado-testcase/SKILL.md).

## Examples already in the trackers

| Tracker | Case | Steps live in |
|---------|------|----------------|
| Azure DevOps | [Work item 31](https://dev.azure.com/soorajram/NUnitTestProject/_workitems/edit/31), org `soorajram`, project `NUnitTestProject` | Test Case step field (action and expected result) |
| Jira Cloud | [SCRUM-31](https://sooraj171.atlassian.net/browse/SCRUM-31) on `https://sooraj171.atlassian.net` | Issue description |

SCRUM-31 is in project **Test Project Team** (key `SCRUM`). That project is team-managed. Its types are Epic, Feature, Task, and Subtask, so the case is a Task labeled `test-case`. The description has the ParaBank steps: open `https://parabank.parasoft.com/`, sign in, and confirm Accounts Overview.

The matching draft is `STAFTests/Tests/Draft/LoginDraftTests.cs`. It reuses `Login` and `AccountsOverview`.

```bash
dotnet test --filter "FullyQualifiedName~STAFTests.LoginDraftTests.Login_ValidCredentials_ShowsAccountsOverview" --settings STAFTests/testrunsetting.runsettings
```

## Sign-in

Keep tokens in the local file only. Those files are gitignored. The example files have empty secret fields.

| Tracker | Copy from | Save as | Fill in |
|---------|-----------|---------|---------|
| Azure DevOps | `STAFTests/ado.local.example.json` | `STAFTests/ado.local.json` | `organization`, `project`, `auth` (`pat` or `interactive`), `pat` |
| Jira Cloud | `STAFTests/jira.local.example.json` | `STAFTests/jira.local.json` | `site`, `email`, `token`, `project` |

```powershell
Copy-Item STAFTests\ado.local.example.json STAFTests\ado.local.json
Copy-Item STAFTests\jira.local.example.json STAFTests\jira.local.json
```

Azure DevOps can use a personal access token in `ado.local.json`, or the **azure-devops** MCP server with interactive sign-in. See [MCPAgent/README.md](../../MCPAgent/README.md).

Jira Cloud needs the Atlassian account email and an API token from [Atlassian account security](https://id.atlassian.com/manage-profile/security/api-tokens). The token is sent with that email. Create the token while signed in to the Jira site you put in `site`.

## Browser used to play the steps

Playback uses the **playwright-csharp** server in `.cursor/mcp.json`. Its command is `../STAF.Playwright.Tests/MCPAgent/PlaywrightCSharpMcp.exe`. When that server is not connected, the agent can play the steps in the IDE browser and still save the Selenium test.
