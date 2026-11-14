# NWMax-driven MAXForge implementation

Date: 2026-11-14. This extends the existing application; it does not replace its designer, editor, theme or project system.

## Implemented in this pass

| Requested area | Delivered behavior |
|---|---|
| Parser corrections | Keyword-shaped named arguments such as `to:` and member names such as `.max` parse in their proper context. Regression checks retain `for ... to ...`, real MAX commands and commented declarations. |
| Multi-file projects | Version 3 `.maxforge` projects retain a relative source tree, entry file, active file and exact Unicode text/newlines. Each editor document retains its own undo/redo buffer, selection and scroll position. Existing version 1/2 projects remain readable. |
| Dreamweaver-style linked navigation | A top row selects project source files. A second row shows `fileIn`/`include` references from the active script. Literal concatenation, authored string alternatives and the package scripts root can resolve to unique project targets; missing, ambiguous and unknown runtime targets remain unresolved. This is navigation, not a claim about 3ds Max's runtime search order. |
| Nested interfaces | Static plugin, custom-attribute, macro and utility owners qualify rollout identities. Identically named rollouts in different owners remain separate. Layout/caption/property changes patch the original nested declaration without moving it or rebuilding plugin parameters and handlers. |
| Floaters | Project Explorer exposes authored `newRolloutFloater` and `addRollout` calls, including conditional call sites. The Properties panel edits title/width/height expressions and panel `rolledUp`/`border` expressions. Edits are undoable, reject stale snapshots and preserve surrounding docking/startup code. Panel entries retain source order, which is not necessarily runtime display order. |
| Controls | Toolbox exposure for CheckButton, Hyperlink, Bitmap, MultiListBox, ProgressBar and Timer. CheckButton reflects its literal checked state; links have a non-launching preview; progress reflects literal values. Caption generation covers checkbuttons/hyperlinks/bitmaps. Timer generation omits layout and visual timer moves are rejected. |
| API intelligence | Bundled signatures increase from 7 to 17, adding stream formatting, file execution, floater hosting and INI operations. Entries retain Autodesk URLs, 2026-only availability evidence, named-argument metadata and documented origin/confidence. Existing completion/signature services consume this catalogue. Repeated catalogue explanatory text has been shortened. |
| Export | Export the active document as `.ms` or `.mcr`, or export the complete source tree to an empty folder with no-overwrite writes. |

## Using it

Open [LinkedFilesDemo.maxforge](../samples/LinkedFilesDemo.maxforge) for a two-file example. [UI preview](multi-file-project.png) and [catalogue preview](api-browser.png) show the implemented graphite layout.

1. Create/open a project and save it.
2. Use **Project → New Source File** to add a relative `.ms` or `.mcr` path beneath the project directory. Source contents are stored inside the `.maxforge` project; the file chooser names the project item rather than writing a loose file immediately.
3. Add a reference such as `fileIn "helper.ms"` in the main source. Select the helper from either the file row, linked-file row or Project Explorer.
4. Save Project to retain all source buffers. Use **Build → Export Project Sources** to write the source tree into an empty destination folder.
5. Select nested rollout nodes to edit their controls. Select **Floater:** or **Panel:** entries to inspect/change source-backed hosting properties.

The first source is the recorded entry point. Build/Copy/Export Script operate on the active document. No source is automatically executed or combined into one script. Opening a loose script imports static linked sources; a detected scripts/UI distribution imports its package trees. See [package paths](PACKAGE-PATHS.md).

## Validation

The fresh corpus analysis completed all 51 NWMax `.ms`/`.mcr` files without analyzer exceptions, errors or warnings. All 56 parsed rollout nodes now project into designer models, compared with 27 in the original baseline. There are 15 active plugin nodes; the earlier regex count of 16 included a commented declaration. See [corpus results](nwmax-implemented-2026-11-14/analysis.tsv) and [original audit with correction](NWMAX-CAPABILITY-AUDIT.md).

Automated checks cover project persistence, Unicode/newline preservation, unsafe paths, duplicate filenames, unknown source metadata, independent native document undo, linked-file navigation, active designer switching, scoped nested rollout edits, floater and panel edits, stale-edit rejection, property-grid integration, control previews and generated control syntax. Existing startup/API and editor regression suites are also run. Build logs and final configuration results are recorded below after validation completes.

Final validation: Debug/x64 and Release/x86 both built all three projects with no reported compiler warnings/errors. Each passed 14 smoke groups, 191 editor assertions and 41 NWMax feature assertions. MSBuild/csc are serviced version 4.8.9037.0 against installed .NET Framework 4 reference assemblies, not the original VS 2010 toolchain.

- Debug/x64 logs: `G:\AppData\Temp\MAXForge-build-db2a8a50778d40529ad4543975cd4307`
- Release/x86 logs: `G:\AppData\Temp\MAXForge-build-a2f6c3f2796a4a7aa424274ff9cb90a2`
- The workspace Debug/x64 build was also updated at `H:\MAXForge\MAXForge\bin\x64\Debug\MAXForge.exe`.
- The example project loads through the real project reader; both source files pass parser checks.

No NWMax scripts or bundled executables were run. Static zero-error parsing does not establish semantic completeness, correct game data or working 3ds Max runtime behavior. Original VS 2010 compiler/IDE and actual VS 2010 Designer opening/editing/saving have not been validated. Runtime screenshots inspect graphite layout only.

## Remaining work and deliberate limits

- **Script opening now implemented:** File → Open / Ctrl+O accepts `.ms` and `.mcr`, loads their exact decoded text into the editor and projects their own rollouts. UTF-8, BOM-marked Unicode and a reported Windows-1252 fallback are supported. Save creates a `.maxforge` project; Export Script writes edited script text as UTF-8. Package source/resource intake is now supported; original-encoding export and external conflict handling remain later work.
- Project-wide symbol resolution, cross-file rename/reference search, configurable load paths and conditional/dynamic dependency evaluation are not implemented. `include` currently remains a source-level call in the parser; compile-time textual splicing, including fragments, needs dedicated analysis support.
- Nested plugin parameter/control binding refactoring is not implemented. Visual rename/removal of nested rollouts/controls is restricted; edit their source and associated bindings together. This preserves parameters and handlers rather than guessing references.
- Floater support now includes an assembled linked-panel preview with collapse/expand, packaged bitmap display and navigation to the owning editable rollout; see [floater preview](FLOATER-PREVIEW.md). Direct multi-panel dragging/reordering, runtime layout/category simulation and CUI docking configuration UI remain outstanding. Runtime-created rollouts inside functions/conditions are preserved but do not become static designer models.
- Bitmap controls currently show their source image reference as a placeholder; image asset loading/rendering and image-button atlases remain outstanding. Computed values and automatic/group layout remain approximations. Full native events/properties for every control are not claimed.
- Seventeen API records are a targeted expansion, not full 3ds Max API coverage. Mesh, skin, animation, material, viewport and CUI catalogue packs, richer receiver inference and target-version compatibility checks remain needed.
- No per-file close/remove/rename UI, external-file watching, automatic installation, encoding-selection UI or project-wide diagnostic aggregation yet. Export uses UTF-8 without BOM and preserves text/newline characters; it does not claim original imported byte identity.

## Files

Created application files:

- `MAXForge.Core/ProjectSources.cs`
- `MAXForge.Core/Language/FloaterSourceProjection.cs`
- `MAXForge/Designer/MAXForgeCodeEditor.Documents.cs`
- `MAXForge/Forms/MAXForgeMainForm.Documents.cs`
- `tests/NWMaxFeatureTests.cs`

Modified integration files:

- Core parser, rollout projection, project/rollout models, bundled API catalogue and Core project file.
- Compiler rollout generator and source synchronizer.
- MainForm backend, Source partial and Designer partial; code editor backend/Designer; control preview factory; API browser backend/Designer; application project file.
- API browser tests and `build/Verify-Build.ps1`.
- Original audit correction; new parser/final-corpus TSV evidence and this status report.

Existing designer selection, movement, resizing, source synchronization, project loading, UI docking and editor behavior remain covered by the existing regression suite. Project persistence, source navigation, generation and catalogue display are intentionally extended.

## Documentation used

- [Autodesk: rollout floaters](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/GUID-A72112A6-BDFB-47A6-88FB-8D49C4CBD049.html)
- [Autodesk: file execution](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Introduction/Accessing-MAXScript/GUID-86D82FCE-B88F-4487-9B34-B6222EDA1C71.html)
- [Autodesk: include](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Introduction/General-MAXScript-Topics/GUID-1CF90959-B604-45F9-8552-7680F535BF50.html)
- [Autodesk: value/common methods](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Language-Reference/Values/GUID-560852AE-1A09-4464-9E96-14C643EA5C6C.html)
- [Autodesk: INI access](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/File-Access/External-Files-Access/GUID-CF408D64-D4E2-4C39-90DB-62E525D7B45A.html)
- [Autodesk: checkbuttons](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/Rollout-User-Interface-Controls/Rollout-User-Interface-Controls-3/GUID-084BC777-9353-455E-A869-9F5C514E0CE6.html)
- [Autodesk: bitmap controls](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/Rollout-User-Interface-Controls/Rollout-User-Interface-Controls-3/GUID-F9F2AE47-958E-4B5E-86F3-17C92A69C66C.html)
