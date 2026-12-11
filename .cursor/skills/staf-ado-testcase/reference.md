# Azure DevOps + Playwright reference

## Work item REST (PAT)

```http
GET https://dev.azure.com/{org}/{project}/_apis/wit/workitems/{id}?$expand=All&api-version=7.1
Authorization: Basic base64(":" + pat)
```

`Microsoft.VSTS.TCM.Steps` is XML. Each `step` has two `parameterizedString` nodes: action, then expected result. Strip HTML before playing the step.

```xml
<steps id="0" last="2">
  <step id="1" type="ActionStep">
    <parameterizedString isformatted="true">Open the home page</parameterizedString>
    <parameterizedString isformatted="true">The standup board is visible</parameterizedString>
  </step>
</steps>
```

## Azure DevOps MCP

Server: `azure-devops`. Tool: `wit_work_item`.

| Arg | Example |
|-----|---------|
| `action` | `get` |
| `id` | `31` |
| `project` | `NUnitTestProject` |
| `expand` | `all` |

Auth flags on `AzureDevOps.Mcp.Server.exe`: `-a interactive`, `-a pat` (env `PERSONAL_ACCESS_TOKEN`), or `-a envvar` (env `ADO_MCP_AUTH_TOKEN`). Set `ado_mcp_project` to the project name.

Local file `STAFTests/ado.local.json`:

```json
{
  "organization": "soorajram",
  "project": "NUnitTestProject",
  "auth": "pat",
  "pat": ""
}
```

`auth` is `pat` or `interactive`.

## Jira Cloud

Local file `STAFTests/jira.local.json`:

```json
{
  "site": "https://sooraj171.atlassian.net",
  "email": "",
  "token": "",
  "project": "SCRUM"
}
```

```http
GET {site}/rest/api/3/myself
Authorization: Basic base64(email + ":" + token)
Accept: application/json
```

Search (Jira Cloud search/jql):

```http
GET {site}/rest/api/3/search/jql?jql={jql}&fields=summary,description,issuetype,status
```

Example JQL for the ParaBank login case: `summary ~ "Verify User is able to login successfully"`. When `project` is set, add `AND project = {project}`.

`description` is Atlassian document JSON. Read each text node in order. Numbered lines that look like steps become the actions. Expected results are lines that start with "Expected" or sit under an Expected heading.

## Playwright MCP

Server: `playwright-csharp`.

| Tool | Use |
|------|-----|
| `browser_navigate` | Open the application URL |
| `browser_snapshot` | Read the page before and after each step |
| `browser_click` | Click a control from the snapshot |
| `browser_type` | Type into a field |
| `browser_fill_form` | Fill several fields |
| `browser_select_option` | Choose a dropdown value |
| `browser_press_key` | Keyboard |
| `browser_check` / `browser_uncheck` | Checkbox or radio |
| `browser_take_screenshot` | Evidence when a step is unclear |
| `browser_close` | Close the browser when the case is finished |

Map snapshot targets to `By.Id` or a short `By.CssSelector`. Keep XPath short and only when id and CSS are not available.
