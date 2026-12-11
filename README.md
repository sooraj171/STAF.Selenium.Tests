# STAF.Selenium.Tests

Sample project for the [STAF](https://github.com/sooraj171/STAF) test framework ([STAF.UI.API](https://www.nuget.org/packages/STAF.UI.API) on NuGet). Download it, run the included tests, or ask Cursor, GitHub Copilot, or Visual Studio to write the next test in the same style.

**Tags:** `STAF` `STAF.UI.API` `Selenium` `C#` `MSTest` `.NET 10` `UI automation` `page object model` `API testing` `Azure DevOps` `Jira` `MCP` `AI test generation`

## Download and run

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Chrome or Edge, then:

```bash
git clone https://github.com/sooraj171/STAF.Selenium.Tests
cd STAF.Selenium.Tests
dotnet test --settings STAFTests/testrunsetting.runsettings
```

When the run finishes, open `STAFTests/TestResults` for the HTML report. Setup details, package versions, and the folder map are in [Getting started](docs/getting-started/README.md).

## Ask an assistant to write a test

Open this folder in the editor and ask in plain language. The assistant uses the STAF page, action, and test pattern already in the repo.

| You ask | You get |
|---------|---------|
| Add a ParaBank login test | A test method that signs in and checks Accounts Overview |
| Add a page for this screen | A page class and an action class |
| Add an API test for this endpoint | A request helper, a response shape, and an API test |
| Automate this Azure DevOps or Jira test case | A draft test in `STAFTests/Tests/Draft/` |

```text
Add a ParaBank login test that opens the site, signs in, and checks Accounts Overview.
```

To start from a test case you already have, paste its link:

```text
Read this test case, play the steps, and save a draft STAF test:
https://dev.azure.com/your-org/your-project/_workitems/edit/31
```

A Jira issue link works the same way. How sign-in and draft review work is in [Test cases from Azure DevOps or Jira](docs/test-cases/README.md). Leave a draft in `Tests/Draft/` until you move that file into `STAFTests/Tests/`.

## More guides

| Guide | Open it for |
|-------|-------------|
| [Getting started](docs/getting-started/README.md) | Prerequisites, reports, layout, package versions |
| [Test cases from Azure DevOps or Jira](docs/test-cases/README.md) | Turning a work item into a draft test |
| [AI quick start](docs/ai/QUICK_START.md) | Prompts for a page, a UI test, or an API test |
| [Framework guide](docs/STAF-Framework-User-Guide.html) | Reporting and architecture |
| [All documentation](docs/README.md) | The full guide list |

Editors also read [AGENTS.md](AGENTS.md). Cursor skills are in `.cursor/skills/`. Copilot instructions are in `.github/copilot-instructions.md`.

## License

MIT License — Copyright © 2026 Sooraj Ramachandran.
