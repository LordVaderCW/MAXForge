# Shared MAXScript source and visual designer

The MAXScript tab is editable as soon as a project opens. There is no separate
Edit Project MAXScript option. Syntax colors, completion and editor commands remain
available, and the Design tab, toolbox and Properties panel stay enabled.

Supported top-level rollout/control declarations update the canvas after background
analysis. Toolbox insertion, rollout creation, layout changes and supported property
changes patch the corresponding source spans. Custom functions, comments, event
bodies and unrelated expressions are retained. Designer changes participate in the
source editor's Undo/Redo history; undoing them updates the canvas after analysis.
Dragging is committed on interaction completion (or after an idle interval).

```maxscript
rollout example "Example" width:300 height:180
(
    button createButton "Create" pos:[20,20] width:120 height:28
    spinner amount "Amount:" pos:[20,60] width:120 height:24 range:[0,100,10]
    on createButton pressed do print amount.value
)
createDialog example 300 180
```

## Source preservation

The project document is authoritative. Build, Copy, Export, settings refresh and tab
switching use that document instead of regenerating it. Initial version 1 projects
are seeded through the existing compiler, including their declarations and handlers.
Saving from the application writes version 2 with `SourceDocument encoding="base64-utf8"`,
which preserves Unicode, line endings and incomplete edits. Version 1 projects remain
readable. Earlier builds that only understand version 1 cannot open these new saves.

Deleting a control comments out its direct event handlers rather than discarding their
bodies. Other references may need manual correction. Renaming updates statically bound
references and direct event targets; dynamic references cannot be inferred safely.

If source has syntax errors or has changed since the current designer snapshot, an
unsafe visual transaction is rolled back and reported in Output. The source is never
rolled back. Finish the source and allow analysis to complete before retrying. The
last valid design remains visible while code is incomplete.

## Supported scope and limitations

This is static visualization, not MAXScript execution. Direct top-level rollouts and
controls/groups are projected. Literal captions, positions, dimensions and enabled/
visible control flags are supported. Existing canvas control representations remain;
other recognized controls use its placeholder. Computed or automatic layout is
approximate and reported. Editing a layout field replaces that field with a literal.
There is a preview limit of 100 rollouts and 1,000 controls per rollout; layout values
above 10,000 use preview defaults and cannot be written by layout edits.

Rollout enabled/visible behavior and declaration reordering must be edited in source.
Whole-rollout removal is also a source operation. Nested rollouts, runtime assignments,
dynamic creation and arbitrary expressions are preserved but not executed or fully
represented. This does not claim complete grammar coverage or 3ds Max runtime validation.
The RichTextBox Output console, palette and designer renderer remain unchanged.

## Implementation and validation

Added `MAXForge.Compiler/MAXForgeSourceSynchronizer.cs` and its project entry.
Updated `MAXForge/Forms/MAXForgeMainForm.Source.cs`, MainForm backend/Designer,
`MAXForge/Controls/MAXForgeCodeEditor.cs` and `tests/CodeEditorTests.cs`.
Documentation changes are in README, CHANGELOG and EDITOR_INTEGRATION.

The regression harness exercises actual hidden WinForms and native Scintilla instances:
default editing, enabled designer, source projection, layout patches, rename, toolbox
insertion, new rollout creation, deletion with handler preservation, Undo/Redo,
incomplete-source protection, exact save/reopen, styling and editor commands.
Run `build/Verify-Build.ps1 -Configuration Debug,Release -Platform x86,x64 -Startup`.
Builds use the installed serviced compiler and .NET Framework 4 Client reference
assemblies. Fresh manual Visual Studio 2010 Designer and 3ds Max checks remain required.

Validation on 2026-11-04: Debug/Release x86/x64 builds all passed, each with
83 editor assertions and 12 smoke groups. No compiler warnings/errors were reported.
Logs: `G:/AppData/Temp/MAXForge-build-4833f4407c4c4c0c85927f36ee26412d`.
This used serviced MSBuild/C# compiler 4.8.9037.0 with .NET Framework 4 Client
reference assemblies, not a fresh build in the Visual Studio 2010 IDE.
