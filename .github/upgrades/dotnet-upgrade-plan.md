# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that an .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade CTOPSlogger\CTOPSlogger.csproj
4. Run unit tests to validate upgrade in the projects listed below:
  (No test projects discovered)

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

Table below contains projects that do belong to the dependency graph for selected projects and should not be included in the upgrade.

| Project name                                   | Description                 |
|:-----------------------------------------------|:---------------------------:|
| (none)                                         |                             |

### Project upgrade details
This section contains details about each project upgrade and modifications that need to be done in the project.

#### CTOPSlogger\\CTOPSlogger.csproj modifications

Project properties changes:
  - Target framework should be changed from `net48` to `net8.0-windows`

Other changes:
  - Convert project file to SDK-style format (remove legacy property groups, imports, and migrate references)
