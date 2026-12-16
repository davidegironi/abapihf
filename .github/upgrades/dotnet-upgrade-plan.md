# .NET 8 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8 SDK required for this upgrade is installed on the machine.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8 upgrade.
3. Upgrade `ABAPIHF/ABAPIHF.csproj`, retaining `net472` and adding the explicitly requested `netcoreapp3.1` and `net8.0` targets. Preserve the existing classic ASP.NET behavior for `net472`, and port framework-specific code and dependencies for the newer targets.

## Settings

### Excluded projects

Projects below were already handled in the previous approved plan and are not part of this correction, which is specifically focused on the `ABAPIHF` library.

| Project name                              | Description                                      |
|:------------------------------------------|:------------------------------------------------:|
| `ABAPIHFModel/ABAPIHFModel.csproj`        | Already targets the requested frameworks        |
| `ABAPIHFModelMongo/ABAPIHFModelMongo.csproj` | Already targets the requested frameworks and package configuration |
| `ABAPIHFModelMongo.Test/ABAPIHFModelMongo.Test.csproj` | Not the requested project; no test project was discovered |

### Aggregate NuGet packages modifications across all selected projects

| Package Name                  | Current Version | New Version | Description |
|:------------------------------|:---------------:|:-----------:|:------------|
| `log4mongo-net`               | 0.10.0          |             | No supported version was found for the newer targets. Preserve legacy use only where valid for `net472`; provide a compatible logging path for `netcoreapp3.1` and `net8.0`. |
| `Microsoft.AspNet.Mvc`        | 5.2.7           |             | Classic MVC package is not the modern target implementation; use ASP.NET Core MVC via the framework reference on newer targets and retain the classic path for `net472`. |
| `Microsoft.AspNet.Razor`      | 3.2.7           |             | Classic Razor package functionality is replaced by the ASP.NET Core framework on newer targets; retain only for `net472` if required. |
| `Microsoft.AspNet.WebApi`     | 5.2.7           |             | Replace classic Web API integration with ASP.NET Core framework functionality for newer targets; retain the legacy path for `net472`. |
| `Microsoft.AspNet.WebApi.Core`| 5.2.7           |             | No supported version was found for the newer targets; port controller/request handling to ASP.NET Core and retain legacy references for `net472`. |
| `Microsoft.AspNet.WebApi.WebHost` | 5.2.7        |             | No supported version was found for the newer targets; use ASP.NET Core hosting for them and retain the legacy path for `net472`. |
| `Microsoft.AspNet.WebPages`   | 3.2.7           |             | Replace classic web pages functionality with supported ASP.NET Core functionality for newer targets; retain the legacy path for `net472` if required. |
| `Microsoft.Web.Infrastructure`| 1.0.0.0         |             | Functionality is provided by the newer framework path; retain only for `net472` if required. |

`mongocsharpdriver` 2.30.0 was also flagged, but the analyzer's recommendation is the identical package ID and version. Keep its existing legacy-target configuration unless the code review identifies a concrete replacement requirement.

### Project upgrade details

#### `ABAPIHF/ABAPIHF.csproj` modifications

Project properties changes:
- Change target frameworks from `net472` to `net472;netcoreapp3.1;net8.0`.
- Keep target-specific references and package groups conditional so classic ASP.NET dependencies remain confined to `net472` and newer targets use supported ASP.NET Core framework functionality.

NuGet packages changes:
- Resolve the incompatible or framework-provided classic ASP.NET packages listed above for the newer targets, while preserving any required legacy packages for `net472`.
- Address `log4mongo-net` on newer targets without inventing an unsupported package version; preserve existing behavior through a compatible implementation or an explicitly justified removal after examining its usage.
- Keep `mongocsharpdriver` unchanged unless code review identifies a distinct supported replacement; the analyzer recommendation repeats the same package and version.

Feature upgrades:
- Port `System.Web`, ASP.NET MVC 5, and ASP.NET Web API 2-specific code to ASP.NET Core equivalents for `netcoreapp3.1` and `net8.0`, including request/response helpers, controllers, selectors, dependency injection, configuration, and logging. Use target-specific implementations or conditional compilation as needed to retain `net472` behavior.

Other changes:
- Review existing `AvioBrain.*` dependencies for compatibility with all three target frameworks and preserve API behavior across targets.
- Build the project for each target framework and resolve compatibility errors before completion.
