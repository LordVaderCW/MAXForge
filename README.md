# MAXForge

### Visual MAXScript Development Environment for Autodesk 3ds Max

**MAXForge** is a Windows desktop development environment designed to simplify the creation, development and management of MAXScript utilities for Autodesk 3ds Max.

Built using C# and Windows Forms, MAXForge combines a visual rollout designer with project management, property editing, MAXScript generation and an extensible architecture intended to support the broader MAXScript language and 3ds Max API.

The objective is to provide developers with a practical development environment in which tools can be visually designed, programmed, validated and exported for use inside 3ds Max.

**Current Version:** 0.1.0 — Development Baseline  
**Development Status:** Pre-release / Active Development  
**Application Platform:** Windows  
**Framework:** .NET Framework 4.0  
**Language:** C# 4.0  
**Development IDE:** Visual Studio 2010  
**Target Application:** Autodesk 3ds Max  
**Target Scripting Language:** MAXScript

---

## 1. Overview

Rollout previews now distinguish captions from field values, display radio labels and literal list items, and use an always-visible list for MAXScript combobox controls. Select a radio control and set **Labels** in Properties using MAXScript syntax, for example `#("Small", "Large")`. New radio controls include a valid default labels array. **Items** accepts the same array syntax for list controls. These edits preserve surrounding authored source.

The control audit targets 3ds Max 2021. See [control coverage and limitations](docs/ROLLOUT-CONTROL-AUDIT.md). Preview geometry approximates native controls; it does not execute runtime expressions or guarantee pixel-identical rendering.

GroupBox designer membership follows geometry: a control fully inside the frame's inset content area appears beneath it in Project Explorer and moves with it. Drag it outside to detach. Nested frames use the smallest containing frame. Membership is recovered from saved positions, including source edits; frame resizing may change membership. MAXScript `groupBox` is a frame rather than a container, so declarations stay flat with rollout-relative positions. No automatic conversion to `group (...)` is performed.

Autodesk 3ds Max provides an extensive scripting environment through MAXScript, allowing developers to automate operations, manipulate scenes, construct geometry, create materials, manage animation and develop custom tools.

However, creating more substantial MAXScript utilities often requires developers to manually construct rollout interfaces, manage control positions, implement event handlers and maintain increasingly complex scripts.

MAXForge is intended to reduce that overhead.

Its visual designer allows developers to construct utility interfaces graphically, while its underlying project and compiler systems provide the foundation for generating MAXScript from those designs.

As development progresses, MAXForge will introduce API intelligence, advanced source editing, runtime integration and version-aware validation.

The long-term objective is not merely to produce rollout layouts, but to support the complete practical workflow of developing functional MAXScript utilities.

## 2. Design Principles

MAXForge is developed around five principles.

**Visual Development**

Developers should be able to construct and modify rollout interfaces without manually calculating every control position.

**MAXScript Compatibility**

Generated source must follow valid MAXScript syntax and respect the capabilities of the targeted 3ds Max version.

**Extensibility**

The application must accommodate additional controls, MAXScript language features, Autodesk APIs and third-party plugin interfaces.

**Source Preservation**

User-authored MAXScript must remain intact when projects are edited, saved, reopened or regenerated.

**Professional Development Workflow**

Project management, source generation, validation, diagnostics and eventual runtime testing should operate as parts of a coherent development environment.

---

## 3. Current Features

MAXForge 0.1.0 establishes the initial application framework and visual designer.

### Unreleased: Scintilla MAXScript editor

The existing MAXScript tab now uses `MAXForgeCodeEditor`, backed by the pinned
ScintillaNET 3.6.3 .NET Framework 4.0 Client Profile assembly. It provides graphite
syntax styles, line numbers, folding, bracket matching, diagnostic indicators,
Find (Ctrl+F), Go To Line (Ctrl+G) and next diagnostic (F8).

Drag either tab to lift its live view into a floating window. Drop near a workspace
edge to dock left, right, top or bottom, or onto the other pane's tab strip to combine.
The central docking guide is hidden; a solid hollow border previews the destination above floating panes without taking focus. The same preview supports repeated drags between the editor and sidebar tab groups.
Release away from a docking area to keep the window floating. Escape restores the
previous location. Closing a floating window returns its group to tabs without losing
source or designer contents. Docking gestures start from the tab; title bars move
floating windows normally.
The designer header reserves space for zoom at narrow widths, truncates the rollout
title and hides dimensions when needed to prevent labels covering the selector.
Alternatively, right-click the Design or MAXScript tab and choose **Design / MAXScript Side by Side**
to view both panes. Drag the divider to resize them. Use **Return Design / MAXScript
to Tabs** to combine them again. The same command is available in **View**.
The Default workspace starts tabbed. Top/bottom edge drops stack the panes with a horizontal divider;
Left/right edge drops place them side by side. Divider positions for each orientation are
retained separately during the current session, independently for each tab group.

The **Workspace** dropdown at the right of the toolbar saves named layouts in the
existing application settings. Arrange the panes, choose **New workspace**, enter
a name and click **Save current layout**. Select a preset under **Saved workspaces**.
Use **Update saved workspace** to replace its saved arrangement, or **Reset current
workspace** to discard layout adjustments. **Use at startup** opens the selected
saved preset on subsequent launches; choose Default and Use at startup to restore
tabbed startup. Saving or switching a preset does not change the startup choice.
**Delete current workspace** removes that preset and returns to Default (including
startup if the deleted preset was selected). Unsaved layout adjustments do not
overwrite presets when the application closes.

Presets include both tab groups, pane order and selected tabs, horizontal/vertical
splits, relative sidebar/Properties/Output sizes, and floating view bounds. They do
not contain project data or source text. Offscreen floating bounds are clamped to
an available monitor; splitter minimum sizes still apply. Main window position,
maximized state and canvas zoom are not part of a workspace preset.

Toolbox and Project support the same floating and docking gestures within the sidebar.
Use sidebar edge/tab-strip drops, the tab context menu, or **View > Toolbox / Project
Side by Side**. Closing a floating tool window restores the sidebar tabs. Tool selections
and control insertion remain active, and sidebar layout changes leave editor docking alone.

The MAXScript editor is editable by default. The Design tab, toolbox and Properties
panel remain available. Supported code declarations update the canvas after analysis;
visual control additions, layout changes and supported property edits update source.
Designer changes support Undo/Redo. Incomplete code retains the last valid canvas,
and unsafe visual changes are rejected without overwriting source.
Build, Copy and Export use the exact authored document. See [SOURCE_DESIGNER.md](SOURCE_DESIGNER.md)
for persistence, supported synchronization and limitations.
Editor preferences use the existing Options dialog and settings file. Deployment
requires `ScintillaNET.dll` beside the executable; its embedded x86/x64 native engine
is extracted into the user's temporary directory. See [EDITOR_INTEGRATION.md](EDITOR_INTEGRATION.md)
for the compatibility audit, command reference, file inventory, validation and limitations.

### 3.1 Visual Rollout Designer

The visual designer provides an interactive workspace for constructing MAXScript rollout interfaces.

Current functionality includes:

- Visual rollout representation.
- Toolbox-based control insertion.
- Control selection.
- Interactive positioning.
- Interactive resizing.
- Selection handles.
- Grid rendering.
- Snap-to-grid functionality.
- Configurable grid spacing.
- Designer zoom.
- Synchronisation between visual controls and project definitions.

The designer is built around the existing `MAXForgeRolloutCanvas` and `MAXForgeDesignerControl` components.

### 3.2 Control Toolbox

The initial toolbox contains entries for:

| Control | Intended purpose |
|---|---|
| Pointer | Select and manipulate controls |
| Button | Execute an action |
| Label | Display static text |
| EditText | Accept text input |
| Spinner | Numeric input |
| Checkbox | Boolean input |
| RadioButtons | Select from related options |
| DropdownList | Select an item |
| ComboBox | Combined input and selection |
| ListBox | Display selectable items |
| GroupBox | Group related controls |
| ColorPicker | Select a colour |
| Slider | Adjust a value |
| PickButton | Pick scene objects |
| MaterialButton | Material-related interaction |
| MapButton | Map-related interaction |

The presence of a toolbox entry does not necessarily mean that all of its MAXScript properties, events and runtime behaviours are implemented.

Full control support remains an active development objective.

### 3.3 Project Management

MAXForge includes a project-oriented development workflow.

The current architecture supports project definitions, rollout definitions and individual control definitions.

The application includes:

- New-project workflow.
- Project opening.
- Project saving.
- Project Explorer.
- Rollout selection.
- Control selection.
- Project state tracking.

The project system is intended to evolve to support custom functions, event handlers, dependencies, multiple source files and version-specific build configurations.

### 3.4 Properties Panel

The Properties panel provides an interface for inspecting and editing selected project elements.

It is integrated with the visual designer and Project Explorer.

The intended interaction is:

1. Select a rollout or control.
2. Inspect its available properties.
3. Modify a property.
4. Synchronise the change with the project model.
5. Update the visual designer.
6. Reflect the change in subsequently generated MAXScript.

Future development will introduce control-specific property schemas, event categories and API-aware validation.

### 3.5 MAXScript Generation

MAXForge includes an initial MAXScript generation architecture.

Principal components include:

- `ScriptGenerator`
- `RolloutGenerator`
- `MacroScriptGenerator`

These provide the foundation for converting project definitions into MAXScript source.

The current implementation should be treated as an initial generation system rather than a complete MAXScript compiler.

Comprehensive language analysis, runtime validation and full API coverage are planned features.

### 3.6 MAXScript Editor and Output Console

The application provides:

- A MAXScript source tab.
- A separate output console.
- Script generation command infrastructure.
- Build and application status messages.
- A dedicated workspace for reviewing generated source.

Advanced editor features such as contextual completion, semantic diagnostics and symbol navigation are not yet implemented.

### 3.7 Graphite User Interface

MAXForge uses a custom graphite-themed Windows Forms interface.

The visual design includes:

- Custom tab controls.
- Themed menus and toolbars.
- Themed buttons and inputs.
- Custom panels and split containers.
- Themed lists and trees.
- A dark designer workspace.
- A centralised colour palette.
- A dedicated theme manager.

The interface is designed to remain familiar to developers accustomed to traditional Autodesk and Windows desktop development tools.

---

## 4. Application Layout

MAXForge uses a three-column development workspace.

```text
+-----------------------------------------------------------------------+
| MAXForge                                      Project / Application    |
+-----------------------------------------------------------------------+
| File  Edit  View  Project  Build  Tools  Help                         |
+-----------------------------------------------------------------------+
| New  Open  Save  Build Script  Copy Script                             |
+----------------+-------------------------------------+----------------+
|                | Design | MAXScript                  |                |
| Toolbox        +-------------------------------------+ Properties     |
|                |                                     |                |
| Project        |        Visual Rollout Designer      | Selected       |
| Explorer       |                                     | Object         |
|                |                                     | Properties     |
|                +-------------------------------------+                |
|                | Output Console                      |                |
|                |                                     |                |
+----------------+-------------------------------------+----------------+
| Application Status                                  Project Status    |
+-----------------------------------------------------------------------+
```

### Toolbox and Project Explorer

The left-hand panel provides access to available controls and the current project structure.

### Designer and MAXScript Editor

The central workspace contains the visual designer and generated MAXScript source.

### Output Console

The lower workspace displays application and build-related messages.

### Properties

The right-hand panel displays editable information for the currently selected project element.

---

## 5. System Requirements

### 5.1 Building MAXForge

The established development target is:

| Component | Requirement |
|---|---|
| Operating system | Windows |
| IDE | Microsoft Visual Studio 2010 |
| Language | C# 4.0 |
| Framework | .NET Framework 4.0 |
| UI framework | Windows Forms |
| Build system | Traditional Visual Studio/MSBuild projects |

The solution is intentionally maintained within these compatibility constraints.

Modern C# language features and newer .NET-only APIs must not be introduced into the existing application without an explicitly approved compatibility change.

### 5.2 Autodesk 3ds Max

MAXForge's visual design and source generation functionality is intended to operate independently of a running 3ds Max instance.

Generated scripts require a compatible Autodesk 3ds Max environment for actual execution.

Runtime integration and automatic target-version validation remain planned features.

A definitive supported-version matrix has not yet been established.

---

## 6. Building from Source

### Step 1 — Obtain the source

Clone the repository:

```bash
git clone <repository-url>
```

Replace `<repository-url>` with the actual repository address.

Alternatively, download and extract the source archive.

### Step 2 — Open the solution

Open:

```text
MAXForge.sln
```

using Microsoft Visual Studio 2010.

### Step 3 — Verify the framework target

Confirm that the projects target:

```text
.NET Framework 4.0
```

Do not automatically upgrade the solution or framework target.

### Step 4 — Restore required dependencies

Ensure that all referenced projects and required libraries are available.

The solution's internal project references must resolve correctly. Keep the supplied
`packages/jacobslusser.ScintillaNET.3.6.3` directory with the solution; the traditional
project references its `lib/net40/ScintillaNET.dll` and copies the DLL and licences to output.

### Step 5 — Build

From Visual Studio:

```text
Build > Build Solution
```

Resolve any missing references or environment-specific configuration issues before running the application.

### Step 6 — Run

Select the MAXForge Windows Forms executable project as the startup project.

Launch the application through Visual Studio or execute the compiled application from its configured output directory.

**Build validation:** All eight Debug/Release and solution-platform combinations passed fresh-source builds on 2026-11-04. Run `build/Verify-Build.ps1 -Startup` for repeatable validation. See [BUILDING.md](BUILDING.md) for configuration mappings, prerequisites, test coverage and toolchain limitations.

---

## 7. Getting Started

### 7.1 Create a Project

Launch MAXForge and select:

```text
File > New Project
```

Configure the project using the available project creation options.

Where supported, create an initial rollout.

### 7.2 Open the Visual Designer

Select the Design tab.

The visual designer displays the active rollout.

### 7.3 Add Controls

Choose a control from the Toolbox and use the supported insertion interaction to add it to the rollout.

Position and resize the control as required.

### 7.4 Edit Properties

Select a control on the canvas or through the Project Explorer.

Use the Properties panel to inspect and modify its definition.

### 7.5 Generate MAXScript

Use the available build command to generate MAXScript from the project.

Review the generated source in the MAXScript tab.

### 7.6 Test in 3ds Max

Where an executable script has been generated and exported, test it in a compatible 3ds Max environment.

Use a disposable scene when testing scripts that create, delete or modify scene data.

MAXForge 0.1.0 does not yet provide a complete automated runtime validation system.

---

## 8. Solution Architecture

The principal architecture consists of three established projects.

```text
MAXForge.sln
|
+-- MAXForge
|   |
|   +-- MainForm
|   +-- ProjectForm
|   +-- OptionsForm
|   |
|   +-- Designer
|   |   +-- MAXForgeRolloutCanvas
|   |   +-- MAXForgeDesignerControl
|   |
|   +-- Controls
|   |   +-- MAXForgePalette
|   |   +-- MAXForgeThemeManager
|   |   +-- Custom Windows Forms Controls
|   |
|   +-- Settings
|
+-- MaxForge.Core
|   |
|   +-- MAXForgeProject
|   +-- MAXForgeRollout
|   +-- MAXForgeControlDefinition
|
+-- MaxForge.Compiler
    |
    +-- ScriptGenerator
    +-- RolloutGenerator
    +-- MacroScriptGenerator
```

The directory layout may differ from this conceptual representation. The solution and project files are authoritative.

### 8.1 MAXForge Application

Contains the Windows Forms application, visual designer, theme infrastructure and user-facing development tools.

### 8.2 MaxForge.Core

Contains the underlying project, rollout and control models.

The Core project should remain independent of unnecessary user-interface dependencies.

### 8.3 MaxForge.Compiler

Contains the source generation infrastructure responsible for producing MAXScript from project definitions.

### 8.4 Future Subsystems

Planned architectural components include:

- MAXScript API Registry
- MAXScript Language Services
- MAXScript Diagnostics
- 3ds Max Runtime Bridge
- Version Compatibility Services
- Advanced Project and Build Services

These components should be introduced incrementally and integrated with the existing solution.

---

## 9. MAXScript API Support

An unreleased Phase 2 implementation now provides metadata models, indexed lookup/search, versioned XML storage and a seven-entry Autodesk-documented sample. Open **Tools > API Catalogue...** to search by name prefix/category and inspect release evidence, signatures and source links. See [API_REGISTRY.md](API_REGISTRY.md) for usage, tested scope and limitations. The editor completion provider consumes evidenced catalogue entries; comprehensive API coverage remains pending.

A central long-term objective is to provide comprehensive access to the documented and discoverable MAXScript-accessible API.

This includes:

- Geometry and scene objects.
- Modifiers.
- Materials and texture maps.
- Animation and controllers.
- Transforms.
- Rendering.
- Scene selection.
- File and asset operations.
- MAXScript interfaces.
- Custom attributes.
- Scripted plugins.
- Plugin-provided functions and interfaces.

MAXForge must not attempt to reproduce the entire 3ds Max runtime inside C#.

Instead, the planned architecture separates API metadata, language analysis, source generation and runtime execution.

### API Intelligence

The initial API registry indexes symbol metadata with version evidence and dependencies. The catalogue browser currently exposes a small 2026 documentation sample; other releases remain unknown until verified.

### Runtime Discovery

Where supported, MAXForge will inspect compatible installed 3ds Max environments to discover exposed API information.

### Language Intelligence

The planned language subsystem will provide syntax analysis, symbol resolution and code completion.

### Runtime Validation

Actual runtime behaviour will be verified through a compatible 3ds Max installation rather than assumed from static source analysis alone.

**Full API integration is a development objective and is not part of the current 0.1.0 baseline.**

---

## 10. Development Roadmap

| Version | Development objective | Status |
|---|---|---|
| 0.1.0 | Initial WinForms application and visual designer | Baseline |
| 0.2.0 | MAXScript API registry | Planned |
| 0.3.0 | MAXScript language analysis | Planned |
| 0.4.0 | Expanded source generation and event handling | Planned |
| 0.5.0 | Runtime API discovery and compatibility | Planned |
| 0.6.0 | Advanced MAXScript editor | Scintilla editor with persisted source and supported bidirectional rollout editing |
| 0.7.0 | 3ds Max runtime integration | Planned |
| 0.8.0 | Advanced utility and plugin generation | Planned |
| 0.9.0 | Integration testing and release candidate | Planned |
| 1.0.0 | First stable release | Planned |

The roadmap is indicative and may change as implementation and testing progress.

Detailed development history is maintained in `CHANGELOG.md`.

---

## 11. Project Documentation

The repository uses the following principal documentation files.

| File | Purpose |
|---|---|
| `README.md` | Project overview, requirements and getting started |
| `AGENTS.md` | Standing instructions for coding agents |
| `CHANGELOG.md` | Development history and release changes |

Additional technical documentation may be introduced as the project expands.

Potential documentation areas include:

- MAXScript API registry format.
- Project file specification.
- Compiler architecture.
- Runtime bridge protocol.
- Control and event schemas.
- Testing procedures.
- Supported 3ds Max versions.

---

## 12. Development Standards

All contributions must preserve the established technical constraints.

### C# Compatibility

Use C# 4.0-compatible syntax.

Do not introduce unsupported modern language features.

### Framework Compatibility

Maintain .NET Framework 4.0 compatibility.

External dependencies must be verified before introduction.

### Windows Forms

Preserve the existing interface and control hierarchy.

Avoid unnecessary modifications to `.Designer.cs` files.

### MAXScript Accuracy

Use valid MAXScript syntax and verified API information.

Do not invent Autodesk API functionality.

### Project Stability

Preserve project data and existing working functionality.

### Source Preservation

Do not silently overwrite user-authored MAXScript.

### Testing

Report compilation and runtime validation results accurately.

For detailed development-agent requirements, consult `AGENTS.md`.

---

## 13. Contributing

MAXForge is under active development.

Contributions should focus on improving the reliability, functionality and extensibility of the existing application.

Before submitting changes:

1. Review `AGENTS.md`.
2. Inspect the relevant existing implementation.
3. Keep changes focused.
4. Preserve compatibility with the established development environment.
5. Avoid unrelated interface redesigns.
6. Validate affected functionality where possible.
7. Update `CHANGELOG.md` when appropriate.
8. Document any breaking changes or migration requirements.

Proposed architectural changes should explain their integration with existing MAXForge components.

---

## 14. Known Limitations

The current development baseline has several important limitations.

- Comprehensive MAXScript API metadata is not yet available.
- Runtime API discovery is not yet implemented.
- Automatic validation against installed 3ds Max versions is not yet implemented.
- Completion is available in project source-editing mode. Dynamic receiver inference and project-wide completion remain incomplete.
- Complete event handler authoring remains under development.
- Advanced scripted plugin generation remains a future objective.
- Full project-wide language analysis is not yet implemented.
- A comprehensive automated regression suite has not yet been established.
- The supported 3ds Max version matrix has not yet been formally verified.

These limitations will be addressed incrementally through the development roadmap.

---

## 15. Security and Runtime Safety

MAXScript can modify scenes, files, application settings and other resources accessible to 3ds Max.

Developers should review generated scripts before execution.

MAXForge must not automatically execute untrusted project source when opening a project.

Runtime discovery should be read-only by default.

Potentially destructive scripts should be tested in disposable scenes or controlled environments.

Future runtime integration must preserve explicit user control over script execution.

---

## 16. Licence

The licence for MAXForge has not yet been specified in this document.

All rights remain with the applicable copyright holders unless a separate licence grants additional permissions.

Do not assume that the repository is open source merely because its source code is accessible.

A `LICENSE` file should be added when the project's distribution and contribution terms are formally determined.

---

## 17. Autodesk and Third-Party Acknowledgements

MAXForge is intended for use with Autodesk 3ds Max and its MAXScript scripting environment.

Autodesk, 3ds Max and MAXScript are names associated with Autodesk, Inc.

MAXForge is an independent development project and should not be represented as an official Autodesk product unless such a relationship is formally established.

Third-party plugins and renderer interfaces remain subject to their respective authors' licensing and compatibility requirements.

---

## 18. Project Objective

MAXForge is being developed to provide a practical, extensible and professional MAXScript development environment.

The intended workflow is straightforward:

**Create a project → Design a rollout → Configure controls → Write functionality → Validate MAXScript → Test in 3ds Max → Export the utility.**

The ultimate objective is to allow developers to construct sophisticated 3ds Max tools without sacrificing the flexibility and power of MAXScript itself.

MAXForge must remain a development tool first: reliable, predictable, maintainable and compatible with the runtime it serves.

**MAXForge — Design. Develop. Generate.**
