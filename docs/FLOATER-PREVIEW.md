# Linked script UI preview

Opening NWMax's `scripts/NWmax/nwmax.ms` now assembles its floater in the existing visual designer. The projector follows resolvable project links, matches global rollout declarations to `addRollout` calls, and preserves their authored order and literal collapsed state. It excludes unrelated files and plugin-owned rollouts from global name matching. Missing or ambiguous definitions remain named placeholders.

NWMax displays eight panels: General Utils, Robes/Armour/Skin, Mesh Tools, Anim Tools, Texture Tools, MDL Loading, Preferences, and NWmax. The first seven start collapsed. The last panel includes the packaged bitmap, version text and hyperlinks.

Click a header to expand or collapse it. Right-click its header and select **Edit rollout source** to open the owning file and its editable rollout in the existing canvas. Returning to the loader reassembles the preview from the current project buffers. This routes visual editing through the existing source-preserving synchronizer and per-document undo history. Preview expansion does not change source or saved `rolledUp:` expressions.

Linked-file parsing runs on a worker using a source snapshot. A revision check rejects results after subsequent edits, navigation or project replacement. UI installation is marshalled to the form thread. The original single-rollout canvas, selection model, zoom and editing tools remain in place; the assembled preview uses its existing control factory and graphite palette. Dynamic panel content belongs to the loaded script, not to a replacement form layout.

## Scope and limitations

This is a static preview, not an embedded 3ds Max session. It never executes scripts, image-button handlers, hyperlinks, import/export operations or bundled executables. Native 3ds Max runtime parity is not claimed.

- Literal floater sizes and `rolledUp:` states are supported, including parenthesized literals. Computed dimensions use bounded defaults. All matching authored calls are considered; conditional execution, loops, removeRollout calls, runtime aliases and saved INI state are not simulated.
- Global rollouts in the reachable linked source set can be assembled. Runtime-created declarations, nested owner bindings and floaters created solely inside another linked file require further projection support.
- Explicit positions use the existing designer projection. The assembled preview lays out literal `across:` columns, `align:`, signed `offset:` points and lexical `group` frames. Literal pixel dimensions are unscaled at 100% zoom. Defaults use compact preview metrics; runtime resize handlers, computed layout expressions, DPI/version-specific native metrics and exact 3ds Max automatic layout still require runtime comparison. The owning rollout editing canvas retains its existing projection.
- Referenced packaged images can be shown when their string expression resolves uniquely. Only the first image reference is previewed; masks, atlases, state frames, file-system images outside the project and procedural bitmaps are not simulated. Images are disposed when the preview is rebuilt/closed.
- Direct text assignments in the rollout's open handler can display a uniquely resolved literal string (NWMax's version label). This does not execute the handler or provide general scope/control-flow evaluation.
- The assembled view supports inspection and source navigation. Direct dragging/resizing of controls remains in the owning rollout's existing editable canvas. It does not silently save approximate preview positions.

## Files

Created: `MAXForge.Core/Language/ProjectFloaterProjection.cs`, `MAXForge/Designer/MAXForgeRolloutCanvas.Floaters.cs`, `MAXForge/Forms/MAXForgeMainForm.Floaters.cs`, `tests/FloaterPreviewTests.cs`, and this document.

Modified: Core/application project registration; canvas preview lifecycle and zoom dispatch; control factory visibility for reuse; MainForm source-analysis integration. No form Designer layout, project serialization format or generated MAXScript syntax changed.

## Validation

The opt-in `FloaterPreviewTests` runner accepts the NWMax distribution root. It covers dependency reachability, ambiguous/missing definitions, invalid input, floater dimensions, eight-panel ordering/collapse states, bitmap display, version text, expansion without source changes, navigation to the owning rollout, returning to the assembled view and zoom. Screenshots are produced beside the test executable.

Builds use the serviced framework compiler against .NET Framework 4 references. Actual VS2010 Designer loading/editing/saving and execution inside 3ds Max remain untested. Target-version runtime validation is still required for native layout and plugin behavior.

Autodesk's [Rollout Floater Windows reference](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/GUID-A72112A6-BDFB-47A6-88FB-8D49C4CBD049.html) documents floater creation, appending panels through `addRollout`, and initial `rolledUp:` state. These are the source constructs used by this projection.

Final validation: Debug/x64 complete solution build passed with 14 smoke groups, 191 editor assertions and 63 existing feature checks. The real NWMax/inline-floater runner passed 25 checks. Workspace Debug/x64 and Debug/x86 builds succeeded without reported compiler warnings/errors. Full-suite logs: `G:\AppData\Temp\MAXForge-build-1f4c9c34dc564adb9c2e41475c858dea`; preview test logs: `MAXForge/bin/x64/Debug/floater-tests.log`.

The broad editor test's intermittent timeout was traced to the workspace-preset fixture closing an unsaved project and entering a Save prompt after its assertions. `tests/CodeEditorTests.cs` now clears the fixture's dirty flag during cleanup, matching other fixtures; source-preservation assertions remain intact. The complete suite then passed.

[Verified assembled NWMax preview](nwmax-assembled-ui.png).

## Compact layout and control navigation update

The assembled floater is centered horizontally and vertically when space permits, with scrolling for smaller workspaces. The existing grid toggle and zoom apply to its workspace. The floater reserves room for the Windows scrollbar; its appearance is still MAXForge's graphite preview, not a native 3ds Max window.

Single-click or right-click a preview control to select it (accent outline). The canvas exposes `SelectedFloaterControl`; this inspection selection does not modify the project or expose an editable clone in Properties. Choose **Edit Control** to open the owning rollout and select the actual editable model in Properties. **Edit Handler** lists existing handlers by event name and navigates to the selected source span; it is disabled when no handler exists. **Edit Code** navigates to the declaration. Double-click continues to open the editable control. Dragging/resizing remains in the owning rollout canvas.

Created: `MAXForge/Designer/MAXForgeRolloutCanvas.FloaterLayout.cs`.
Modified: `MAXForge.Core/Language/ProjectFloaterProjection.cs` (read-only declaration access), `MAXForge/Designer/MAXForgeRolloutCanvas.Floaters.cs`, `MAXForge/Designer/MAXForgeRolloutCanvas.cs`, `MAXForge/Forms/MAXForgeMainForm.Floaters.cs`, `MAXForge/MAXForge.csproj`, `tests/FloaterPreviewTests.cs`, and this document. No serialization or authored source changes are introduced by preview layout or selection. No form Designer layout was changed.

The compact button preview extends MAXForgeButton and uses the existing palette. Group frames are painted behind controls rather than inserted as opaque siblings; this also fixes DrawToBitmap captures hiding grouped controls. Preview fonts and image resources are disposed with their controls.

Autodesk's [common layout parameter reference](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/Rollout-User-Interface-Controls/GUID-EA37E7DB-1E74-4377-B3D8-EDAE19CE27E7.html) specifies equal-width columns for `across:`, alignment within columns, offsets after automatic placement, and fixed coordinates for `pos:`. These semantics guide the static layout; undocumented native pixel defaults are not claimed as verified.

The expanded real-NWMax runner passed 33 checks, including paired row geometry, literal 68x18 button dimensions, 22-pixel row pitch, grouped control presence, selection, handler menus and navigation to the correct handler span. `nwmax-layout-ui.png` and `nwmax-assembled-ui.png` were captured from the application; the expanded screenshot was inspected after correcting group-frame occlusion. 3ds Max runtime and actual VS2010 Designer opening/editing/saving remain untested.

Current update validation: full Debug/x64 suite passed (14 smoke groups, 191 editor assertions, 63 feature checks). Logs: G:\AppData\Temp\MAXForge-build-4d5c59a477f84945af4e5acc7d9b88b6. Targeted NWMax preview runner: 33 checks passed.
