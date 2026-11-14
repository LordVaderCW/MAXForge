# Events panel

The right sidebar now contains Properties and Events, separated by a movable splitter. Select a control in an editable rollout, choose an event, then press **Create Handler** or **Edit Handler**. The MAXScript editor selects the complete handler. Select the rollout background for rollout events. In the assembled project preview, use **Edit Control** first to open the owning rollout design tab.

Events come from the existing bundled API registry, extended to 50 documented event signatures. Supported owners are button, checkbox, checkbutton, edittext, spinner, slider, pickbutton, colorpicker, listbox, multilistbox, dropdownlist, combobox, mapbutton, materialbutton, radiobuttons, progressbar, timer, hyperlink, and rollout. The API Catalogue also exposes these entries. Each record retains Autodesk documentation evidence; a documented release is not extrapolated to other releases.

The grid shows **Defined**, **Not implemented**, or **Duplicate handlers**. Existing source handlers absent from the catalogue remain navigable. The description area shows the signature, documentation reference, and recorded version notes. The grid is a source navigator, not a second editable copy of handler bodies: edit bodies directly in MAXScript.

Creation inserts only the new handler into the owning rollout. Required parameters are included; optional spinner/listbox parameters remain documented and can be added in source. A new `oktoclose` handler evaluates to `true` so its initial implementation allows closing. Other new handlers evaluate to `undefined`. Existing source, comments, newline style, and other files remain intact. Creation is one editor undo transaction and uses the existing project source persistence. No MAXScript is executed.

Malformed source, duplicate rollout declarations, duplicate event declarations, missing targets, and incompatible templates are rejected with an Output diagnostic. Owner paths distinguish rollouts nested in MacroScripts, scripted plugins, and custom attributes. Event discovery traverses rollout blocks and lexical groups without entering functions or nested definitions.

## Files

Created:

- `MAXForge.Compiler/MAXForgeEventEditor.cs`: source handler lookup and insertion.
- `MAXForge/Forms/MAXForgeMainForm.Events.cs`: Events grid coordination and descriptors.
- `tests/EventHandlerTests.cs`: templates, preservation, navigation, undo and project persistence checks.
- This document.

Modified:

- `MAXForge.Core/MaxScriptAPI/BuiltInCatalog.xml`: documented event metadata.
- `MAXForge/Forms/MAXForgeMainForm.Designer.cs`: designer-compatible Events controls and event wiring.
- `MAXForge/Forms/MAXForgeMainForm.Source.cs`: refresh Events after source changes and analysis.
- `MAXForge/MAXForge.csproj`, `MAXForge.Compiler/MAXForge.Compiler.csproj`: compile entries.
- `tests/ApiBrowserTests.cs`: expanded catalogue expectations and evidence checks.
- `tests/FloaterPreviewTests.cs`: NWMax linked-file handler creation and undo checks.
- `build/Verify-Build.ps1`: includes event workflow tests.

Existing Properties editing, canvas selection, source synchronization, API browsing, and project persistence remain the integration points. The project format is unchanged.

## Validation (2026-11-14)

- Complete solution Debug/x64 build: 0 warnings, 0 errors.
- 14 smoke groups, 191 editor assertions, 63 NWMax feature checks passed.
- 121 Events checks passed, including each documented template, scoped lookup, source preservation, status/selection refresh, navigation, undo, and save/reopen.
- 44 actual NWMax floater/designer checks passed, including creating a handler in `aurora_gui_speedbtns.ms`, preserving `nwmax.ms`, and restoring the exact linked source with undo.
- Events screenshot inspected: `docs/events-panel.png`.
- Tested binaries: `MAXForge/bin/EventsPreview/MAXForge.exe`.
- Logs: `G:\AppData\Temp\MAXForge-build-cf66bacc75e7437f8af1d7453abc2c1a\Debug-x64`. The final status-descriptor correction was rebuilt and the 121 Events checks rerun.

## Limits and manual validation

This is a documented native rollout event subset, not the entire 3ds Max or third-party control event API. Custom .NET/ActiveX controls, angle, imgTag and curvecontrol templates require further metadata/parser work; existing parsed source handlers remain visible. Templates do not enforce a project target version. Read the signature/version notes before using an event in an older Max release.

Actual 3ds Max execution and Visual Studio 2010 Designer opening/editing/saving have not been validated. Build and WinForms tests use the installed serviced .NET Framework compiler and .NET 4 reference assemblies. Manual validation should include opening a disposable rollout in the intended Max release and exercising changed, selection and close events with the documented arguments. Passive import never executes scripts.

## Autodesk references

- [Control reference index](https://help.autodesk.com/cloudhelp/2024/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/Rollout-User-Interface-Controls/GUID-E421933F-958E-42FD-80A1-D66F2A2C0A06.html)
- [Rollout events](https://help.autodesk.com/cloudhelp/2020/ENU/3DSMax-MAXScript/files/GUID-DC435555-362D-4A03-BCF2-21179C5442F2.htm)
- [Spinner signatures](https://help.autodesk.com/cloudhelp/2021/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/Rollout-User-Interface-Controls/Rollout-User-Interface-Controls-3/GUID-411DB273-7B74-4FD7-89E9-B74B9CED102B.html)
- [Visual MAXScript](https://help.autodesk.com/cloudhelp/2024/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/GUID-C3EEFA6F-6132-445E-B256-083679CEC9CB.html)

Individual control references are retained with their API entries.
