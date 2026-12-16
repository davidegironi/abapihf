# .NET 8 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8 SDK required for this upgrade is installed on the machine.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8 upgrade.
3. Upgrade ABAPIHFModel.csproj, preserving the explicitly requested target frameworks `net472;netcoreapp3.1;net8.0`.
4. Upgrade ABAPIHFModelMongo.csproj, aligning its MongoDB library configuration and target-specific code with the supplied reference model while preserving the explicitly requested target frameworks `net472;netcoreapp3.1;net8.0`.

## Settings

### Excluded projects

No projects are excluded.

### Project upgrade details

#### ABAPIHFModel/ABAPIHFModel.csproj modifications

Project properties changes:
- Preserve the requested target frameworks `net472;netcoreapp3.1;net8.0`. Analysis suggested appending another `net8.0`, but that would duplicate the existing target and contradict the requested framework list.

Other changes:
- Validate project compatibility as a dependency of `ABAPIHFModelMongo`.

#### ABAPIHFModelMongo/ABAPIHFModelMongo.csproj modifications

Project properties changes:
- Preserve the requested target frameworks `net472;netcoreapp3.1;net8.0`. Analysis suggested appending another `net8.0`, but that would duplicate the existing target and contradict the requested framework list.

NuGet packages changes:
- Keep the framework-conditional MongoDB package references aligned with the supplied reference model: `mongocsharpdriver` 2.30.0 for `net472`, and `MongoDB.Driver` 2.30.0 for `netcoreapp3.1` and 3.12.0 for `net8.0`. The analyzer suggested replacing `mongocsharpdriver` with the same package ID and version; the reference uses that same configuration, so no different replacement is specified.

Other changes:
- Compare model code against the reference and resolve any target-framework compatibility issues discovered during the upgrade/build validation.
