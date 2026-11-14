# MAXScript API registry foundation

Implemented 2026-11-04 under MAXForge.md Phase 2 (sections 5, 7, 14 and 20). The registry now includes a small documentation-backed sample and an application search window. It is not a complete API catalogue, parser, completion provider or runtime integration.

## Using the catalogue browser

Build and launch MAXForge, then select **Tools > API Catalogue...**. A project does not need to be open. The window loads the bundled catalogue on a BackgroundWorker and caches its immutable registry. Type the beginning of a symbol name, choose a category, and enter a release year (or leave it blank). Select a result to inspect its signature, description, parameters and evidence. **Open Autodesk Help** opens the selected source only on an explicit click. Loading/searching performs no network access or script execution.

Seven entries are bundled: button (basic declaration only), button.pressed, button.rightclick, button.tooltip, classOf, superClassOf and isKindOf. Their sources were checked on 2026-11-04:

- [Autodesk 2026 Button UI Control](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/Rollout-User-Interface-Controls/Rollout-User-Interface-Controls-3/GUID-E03EED5F-E21F-4C2F-AFA9-BA16A6602ACA.html).
- [Autodesk 2026 Value methods](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Language-Reference/Values/GUID-560852AE-1A09-4464-9E96-14C643EA5C6C.html).

The sample deliberately records documentation evidence only for 2026. Other release years return Unknown, not Unavailable. No entry claims runtime testing. Descriptions are short independent summaries; the application stores links rather than reproducing full documentation. The button signature is explicitly a basic subset, not a complete control schema.

## Integration

The dedicated `MaxForge.MaxScriptAPI` namespace is compiled into the existing MAXForge.Core assembly. This avoids another project and remains independent of Windows Forms. The browser consumes it through the application's existing Core reference. The new menu opens a dedicated form using existing theme infrastructure and controls. MainForm retains its original workspace, selection and project handling. Generator and project serialization behaviour are unchanged; catalogue loading is deferred until the user opens its window.

Public entry points:

- `ApiRegistry(ApiCatalog)` validates and deep-copies an entire catalogue into an immutable snapshot.
- `FindById` and `FindByName` perform ordinal case-insensitive lookup. Different signatures/owners may share a name but require distinct stable IDs. Duplicate IDs are rejected.
- `Search(prefix, kind, releaseYear)` searches names by prefix, optionally filters category, and reports availability for each result. It keeps unknown, unavailable and conflicting entries visible rather than implying they are verified suggestions.
- `Export()` returns editable detached metadata; modifying it or any lookup/search result cannot mutate the registry.
- `ApiCatalogStorage.Load/Save` support paths and caller-owned streams. Path saving serializes to a unique sibling temporary file before replacing the destination. The parent directory must already exist.
- `BuiltInApiCatalog.Load()` validates an embedded XML resource once and returns the cached immutable snapshot. Adding further verified records does not require hard-coded search logic.

Construct and load snapshots on a worker thread when integrating large catalogues with the UI. Concurrent reads are supported after construction; do not mutate an input DTO while another thread is constructing its snapshot. Search is deterministic by name then ID and uses a sorted-prefix lower bound. It is not a full-text documentation search engine and performance at large catalogue sizes has not been benchmarked.

## Metadata and evidence

Each symbol stores its ID, name, display label, owner, kind, description, signature, return information, property access semantics, deprecation year, ordered parameters, applicable types, dependencies and source-attributed evidence. Missing kinds default to Unknown. Nullable parameter optionality, default-value text and release bounds remain unspecified when unknown.

Each evidence item records its origin, source reference, inclusive release-year interval, optional presence/absence claim and notes. Runtime discovery and runtime testing remain distinct from documentation, inference and unverified claims. Runtime observations must identify one release, not an inferred range. Different source signatures can be represented as separate IDs; the registry does not silently merge them.

Availability rules are deliberately conservative:

1. A target release must be supplied.
2. A claim must be documentation, runtime discovery or runtime test evidence, with both version bounds and explicit presence/absence.
3. The target must fall inside that recorded interval.
4. Presence and absence from overlapping evidence produce Conflicting. Only absence produces Unavailable; only presence produces Available. Otherwise the result is Unknown.

Missing bounds do not mean unlimited support. A documented introduction date alone is insufficient to assert every later version is supported. Encode an explicit evidence-covered interval; observations outside it stay Unknown. Deprecation does not imply removal. Dependency names and evidence notes are preserved, but installed plugins are not detected or evaluated. Available means recorded availability under the source's conditions, not confirmation that the user's current installation can execute the API.

The registry checks structural validity, not truthfulness of supplied metadata. Source references are stored without fetching URLs or executing scripts. General registry tests use clearly marked synthetic symbols; separate seed tests check bundled coverage, provenance and conservative version claims. Broad documentation ingestion, custom catalogue import UI and additional verified seed coverage remain future work.

## Storage contract

The XML root is `MaxScriptApiCatalog` with required `formatVersion="1"`. XmlSerializer writes the model properties and collections. This standalone schema is separate from `.maxforge` version 1 and does not alter existing projects.

Loads reject unsupported/missing format versions, unknown elements/attributes, unexpected text, invalid enum values, duplicate IDs, invalid parameter collections and invalid evidence intervals. Unknown schema data is rejected explicitly rather than discarded on resave. DTDs/external resolution are disabled, documents are limited to 32 MiB of XML characters, and the complete document is consumed before returning. Stream overloads leave ownership with the caller; only path saving guarantees replacement after successful serialization. Save errors propagate to the caller, which must report them in the UI when integrating imports/exports.

## Validation and limits

Ran `build/Verify-Build.ps1 -Platform x86,x64 -Startup` against four fresh source copies (Debug/Release, x86/x64). All builds reported zero warnings/errors. Nine smoke groups passed per configuration (36 executions), including five new registry groups covering lookup/overloads, snapshot isolation, evidence boundaries/conflicts, invalid metadata, XML round trips, failed-save preservation, unknown formats and unsafe XML. Existing model/compiler and MainForm startup/close checks also passed.

Logs: `G:\AppData\Temp\MAXForge-build-dde1efb43b1e46089266948ab7a7b2a8`. Toolchain constraints and serviced-runtime limitations are described in BUILDING.md. No 3ds Max execution, completion UI, project round-trip validation or complete interactive regression was performed.

Created: MAXForge.Core/MaxScriptAPI/ApiMetadata.cs, ApiRegistry.cs, ApiCatalogStorage.cs; tests/ApiRegistryTests.cs; API_REGISTRY.md.

Modified: MAXForge.Core/MAXForge.Core.csproj, tests/BuildSmokeTests.cs, build/Verify-Build.ps1, DEVELOPMENT_PLAN.md, README.md, CHANGELOG.md and BUILDING.md.

Existing files inspected for this slice: MAXForge.md, AGENTS.md, DEVELOPMENT_PLAN.md, the Core project file, the complete smoke harness and build validation script, and relevant README/changelog/build documentation. No existing application class required modification.

## Seed and browser milestone validation

Ran `build/Verify-Build.ps1 -Platform x86,x64 -Startup` after browser integration. All four fresh Debug/Release x86/x64 builds passed with zero warnings/errors; all 12 test groups per configuration passed (48 executions). Tests open the browser through the actual MainForm menu, wait for background loading, exercise prefix/category/year filters and selection details, check empty/invalid states, and close during loading. The documentation-launch button's URL availability is tested; launching the external browser itself was not automated.

Default-size and minimum-size DrawToBitmap renders were inspected, and a clipped filter label was corrected. These checks do not establish high-DPI coverage or a complete manual GUI regression. 3ds Max execution remains untested. The original persistence and generation omissions recorded in DEVELOPMENT_PLAN.md remain pending.

Final logs/renders: `G:\AppData\Temp\MAXForge-build-f8277b987a744fb5ad4f9dcbab05a3eb`. An in-place Debug x64 build also succeeded, updating `MAXForge/bin/x64/Debug/MAXForge.exe`.

Files created in this milestone: MAXForge.Core/MaxScriptAPI/BuiltInCatalog.xml, MAXForge.Core/MaxScriptAPI/BuiltInApiCatalog.cs, MAXForge/Forms/MAXForgeApiBrowserForm.cs, tests/ApiBrowserTests.cs.

Files modified: MAXForge.Core/MAXForge.Core.csproj, MAXForge/MAXForge.csproj, MAXForge/Forms/MAXForgeMainForm.cs, tests/BuildSmokeTests.cs, build/Verify-Build.ps1, API_REGISTRY.md, DEVELOPMENT_PLAN.md, README.md, CHANGELOG.md and BUILDING.md. No existing Designer file was modified.

Inspected the complete MainForm and its Designer partial, theme manager integration, existing custom control types, registry contracts, project files and test/build harness before integration. The browser is a dedicated form rather than adding registry logic to MainForm.

Next bounded objective: Phase 3 source-preserving lexical analysis and diagnostics, with limited parsing added incrementally. Address the recorded project data omissions before exposing source authoring or storing new project metadata. API coverage remains a small sample and can expand alongside later phases.

## Browser Designer structure correction

Design-time theme follow-up: the Designer partial now serializes the existing MAXForgePalette colours using standard Color assignments, matching the other forms. Grid header, alternate-row and selection styles are serialized as DataGridViewCellStyle objects. Runtime styling still uses MAXForgeThemeManager. A Debug x86 build and all 12 smoke groups passed with zero warnings/errors. A temporary design-context check disabled runtime theming, verified palette equality and absence of catalogue loading, and rendered the form for visual inspection. Artifacts: `G:\AppData\Temp\MAXForge-build-2282e91df5bf433b95ca70f294fb7ad6`. This is not an actual VS 2010 designer session. Modified the browser Designer partial, AGENTS.md, CHANGELOG.md and this document; no repository files were created for this follow-up, and no project data or MAXScript behaviour changed.

The browser now follows the existing Visual Studio Windows Forms structure. Created `MAXForge/Forms/MAXForgeApiBrowserForm.Designer.cs` and `MAXForge/Forms/MAXForgeApiBrowserForm.resx`; modified the backend `MAXForgeApiBrowserForm.cs` and `MAXForge/MAXForge.csproj` to use partial classes, InitializeComponent and DependentUpon nesting. Layout and control event wiring reside in the Designer partial; loading, filtering, navigation and runtime resource cleanup remain in the backend. Runtime initialisation is skipped in design mode. Existing behaviour and project persistence are preserved. CHANGELOG.md and this document record the change.

Validation: `build/Verify-Build.ps1 -Platform x86,x64 -Startup` passed all four clean builds with zero warnings/errors and all 48 test-group executions, including search/details and closing during loading. Default/minimum renders were inspected. Logs and renders: `G:\AppData\Temp\MAXForge-build-79143db60f3a4d83acc04de764a90577`. Builds used the installed serviced Framework compiler; original VS 2010 designer opening/editing has not been tested. Reload the project and use View Designer on MAXForgeApiBrowserForm.cs to check that environment. No 3ds Max runtime validation was performed for this UI structure change.
