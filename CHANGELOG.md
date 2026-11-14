# CHANGELOG.md

# MAXForge — Changelog

All notable changes to MAXForge will be documented in this file.

MAXForge is a Windows desktop development environment for creating, designing, generating and managing MAXScript utilities for Autodesk 3ds Max.

The project follows the principles of [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html) as its intended versioning convention.

Until version 1.0.0, MAXForge remains under active development. Features, internal interfaces and project structures may evolve, subject to the compatibility and preservation requirements established in `AGENTS.md`.

## Versioning Policy

- **MAJOR:** Significant architectural or compatibility changes.
- **MINOR:** New functionality, development milestones and substantial enhancements.
- **PATCH:** Bug fixes, stability improvements and minor corrections.

Versions below 1.0.0 represent pre-release development.

Each release should distinguish between implemented functionality, experimental functionality and planned capabilities.

---

## [Unreleased]

### Fixed — Drag Repainting and Designer GroupBox Membership

- Validation: Debug x86/x64 solution builds and smoke checks passed, with 191 editor assertions per architecture. Both normal Debug executables updated. Logs: G:/AppData/Temp/MAXForge-build-d2bbf663265d406f8194d96165cc75b5. Actual VS 2010 Designer and 3ds Max runtime checks were not performed.

- Dragging/resizing repaints the union of old and new control bounds, including overlapping siblings, and flushes the dirty parent region during interaction to avoid trails.
- Controls fully inside a GroupBox's inset content area appear nested in Project Explorer and move with that frame. Dragging outside detaches; the smallest containing frame handles nested groups. Membership is derived from saved geometry, with the member list frozen during each drag to avoid picking up unrelated controls en route. Solid frames stay behind their controls.
- Followed Autodesk's native GroupBox specification: source declarations remain flat with rollout-space positions. Frame and child moves update those positions through the existing source-preserving synchronizer. No invented GroupBox nesting syntax, project format changes or new dependencies.
- Modified MAXForgeDesignerControl.cs, MAXForgeRolloutCanvas.cs, MAXForgeMainForm.cs, editor/smoke tests and README. No new files. Added attachment/detachment, nested-frame, movement, redraw-region, stacking and source-preservation checks. Frame resize recalculates membership; pixel-perfect drag rendering and native 3ds Max behavior still require manual review.

### Fixed — Checkbox Background Ghosting

- Validation: native background regression failed against the previous checkbox and passed for checkbox/radio on fixed x86 and x64 binaries. Both normal Debug builds succeeded and were updated. Full editor runs timed out before reaching the focused check; no full-suite success is claimed. Targeted artifacts: G:/AppData/Temp/MAXForge-build-d36c52ef73654c6aa237bbd0553f0057 and G:/AppData/Temp/MAXForge-checkbox-x64-9a3543f531874657baaa8ce01cf28223. No fresh VS 2010 Designer validation performed.

- Cleared the inherited ButtonBase Opaque paint style in MAXForgeCheckBox and MAXForgeRadioButton. Their transparent owner-drawn previews now receive normal parent-background painting instead of retaining pixels from earlier buffered draws. Existing double buffering, selection behavior, solid GroupBox styling and darker grid remain intact.
- Modified those two control backends and tests/CodeEditorTests.cs; no new files or Designer layout changes. Added a native WM_PRINTCLIENT regression that seeds stale pixels and verifies they are replaced with the parent's background for both controls.

### Fixed — Design Canvas Repainting

- Validation: Debug x86/x64 builds, smoke checks and 183 editor assertions per architecture passed; normal Debug executables updated and rendered previews inspected. An initial UI test run timed out; the subsequent complete run passed (G:/AppData/Temp/MAXForge-build-cc6319eb61934640959ff828b5f55256), as did a diagnostic x86 rerun.

- Enabled canvas buffering and reused buffered MAXForgePanel containers for compound previews. Grid drawing now intersects the incoming paint clip instead of replacing it; radio captions preserve translated clipping, and moving/resizing previews or changing the grid invalidates their child backgrounds.
- Restored a solid graphite GroupBox preview with a visible border. Darkened RolloutBackground and aligned the VS 2010 Designer default; grid lines now use the shared palette.
- Modified rollout canvas/backend Designer, designer control/preview partial, MAXForgePalette and editor regression tests. No new files or dependencies. Added translated partial-paint clipping and solid GroupBox regression checks. Runtime drag/tooltip behavior still needs user confirmation; no VS 2010 Designer session was run.

### Fixed — Rollout Control Generation and Preview Fidelity

- Validation: Debug x86/x64 solution builds and smoke checks passed, with 181 editor assertions per architecture. Normal Debug executables updated. Rendered preview contact sheets inspected. Logs: G:/AppData/Temp/MAXForge-build-0b25c9490fb34d7eb0085bb56b453ac5. Builds use the installed serviced framework compiler against .NET Framework 4 reference assemblies, not the original VS 2010 compiler.

- Radio controls now generate the required labels array; Labels and Items are editable MAXScript expressions in Properties. Source synchronization patches changed control arguments while preserving handlers and comments. Authored declarations missing labels are reported rather than rewritten on load.
- Corrected edittext, spinner, slider and colorpicker captions/default values; combobox now shows its edit field and permanent list. Literal list items and radio choices are previewed. Material/map buttons retain their captions. Checkbox/radio backgrounds and group frames no longer obscure the rollout background.
- List-family creation heights remain row counts; canvas conversions and toolbox defaults account for those units. Moving controls preserves their original height values.
- Created Designer/MAXForgeDesignerControl.Previews.cs and docs/ROLLOUT-CONTROL-AUDIT.md. Modified the control model, rollout generator, source synchronizer/projection, toolbox catalogue, MainForm insertion defaults, designer control/canvas, checkbox/radio/group painting, project entries, regression tests and README. Existing project source remains authoritative; the user's TestMAXForge project was not edited.
- Documentation baseline: Autodesk 3ds Max 2021. Native rendering, computed expressions, automatic layout and additional specialised controls remain subject to the limitations in the audit. Actual 3ds Max execution and VS 2010 Designer validation have not been performed for this change.

### Added — Workspace Layout Presets

- Validation: Debug x86/x64 builds passed 173 editor/workspace assertions and 12 smoke groups each; normal Debug executables rebuilt. Coverage includes XML round trips, deep copies, repeated reversed splits, all four floating panes, offscreen recovery, startup restoration and source/native-editor preservation. Logs: G:/AppData/Temp/MAXForge-build-448b1b4d9727457bae4f859166e8da4b. Fresh manual UI and VS 2010 Designer validation were not performed.
- Added the graphite toolbar Workspace dropdown with Default, named saved workspaces, save/update/reset/delete commands and an explicit startup selection.
- Snapshots preserve both docking groups, pane order, active tabs, split orientations/proportions, surrounding panel proportions and floating bounds. Restoring reuses the existing controls and source editor; offscreen floating windows are clamped to an available monitor.
- Presets use the existing settings.xml persistence and atomic save mechanism. Settings Clone/CopyFrom deep-copy snapshots so Options cannot modify them through shared references. Old settings without presets retain tabbed startup. Main window geometry and canvas zoom are outside preset scope.
- Created Settings/MAXForgeWorkspace.cs and Forms/MAXForgeMainForm.Workspaces.cs. Modified MainForm backend/Designer/layout partial, MAXForgeSettings.cs, project entries, editor regression tests and README. No new dependencies or changes to project serialization.

### Fixed — Repeated Docking Across Tab Groups

- Mouse move and release coordinates now use the event's actual tab host, preventing offsets when events arrive from another host during a drag. Drag startup also stops safely if cancelled while creating the floating window.
- The reusable outline is raised above floating panes without activation. It uses hit-test pass-through rather than transparent paint deferral, keeping its solid border visible when reused for Toolbox/Project.
- Modified MainForm.Layout.cs, MAXForgeDockPreviewForm.cs, tests/CodeEditorTests.cs and documentation; no new files or dependencies. Existing form Designer structure is unchanged.
- Debug x86/x64 builds passed 151 editor assertions and 12 smoke groups each, including editor-to-toolbox outline reuse, cross-host coordinates, release cleanup and non-activating outline ordering. Logs: G:/AppData/Temp/MAXForge-build-6daa51f56c2645a5811fe8eb130bfd99. Actual user mouse dragging and VS 2010 Designer validation were not performed.

### Fixed — Docking Preview Flicker

- Validation: Debug x86/x64 passed 146 editor assertions and 12 smoke groups each; normal Debug outputs rebuilt. Logs: G:/AppData/Temp/MAXForge-build-a288957d82744500a91c91cad4fbb16d. Fresh manual visual/VS 2010 Designer validation was not performed.

- Hid the central docking guide; edge and tab-strip docking remain available for both groups.
- Replaced desktop XOR frame erase/redraw with a persistent, non-activating hollow border window using the palette accent. Movement within the same docking region no longer hides/recreates the preview. Drop/cancel hides it and MainForm disposal releases it.
- Added MAXForgeDockPreviewForm.cs/.Designer.cs/.resx and project entries; modified MainForm.Layout.cs, editor regression tests and README. Checks cover guide visibility, solid border geometry, retained handle/visibility during mouse moves and existing docking workflows.

### Added — Top and Bottom Docking

- Validation: Debug x86/x64 passed 142 editor assertions and 12 smoke groups each; normal Debug outputs rebuilt. Logs: G:/AppData/Temp/MAXForge-build-b51a99430161428e832e1c6e8e07620c. Fresh VS 2010 Designer/manual interaction validation was not performed.

- Added Top/Bottom targets to the docking guide and workspace-edge handling for Design/MAXScript and Toolbox/Project. Either view can dock above or below its partner, with an adjustable horizontal divider.
- Retained floating, cancellation, tabs and left/right docking. Each group remembers separate stacked and side-by-side divider positions during the session.
- Modified MainForm.Layout.cs, MainForm.Designer.cs, tests/CodeEditorTests.cs and README. Added native mouse-message regressions for top/bottom targets, edge drops, orientation changes, control identity, divider restoration and independent tab groups. No new dependency or project-format change.

### Added — Toolbox and Project Docking

- Validation: Debug x86/x64 passed 132 editor assertions and 12 smoke groups each; normal Debug outputs rebuilt. Logs: G:/AppData/Temp/MAXForge-build-05650e68fa2e4e5ea7589d884b0cd7af. Fresh VS 2010 Designer/manual interaction checks remain outstanding.

- Extended the shared tab dragging/floating implementation to Toolbox and Project. Supports live floating windows, sidebar Left / Tabs / Right targets, either side-by-side order, cancellation and close-to-redock.
- Added independent View/context commands and a Designer-owned graphite sidebar splitter/tab host. Docking guide adapts to the narrow sidebar. Editor and sidebar groups retain independent layouts and floating windows.
- Modified MainForm.cs, MainForm.Layout.cs, MainForm.Designer.cs, tests/CodeEditorTests.cs and README. No new dependencies or forms. Added regressions for tool selection, floating control insertion, redocking and isolation from floating source windows.

### Added / Fixed — Floating Editor Views and Narrow Designer Header

- Validation: Debug x86/x64 passed 121 editor assertions and 12 smoke groups each. Both normal Debug outputs rebuilt. Logs: G:/AppData/Temp/MAXForge-build-57b5ba951c314a95a8c57dafe1c9bf06.

- Dragging a Design/MAXScript tab now lifts its actual content into a resizable floating window. Large Left / Tabs / Right docking targets supplement workspace-edge drops; releasing elsewhere keeps the view floating. Escape restores its previous host/location. Closing a floating window returns views to tabs without disposing their contents.
- Added MAXForgeFloatingEditorForm.cs/.Designer.cs/.resx using existing graphite controls/theme and VS 2010 form structure. Updated MainForm Layout/Designer and the project file; retained native editor/canvas instances and source synchronization.
- Fixed designer header/footer label overlap with responsive layout in MAXForgeRolloutCanvas.cs/.Designer.cs. Zoom keeps reserved space; titles truncate and dimensions hide at narrow widths.
- Updated README and editor tests for floating edits, undo, redocking, close-to-redock, native control identity and header bounds at 120–700 pixels. Fresh VS 2010 Designer/manual interaction checks remain outstanding; no 3ds Max runtime change or validation.

### Added — Drag-to-Dock Editor Tabs

- Validation: Debug x86/x64 passed 104 editor assertions (including native Windows mouse-message gestures) and 12 smoke groups each. Normal Debug outputs rebuilt. Fresh VS 2010 Designer/manual mouse validation remains outstanding. Logs: G:/AppData/Temp/MAXForge-build-0d7340c50d9148c894399de5c2a4cf86.

- Drag Design or MAXScript to a workspace edge to split or swap left/right panes; drop onto the other pane's tab strip to return to tabs.
- Added destination outline and status feedback, standard drag threshold, Escape cancellation, invalid-drop cancellation and mouse-capture cleanup. Existing menu commands still work with either pane order. Docking is confined to the main window.
- Retains existing page/control instances, native editor handle, source, selection, Undo/Redo and synchronization. Updated MainForm Layout/Designer partials, editor regressions and README; no dependency or framework change.

### Added — Side-by-Side Design and MAXScript

- Validation: Debug x64 and Release x86 passed 94 editor assertions and 12 smoke groups each. Normal Debug x86/x64 outputs were rebuilt. Fresh VS 2010 Designer validation was not performed.

- Added a View command and tab context menu to split Design and MAXScript into resizable left/right panes and return them to tabs.
- Moves the existing tab page without recreating the canvas or Scintilla engine. Source, selection, Undo/Redo and bidirectional synchronization remain available in both layouts. Divider position is retained for the session.
- Layout controls and menu wiring remain in the VS 2010 Designer partial; behavior is isolated in MAXForgeMainForm.Layout.cs. Uses existing graphite tab, splitter and theme components.

### Changed — Shared Source and Visual Editing

- Validation: all four Debug/Release x86/x64 builds passed, each with 83 editor assertions and 12 smoke groups. Fresh VS 2010 Designer and 3ds Max runtime validation remain outstanding.

- Project MAXScript is editable by default; removed the opt-in edit menu and kept the visual designer, toolbox and Properties enabled.
- Added targeted source patches for control insertion/deletion, rollout creation, captions, layout, control flags and statically resolvable renames. Designer transactions use native Undo/Redo and preserve unrelated authored source. Deleted controls retain direct handlers as comments.
- Incomplete or stale source rejects unsafe visual changes without overwriting the document. New rollout names avoid the reserved `rollout` keyword.
- Existing version 1 projects open normally and receive a source document; application saves now use version 2. Updated regression checks and SOURCE_DESIGNER.md with supported scope and limitations.

### Added — Initial Persisted Source and Code-Driven Rollout Preview (superseded workflow)

- Added Edit > Edit Project MAXScript (code-driven preview). The syntax-colored editor now supports persisted project source, with completion and editing commands enabled in that mode.
- Added background static rollout/control projection into the existing canvas and Project Explorer. Literal captions, positions, dimensions and enabled/visible flags are read without executing MAXScript. Incomplete/duplicate declarations retain the last valid preview; unsupported/computed layout is reported and preserved in source.
- Version 2 project files retain the exact UTF-8 source and line endings using a tagged base64 payload. Version 1 visual projects remain readable/writable. Build, Copy, Export, settings and tab refreshes preserve authored source. Code-driven projects use a preview-only canvas; bidirectional visual/source editing is not implemented.
- Added code-to-model/canvas, literal layout, duplicate/incomplete source, rename/delete, clone and version 2 save/reopen regression assertions. Four Debug/Release x86/x64 builds passed, each with 73 editor assertions and 12 smoke groups. See SOURCE_DESIGNER.md for validation/toolchain limits.

### Added — Scintilla MAXScript Editor

- Replaced only the MAXScript preview control with the self-contained `MAXForgeCodeEditor`; retained its existing field identifier, tab, docking, generation workflow and RichTextBox output console. Generated preview remains read-only and refuses generated replacement in editable mode.
- Pinned ScintillaNET 3.6.3 (net40 Client Profile, embedded Scintilla 3.7.2 x86/x64), retained both licences, and verified the release's actual assembly/native dependencies and API. No framework or project-format upgrade.
- Added native graphite syntax styling using existing MAXScript lexer/parser services, line numbers, folds, bracket matching, diagnostics/navigation, completion-provider and signature interfaces, file I/O and editing commands. Analysis is cancellable and debounced off the UI thread; only changed style ranges are applied.
- Added a standard Designer-backed Find/Replace/Go To form and persisted editor preferences in the existing Options/settings infrastructure. Corrected existing off-panel Options buttons so settings can be applied.
- Added editor regressions and included them in `build/Verify-Build.ps1`. Updated older catalogue tests for supported format version 2, current Designer identifiers and asynchronous search. The build harness now stages the pinned dependency and retains process handles for reliable Windows PowerShell exit codes.
- Validation and exact scope are recorded in [EDITOR_INTEGRATION.md](EDITOR_INTEGRATION.md). Full MAXScript grammar coverage, editable project-source persistence and 3ds Max runtime execution are not claimed.

### Fixed — API Catalogue Form Designer Structure

- Added serialized design-time colours matching MAXForgePalette for the browser form, panels, labels, inputs, buttons and grid cell styles. Runtime MAXForgeThemeManager integration is preserved. Verified Debug x86 build (zero warnings/errors), all 12 smoke groups and palette colours in a design-context instance with runtime theming disabled; inspected its render. Actual VS 2010 designer rendering remains a manual check.

- Qualified all framework types and enum references in the browser Designer partial after VS 2010 rejected the short DialogResult.Cancel expression. This also removes the same ambiguity for AutoScaleMode, Font and other inherited property names. Recorded the required qualification convention in AGENTS.md.

- Split MAXForgeApiBrowserForm into backend and Designer partial classes, with a companion .resx and project nesting matching the existing forms. Fixed layout and control event wiring now live in InitializeComponent; catalogue loading and interaction remain in the backend.
- Preserved control identifiers, graphite styling, filtering, documentation links and background-loading cleanup. Runtime initialisation is guarded against design mode.
- Four clean Debug/Release x86/x64 builds passed with zero warnings/errors and 48 passing test-group executions; default/minimum renders were inspected. Opening and editing the form in the original VS 2010 designer remains a manual validation step.

### Fixed — Visual Studio 2010 Language Option

- Removed the numeric LangVersion=4 setting from all three projects and both validation-script compiler invocations. The VS 2010 compiler rejects that value; its default mode supports C# 4.
- Corrected build documentation and added compiler-version reporting. Previous serviced-toolchain success did not establish original VS 2010 compiler compatibility. No application source, framework target or UI behaviour changed.

### Added — API Catalogue Browser and Documented Sample

- Added Tools > API Catalogue with background loading, prefix/category search, release-year evidence, signature/parameter details and explicit Autodesk Help links, using the existing theme infrastructure.
- Bundled seven entries verified against Autodesk 2026 documentation: the basic button declaration, pressed/rightclick events, tooltip property, classOf, superClassOf and isKindOf. Other release years stay unknown; no runtime support is claimed.
- Verified four clean Debug/Release x86/x64 builds with zero warnings/errors and 48 passing test-group executions. Tested actual menu integration, filter/detail states and close-during-load; inspected default/minimum window renders. Existing designer, generation and project persistence behaviour is unchanged. No 3ds Max execution was performed.

### Added — API Registry Foundation

- Implemented a dedicated MaxForge.MaxScriptAPI namespace in Core with signature metadata, dependencies, provenance and explicit unknown/conflicting version availability, following MAXForge.md Phase 2.
- Added immutable snapshot indexing, overload-aware lookup, prefix/category search and versioned standalone XML catalogue storage with safe file replacement and strict unsupported-data rejection.
- Added registry regression tests. Four fresh Debug/Release x86/x64 builds passed with zero warnings/errors and 36 passing smoke-group executions including existing startup checks. No UI or .maxforge format changes; no seeded Autodesk catalogue or 3ds Max runtime validation yet. See API_REGISTRY.md.

### Fixed — Build Reliability

- Replaced application references to Debug-folder Core/Compiler DLLs with project references and enabled every required project in each solution configuration.
- Aligned Core and Compiler with the application's existing .NET Framework 4.0 Client Profile and explicitly enforced C# 4 in all three projects.
- Completed x64 Debug/Release settings for symbols, optimization, constants and warning levels to match x86.

### Added — Build Validation

- Added a fresh-source build matrix script, dependency-free model/compiler smoke harness and optional hidden MainForm startup/close check; documented the procedure in BUILDING.md.
- Verified eight fresh Debug/Release/platform builds with zero warnings and errors and 32 passing smoke-case executions. Visual Studio 2010 IDE interaction, complete GUI regressions and 3ds Max execution remain untested. Application behaviour and Designer source are unchanged.

### Planned — MAXScript API Intelligence

- Expand the initial documented sample and catalogue browser with broader verified coverage and import workflows.
- Support API discovery from compatible installed 3ds Max environments.
- Extend evidence-based version metadata into project compatibility checks and plugin availability reporting.
- Support Autodesk documentation indexing and contextual API references.
- Provide an extensible mechanism for third-party plugin API metadata.

### Planned — MAXScript Language Services

- Introduce a dedicated MAXScript lexer and parser.
- Add syntax tree representations for supported language constructs.
- Implement symbol indexing and scope analysis.
- Introduce syntax and semantic diagnostics.
- Support user-defined functions, structs and declarations.
- Preserve custom MAXScript during visual designer operations.
- Add contextual symbol completion and function signature assistance.

### Planned — Code Generation

- Extend the existing script generation pipeline.
- Support event handler bodies and user-authored helper functions.
- Introduce structured validation before source generation.
- Support additional MAXScript output targets.
- Improve MacroScript generation.
- Introduce multi-rollout and multi-file project support.
- Add version-aware generation warnings.
- Preserve generated and user-authored source boundaries.

### Planned — Visual Designer

- Introduce control-specific property and event schemas.
- Add an event handler editing workflow.
- Improve synchronization between selected controls and generated source.
- Expand support for MAXScript rollout controls.
- Introduce property validation against target-version capabilities.

### Planned — Runtime Integration

- Introduce an optional 3ds Max runtime connection.
- Support controlled script execution and testing.
- Capture runtime errors and diagnostics.
- Support runtime version detection.
- Add safe API discovery workflows.
- Introduce runtime compatibility reporting.

### Planned — Development Infrastructure

- Add automated regression tests.
- Introduce compiler and project serialization tests.
- Add API registry validation tests.
- Establish repeatable release-build procedures.
- Improve error reporting and diagnostic logging.

---

## [0.1.0] — 2026-11-04

### Initial Development Baseline

This milestone establishes the first functional MAXForge Windows Forms development environment.

The application provides a graphical foundation for MAXScript utility development, including project management, visual rollout editing, a MAXScript source view, an output console and property inspection.

Version 0.1.0 is a development baseline rather than a production-ready release.

### Added — Application Framework

- Established the MAXForge Windows Forms application.
- Established compatibility targets for Visual Studio 2010, C# 4.0 and .NET Framework 4.0.
- Introduced a multi-project solution architecture.
- Separated application, core model and compiler responsibilities.
- Introduced the principal application forms.
- Added an application menu and command toolbar.
- Added an application status bar.
- Added a dedicated output console.
- Introduced project status and development feedback.

### Added — Project Management

- Introduced the MAXForge project model.
- Introduced rollout definitions.
- Introduced control definitions.
- Added new-project creation workflow.
- Added project opening and saving functionality.
- Introduced project-level metadata and settings.
- Added a Project Explorer interface.
- Added project and rollout selection handling.

### Added — Visual Rollout Designer

- Introduced `MAXForgeRolloutCanvas`.
- Introduced `MAXForgeDesignerControl`.
- Added visual rollout representation.
- Added control insertion from the toolbox.
- Added control selection.
- Added interactive control movement.
- Added interactive control resizing.
- Added resize handles and selection feedback.
- Added grid rendering.
- Added configurable grid spacing.
- Added snap-to-grid functionality.
- Added designer zoom functionality.
- Added model-to-canvas synchronization.
- Added control interaction events.

### Added — Initial Control Toolbox

Introduced initial toolbox entries for:

- Pointer
- Button
- Label
- EditText
- Spinner
- Checkbox
- RadioButtons
- DropdownList
- ComboBox
- ListBox
- GroupBox
- ColorPicker
- Slider
- PickButton
- MaterialButton
- MapButton

Toolbox entries represent the initial designer-facing control catalogue. Full property, event and runtime support remains subject to implementation and validation.

### Added — Property Editing

- Integrated the Property Grid into the MainForm workspace.
- Added selected-object inspection.
- Added support for displaying project, rollout and control definitions.
- Added property editing integration.
- Added Property Grid refresh handling.
- Connected Property Grid changes to designer updates.
- Added project modification tracking for applicable changes.

### Added — MAXScript Generation Foundation

- Introduced `ScriptGenerator`.
- Introduced `RolloutGenerator`.
- Introduced `MacroScriptGenerator`.
- Added the initial MAXScript generation workflow.
- Added a MAXScript source display.
- Added script build and copy command infrastructure.
- Established the foundation for generated rollout definitions.

Full MAXScript language coverage, comprehensive API validation and runtime execution are not included in this baseline.

### Added — Graphite User Interface

- Introduced the MAXForge graphite visual theme.
- Added `MAXForgePalette` as the central colour definition system.
- Added `MAXForgeThemeManager`.
- Introduced custom themed Windows Forms controls.
- Added themed menus, toolbars and status bars.
- Added custom tab rendering.
- Added themed buttons and input controls.
- Added themed list and tree controls.
- Added themed Property Grid styling.
- Added themed panels and split containers.
- Established consistent background, foreground, border and accent colours.

### Improved — Application Layout

- Established the three-column development workspace.
- Positioned the Toolbox and Project Explorer on the left.
- Positioned the visual designer and MAXScript editor centrally.
- Positioned the Properties panel on the right.
- Positioned the output console beneath the editor.
- Improved splitter behaviour and workspace proportions.
- Improved tab visibility and selection indicators.
- Improved consistency across custom control backgrounds.
- Refined the visual hierarchy of the application.

### Fixed — Visual Designer

- Corrected control selection synchronization issues.
- Corrected control bounds synchronization between the model and designer.
- Corrected toolbox control insertion behaviour.
- Corrected checkbox text sizing behaviour.
- Addressed a MAXScript tab activation failure.
- Corrected control selection handling involving model identifiers.

### Fixed — Windows Forms Integration

- Removed unsupported Designer helper method invocation patterns.
- Corrected invalid splitter sizing configurations.
- Improved custom tab rendering.
- Addressed tab header clipping.
- Improved custom control integration with the application theme.

### Fixed — Property Grid Integration

- Restored the canvas selection-to-Property Grid binding.
- Updated the canvas selection handler to use the selected control definition.
- Preserved rollout selection when no individual control is selected.
- Improved initial Property Grid object assignment during project loading.

### Improved — Theme Integration

- Replaced hard-coded interface colours with central palette references in the updated MainForm Designer.
- Integrated the theme manager into application initialization.
- Improved theme handling for ToolStrip and Property Grid subclasses.
- Preserved distinct background colours for designer, editor and output regions.
- Improved consistency between custom MAXForge controls and standard Windows Forms components.

### Known Limitations

- MAXScript API coverage is not yet comprehensive.
- Generated scripts are not automatically validated against an installed 3ds Max runtime.
- The MAXScript editor does not yet provide comprehensive language intelligence.
- Runtime API discovery is not yet implemented.
- Version-specific API compatibility checking is not yet implemented.
- Advanced event handler editing remains a development objective.
- Scripted plugin and multi-file project support remain future development areas.
- The current release has not been established as production-ready through a complete automated regression suite.

---

## Development Milestones

| Version | Milestone | Status |
|---|---|---|
| 0.1.0 | Initial WinForms application and visual designer | Development baseline |
| 0.2.0 | MAXScript API registry and metadata system | Planned |
| 0.3.0 | MAXScript language analysis and source preservation | Planned |
| 0.4.0 | Expanded code generation and event handling | Planned |
| 0.5.0 | Runtime API discovery and version compatibility | Planned |
| 0.6.0 | MAXScript editor intelligence | Planned |
| 0.7.0 | 3ds Max runtime execution and diagnostics | Planned |
| 0.8.0 | Advanced utility and plugin generation | Planned |
| 0.9.0 | Integration testing and release candidate | Planned |
| 1.0.0 | First stable release | Planned |

These milestones are indicative and may be revised as development progresses.

---

## Changelog Maintenance Rules

All development agents contributing to MAXForge must maintain this changelog.

### 1. Record significant changes

Changes affecting application behaviour, public interfaces, project persistence, code generation, API compatibility, user experience or stability must be documented.

### 2. Use established categories

Use the following categories where applicable:

- **Added** — New functionality.
- **Changed** — Changes to existing behaviour.
- **Deprecated** — Functionality scheduled for removal.
- **Removed** — Removed functionality.
- **Fixed** — Defect corrections.
- **Security** — Security-related changes.

### 3. Maintain the Unreleased section

Newly implemented changes must first be recorded under `Unreleased`.

Do not automatically assign a release version merely because code has been modified.

### 4. Do not confuse planned and completed work

Planned features must be clearly identified as planned.

Do not move a feature into a released version until it has been implemented and its completion appropriately verified.

### 5. Preserve historical records

Do not silently rewrite or remove historical changelog entries.

Correct factual inaccuracies when necessary and explain substantial historical corrections.

### 6. Document compatibility changes

Any change affecting C# compatibility, .NET Framework compatibility, Visual Studio compatibility, MAXScript syntax, project serialization or supported 3ds Max versions must be documented.

### 7. Document breaking changes

Breaking changes must identify:

- The affected component.
- The previous behaviour.
- The new behaviour.
- The reason for the change.
- Any required migration procedure.

### 8. Document validation honestly

Do not claim that a feature has passed compilation, automated tests or 3ds Max runtime validation unless those checks were actually performed.

### 9. Keep entries concise and technical

Changelog entries must describe observable changes rather than development intentions or promotional claims.

### 10. Update documentation alongside implementation

Where applicable, changes should also be reflected in:

- `README.md`
- `AGENTS.md`
- API documentation
- Project format documentation
- Development and build instructions

---

## Release Objective

MAXForge's long-term objective is to provide a reliable, extensible development environment for creating professional MAXScript utilities and tools for Autodesk 3ds Max.

Development must continue to prioritise:

**Compatibility. Stability. Correctness. Extensibility. Runtime reliability.**

The changelog serves as the permanent technical record of that progression.
