# .NET 8 Upgrade Plan: ABAPIHFSampleWebAPI

## Execution Steps

Execute steps sequentially in the order listed.

1. Validate that the .NET 8 SDK is installed.
2. Ensure `global.json` is compatible with the .NET 8 SDK.
3. Upgrade `ABAPIHFSampleWebAPI/ABAPIHFSampleWebAPI.csproj`. Restore and build the sample separately for each of the three target frameworks. Verify the legacy IIS entry point and run ASP.NET Core startup and route smoke checks where runtimes and configuration permit. Report any checks that cannot run.

## Settings

### Excluded projects

- `ABAPIHFModel/ABAPIHFModel.csproj`: Outside the requested sample scope; already targets all three requested frameworks. Do not duplicate `net8.0`.
- `ABAPIHFModelMongo/ABAPIHFModelMongo.csproj`: Outside the requested sample scope; already targets all three frameworks. Analyzer recommends replacing `mongocsharpdriver` with the same package and version.
- `ABAPIHF/ABAPIHF.csproj`: Outside the requested sample scope; already targets all three frameworks. Its flagged classic ASP.NET packages and `log4mongo-net` are already conditioned on `net472`; check via the sample's restore and build. The MongoDB recommendation is a self-replacement.
- `ABAPIHFModelMongo.Test/ABAPIHFModelMongo.Test.csproj`: Outside the requested sample scope; already targets all three frameworks.
- `ABAPIHFSer/ABAPIHFSer.csproj`: Outside the requested sample scope; already targets all three frameworks. Do not add a Windows-specific target or apply the MongoDB self-replacement.

### Aggregate NuGet packages modifications across all projects

- `log4mongo-net` (`0.10.0`): Retain for `net472` only. Verify a compatible logging path for the ASP.NET Core hosts.
- `Microsoft.AspNet.Mvc` (`5.2.7`), `Microsoft.AspNet.Razor` (`3.2.7`), `Microsoft.AspNet.WebApi.Core` (`5.2.7`), `Microsoft.AspNet.WebApi.WebHost` (`5.2.7`), `Microsoft.AspNet.WebPages` (`3.2.7`), and `Microsoft.Web.Infrastructure` (`1.0.0.0`): Retain for `net472` only. Use the `Microsoft.AspNetCore.App` framework reference for the modern hosts.
- `mongocsharpdriver` (`2.30.0`): Retain for `net472` where required; the analyzer's proposed replacement is identical. If the modern sample needs a direct MongoDB driver reference, verify the supported package and version against the existing dependency graph before adding it.
- Verify existing `AvioBrain.*` package assets for each target without relying on .NET Framework fallback. Change versions only if required and a compatible version is verified.

### Project upgrade details

#### `ABAPIHFSampleWebAPI/ABAPIHFSampleWebAPI.csproj` modifications

Project properties changes:
- Keep the existing SDK-style project. Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0`.
- Keep library output and IIS/System.Web hosting for `net472`; use executable output and ASP.NET Core hosting for `netcoreapp3.1` and `net8.0`.

NuGet packages changes:
- Apply the target-specific package and framework-reference split described above. Keep classic framework references and web transforms scoped to `net472`.

Feature upgrades:
- Preserve legacy startup and routing for `net472`. Port startup, routing, controllers, serialization, configuration, logging and relevant authentication/authorization integration to ASP.NET Core for both modern targets. Reuse shared logic where possible and verify behavior against the legacy host.

Other changes:
- Replace the stale reference to `ABAPIHFSampleModel2.csproj` with the existing multi-targeted `ABAPIHFSampleModel.csproj`, after verifying the model API aligns.
- Preserve framework-specific deployment/configuration files and keep build outputs isolated by target framework.
- Keep `netcoreapp3.1` as requested; report its end-of-support warning without suppressing it.
