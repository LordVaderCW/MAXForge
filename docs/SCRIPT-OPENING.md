# Opening MAXScript source

Use **File → Open**, **Ctrl+O**, or the toolbar **Open** button. The chooser accepts `.maxforge`, `.ms`, and `.mcr` files. A script opens as an editable, unsaved project with its original filename. Syntax highlighting, completion, diagnostics, nested-rollout projection and floater navigation use the same source buffer. Opening never evaluates MAXScript. Static linked-file intake and package folder detection are described in [Package paths and export](PACKAGE-PATHS.md).

Use this primary acceptance file:

`I:\Knights III\3d Tools\NWMax\scripts\NWmax\nwmax.ms`

This is NWMax's loader: 591 lines, one floater creation, eight `addRollout` calls and no inline rollout declarations. Its 25 file references use computed paths; the package-aware navigator now resolves all of them to existing project sources. The designer now assembles its eight linked panels as a [floater preview](FLOATER-PREVIEW.md). Open `nw_ie_inc\aurora_helper_reference.ms` to inspect a nested plugin rollout, or `I:\Knights III\3d Tools\NWMax\UI\MacroScripts\nwmax.mcr` for the macro entry point.

The reader preserves decoded text, comments and newline characters. It recognizes UTF-8 and UTF-16/32 byte-order marks; unmarked invalid UTF-8 falls back to Windows-1252, reported in Output. Verify non-ASCII text when fallback is used. Invalid BOM-marked Unicode, binary/NUL-containing input and files exceeding 16 MB are rejected. Syntax errors do not prevent opening/editing. Original files are not overwritten: **Save** stores a `.maxforge` project; **Export Script** writes a chosen `.ms`/`.mcr` destination using UTF-8.

Source reads run in a BackgroundWorker. Completion explicitly posts to the MainForm handle using BeginInvoke rather than assuming a Windows Forms SynchronizationContext is present. This fixes the cross-thread control-access error seen while opening NWMax. Regression tests enable illegal-thread checks and deliberately remove the caller's synchronization context.

New files: `MAXForge.Core/ScriptSourceReader.cs`, `tests/NWMaxOpenTests.cs`, this document. Modified: Core project registration, MainForm/Documents/Designer integration, `tests/NWMaxFeatureTests.cs`, and implementation status. Existing Open Project and Save Project behavior is retained; the Open chooser now also accepts script files.

`tests/NWMaxOpenTests.cs` is an opt-in real-file integration runner. Compile it against the built MAXForge executable and Core assembly, place it beside those assemblies, and pass the NWMax installation root as its argument. It opens the loader, reference helper and macro through the asynchronous editor path, verifies source preservation, parser results, source/API completion and nested UI projection, and checks that input bytes remain unchanged. It does not run MAXScript.

3ds Max runtime behavior and actual Visual Studio 2010 Designer opening/saving remain untested. Builds use the installed serviced framework compiler with .NET Framework 4 references.

Validated 2026-11-14: fresh Debug/x64 build passed 14 smoke groups, 191 editor assertions and 53 feature checks. The real-file runner then passed all three NWMax inputs: loader (591 lines, zero inline rollouts), reference helper (76 lines, one nested rollout), macro (44 lines). All had zero parser errors and unchanged original bytes. That earlier run verified source/API completion, one floater and eight panel calls; the previously unresolved 25 references are now covered by the package-path tests. [Editor screenshot](nwmax-editor-open.png).

Logs: `G:\AppData\Temp\MAXForge-build-931cae27e77b438d99785696ef59f8fd`. The workspace Debug/x64 and Debug/x86 executables were rebuilt; no compiler warnings/errors were reported. The initial reader completion failed the real-file test with a thread-context problem; the explicit BeginInvoke fix passed the repeated test with cross-thread checking enabled.
