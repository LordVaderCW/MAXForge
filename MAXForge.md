# CODEX MASTER DEVELOPMENT PROMPT
## MAXForge — Full MAXScript API Integration and Professional Utility Development Environment

**Project:** MAXForge  
**Platform:** Windows Forms / .NET Framework 4.0  
**IDE compatibility:** Visual Studio 2010  
**Language:** C# 4.0  
**Target runtime:** Autodesk 3ds Max / MAXScript  
**Development objective:** Transform MAXForge from a visual rollout designer into a comprehensive MAXScript-aware development environment.

---

# 1. PRIMARY DIRECTIVE

You are working within an existing C# Windows Forms application named **MAXForge**.

MAXForge currently supports project creation, rollout definitions, visual placement of controls, property editing, project persistence and basic MAXScript generation.

Your task is to extend this existing application into a fully integrated MAXScript development environment capable of creating sophisticated, functional utilities for Autodesk 3ds Max.

MAXForge must support the breadth of the MAXScript language and the exposed 3ds Max runtime API, including functionality unavailable through the existing visual designer.

**Do not rewrite MAXForge from scratch. Do not replace its existing user interface, theme system, project model or working components unless demonstrably necessary.**

Preserve backwards compatibility with existing `.maxforge` project files wherever possible.

All implementation must use professional C# 4.0 syntax compatible with .NET Framework 4.0 and Visual Studio 2010.

Do not introduce C# language features or framework APIs that exceed these constraints.

# 2. DEVELOPMENT PHILOSOPHY

MAXForge must be developed around five fundamental capabilities:

1. **Visual construction:** Design rollout interfaces and utility windows using the existing drag-and-drop designer.
2. **Language intelligence:** Understand MAXScript syntax, functions, expressions, scopes, values and event handlers.
3. **API intelligence:** Discover, catalogue and expose the capabilities of the installed 3ds Max version.
4. **Code generation:** Produce complete, correctly structured MAXScript utilities with executable functionality.
5. **Runtime integration:** Validate, execute, test and debug generated utilities through an appropriately configured 3ds Max installation.

MAXForge must not depend on a hard-coded list of a few dozen commands.

It must use an extensible API intelligence system with version-aware metadata and runtime discovery.

# 3. EXISTING SOLUTION ARCHITECTURE

Inspect the entire existing solution before making changes.

The current solution contains these principal components:

### MAXForge executable

- `MainForm`
- `ProjectForm`
- `OptionsForm`
- `MAXForgeSettings`
- `MAXForgeRolloutCanvas`
- `MAXForgeDesignerControl`
- `MAXForgeThemeManager`
- `MAXForgePalette`
- Custom MAXForge Windows Forms controls

### MaxForge.Core

- `MAXForgeProject`
- `MAXForgeRollout`
- `MAXForgeControlDefinition`

### MaxForge.Compiler

- `ScriptGenerator`
- `RolloutGenerator`
- `MacroScriptGenerator`

Preserve the existing separation of responsibilities.

Before implementation, inspect all classes, events, dependencies, serialization logic and existing generated MAXScript.

Identify which features already exist and extend them rather than creating duplicate systems.

# 4. FULL MAXSCRIPT LANGUAGE SUPPORT

Implement a MAXScript language intelligence subsystem.

The subsystem must understand, parse and represent the language structures required for practical MAXScript development.

Support includes:

### 4.1 Language fundamentals

- Variables and assignments
- Local and global declarations
- Function definitions and calls
- Optional and named arguments
- Expressions and operators
- Conditional statements
- Loops and iteration
- Arrays and nested arrays
- BitArrays
- Strings and string operations
- Names and name literals
- Numbers and numeric operations
- Time values
- Point2, Point3 and Point4 values
- Quaternions and Euler angles
- Matrix3 transforms
- Colors
- References and object values
- `undefined` and other relevant language values
- Error handling
- File inclusion and script execution
- Scope resolution and nested functions
- Struct definitions and instances
- Persistent globals where supported
- Rollout definitions
- MacroScript definitions
- Utility plugin definitions
- Scripted plugin definitions
- Attributes and custom attributes

### 4.2 Parser requirements

Build a reusable lexer and parser capable of identifying MAXScript constructs.

The parser must preserve source positions and diagnostics.

It must support incomplete source during editing without unnecessarily discarding the entire syntax tree.

Provide appropriate syntax nodes for:

- Declarations
- Functions
- Statements
- Expressions
- Rollouts
- Controls
- Event handlers
- MacroScripts
- Structs
- Plugin declarations
- Comments
- String literals
- API references

Do not claim complete language coverage until the relevant grammar and regression tests demonstrate it.

Unknown or unsupported constructs must be preserved in source and reported accurately rather than silently removed.

# 5. MAXSCRIPT API REGISTRY

Create a dedicated project or namespace:

`MaxForge.MaxScriptAPI`

This subsystem will serve as MAXForge's authoritative API catalogue.

It must support the following metadata:

- API identifier
- Display name
- MAXScript symbol name
- Symbol category
- Description
- Syntax and call signatures
- Parameters
- Parameter types
- Optional parameters
- Default values where known
- Return type
- Property access semantics
- Event signatures
- Applicable object classes
- Minimum supported 3ds Max version
- Maximum or deprecated version where known
- Relevant renderer or plugin dependencies
- Documentation references
- Runtime discovery status
- Source and confidence of metadata

The registry must support:

- Built-in functions
- Built-in classes
- Constructors
- Object properties
- Modifier properties
- Material and map properties
- Controller interfaces
- Global interfaces
- MAXScript-exposed interfaces
- Struct members
- Scene operations
- Node operations
- Animation operations
- Rendering operations
- UI functions
- File and asset operations
- User-defined functions
- Plugin-provided symbols

The registry must not assume every function exists in every 3ds Max version.

**Do not invent signatures, properties, classes or version compatibility.**

# 6. RUNTIME API DISCOVERY

Implement an optional integration service for a locally installed Autodesk 3ds Max instance.

MAXForge must be capable of collecting API metadata through controlled MAXScript inspection.

Where supported, investigate and use appropriate MAXScript reflection and inspection facilities, including:

- `showClass`
- `showProperties`
- `showInterfaces`
- `showMethods`
- `getPropNames`
- `getProperty`
- `isProperty`
- `classOf`
- `superClassOf`
- `getClassInstances`

These are examples, not an exhaustive discovery API.

Determine which inspection functions are applicable to each symbol category.

Do not assume every function can enumerate every kind of symbol.

The discovery subsystem must:

1. Detect or accept a configured 3ds Max installation.
2. Identify the installed 3ds Max version.
3. Identify the relevant MAXScript runtime capabilities.
4. Execute a controlled discovery script where supported.
5. Capture discovery results.
6. Convert results into structured metadata.
7. Merge discovered information with the existing registry.
8. Preserve the provenance of discovered metadata.
9. Report incomplete or failed discovery operations.
10. Cache successful results by application version and relevant plugin configuration.

Runtime discovery must be read-only by default.

Do not instantiate arbitrary scene objects, execute unknown third-party functions or mutate the active scene merely to discover APIs.

# 7. DOCUMENTATION INTEGRATION

Build a documentation indexing subsystem capable of ingesting legitimately accessible Autodesk MAXScript documentation and locally installed help resources.

The system must support:

- API name indexing
- Function syntax indexing
- Parameter descriptions
- Return-value descriptions
- Version compatibility
- Usage examples
- Search by category
- Search by symbol name
- Contextual help
- Documentation source links

Respect documentation licences and access restrictions.

Do not redistribute proprietary documentation wholesale without appropriate permission.

Where documentation cannot be imported, store links and independently generated metadata instead.

Distinguish documented facts from runtime observations and inferred information.

# 8. VISUAL DESIGNER EXPANSION

Extend the existing rollout designer so that each control supports its appropriate MAXScript properties and events.

The existing visual designer must remain functional.

Control definitions must support:

- Control type
- MAXScript identifier
- Caption or text
- Position
- Dimensions
- Enabled state
- Visible state where supported
- Tooltip where supported
- Control-specific properties
- Event handlers
- Custom source code
- Version compatibility metadata

Add a control schema system describing which properties and events are valid for each control type.

Do not emit unsupported properties for a control.

Do not treat all control types as having identical MAXScript syntax.

# 9. EVENT HANDLER EDITOR

Implement a dedicated event-editing workflow.

When a user selects a control, MAXForge should expose the events supported by that control.

For example, a button may expose a pressed event.

The developer must be able to associate MAXScript code with that event.

Example:

```maxscript
rollout exampleRollout "Example Utility"
(
    button btnCreate "Create Box" pos:[10,10] width:140 height:28

    on btnCreate pressed do
    (
        local newBox = box width:50 length:50 height:50
        select newBox
    )
)

createDialog exampleRollout 170 60
```

MAXForge must understand that:

- `btnCreate` is the control identifier.
- `pressed` is the event.
- The event body contains executable MAXScript.
- `box` is a 3ds Max geometry constructor.
- `select` is a MAXScript operation.
- The event must be emitted inside the correct rollout scope.

Event handlers must be editable without losing code during visual designer changes.

# 10. INTELLISENSE AND CODE COMPLETION

Develop a MAXScript-aware editing experience.

Implement:

- Syntax highlighting
- Symbol completion
- Function completion
- Property completion
- Event completion
- Parameter hints
- Signature assistance
- Symbol descriptions
- Contextual documentation
- Error highlighting
- Bracket matching
- Scope-aware variable completion
- Navigation to declarations
- Search across project scripts

Completion must combine:

1. Built-in MAXScript language symbols.
2. Version-aware API registry entries.
3. Runtime-discovered API entries.
4. User-defined project symbols.
5. Plugin-provided API entries.

Completion results must distinguish verified symbols from incomplete or unverified entries.

Do not suggest nonexistent APIs as if they were valid.

# 11. PROFESSIONAL MAXSCRIPT GENERATION

Replace the limited control-only generation logic with an extensible compiler pipeline.

Recommended architecture:

`Project Model → Semantic Validation → MAXScript Intermediate Representation → Code Generation → Syntax Validation → Output`

The generated script must support:

- Global declarations
- Local declarations
- Functions
- Structs
- Rollouts
- Rollout controls
- Event handlers
- MacroScripts
- Scripted utilities
- Scripted plugins where supported
- Custom attributes
- User-authored code blocks
- Multiple rollouts
- Supporting helper functions
- Plugin dependencies
- Appropriate startup and cleanup code

Preserve correct scope and declaration order.

Escape strings correctly.

Preserve user-authored MAXScript.

Prevent duplicate declarations where possible.

Do not silently discard unknown properties or custom code.

Do not emit unsupported control attributes.

# 12. MULTIPLE UTILITY TYPES

MAXForge must support distinct output targets.

### Standard MAXScript

Generate `.ms` files for ordinary MAXScript execution.

### MacroScript

Generate `.mcr` files with valid MacroScript declarations, categories and tooltips.

### Rollout utilities

Generate rollout definitions with appropriate dialog creation or hosting behaviour.

### Scripted utility plugins

Support the applicable scripted utility plugin structure.

### Scripted plugins

Support appropriate scripted plugin definitions, including plugin-specific declarations and handlers.

### Multi-file projects

Support projects containing multiple source files and dependencies.

Each output target must have its own validated generation strategy.

Do not assume that a standalone rollout, a MacroScript and a scripted plugin are interchangeable.

# 13. PROPERTY GRID INTELLIGENCE

Extend the existing `MAXForgePropertyGrid` integration.

When selecting a rollout or control, the Properties panel should expose relevant editable properties.

Properties must be grouped into meaningful categories such as:

- General
- Layout
- Appearance
- Behaviour
- Events
- MAXScript
- Compatibility

Only display properties appropriate to the selected item.

Where a property is constrained, provide appropriate editors or validation.

Changes must synchronize with the visual designer.

Maintain the existing `SelectedObject` workflow and canvas selection events.

Avoid introducing a parallel selection system.

# 14. VERSION COMPATIBILITY

Implement an explicit target-version system.

A MAXForge project must identify its intended 3ds Max version or version range.

MAXForge must use that target to determine:

- Available API functions
- Supported object classes
- Supported properties
- Valid UI controls
- Supported script features
- Plugin requirements
- Deprecated functionality
- Compatibility warnings

Allow developers to select the intended target version independently of the installed runtime, but do not claim runtime validation for a version that has not actually been tested.

Provide a compatibility report before export.

# 15. 3DS MAX RUNTIME INTEGRATION

Design a runtime execution service that communicates with 3ds Max using a documented, version-appropriate mechanism.

Investigate supported options for:

- MAXScript execution
- Script-file loading
- Structured command and response exchange
- Runtime error reporting
- Version identification
- Scene-safe testing
- Execution cancellation where feasible

Do not assume that all 3ds Max releases expose the same automation interface.

Prefer documented integration mechanisms.

Any runtime bridge must have:

- Explicit connection state
- Version negotiation
- Error reporting
- Execution timeouts where enforceable
- Structured results
- Logging
- User-controlled execution
- Clear security boundaries

Do not automatically execute arbitrary generated scripts in an open production scene.

Provide an explicit test execution mode.

Where feasible, support testing in an isolated or disposable 3ds Max session.

# 16. VALIDATION AND DIAGNOSTICS

Implement multiple validation stages.

### Static validation

Check:

- Invalid identifiers
- Duplicate declarations
- Missing required attributes
- Incorrect control event signatures
- Invalid property usage
- Unsupported target-version features
- Missing dependencies
- Unresolved project symbols
- Malformed expressions
- Invalid rollout structures

### Runtime validation

Where a compatible 3ds Max installation is available, report:

- Runtime errors
- Failed function calls
- Missing plugins
- Unsupported classes
- Invalid property assignments
- Script execution failures

Classify diagnostics by severity.

Each diagnostic should include:

- Error code
- Message
- Severity
- Source file
- Line and column where available
- Related symbol
- Suggested correction where reliable

Do not describe static validation as proof that a script will execute successfully.

# 17. PROJECT FILE FORMAT

Extend the existing `.maxforge` project format.

Preserve the ability to read existing version 1 project files.

Introduce explicit format versioning for new features.

The extended project format must support:

- Target 3ds Max version
- Project output type
- Source files
- Custom MAXScript
- Function definitions
- Event handler bodies
- API dependencies
- Plugin dependencies
- Rollout definitions
- Control metadata
- Build settings
- Export settings

Implement migration from the existing project format.

Ensure that loading and saving a project does not discard unsupported or future-version metadata unnecessarily.

Provide regression tests for project round-trip serialization.

# 18. SECURITY AND RELIABILITY

MAXForge will generate executable scripts that can manipulate scenes, files and application state.

Therefore:

- Never execute code merely because a project was opened.
- Never execute code during documentation indexing.
- Never execute arbitrary code during passive API discovery.
- Require explicit user action for script execution.
- Distinguish static analysis from execution.
- Warn before potentially destructive runtime operations.
- Preserve user source files.
- Avoid modifying production scenes during automated tests.
- Validate external input.
- Handle malformed project files gracefully.
- Use structured error handling.
- Avoid unnecessary elevated privileges.

# 19. PERFORMANCE REQUIREMENTS

The application must remain responsive while handling substantial API catalogues and larger MAXScript projects.

Implement:

- Background indexing
- Cached API metadata
- Incremental source analysis where practical
- Debounced editor analysis
- Efficient symbol lookup
- Lazy loading of documentation
- Cancellation for long-running discovery operations
- Appropriate UI-thread marshaling

All background operations must use mechanisms compatible with .NET Framework 4.0.

Do not block the WinForms UI thread during indexing or runtime communication.

# 20. DEVELOPMENT PHASES

Implement the system incrementally.

**Phase 1 — Architecture audit**

Inspect the existing solution and produce an inventory of current capabilities, dependencies, limitations and integration points.

**Phase 2 — API registry**

Implement the API metadata models, storage, indexing and search interfaces.

**Phase 3 — Language analysis**

Implement the lexer, parser, syntax diagnostics and symbol model.

**Phase 4 — Runtime discovery**

Implement safe, version-aware discovery from an installed 3ds Max runtime.

**Phase 5 — Visual designer integration**

Introduce control schemas, event metadata, property validation and synchronization.

**Phase 6 — Code generation**

Implement the expanded script generation pipeline, preserving custom source and correct MAXScript syntax.

**Phase 7 — Code editor intelligence**

Implement syntax highlighting, completion, parameter assistance and diagnostics.

**Phase 8 — Runtime testing**

Implement controlled script execution and structured error reporting.

**Phase 9 — Compatibility system**

Implement target-version checking and plugin dependency validation.

**Phase 10 — Regression testing and release**

Test existing projects, generated scripts, supported controls, events and export targets.

# 21. REQUIRED TEST CASES

The completed system must demonstrate the following workflows.

### Test A — Geometry utility

Create a rollout containing a button that generates a box with user-configurable dimensions.

### Test B — Scene selection utility

Create a utility that inspects the current scene selection and displays useful object information.

### Test C — Modifier utility

Create a utility that applies a supported modifier to selected geometry.

### Test D — Material utility

Create a utility that creates or assigns a material using APIs supported by the selected target version.

### Test E — Animation utility

Create a utility that manipulates animation keys or controller values.

### Test F — Multi-rollout utility

Generate a tool containing multiple rollouts and shared helper functions.

### Test G — MacroScript

Generate a valid MacroScript that can be installed and invoked through the appropriate 3ds Max interface.

### Test H — API completion

Verify that completion resolves built-in functions, documented classes, discovered symbols and user-defined functions.

### Test I — Version compatibility

Verify that an unavailable API is reported when targeting a 3ds Max version that does not support it.

### Test J — Project round trip

Save a project containing custom functions, controls and event handlers; reopen it and verify that no source code or metadata has been lost.

# 22. CODING STANDARDS

All C# code must:

- Compile under C# 4.0.
- Target .NET Framework 4.0.
- Remain compatible with Visual Studio 2010.
- Use explicit, maintainable class and method structures.
- Use correct namespace separation.
- Preserve existing public interfaces unless migration is necessary.
- Avoid unsupported language syntax.
- Avoid unnecessary external dependencies.
- Include appropriate XML documentation for public APIs.
- Use meaningful exception handling.
- Dispose managed and unmanaged resources correctly.
- Avoid UI-thread blocking.
- Avoid duplicate event subscriptions.
- Preserve existing MAXForge control names.
- Preserve existing theme integration.

Do not introduce nullable reference type syntax, records, modern switch expressions, interpolated strings, async/await or other unsupported language features.

Do not modify `.Designer.cs` files unnecessarily.

Where Designer changes are required, preserve the existing WinForms control hierarchy and field names.

# 23. EXPECTED CODEX OUTPUT

For every development phase:

1. Identify the existing files inspected.
2. Explain the implementation scope.
3. List files to be created or modified.
4. Implement complete source code.
5. Preserve existing working behaviour.
6. Report compilation results.
7. Report tests executed.
8. Identify unsupported or incomplete features.
9. Explain how the implementation integrates with existing MAXForge components.
10. Provide the next development milestone.

Do not report compilation or testing as successful unless actually performed.

Do not replace functional code with placeholders.

Do not silently remove existing features.

Do not fabricate API coverage.

# 24. FINAL DEVELOPMENT OBJECTIVE

MAXForge must become a dependable visual and code-based MAXScript development environment.

A developer should be able to:

- Create a project.
- Design a rollout.
- Add controls.
- Configure properties.
- Attach functional MAXScript event handlers.
- Call supported 3ds Max APIs.
- Create custom functions.
- Use code completion and documentation.
- Validate the generated source.
- Test the utility in a compatible 3ds Max runtime.
- Export a functional `.ms` or `.mcr` utility.
- Reopen the project and continue development without losing work.

The architecture must accommodate the full discoverable and documented MAXScript API surface, including future Autodesk releases and third-party extensions.

**The central requirement is extensibility, accuracy and runtime compatibility—not a claim that every 3ds Max API can be known statically or supported identically across releases.**

Begin with **Phase 1: Architecture Audit**, followed by a concrete implementation plan. Do not proceed to invasive architectural changes until the existing solution has been inspected and its compatibility requirements established.