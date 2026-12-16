# .NET 8 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8 SDK required for this upgrade is installed on the machine.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8 upgrade.
3. Upgrade `ABAPIHFSer/ABAPIHFSer.csproj`. Keep the explicitly requested target frameworks `net472;netcoreapp3.1;net8.0`; validate and complete the multi-target port using `ABSettingsSer` as the reference, preserve target-specific service hosting and MongoDB code, and build for every target framework.

## Settings

### Excluded projects

The scope is limited to the requested service project. These referenced projects are not being modified as part of this project-specific upgrade; they already target the requested frameworks or are separate test/application projects.

| Project name | Description |
|:-------------|:------------|
| `ABAPIHF/ABAPIHF.csproj` | Referenced library; outside the requested service-project scope |
| `ABAPIHFModel/ABAPIHFModel.csproj` | Referenced library; already targets the requested frameworks |
| `ABAPIHFModelMongo/ABAPIHFModelMongo.csproj` | Referenced library; already targets the requested frameworks |
| `ABAPIHFModelMongo.Test/ABAPIHFModelMongo.Test.csproj` | Separate test project; outside the requested project scope |

### Project upgrade details

#### `ABAPIHFSer/ABAPIHFSer.csproj` modifications

Project properties changes:
- Retain `net472;netcoreapp3.1;net8.0`, as explicitly requested. Do not add the analyzer-suggested `net8.0-windows` target because it conflicts with the requested target list.

NuGet packages changes:
- Keep framework-specific package groups consistent with the reference project: legacy Windows service and configuration references only for `net472`, and supported hosting/service-controller and MongoDB driver packages for `netcoreapp3.1` and `net8.0`.
- Review the analyzer's deprecated `mongocsharpdriver` finding. It is currently confined to `net472`, while modern `MongoDB.Driver` references are already present for the newer targets. The analyzer recommendation repeats the same package ID and version, so do not make an unsupported or speculative package replacement; verify the legacy-target requirement and preserve behavior.

Feature upgrades:
- Validate and complete conditional compilation and hosting/service behavior across all three target frameworks using `ABSettingsSer` as the reference.
- Verify MongoDB purge logic uses APIs supported by each framework's configured driver.

Other changes:
- Preserve the existing service assembly metadata, configuration transforms, packaging assets, and `net472` installer/service designer behavior.
- Resolve build errors for each target framework without changing the user-requested target framework list.