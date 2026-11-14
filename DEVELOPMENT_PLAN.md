# MAXForge development goals

Audit date: 2026-11-04. Status: G1 complete; G4 bounded registry foundation, verified seven-entry seed and catalogue browser implemented. Broader API coverage and later phases remain pending. Initial observations below describe the pre-G1 baseline; see BUILDING.md and API_REGISTRY.md for subsequent implementation results.

## Scope and constraints

Read AGENTS.md, README.md, MAXForge.md and CHANGELOG.md. Inspected the solution and project configuration, core model and compiler source, MainForm persistence and generation paths, and designer event/public-member integration points. This is an initial architecture audit, not an exhaustive review of every custom control or a GUI regression test. Before changing any class, read it completely together with its partial classes and callers.

Retain Visual Studio 2010, C# 4.0, .NET Framework 4.0, the existing graphite theme, canvas-owned selection, public interfaces and existing project data. Extend existing components in small verified steps. As requested on 2026-11-04, derive bounded goals from MAXForge.md's phases, preserving AGENTS.md's stability constraints.

## Goal mapping to MAXForge.md

The phase sequence in section 20 now guides feature goals. The original G numbers below remain stable references, not a requirement to execute them numerically.

| MAXForge.md phase | Bounded work and status |
|---|---|
| 1 — Architecture audit | Initial audit and G1 build foundation complete; inspect relevant classes fully before each later change. |
| 2 — API registry | Metadata, version evidence, indexed lookup/search, versioned storage, seven Autodesk-documented seed entries and Tools > API Catalogue inspection/search implemented and tested under G4. Broad API coverage/import tooling remain future expansion. |
| 3 — Language analysis | G6: start with source-preserving lexical analysis and diagnostics, then limited parsing/symbols. |
| 4 — Runtime discovery | G7: investigate one documented runtime/version before implementing optional discovery. |
| 5 — Visual designer integration | G5: verified control/event schemas and source editing, preserving existing canvas selection. |
| 6 — Code generation | G3 and G8: integrate the existing compiler, preserve source and validate each output target. |
| 7 — Code editor intelligence | G6: consume tested language services and registry, rather than embedding analysis in MainForm. |
| 8 — Runtime testing | G7: explicit, logged testing in an identified disposable runtime environment. |
| 9 — Compatibility system | Extend evidence-based registry checks to project targets and plugin dependencies. |
| 10 — Regression/release | Validate MAXForge.md section 21 scenarios and report actual coverage. |

G2 remains a stability prerequisite for exposing new source-authoring or project metadata: MAXForge.md sections 17–18 and Test J require preservation of user data. It is not considered fixed by the separate API catalogue storage implementation.

## Observed baseline

| Area | Evidence and implication |
|---|---|
| Solution | Three traditional projects: MAXForge, MAXForge.Core and MAXForge.Compiler. No Git repository was found at H:\MAXForge. |
| References | MAXForge.csproj references Core and Compiler DLLs under Compiler/bin/Debug. Compiler correctly has a Core project reference. The executable targets the .NET 4 Client Profile, while the libraries target the full framework. Audit this mismatch before changing references. |
| Configurations | Mixed Platforms selects all three projects. x86/x64 solution configurations omit library Build.0 entries; Any CPU omits the executable Build.0 entry. A reliable full-solution build matrix needs explicit verification. |
| Core | Existing models already contain project global declarations, MacroScript metadata, rollout declarations/open/close bodies, control properties and event-handler dictionaries. Reuse these. |
| Persistence | MainForm.WriteProjectFile/ReadProjectFile handle version 1 XML. They preserve control properties/events and rollout declarations, but omit GlobalDeclarations, MacroScript category/tooltip/button text, IDs, timestamps and rollout Enabled/Visible. Version checking rejects unsupported versions. Saving already uses a temporary file followed by Replace/Move. |
| Generation | MainForm.GenerateScript builds its own layout-only source. Build, preview and export use this path rather than MAXForgeScriptGenerator. It omits stored handlers, declarations and custom properties; export offers only .ms. The compiler project already supports handlers, declarations and MacroScript output. |
| Behaviour difference | MainForm currently creates dialogs for each rollout; the compiler creates the primary rollout dialog. Integration must explicitly resolve this difference rather than silently changing multi-rollout behaviour. |
| Editor | ConfigureEditor makes the script view read-only. Event dictionaries and rollout source properties are hidden from the Property Grid. Existing storage needs an authoring workflow. |
| Designer | Canvas exposes SelectedDefinition, SelectedControlChanged, RolloutModified and ControlInteractionCompleted. MainForm already binds selection to the Property Grid. Preserve this coordination. |
| Testing | No automated test project or .maxforge fixture was found in the inventory. MAXForgeTestForm is a form whose constructor initializes its UI, not an automated regression suite. |

## Validation performed

Subsequent compatibility correction: the historical `/p:LangVersion=4` invocation below worked with the installed serviced tools but was rejected by the user's VS 2010 compiler. The explicit option has been removed from the projects and build script. Earlier statements that C# 4 was enforced describe those historical runs, not proof of original VS 2010 compatibility. Future validation must record the compiler version and distinguish default-mode serviced builds from VS 2010 builds.

Ran:

```powershell
& C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe MAXForge.sln /t:Build /p:Configuration=Debug '/p:Platform=Mixed Platforms' /p:LangVersion=4 /nologo /verbosity:minimal
```

Exit code 0; all three projects reported build outputs and no warnings or errors were printed. .NET Framework 4.0 reference assemblies are installed. This was an incremental baseline build using existing output folders, not proof of a clean build or correct dependency ordering. Application startup, interactive workflows, serialization round trips and 3ds Max execution were not tested. No supported 3ds Max version has been established by this audit.

## Work items and completion criteria

### G1 — Make the build reproducible

Status: complete, 2026-11-04. Internal references and solution mappings corrected; Client Profile alignment verified; C# 4 enforced; build procedure and regression harness added. Eight fresh builds passed with zero warnings/errors and 32 smoke-case passes including MainForm startup/close. No UI source changed. Manual visual inspection and full application regression remain outstanding; see BUILDING.md for precise coverage and runtime/toolchain limits.

Replace internal binary references with appropriate project references after checking framework-profile compatibility. Correct solution configuration mappings without upgrading the framework or project format. Add a documented repeatable build procedure and a minimal compatible regression harness.

Completion: clean Debug and Release builds compile every required project with C# 4 constraints and .NET 4 references, without relying on old Debug DLLs. Record warnings, architecture targets and toolchain details. Confirm application startup and preserve the existing layout. First expected changes: solution/project files and build/test documentation; no UI redesign.

### G2 — Protect project data

Inventory every persisted model field against the XML reader/writer. Move serialization into a testable component only as needed, keeping MainForm as the command coordinator. Preserve existing temporary-write behaviour; define explicit format evolution, version 1 loading and unknown-metadata handling before extending the format.

Completion: old version 1 fixtures still open; save/reopen preserves declarations, event bodies, custom properties, MacroScript metadata, identities and other documented project state. Tests cover multiline/Unicode source, malformed files, unsupported versions and failed saves that leave the existing file intact. Unsupported metadata must be preserved or rejected explicitly, never silently lost.

### G3 — Connect the existing compiler to the application

Route build, preview, copy and export through a shared compiler entry point. Preserve indentation/newline preferences, diagnose unsupported controls and resolve dialog-hosting behaviour explicitly. Honour MacroScript selection and choose .ms/.mcr consistently. Inspect and verify the compiler's control syntax before treating integration as correctness.

Completion: all user-facing generation paths produce consistent output; fixtures demonstrate declarations, event bodies, properties, strings, multiple rollouts and both output formats. Duplicate names and unsupported constructs produce useful diagnostics. Document any intentional behaviour change. Verify syntax against Autodesk documentation and record runtime validation separately.

### G4 — Introduce a bounded API registry

Status: bounded goal complete, 2026-11-04, corresponding to MAXForge.md Phase 2. Core contains metadata, immutable indexing, evidence-aware search, standalone XML storage and seven documentation-backed seed entries. Tools > API Catalogue exposes inspection/search in a themed form. The latest four clean builds and 48 test-group executions passed with zero warnings/errors. Runtime discovery, project compatibility reports and broad API coverage remain future work. See API_REGISTRY.md.

Add API metadata, indexing and search behind a dedicated namespace or component. Represent symbol kind, signatures, documentation sources, version evidence, plugin dependencies and verification status. Start with a small documented control/event set useful to the current application. Do not claim exhaustive API coverage.

Completion: metadata loads, validates and searches independently of WinForms; unknown availability stays unknown; conflicting documented and discovered information retains provenance; tests cover duplicate symbols, overloads, malformed metadata and version filtering. Verify each seeded API against authoritative Autodesk documentation before adding it.

### G5 — Deliver an event-authoring workflow

Use verified control/event schemas and existing model source fields to expose a focused event editor. Start with a button event and rollout declarations, then expand. Keep generated preview distinct from editable source and retain canvas-owned selection and dirty-state tracking.

Completion: design a button utility, enter an event body and helper declaration, move/resize the control, save, reopen and export without losing source. Invalid or unrecognized event information remains recoverable and receives a diagnostic. Manually validate the exported utility in an identified compatible 3ds Max installation when available.

### G6 — Add language services incrementally

Introduce a source-position-preserving lexer and limited parser outside MainForm. Start with comments, strings, identifiers, declarations, functions and rollout events. Preserve unsupported and incomplete source. Build highlighting and completion from language symbols and the registry only after analysis is testable.

Completion: fixtures distinguish supported, incomplete and unsupported syntax; diagnostics have useful locations; editing does not rewrite user code; background analysis remains compatible with .NET 4 and marshals UI updates correctly.

### G7 — Add optional runtime discovery and testing

Investigate documented integration for an explicitly identified 3ds Max version. Separate passive discovery from execution, cache discovered metadata with provenance, and expose connection state and errors. Never execute project source on load.

Completion: explicit discovery and execution commands report actual outcomes, unavailable runtimes are handled clearly, and validation uses disposable scenes. Record runtime/plugin versions and distinguish documentation, static checks and executed tests.

### G8 — Expand outputs after the foundation is reliable

Build on tested generation and persistence to support richer multi-rollout hosting, multi-file projects and distinct utility/plugin targets. Each target needs documented syntax, fixtures and appropriate runtime tests.

Completion: supported targets have explicit contracts and no placeholder success paths; the end-to-end cases in MAXForge.md have recorded results and remaining limitations. Do not mark the broad roadmap complete based on interface availability.

## Next implementation milestone

### Active user-requested goal — MAXForge.md sections 4–6

Implement practical MAXScript language intelligence, extend the existing version-aware API registry, and add optional controlled runtime API discovery. This goal supersedes the previously bounded G4 completion as the scope for further registry work; that earlier milestone remains a completed foundation, not full API coverage.

1. Establish documented grammar and a coverage matrix for every construct listed in section 4. Implement a reusable source-preserving lexer, syntax nodes, positioned diagnostics and parser recovery for incomplete editing input. Expand expressions, statements, declarations, functions, scopes and structured definitions through tested slices. Preserve unsupported source explicitly.
2. Extend the existing MaxForge.MaxScriptAPI metadata and indexing only where gaps remain against section 5. Preserve version-specific evidence, provenance, plugin dependencies, confidence and unknown metadata. Add verified symbols and language-symbol integration without fabricating signatures or availability.
3. Investigate documented integration for identified local 3ds Max versions. Implement installation configuration/detection, capability identification, explicit read-only discovery, structured capture/import, evidence-preserving merges and version/plugin-aware caching. Report failures and incomplete discovery. Do not instantiate arbitrary objects, invoke unknown functions or mutate scenes for discovery.
4. Validate each slice with compatible builds and regression fixtures, document exact grammar/API coverage, and distinguish static checks from actual 3ds Max execution. Preserve the application, source and project data. All form changes must follow AGENTS.md's VS 2010 Designer structure and design-time/runtime graphite styling rules.

First implementation slice: source-position-preserving lexical analysis and diagnostics, followed by recoverable parsing. No language implementation or runtime discovery is claimed complete by recording this goal. Full completion requires demonstrated coverage of the requested requirements; unavailable runtime validation must be reported explicitly.

Begin MAXForge.md Phase 3 with source-preserving lexical analysis and diagnostics, followed by limited parsing/symbol support. Expand verified API coverage incrementally. Complete G2 before source-authoring/project-metadata expansion. G3 remains the generation integration work for Phase 6. Update this checklist and CHANGELOG.md as each bounded goal is actually verified; do not equate a small catalogue with comprehensive API support.
