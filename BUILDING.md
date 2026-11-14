# Building and validating MAXForge

The solution remains a Visual Studio 2010 project targeting .NET Framework 4.0. All three projects target the Client Profile. C# 4-compatible source remains required, but the projects deliberately omit LangVersion: the VS 2010 compiler rejects the numeric value 4 and supports its C# 4 features through its default mode. Core and Compiler use only references available in that profile. No external dependencies were added.

Compatibility correction: earlier validation used serviced Framework tools that accepted `/langversion:4`; those successful builds did not prove that the same switch worked in VS 2010. The unsupported setting has now been removed from all three projects and both compiler invocations in the validation script. The script reports the installed compiler version as well as MSBuild. On a newer compiler, default mode is not a C# 4 language restriction; actual VS 2010 validation remains a separate check.

## Build in place

Open MAXForge.sln in Visual Studio 2010 and build the desired configuration, or run from the repository root:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe" MAXForge.sln /t:Rebuild /p:Configuration=Debug /p:Platform=x86 /nologo
```

All configurations now select all three projects. Project references establish the order Core, Compiler, application. The executable's x64 Debug/Release settings now match the corresponding x86 debugging, optimization, constants and warning settings.

| Solution platform | Application architecture | Library architecture | Application output |
|---|---|---|---|
| x86 | x86 | Any CPU | MAXForge/bin/Debug or Release |
| x64 | x64 | Any CPU | MAXForge/bin/x64/Debug or Release |
| Any CPU | x64 | Any CPU | MAXForge/bin/x64/Debug or Release |
| Mixed Platforms | x64 | Any CPU | MAXForge/bin/x64/Debug or Release |

The existing Any CPU and Mixed Platforms application mappings to x64 are preserved. Select x86 to build for a 32-bit environment.

## Repeatable clean validation

On a Windows development machine with .NET 4 reference assemblies and the Framework v4.0.30319 MSBuild/C# tools, run:

```powershell
.\build\Verify-Build.ps1 -Startup
```

The script creates a separate temporary source tree for every configuration/platform pair, excluding bin and obj directories. It builds all eight combinations, compiles a dependency-free C# 4 smoke harness against .NET 4 Client reference assemblies and the freshly built outputs, and runs it with a 30-second timeout per test process. Nonzero build/test exits stop validation. Build logs and test output remain under the printed temporary directory for inspection. Existing repository binaries are neither deleted nor overwritten.

For a single combination:

```powershell
.\build\Verify-Build.ps1 -Configuration Debug -Platform x86 -Startup
```

Omit `-Startup` for model/compiler/registry tests only. Startup validation requires a Windows desktop session. It initializes MainForm, exercises its API Catalogue menu and browser filters, renders default/minimum browser sizes, and closes the windows. It reads existing application settings through the normal startup path, but does not create/open/save a project or modify settings. It does not automate the Program entry point or launch external documentation links. Renders are written alongside the test executable.

The harness checks independent cloning of source/properties, preservation of stored source in both compiler output formats, rejection of duplicate control names, and optionally MainForm startup/close. These are baseline regressions; they do not validate MAXScript syntax or runtime behaviour and do not cover the separate MainForm generation path.

## Language-option fix validation — 2026-11-04

After removing the numeric language option, `.\build\Verify-Build.ps1 -Platform x86,x64 -Startup` passed four clean builds (Debug/Release, x86/x64), each with zero warnings and errors, and all 48 smoke-group executions. Logs are under `G:\AppData\Temp\MAXForge-build-ca705a327fa24c23838a1da7fe7bb8cf`. These results use the installed serviced Framework tools, not the original VS 2010 compiler. No application source or project data changed; no new files were created for this fix. Reload the projects in VS 2010 and rebuild to verify that environment. No 3ds Max runtime validation was performed or required for this build-option correction.

## Earlier G1 results — 2026-11-04

- Command: `.\build\Verify-Build.ps1 -Startup`.
- All eight fresh builds passed: Debug and Release for x86, x64, Any CPU and Mixed Platforms.
- Each build reported zero warnings and zero errors.
- Four smoke cases passed in each configuration, for 32 successful case executions.
- Host MSBuild file version: 4.8.9037.0 (serviced Framework v4.0.30319 tools); target reference assemblies: .NET Framework 4.0 Client Profile; C# language version: 4.
- Logs: `G:\AppData\Temp\MAXForge-build-7b3b6fa9c0544853b566244678551935` (temporary machine-local artifacts).

Visual Studio 2010 IDE interaction and execution on an original .NET 4-only machine were not tested. The installed serviced runtime was used for smoke execution. Manual designer selection, movement, resizing, property editing, project round trips, export and 3ds Max validation remain separate checks. No application or Designer source was modified in this milestone.

## Files changed for G1

The later seed/browser milestone passed four clean Debug/Release x86/x64 builds with zero warnings/errors and 48 test-group executions, including catalogue UI integration and closing during loading. See API_REGISTRY.md for the final logs, render inspection and limits. Earlier counts below are retained as historical milestone results.

Subsequent Phase 2 validation extends the harness with five API registry groups. The 2026-11-04 registry run tested Debug/Release x86/x64: four fresh builds, zero warnings/errors and 36 successful smoke-group executions including startup. See API_REGISTRY.md for results and logs. The eight-build results above describe the earlier G1 milestone.

Created: BUILDING.md, build/Verify-Build.ps1, tests/BuildSmokeTests.cs.

Modified: MAXForge.sln, MAXForge/MAXForge.csproj, MAXForge.Core/MAXForge.Core.csproj, MAXForge.Compiler/MAXForge.Compiler.csproj, README.md, CHANGELOG.md and DEVELOPMENT_PLAN.md.
