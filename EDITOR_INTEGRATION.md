Current workflow: project source is editable by default and supported designer edits patch that source. See [SOURCE_DESIGNER.md](SOURCE_DESIGNER.md). The initial audit below records the original integration.

# Scintilla editor integration

The initial integration below has since gained persisted project-source editing and
code-to-designer preview. See [SOURCE_DESIGNER.md](SOURCE_DESIGNER.md) for the current
workflow and version 2 project format; initial read-only-only limitations below are historical.

## Verified dependency

Pinned package: `jacobslusser.ScintillaNET` **3.6.3**, unsigned assembly
`ScintillaNET, Version=3.6.3.0`. NuGet package downloaded from
https://api.nuget.org/v3-flatcontainer/jacobslusser.scintillanet/3.6.3/jacobslusser.scintillanet.3.6.3.nupkg.
Source/API audit: https://github.com/jacobslusser/ScintillaNET/tree/v3.6.3.

The actual assembly's TargetFrameworkAttribute is
`.NETFramework,Version=v4.0,Profile=Client`; all referenced framework assemblies
are version 4.0.0.0. The tagged upstream project uses ToolsVersion 12, so it is
**not** imported into this VS 2010 solution. MAXForge references the precompiled
net40 binary using a traditional HintPath/Copy Local reference. Consumer probes
compiled with C# 4 syntax successfully loaded and styled native controls in both
x86 and x64 processes, including Greek and supplementary Unicode text. Managed
positions use UTF-16, matching MAXForge's SourceSpan positions.

ScintillaNET.dll SHA-256:
`AD0CC5A4D4A6AAE06EE360339C851892B74B8A275CE89C1B48185672179F3163`.

Scintilla 3.7.2 x86/x64 SciLexer binaries are compressed embedded resources.
The audited loader selects by IntPtr.Size and extracts to
`%TEMP%/ScintillaNET/3.6.3/x86|x64/SciLexer.dll` before LoadLibrary. Deploy the
managed DLL alongside MAXForge.exe; no NuGet client is required at runtime.
The user must have write/load access to this temporary location. VS 2010's
32-bit runtime host needs the x86 resource; the MAXForge Designer placeholder does
not load the native engine. Native import inspection using VS 2010
dumpbin found only KERNEL32, USER32, GDI32, IMM32, ole32 and OLEAUT32 dependencies,
with no separately deployed VC runtime DLL. MIT ScintillaNET and Scintilla licence
notices are retained alongside the package and must accompany distributions.

This is a legacy, archived dependency, deliberately pinned for compatibility.
Modern ScintillaNET documentation is not its API contract. Native scrollbars use
the operating system theme. Validation results below are separate from dependency probes.

## Existing source flow and migration

`MainForm.ConfigureEditor` makes richTextBoxScript read-only. BuildScript,
ExportScript, ShowScript, TabControlEditor_SelectedIndexChanged and RefreshScript
assign generated text; project load and settings application invoke refresh.
CopyScript_Click copies GenerateScript's result. ScriptAnalysisController consumes
Text/TextChanged. ApplySettings supplies font and wrap preferences.

The current MainForm has a local GenerateScript implementation; the separate
MAXForgeScriptGenerator/RolloutGenerator/MacroScriptGenerator are not replaced or
rewired by this editor migration. MainForm's version-1 project serializer does not
persist arbitrary editor buffers. Consequently generated preview stays read-only.
Standalone editable buffers require explicit load/save through the editor API;
they are not silently substituted for project source. The output RichTextBox stays.

Migration order: verify dependency; implement and exercise the standalone wrapper,
highlighter, completion and diagnostics services; then change the Designer field
type while retaining its identifier, tab, docking and generated-preview workflow.
Reuse MaxForge.Language's lossless lexer/parser instead of adding a competing lexer.
Use debounced cancellable snapshot analysis and native styling, not text-selection
colouring. Keep Scintilla APIs inside the editor subsystem.

## Implemented boundaries and commands

`MAXForgeCodeEditor` owns the private native engine; its presentation and command
partial classes keep the backend manageable. `IMAXForgeSourceEditor` supplies the
analysis controller adapter. `MAXScriptSyntaxHighlighter` classifies the existing
`MaxForge.Language` lexer/parser output; no replacement grammar or API catalogue
was introduced. `IMAXScriptCompletionProvider` separates completion/signature data
from native popup rendering. Diagnostics reuse `LanguageDiagnostic`, including
UTF-16 spans, severity, position, message and code.

The native engine is created at runtime only. Design time uses serialized graphite
defaults and a placeholder; opening the form does not load a native DLL or start
language analysis. The new command form has standard backend/Designer/resx nesting
and registers with `MAXForgeThemeManager` at runtime.

| Operation | Shortcut / API |
|---|---|
| Copy, select all | Ctrl+C, Ctrl+A |
| Find, replace, go to line | Ctrl+F, Ctrl+H, Ctrl+G |
| Next diagnostic / details | F8 / hover indicator |
| Fold or expand | Click folding gutter |
| Completion | Ctrl+Space; automatic after a two-character prefix in editable mode |
| Recorded signature | Ctrl+Shift+Space |
| Undo, redo, cut, paste | Ctrl+Z, Ctrl+Y, Ctrl+X, Ctrl+V; editable mode only |
| Toggle comment | Ctrl+/; editable mode only |
| Indent / unindent selection | Ctrl+] / Ctrl+[; editable mode only |
| Explicit source file I/O | LoadSourceFile / SaveSourceFile |
| Refresh bindings and styles | RefreshSyntaxStyles |

Settings use existing XML persistence and retain defaults when older files omit
new fields. Font, size, wrap, line numbers, current line, folding, completion,
brackets and whitespace are configurable. Tab width and tabs/spaces share the
existing MAXScript Generation options rather than introducing competing settings.

Snapshot analysis runs after a 350 ms debounce on a BackgroundWorker. Cancellation
and revision checks reject stale results; unchanged snapshots are reused for help.
Native styling applies changed runs; matching ignores strings/comments, and folding
uses multiline delimiters/comments. Identical generated refreshes preserve folds,
selection and scroll. Diagnostics are cleared on edits and capped at 1,000.

Completion uses visible source declarations, language constructs and catalogue
symbols with recorded documentation/runtime presence. It suppresses literals and
comments, never executes a candidate and does not guess dynamic receiver types.
Signature text includes only recorded metadata, provenance and compatibility caveats.

## File inventory

Inspected before integration: MainForm backend/Designer, MAXForgePalette,
MAXForgeThemeManager, MAXForgeTabControl, OptionsForm backend/Designer,
MAXForgeSettings, ScriptAnalysisController, the project/rollout/control models,
MAXForgeScriptGenerator, MAXForgeRolloutGenerator, MAXForgeMacroScriptGenerator,
the solution/project references, existing Language/API services, README,
CHANGELOG, AGENTS and MAXForge.md.

Created:

- `MAXForge/Controls/MAXForgeCodeEditor.cs`, `.Designer.cs`, `.Presentation.cs`, `.Commands.cs`.
- `MAXForge/Editor/IMAXForgeSourceEditor.cs`, `MAXScriptSyntaxHighlighter.cs`, `MAXScriptCompletionProvider.cs`.
- `MAXForge/Forms/MAXForgeEditorCommandForm.cs`, `.Designer.cs`, `.resx`.
- `tests/CodeEditorTests.cs`, this document, and the pinned `packages/jacobslusser.ScintillaNET.3.6.3` payload/licences.

Modified:

- `MAXForge/MAXForge.csproj` for the reference, source/resource nesting and licence copying.
- `MAXForge/Forms/MAXForgeMainForm.cs` and `.Designer.cs` for the editor adapter and design-time guard.
- `MAXForge/Editor/ScriptAnalysisController.cs` for the source interface and preview diagnostics.
- `MAXForge/Settings/MAXForgeSettings.cs` and OptionsForm backend/Designer for persisted preferences.
- `tests/ApiRegistryTests.cs`, `tests/ApiBrowserTests.cs` to update stale expectations without changing API application behaviour.
- `build/Verify-Build.ps1`, `README.md`, `CHANGELOG.md`.

Compiler, model, visual canvas, theme palette and output-console implementation
remain unchanged by this integration.

## Validation and limitations

On 2026-11-04, actual VS 2010 Rebuild All (Debug x86) reported three successful
projects, zero failures and zero skips. MainForm and the new command form opened
in the actual VS 2010 Windows Forms Designer; graphite controls rendered without
a Designer error. These are separate observations from the native engine probes.

Repeat the isolated build and native-control regressions from PowerShell:

```powershell
./build/Verify-Build.ps1 -Configuration Debug,Release -Platform x86,x64 -Startup
```

The script compiles against .NET 4.0 Client reference assemblies. The machine's
command-line tools are serviced version 4.8.9037.0; those checks alone must not be
described as original VS 2010 compiler validation. The active-IDE rebuild above
provides the separate VS 2010 evidence.

Final isolated run: Debug/Release x86/x64 all passed with zero compiler warnings
or errors, **58 editor assertions and 12 smoke groups per configuration** (232
editor assertions and 48 smoke-group executions in total). Coverage includes native
Unicode styling, escaped/incomplete strings, brackets, folding visibility, dirty
restyling after comment insertion/deletion, explicit cache invalidation, documented
signature metadata, read-only guards, undo/redo, find/replace, indentation,
diagnostic positions/clearing, file round trips, legacy settings defaults, Options
button bounds, startup, tab switching, generated refresh and model source round trips.
A 3,000-line sample took 465–505 ms for analysis and styling, including debounce,
on this machine; that is a sample measurement, not a general performance guarantee.
Logs: `G:/AppData/Temp/MAXForge-build-408638cc017f48d985c4e20077afc42c`.

The broader smoke run initially exposed stale tests for catalogue version 2,
pre-Designer control names and synchronous search. Those assertions were updated
to the existing supported format, actual control identifiers and bounded async
completion waits. Unknown XML/version rejection checks remain in place.

Remaining limits:

- Visual projects use generated preview; explicit project-source mode now supports
  persistence and code-driven canvas projection. Multi-file editing
  remain future work (see SOURCE_DESIGNER.md).
- The existing MainForm local generator is unchanged; preserving model event/source
  fields during save/reopen does not imply that every field is emitted by that generator.
- Parser coverage is incomplete. Unsupported/incomplete source remains intact and
  diagnostics are static analysis, not successful 3ds Max runtime validation.
- Analysis uses whole snapshots in the background, not an incremental parser. Very
  large/deeply nested files need additional stress testing; no unlimited-file guarantee.
- Full text replacement may reset folds; unchanged refreshes and ordinary native edits
  preserve them where possible. Native scrollbars retain the operating system theme.
- Completion currently analyzes this source plus the shared session catalogue, not
  every project file. Catalogue evidence does not prove availability in a target runtime.
- No 3ds Max scripts were executed by the editor integration tests. High-DPI layouts,
  clipboard contention and extended interactive editing remain manual checks.
