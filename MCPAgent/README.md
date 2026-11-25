# MCP Sharp STAF Selenium – Agent Build

Self-contained MCP server for Selenium WebDriver + STAF code generation. The server uses **stdio** (stdin/stdout)—no network port or URL.

## Contents

- **publish/** – Published build (win-x64, self-contained, .NET 10).
  - **mcp-sharp-staf-selenium.exe** – MCP server binary used by Cursor / VS Code / Visual Studio.

## Usage

MCP configs in this repo already point here:

| Editor | Config |
|--------|--------|
| Cursor | `.cursor/mcp.json` → `MCPAgent/publish/mcp-sharp-staf-selenium.exe` |
| VS Code | `.vscode/mcp.json` → same |
| Visual Studio | `.mcp.json` → same |

Example:

```json
{
  "mcpServers": {
    "selenium-staf": {
      "command": "MCPAgent/publish/mcp-sharp-staf-selenium.exe",
      "args": []
    }
  }
}
```

Absolute path if needed:

```json
"command": "C:/repo/cursor/STAF.Selenium.Tests/MCPAgent/publish/mcp-sharp-staf-selenium.exe"
```

Restart the editor (or reload Copilot Agent) after updating the binary so **selenium-staf** picks up new tools.

## Rebuilding

From the **mcp-sharp-staf-selenium** repo:

```powershell
dotnet publish mcp-sharp-staf-selenium/mcp-sharp-staf-selenium.csproj `
  -c Release -r win-x64 --self-contained true `
  -o C:\repo\cursor\STAF.Selenium.Tests\MCPAgent\publish
```

Requires .NET 10 SDK. No SDK is required on machines that only **run** the published exe.
