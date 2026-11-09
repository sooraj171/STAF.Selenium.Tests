# Release Notes

## Dependency refresh (STAF.UI.API 4.4.5)

Direct package references in `STAFTests/STAF.Selenium.Tests.csproj` are on the latest stable versions. The project still targets **net10.0**. STAF.UI.API **4.4.5** does not change the public API. **MSTest.TestFramework** and **MSTest.TestAdapter** both move to **4.5.2**; an older pin fails restore with **NU1605**.

| Package | Previous | Updated |
|---------|----------|---------|
| STAF.UI.API | 4.4.4 | 4.4.5 |
| Microsoft.NET.Test.Sdk | 18.10.1 | 18.11.0 |
| MSTest.TestAdapter | 4.4.1 | 4.5.2 |
| MSTest.TestFramework | 4.4.1 | 4.5.2 |
| RestSharp | 114.0.0 | 114.1.0 |
| HtmlAgilityPack | 1.13.0 | 1.13.1 |

STAF.UI.API 4.4.5 also updates packages it brings in: Selenium.WebDriver and Selenium.Support **4.52.0**, Microsoft.Data.SqlClient **7.1.1**, Deque.AxeCore.Selenium **4.14.0**, Microsoft.Extensions.Configuration.Json **10.0.14**, and System.Security.Cryptography.Pkcs **10.0.14** (replacing the vulnerable 9.0.18 build). ClosedXML stays at **0.105.1**.

## Dependency refresh (STAF.UI.API 4.4.4)

Direct package references in `STAFTests/STAF.Selenium.Tests.csproj` were updated as follows. The project still targets **net10.0**.

| Package | Previous | Updated |
|---------|----------|---------|
| STAF.UI.API | 4.4.2 | 4.4.4 |
| Microsoft.NET.Test.Sdk | 18.3.0 | 18.10.1 |
| MSTest.TestAdapter | 4.2.3 | 4.4.1 |
| MSTest.TestFramework | 4.2.3 | 4.4.1 |
| RestSharp | 113.1.0 | 114.0.0 |
| HtmlAgilityPack | 1.12.4 | 1.13.0 |

MCP configs (`.cursor/mcp.json`, `.vscode/mcp.json`, `.mcp.json`) now include **azure-devops** (`MCPAgent/AzureDevOps/AzureDevOps.Mcp.Server.exe`) next to **selenium-staf**. See [MCPAgent/README.md](MCPAgent/README.md).

## Project upgraded to .NET 10

The project has been upgraded from **.NET 8** to **.NET 10**.

### Details

- **Target framework:** `net8.0` → `net10.0`
- **Prerequisites:** .NET 10 SDK is required to build and run the project. See [Prerequisites](README.md#prerequisites) in the README.

### Dependency updates (aligned with .NET 10)

| Package | Previous | Updated |
|---------|----------|---------|
| Microsoft.NET.Test.Sdk | 18.0.1 | 18.3.0 |
| MSTest.TestAdapter | 4.0.2 | 4.1.0 |
| RestSharp | 113.0.0 | 113.1.0 |
| HtmlAgilityPack | 1.12.4 | 1.12.4 (unchanged) |
| STAF.UI.API | 4.3.3 | 4.4.0 |

Build and test execution have been verified on .NET 10.
