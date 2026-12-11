# MCP servers

This folder ships two local MCP servers. Both use **stdio** (stdin/stdout). No port or URL is required. This repo already points Cursor, VS Code, and Visual Studio at them.

| Server | Executable | Role |
|--------|------------|------|
| **selenium-staf** | `MCPAgent/publish/mcp-sharp-staf-selenium.exe` | Browser automation and STAF-aware code generation |
| **azure-devops** | `MCPAgent/AzureDevOps/AzureDevOps.Mcp.Server.exe` | Azure DevOps tools (work items, repos, pipelines, and the other domains enabled by `-d all`) |

## Checked-in configuration

Open the solution from the repo root (the folder that contains `STAF.Selenium.Tests.sln` and `MCPAgent/`).

| Editor | File | Server object |
|--------|------|----------------|
| Cursor | [.cursor/mcp.json](../.cursor/mcp.json) | `mcpServers` |
| VS Code | [.mcp.json](../.mcp.json) (solution root) | `mcpServers` |
| Visual Studio | [.mcp.json](../.mcp.json) (solution root) | `servers` |

VS Code Copilot reads the solution-root `.mcp.json` directly. `.vscode/mcp.json` is not used.

**selenium-staf** (all three editors):

```json
"command": "MCPAgent/publish/mcp-sharp-staf-selenium.exe"
```

**azure-devops** signs in interactively and enables every domain.

VS Code uses the portable `mcpServers` entry. Set the `ADO_ORG` environment variable to the organization name (for example `contoso`). Portable config does not support `${input:...}` prompts.

```json
"command": "MCPAgent/AzureDevOps/AzureDevOps.Mcp.Server.exe",
"args": ["${ADO_ORG}", "-a", "interactive", "-d", "all"]
```

Cursor and Visual Studio still prompt for the organization (`ado_org`):

```json
"command": "MCPAgent/AzureDevOps/AzureDevOps.Mcp.Server.exe",
"args": ["${input:ado_org}", "-a", "interactive", "-d", "all"]
```

Optional environment values in the same config scope the server to one project or team. Leave them empty to choose later:

- `ado_mcp_project`
- `ado_mcp_team`

### Cursor

Config is in `.cursor/mcp.json` (`mcpServers`). On first use, approve **selenium-staf** and **azure-devops**, and enter the Azure DevOps organization when prompted (for example `contoso`).

### VS Code

Config is the `mcpServers` object in the solution-root `.mcp.json`. Start or enable both servers from the MCP panel. Set `ADO_ORG` before **azure-devops** starts. `.vscode/mcp.json` is not read.

### Visual Studio (Copilot Agent mode)

Config is the `servers` object in the same solution-root `.mcp.json`. GitHub Copilot discovers it when the solution is opened from the repo root. The `ado_org` input asks for the organization name.

- **GitHub Copilot Chat** → mode **Agent** → enable **selenium-staf** and **azure-devops** when prompted.
- Optional: merge the same `servers` block into `%USERPROFILE%\.mcp.json` for a user-wide config, or into `.vs/mcp.json` if you need an absolute path to an exe.

## Using the servers in another project

Copy `MCPAgent/publish/` for **selenium-staf**, and `MCPAgent/AzureDevOps/` for **azure-devops**. Point `command` at those exes. Use an absolute path when the client does not run from the repo root:

```json
"command": "C:/path/to/YourTestProject/MCPAgent/publish/mcp-sharp-staf-selenium.exe"
```

Example fragments:

- [mcp-config.example.json](mcp-config.example.json) — selenium-staf (`mcpServers`)
- [AzureDevOps/mcp-config.example.json](AzureDevOps/mcp-config.example.json) — azure-devops (`servers` + `inputs`, Visual Studio)

## What is not in this folder

The **selenium-staf** source lives in [mcp-sharp-staf-selenium](https://github.com/sooraj171/mcp-sharp-staf-selenium). This repo includes the published Windows executable only. There is no rebuild script here; replace `MCPAgent/publish/` with a new publish output when you rebuild that project.

The test project does not reference either server at build or `dotnet test` time.
