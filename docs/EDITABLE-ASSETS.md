# Editable rollout image assets

Opening NWMax's AboutRollout in its design tab now shows the packaged logo and version label. The normal designer wrapper continues to own selection, movement, resizing and context menus.

The selected control's **Images** category exposes:

- **Images expression**: the original MAXScript `images:` expression, editable for button/checkbutton/mapbutton/materialbutton controls.
- **File name expression**: the `fileName:` expression, editable for bitmap controls.
- **Resolved image** and **Resolved mask**: read-only project asset paths.
- **Preview status**: whether the asset resolved, is missing/ambiguous, or cannot be rendered statically.

For NWMax, `#(bmap, maskmap, 1, 1, 1, 1, 1)` stays intact. The preview resolves the rollout-local variables and the linked entry script's path variables. It reads packaged asset bytes, not arbitrary external files, and executes no MAXScript. Unrelated source files and other rollouts' local variables do not participate in editable asset resolution. Relative `.`/`..` paths remain within the package; ambiguous matches are left unresolved.

Property edits use the existing source synchronizer, preserving declarations and handlers. Preview-only paths/status are not written into script or project files. Source undo, design-tab navigation, and control selection continue to work. File format version is unchanged.

Static rendering supports literal image-strip counts, enabled/disabled state indices, checkbutton state, black/white masks and literal mask inversion. See [Autodesk Image Buttons](https://help.autodesk.com/cloudhelp/2025/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/Creating-MAXScript-Tools/Scripted-Utilities-and-Rollouts/Rollout-User-Interface-Controls/GUID-63E016F3-250E-4C93-B213-2C1AB51710F7.html).

## Changed files

Created:

- `MAXForge/Forms/MAXForgeMainForm.Images.cs`: background project asset resolution with stale-result protection.
- `MAXForge/Designer/MAXForgeRolloutCanvas.Images.cs`: applies assets to editable controls and Properties metadata.
- `MAXForge/Designer/MAXForgeDesignerControl.Images.cs`: image/mask rendering and resource ownership.
- `tests/AssetPreviewTests.cs`: resolver, masks, strip indices, corrupt images and source-preservation checks.
- This document and `docs/nwmax-editable-assets.png`.

Modified:

- `MAXForge.Core/MAXForgeControlDefinition.cs`: image expression and preview properties.
- `MAXForge.Core/Language/ProjectFloaterProjection.cs`: reuses asset resolution for editable rollouts; resolves mask paths and relative/verbatim filenames.
- `MAXForge/Designer/MAXForgeDesignerControl.cs`, `MAXForge/Designer/MAXForgeRolloutCanvas.cs`: image preview lifecycle integration.
- `MAXForge/Forms/MAXForgeMainForm.cs`, `MAXForge/Forms/MAXForgeMainForm.Source.cs`: refresh assets on rollout selection and source synchronization.
- `MAXForge/MAXForge.csproj`: registers partial classes.
- `tests/FloaterPreviewTests.cs`: NWMax editable logo, Properties, editing and undo coverage.
- `build/Verify-Build.ps1`: includes asset checks.

## Validation and limits

17 targeted asset/text checks and 51 real NWMax floater/designer checks passed. The NWMax screenshot was visually inspected, including the logo and `0.8 b61` label. Image edits and undo retained the original local declarations and handler source. The full Debug/x64 solution build passed, along with 14 smoke groups, 191 editor assertions, 63 NWMax feature checks and 121 event-handler checks.

Validation logs: `G:\AppData\Temp\MAXForge-build-a37f8228be3c4c3ca405b2555b59efa1`. Tested application: `H:\MAXForge\MAXForge\bin\AssetsPreview\MAXForge.exe`.

Runtime-created bitmap values, `openBitmap` calls, 3ds Max icon libraries, runtime search directories, dynamic strip indices, theme/color-space transformations and arbitrary script evaluation are not implemented by this static preview. Images exceeding 16 million decoded pixels or one million pixels per frame are declined. Unsupported/corrupt image data leaves a normal control preview and a status message. A missing mask is reported while the resolved image remains visible.

The assembled floater retains its existing image rendering. The new mask/strip rendering is in the editable designer. Direct text assignments in rollout open handlers are previewed when a unique static string can be resolved. NWMax's `lbl_ver.text = gblVersion` displays `0.8 b61`; the authored label Text remains empty and the handler is unchanged. The read-only Appearance / Preview text property exposes this resolved value. Conditional assignments and runtime function calls are not evaluated.

Actual 3ds Max runtime execution and Visual Studio 2010 Designer opening/editing/saving were not validated. The build uses installed serviced .NET Framework tools with .NET 4 reference assemblies; all new code uses C# 4-compatible syntax. No fixed form layout or Designer partial was changed.
