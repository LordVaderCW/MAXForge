# Rollout design documents and source navigation

Opening **Edit rollout source** or **Edit Control** now creates/reuses a design tab identified by source path, rollout name and static owner. The **Project UI** tab returns to the entry script and reassembles its UI. Tabs share the existing editing canvas; switching flushes pending source-preserving edits rather than creating competing editable models. Tabs are session state and are reset for a different project. Editing code from an already-open rollout does not reload its source buffer or duplicate its tab.

The source projection now positions ordinary editable controls using literal across, align and signed offsets, including grouped declarations. The canvas expands its *display bounds* to contain controls below or beside the declared rollout bounds. This leaves NWMax's authored height:68 unchanged while making the whole rollout accessible by scrolling. Lexical group frames are painted behind their controls. Computed positions/dimensions remain static approximations with diagnostics; no script executes.

The normal editing canvas now has its own source-aware menu. Right-click selects the targeted control. Edit Control selects its actual model in Properties; Edit Handler offers existing event handlers; Edit Code selects the control declaration (or rollout declaration when no control is selected). Source navigation selects the complete syntax span, unfolds its starting line and scrolls to the beginning. The source menu is also available after entering a rollout from the assembled floater.

Workspace layout menus are restricted to tab header hit areas, including floating tab hosts. They no longer appear through inheritance on designer contents. Existing docking commands and drag/drop behavior remain in place.

## Files

Created:
- MAXForge/Forms/MAXForgeMainForm.DesignDocuments.cs
- MAXForge/Designer/MAXForgeRolloutCanvas.SourceMenu.cs
- This document

Modified:
- MAXForge.Core/Language/RolloutSourceProjection.cs
- MAXForge/Designer/MAXForgeRolloutCanvas.cs
- MAXForge/Designer/MAXForgeRolloutCanvas.Floaters.cs
- MAXForge/Designer/MAXForgeCodeEditor.cs
- MAXForge/Forms/MAXForgeMainForm.Floaters.cs
- MAXForge/Forms/MAXForgeMainForm.Source.cs
- MAXForge/Forms/MAXForgeMainForm.Designer.cs
- MAXForge/MAXForge.csproj
- tests/FloaterPreviewTests.cs

The design document host is declared in InitializeComponent with the existing custom tab control and serialized graphite palette. Dynamic pages contain project-specific data and reuse panelDesigner. No new form, dependency, project format or automatic source execution was introduced.

## Limits and manual validation

Design tabs are not persisted across application sessions. Native 3ds Max rendering, computed control states and bitmap masks remain outside this change. The ordinary editable preview still uses its established control renderers; exact visual parity with the assembled preview/3ds Max is not claimed. Actual VS2010 Designer opening, editing and saving must be verified in VS2010; compilation and runtime screenshots are not substitutes. No 3ds Max runtime execution was performed.

## Validation

Full Debug/x64 solution and regression suite passed: 14 smoke groups, 191 editor assertions and 63 feature checks. Build log root: G:\AppData\Temp\MAXForge-build-2ee5091e4e4349c38654dbe10d3313fa. The installed serviced compiler targets .NET Framework 4 references; original VS2010 tooling was not exercised. The workspace x64 executable was locked by the running user application, so the tested output was copied to MAXForge/bin/DesignTabsPreview/MAXForge.exe. That running instance was not stopped or replaced.

The real-NWMax test exercises full editable content bounds without changing height:68, grouped/paired controls, separate reusable design tabs, return to Project UI, source selection for handlers and declarations, source preservation and tab reactivation. Screenshot: [Editable rollout and selected source](nwmax-editable-rollout.png).

Final targeted result: 41 NWMax preview/navigation checks passed. No MAXScript was executed.
