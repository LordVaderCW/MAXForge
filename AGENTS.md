# AGENTS.md — MAXForge Development Instructions

## 1. Project Identity

**Project:** MAXForge  
**Product:** Visual MAXScript Development Environment  
**Primary language:** C# 4.0  
**Framework:** Microsoft .NET Framework 4.0  
**Development environment:** Microsoft Visual Studio 2010  
**Application framework:** Windows Forms  
**Target platform:** Autodesk 3ds Max  
**Target scripting language:** MAXScript

MAXForge is a professional Windows desktop application for visually designing, developing, validating and exporting MAXScript utilities for Autodesk 3ds Max.

It is intended to evolve beyond a conventional rollout designer into a comprehensive MAXScript development environment with language intelligence, API discovery, code generation, project management and runtime integration.

The existing application is operational and must be treated as an established codebase.

**Do not rebuild, redesign or replace working MAXForge components without a documented technical necessity.**

---

## 2. Agent Operating Instructions

All coding agents working on MAXForge must follow these rules.

1. Inspect relevant existing source files before proposing modifications.
2. Preserve existing functionality unless explicitly instructed otherwise.
3. Maintain compatibility with Visual Studio 2010, C# 4.0 and .NET Framework 4.0.
4. Produce complete, production-quality implementations.
5. Prefer extending existing components over introducing duplicate systems.
6. Maintain established namespaces, class names, control identifiers and public interfaces.
7. Preserve the application's current graphite visual design.
8. Use MAXForge's existing theme and palette infrastructure.
9. Keep project serialization backward-compatible wherever possible.
10. Never fabricate MAXScript APIs, signatures or runtime compatibility.
11. Validate generated MAXScript against documented syntax and runtime capabilities where available.
12. Never claim a build, test or runtime validation succeeded unless it was actually performed.

Agents must favour correctness, maintainability and compatibility over novelty.

### 2.1 Before editing

Before modifying any source file:

- Read the complete relevant class.
- Identify its dependencies.
- Identify the events and methods used by other components.
- Inspect related Designer and partial-class files.
- Determine whether the requested functionality already exists.
- Identify potential compatibility regressions.
- Establish the smallest reliable change set.

Do not make speculative architectural changes.

### 2.2 During implementation

- Preserve existing code wherever practical.
- Avoid unrelated formatting changes.
- Avoid renaming public members unnecessarily.
- Do not delete functionality to resolve compilation errors.
- Do not replace working implementations with stubs.
- Do not introduce temporary hacks as permanent solutions.
- Do not introduce dependencies without explaining their purpose and compatibility.
- Maintain consistent exception handling and resource management.

### 2.3 After implementation

Report:

- Files created.
- Files modified.
- Functionality introduced.
- Existing functionality affected.
- Compilation results.
- Tests performed.
- Known limitations.
- Any required manual validation in 3ds Max.

If the project cannot be compiled in the available environment, state that explicitly.

---

## 3. Mandatory Technology Constraints

The MAXForge application must remain compatible with:

- C# 4.0
- .NET Framework 4.0
- Windows Forms
- Visual Studio 2010
- Traditional MSBuild project files

### 3.1 Prohibited language features

Do not use:

- C# string interpolation
- `async` / `await`
- Nullable reference types
- Records
- Pattern matching
- Switch expressions
- File-scoped namespaces
- Target-typed `new`
- Primary constructors
- Expression-bodied members
- `nameof`
- Null-conditional operators
- Tuples requiring modern language support
- Modern collection expressions
- Required members
- Init-only setters
- Modern .NET-only APIs

Use conventional C# 4.0 syntax.

Example:

```csharp
string message = String.Format(
    "Generated {0} controls.",
    controlCount);
```

Do not use:

```csharp
string message = $"Generated {controlCount} controls.";
```

### 3.2 Framework compatibility

Do not introduce APIs requiring .NET Framework 4.5 or later.

Any external library must be explicitly verified as compatible with .NET Framework 4.0.

Prefer standard framework functionality when appropriate.

### 3.3 Threading

Long-running operations must not block the WinForms UI thread.

Use compatible mechanisms such as:

- `BackgroundWorker`
- `Thread`
- `ThreadPool`
- `Task` where supported by .NET Framework 4.0
- `Control.Invoke`
- `Control.BeginInvoke`

Ensure that Windows Forms controls are accessed only from the appropriate UI thread.

---

## 4. Existing Solution Structure

The established solution is organised into the following principal projects.

```text
MAXForge.sln
|
+-- MAXForge
|   |
|   +-- Forms
|   +-- Designer
|   +-- Controls
|   +-- Settings
|   +-- MainForm
|   +-- ProjectForm
|   +-- OptionsForm
|   +-- Program.cs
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

This is the conceptual structure. Inspect the actual solution and project files to establish authoritative paths and class locations.

### 4.1 Future architecture

The following subsystems may be introduced as development progresses:

```text
MaxForge.MaxScriptAPI
MaxForge.Language
MaxForge.Runtime
MaxForge.Diagnostics
MaxForge.ProjectSystem
```

These names describe intended architectural boundaries, not a requirement to create all projects immediately.

Avoid unnecessary project proliferation.

---

## 5. Architectural Responsibilities

### MAXForge executable

Responsible for:

- User interface
- Visual designer
- Project interaction
- Property editing
- Script editor
- Output console
- Application settings
- User commands
- Runtime status display

The executable must not become the primary location for language parsing, API indexing or script compilation logic.

### MaxForge.Core

Responsible for:

- Project definitions
- Rollout definitions
- Control definitions
- Project metadata
- Model validation
- Model relationships
- Serialization contracts

Core models must not depend unnecessarily on Windows Forms.

### MaxForge.Compiler

Responsible for:

- MAXScript generation
- Declaration ordering
- Rollout generation
- MacroScript generation
- Source escaping
- Code formatting
- Build diagnostics
- Output target handling

Compiler components must be independently testable wherever practical.

### MAXScript API subsystem

Responsible for:

- API metadata
- Symbol indexing
- Function signatures
- Property definitions
- Event definitions
- Runtime discovery results
- Version compatibility
- Documentation references

### MAXScript language subsystem

Responsible for:

- Lexical analysis
- Parsing
- Syntax trees
- Symbol resolution
- Scope analysis
- Semantic diagnostics
- Code completion support

### Runtime subsystem

Responsible for:

- 3ds Max version detection
- Runtime communication
- Controlled script execution
- API inspection
- Runtime diagnostics
- Connection lifecycle

---

## 6. MAXScript Is the Authoritative Target Language

MAXForge generates MAXScript.

MAXScript syntax and 3ds Max runtime semantics must take precedence over assumptions based on C#, C++, JavaScript or other languages.

Agents must understand the differences between:

- MAXScript functions
- MAXScript properties
- MAXScript interfaces
- MAXScript classes
- Rollout controls
- Rollout event handlers
- MacroScripts
- Scripted utilities
- Scripted plugins
- Custom attributes
- Native 3ds Max plugin interfaces

Do not treat these constructs as interchangeable.

### 6.1 Example of valid rollout generation

```maxscript
rollout exampleRollout "Example Utility"
(
    button btnCreate "Create Box" pos:[10,10] width:140 height:28

    on btnCreate pressed do
    (
        local createdObject = box width:50 length:50 height:50
        select createdObject
    )
)

createDialog exampleRollout 170 60
```

Generated MAXScript must respect valid declaration placement, event syntax and runtime scope.

### 6.2 Source preservation

User-authored MAXScript is project data.

Never discard, overwrite or silently regenerate user-authored code unless the operation explicitly requires it and the user has been informed.

The generator must distinguish between:

- Generated declarations
- Generated control definitions
- Generated event scaffolding
- User-authored event bodies
- User-authored functions
- User-authored declarations
- User-authored script blocks

Where an unsupported construct is encountered, preserve its source whenever feasible and issue an appropriate diagnostic.

---

## 7. Full 3ds Max API Support Strategy

MAXForge must be architecturally capable of supporting the full documented and discoverable MAXScript-accessible API surface.

This includes:

- Scene objects
- Geometry
- Shapes
- Cameras
- Lights
- Helpers
- Modifiers
- Materials
- Texture maps
- Controllers
- Animation
- Rendering
- Scene selection
- Nodes
- Transforms
- File operations
- Asset management
- MAXScript interfaces
- Custom attributes
- Scripted plugins
- Third-party plugin APIs

Full support must not be interpreted as hard-coding every function.

Use an extensible, version-aware API registry.

### 7.1 API metadata

API entries should support:

- Symbol name
- Symbol type
- Namespace or interface where applicable
- Description
- Parameters
- Return information
- Applicable object types
- Version compatibility
- Plugin dependency
- Documentation source
- Discovery provenance
- Verification status

### 7.2 API discovery

Use documented MAXScript reflection and inspection facilities where appropriate.

Examples include:

```maxscript
showClass
showProperties
showInterfaces
showMethods
getPropNames
classOf
superClassOf
```

These functions have different purposes and valid invocation requirements.

Do not assume they are interchangeable or collectively exhaustive.

Runtime inspection must not execute arbitrary unknown methods merely to determine their existence.

### 7.3 API accuracy

Never invent:

- Function names
- Parameters
- Return types
- Class constructors
- Property names
- Interface members
- Supported versions
- Plugin dependencies

When metadata is incomplete, report that it is incomplete.

When an API is available only through a particular renderer or plugin, preserve that dependency.

### 7.4 Version awareness

MAXForge must support version-specific API metadata.

Do not assume an API available in one release exists in every release.

Maintain separate distinctions between:

- Documented availability
- Runtime-discovered availability
- Static compatibility analysis
- Successfully tested runtime behaviour

---

## 8. Visual Designer Preservation

The existing visual designer is a core MAXForge feature.

Preserve:

- `MAXForgeRolloutCanvas`
- `MAXForgeDesignerControl`
- Control selection
- Control positioning
- Control resizing
- Grid rendering
- Snap-to-grid
- Zoom
- Model synchronisation
- Control interaction events

Do not replace the designer with an unrelated framework.

### 8.1 Selection synchronisation

The canvas owns visual selection.

The MainForm coordinates the selection with the Properties panel and Project Explorer.

The selected control definition must be passed to the existing Property Grid.

Example:

```csharp
MAXForgeControlDefinition selectedControl =
    rolloutCanvas.SelectedDefinition;

propertyGrid1.SelectedObject =
    selectedControl != null
        ? (object)selectedControl
        : (object)currentRollout;

propertyGrid1.Refresh();
```

Do not create competing selection models without a demonstrated architectural requirement.

### 8.2 Property editing

Property changes must:

1. Update the selected model.
2. Refresh the visual representation.
3. Preserve the selected control where possible.
4. Update the Project Explorer where relevant.
5. Mark the project modified.
6. Affect generated MAXScript correctly.

Avoid recursive event loops during synchronisation.

---

## 9. User Interface and Theme Rules

MAXForge uses a custom graphite-themed Windows Forms interface.

The existing visual design is an approved baseline.

Do not introduce unnecessary cosmetic changes.

### 9.1 Theme infrastructure

Use:

- `MAXForgePalette`
- `MAXForgeThemeManager`
- Existing MAXForge custom controls

Do not introduce competing theme systems.

Do not hard-code RGB values throughout application forms when an appropriate palette entry exists.

The deliberate exception is Designer-serialized colour defaults required for Visual Studio 2010 preview, as described in section 9.3. These must match named MAXForgePalette entries and must not establish a separate palette. Backend styling must continue to use the existing palette and theme manager.

### 9.2 Existing interface

Preserve the established layout:

- Left: Toolbox and Project Explorer
- Centre: Visual Designer and MAXScript editor
- Bottom: Output console
- Right: Properties panel
- Top: Menu and toolbar
- Bottom edge: Application status bar

Preserve the current custom tab appearance, graphite backgrounds and understated accent styling.

### 9.3 Designer files

Windows Forms Designer files must remain compatible with Visual Studio 2010.

**Mandatory: preserve the established form construction and styling conventions. Do not deviate from this structure or replace it with programmatically built forms. This applies to every new form and every modification to an existing form.**

Before implementing a form, inspect an existing form's backend, Designer partial, resources and project entries (for example, MAXForgeOptionsForm or MAXForgeProjectForm) and follow that pattern. The required Solution Explorer structure is:

```text
FormName.cs
  FormName.Designer.cs
  FormName.resx
```

All new and modified forms must follow the same Visual Studio Windows Forms Designer structure as the existing forms:

- Create forms using the standard Visual Studio Windows Form pattern, with matching partial classes in `FormName.cs` and `FormName.Designer.cs`, plus `FormName.resx` for form resources.
- Put design-time control creation, layout, property assignments and event wiring in `InitializeComponent()` in `FormName.Designer.cs`. Keep the form editable in the Visual Studio 2010 visual designer.
- Use fully qualified framework types, enum values and event delegate constructors in Designer code, matching Visual Studio 2010 output (for example, `System.Windows.Forms.DialogResult.Cancel` and `System.Windows.Forms.AutoScaleMode.Font`). Do not rely on using directives or short enum names that can collide with form properties.
- Forms must display the graphite theme in the Visual Studio designer as well as at runtime. Follow the existing forms' serialized Color property pattern for design-time palette defaults, documenting their MAXForgePalette equivalents; keep these values aligned with that palette. Use MAXForge custom controls and retain MAXForgeThemeManager for runtime application. Do not rely solely on runtime constructor code for design-time colours or put custom theme helper calls in InitializeComponent.
- Put event-handler implementations, application logic, data loading and runtime behaviour in the backend `FormName.cs`. Its constructor must call `InitializeComponent()` before accessing the controls.
- Do not construct a form's fixed layout in its backend constructor or custom layout-building methods. Follow the existing forms' Designer conventions when editing layout.
- Register the form and its companion files in the traditional project file with the appropriate `SubType` and `DependentUpon` metadata so Visual Studio recognises and nests them correctly.
- Keep runtime work, such as API loading or background operations, out of design-time initialisation. Verify designer loading in VS 2010 when available; a successful build alone does not establish designer compatibility.

Preserve design-time and runtime styling together: form and panel backgrounds, input colours, text, buttons, grid headers, alternate rows and selection colours must follow the existing graphite palette wherever those elements are present. A form must not depend on running the application to display its intended theme. Preserve layout, control identifiers, event wiring and existing behaviour when correcting Designer compatibility or styling.

For form changes, build and run proportionate regression checks, inspect the design-time appearance, and verify opening, editing and saving in the VS 2010 Designer when available. Report explicitly when actual VS 2010 Designer validation could not be performed; compilation, runtime rendering and simulated design-context checks are not substitutes for that verification.

Do not introduce:

- Unsupported helper calls inside `InitializeComponent()`
- Modern language syntax
- Invalid splitter dimensions
- Missing field declarations
- Duplicate component initialisation
- Unsupported property assignments

Maintain existing control identifiers.

Keep field declarations at the bottom of the `.Designer.cs` partial class, after `#endregion`, except for the standard `components` field.

---

## 10. MAXScript Editor Requirements

The MAXScript editor must eventually support:

- Syntax highlighting
- Code completion
- Function signatures
- Parameter assistance
- Symbol navigation
- Contextual documentation
- Error highlighting
- Bracket matching
- Search
- User-defined symbols
- Plugin-provided API symbols

Do not attempt to implement all editor functionality inside `MainForm`.

Use a dedicated editor subsystem.

The existing RichTextBox may remain as an interim editor.

Any proposed replacement must be compatible with the application's technology constraints and justified by clear technical benefits.

---

## 11. Code Generation Requirements

The code generation system must produce structurally valid MAXScript.

The generation pipeline should separate:

1. Project model validation
2. Symbol resolution
3. Compatibility checks
4. Intermediate representation
5. Source generation
6. Static diagnostics
7. Optional runtime validation

The generator must support distinct output types, including:

- `.ms` scripts
- `.mcr` MacroScripts
- Rollout utilities
- Scripted utility plugins
- Scripted plugins where supported

Each output target requires its own appropriate generation strategy.

Do not assume a standard rollout can simply be renamed into another utility type.

### 11.1 Code generation safety

Do not silently generate unsupported syntax.

Do not discard event handlers.

Do not duplicate function declarations.

Do not incorrectly escape strings.

Do not generate properties that are invalid for the target control.

Do not report successful runtime validation without actual execution in a compatible 3ds Max environment.

---

## 12. Project Persistence

The existing `.maxforge` project format must be preserved.

New features must be introduced through explicit format versioning.

Where possible, existing version 1 projects must remain readable.

Future project metadata may include:

- Target 3ds Max version
- Output type
- Source files
- Event handlers
- Custom functions
- API dependencies
- Plugin dependencies
- Compiler settings
- Runtime settings

Project loading and saving must preserve user data.

Never silently discard unknown future-version metadata without a documented compatibility policy.

Use safe file-writing techniques to reduce the risk of project corruption.

---

## 13. Runtime Integration

3ds Max is the authority for actual runtime behaviour.

MAXForge may perform static analysis independently, but runtime validation requires an appropriate 3ds Max installation.

Runtime integration must be:

- Version-aware
- Explicitly initiated
- Observable
- Logged
- Error-aware
- Safe by default

Do not execute project code automatically when opening a project.

Do not mutate an active scene during passive API discovery.

Do not assume every 3ds Max release exposes identical automation facilities.

Prefer documented Autodesk-supported integration mechanisms.

If runtime execution is unavailable, report that clearly.

---

## 14. Diagnostics and Error Handling

All development subsystems should produce useful diagnostics.

Where appropriate, diagnostics must contain:

- Diagnostic code
- Severity
- Message
- File
- Line
- Column
- Related symbol
- Suggested correction

Distinguish between:

- Syntax errors
- Semantic errors
- Compatibility warnings
- Missing dependencies
- Runtime errors
- Internal MAXForge failures

Do not suppress exceptions without a justified reason.

Do not replace error handling with empty `catch` blocks.

Use the existing Output console for appropriate application and build messages.

---

## 15. Performance

MAXForge must remain responsive during normal development.

Avoid unnecessary full-project regeneration after every minor interaction.

Use incremental or cached operations where appropriate.

API indexing, documentation parsing and runtime discovery must not block the UI thread.

Avoid excessive allocations during canvas rendering and mouse interaction.

Do not introduce memory leaks through undisposed GDI resources, event subscriptions or long-lived control references.

---

## 16. Testing Requirements

Agents must test changes proportionately to their scope.

### 16.1 Build validation

Where the necessary tools are available:

- Build the complete solution.
- Verify project references.
- Verify C# 4.0 compatibility.
- Verify .NET Framework 4.0 compatibility.
- Report compiler errors and warnings.

Do not claim success based solely on visual inspection.

### 16.2 Application regression tests

Preserve the following workflows:

- Application startup
- New project creation
- Project opening
- Project saving
- Rollout creation
- Control insertion
- Control selection
- Control movement
- Control resizing
- Property editing
- Project Explorer navigation
- MAXScript preview
- MAXScript generation
- Script export
- Application settings
- Graceful application closing

### 16.3 MAXScript tests

Where runtime validation is available, test generated scripts inside the target 3ds Max version.

Use disposable scenes or an isolated test environment for operations that modify scene state.

### 16.4 Project round-trip tests

Verify that a saved and reopened project preserves:

- Rollouts
- Controls
- Properties
- Events
- Custom source
- Project metadata
- Build settings

---

## 17. Agent Change Management

Agents must keep changes focused.

### Small changes

For isolated defects:

- Identify the cause.
- Modify only the necessary code.
- Preserve surrounding functionality.
- Verify the correction.

### Large changes

For architectural development:

1. Audit existing components.
2. Identify integration points.
3. Define the intended interfaces.
4. Implement a limited vertical slice.
5. Verify compatibility.
6. Expand functionality incrementally.

Do not begin large-scale rewrites without first understanding the existing architecture.

### Refactoring

Refactoring is permitted when it provides a measurable improvement and preserves behaviour.

Do not use refactoring as an excuse to replace unrelated systems.

---

## 18. Source File Output Requirements

When asked to modify a source file:

- Use the user's actual current file as the baseline.
- Preserve unrelated code.
- Preserve existing public APIs.
- Avoid truncation.
- Avoid placeholder methods.
- Avoid incomplete class implementations.
- Maintain valid syntax.
- Clearly identify modifications.

When asked for a complete replacement file, provide the entire file rather than isolated fragments.

If the complete source is unavailable, request it rather than inventing missing sections.

For partial-class implementations, inspect related files before introducing new members.

---

## 19. Development Priorities

MAXForge development must prioritise functionality in the following order.

**Priority 1 — Existing application stability**

Preserve the working WinForms application, visual designer, project persistence and Properties panel.

**Priority 2 — MAXScript API intelligence**

Introduce a reliable API registry, symbol metadata and version awareness.

**Priority 3 — Source-preserving script generation**

Support complete event handlers, user functions and additional MAXScript constructs without losing user code.

**Priority 4 — Language intelligence**

Implement parsing, syntax analysis, symbol resolution and diagnostics.

**Priority 5 — Runtime discovery**

Discover supported APIs from installed 3ds Max environments.

**Priority 6 — Editor intelligence**

Introduce code completion, contextual help and advanced editing.

**Priority 7 — Runtime execution and testing**

Support controlled script execution and runtime diagnostics.

**Priority 8 — Extended utility and plugin generation**

Expand support for MacroScripts, scripted utilities, scripted plugins and multi-file projects.

---

## 20. Definition of Done

A MAXForge feature is complete only when:

- It satisfies the requested functional requirements.
- It integrates with the existing architecture.
- It preserves unrelated working behaviour.
- It uses permitted language and framework features.
- It includes appropriate validation and error handling.
- It does not introduce unnecessary dependencies.
- It preserves project data.
- It has been tested to the extent possible.
- Its limitations are documented.
- Its implementation is maintainable.

A feature must not be described as fully functional merely because its interface exists.

A MAXScript generator must not be described as runtime-validated merely because it produces text.

An API registry must not be described as complete merely because it contains a collection of function names.

---

## 21. Final Agent Directive

**MAXForge is an established application being developed into a professional MAXScript development environment.**

The agent's responsibility is to advance that application without compromising its stability, compatibility or architectural integrity.

The guiding principles are:

**Preserve what works. Extend what exists. Validate what is generated. Never invent API behaviour.**

MAXForge must ultimately enable developers to design a utility visually, implement its functionality using the breadth of the MAXScript-accessible 3ds Max API, validate its source, test its behaviour and export a dependable tool.

All development decisions must support that objective.

**End of AGENTS.md**
