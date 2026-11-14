# Package paths and export

Open `I:\Knights III\3d Tools\NWMax\scripts\NWmax\nwmax.ms` with File → Open. MAXForge detects the ancestor containing `scripts` and `UI/MacroScripts`, imports both trees as data, and keeps the selected file as the entry point. NWMax contains 51 editable sources and 129 supporting assets. The original distribution is never modified or executed.

The linked-file strip resolves all 25 references in this loader. Repeated references to the same target appear once; the overflow chevrons reveal files that do not fit. Selecting `aurora_helper_reference.ms` opens its source and projects its nested rollout into the existing designer. The loader itself has no inline rollouts; its linked panels now appear in an assembled [floater preview](FLOATER-PREVIEW.md).

Resolution considers the current source directory and the package scripts directory, literal concatenation, authored literal string alternatives such as `g_startpath`, and `scriptsPath` mapped to the package scripts root. A unique existing project target is a **static navigation match**, not proof of the runtime value or execution order. Distinct matching targets are ambiguous. Unknown assignments, arbitrary calls, absolute runtime paths and paths outside the package remain unresolved. This is deliberately not a MAXScript interpreter or a scope-aware cross-file evaluator. `include` still requires a literal argument. Edits to path expressions refresh navigation against the imported project inventory; external changes are not watched.

For a loose source outside a detected package, MAXForge inventories source paths under its directory and imports the statically reachable source closure. It does not read unrelated source contents or collect arbitrary assets in that mode. Import limits are 4096 files and 128 MB total, with the existing 16 MB per-source limit. Package directory/file links are rejected; loose-source inventory skips links. Installed trees containing `3dsmax.exe` are not automatically treated as one distribution.

## Saving and packaging

Save Project embeds paths, decoded source text and asset bytes in `.maxforge`. Version 4 adds the `max-directories` layout and base64 asset entries. Versions 1–3 remain readable; ordinary multi-source projects still save as version 3. Assets are immutable and shared safely between editing snapshots. Saving the project elsewhere does not change its package paths.

Use **Build → Export Project Sources**, choosing an empty destination. For this NWMax project the output is:

```text
destination/
  scripts/
    NWmax/
      nwmax.ms
      nw_ie_inc/...
      ...supporting files...
    ...existing startup files...
  UI/
    MacroScripts/nwmax.mcr
    ...existing UI assets...
```

Export preserves imported paths; it does not flatten, relocate, install, or rewrite startup behavior. It writes edited source as UTF-8 without BOM, preserving text and newlines, and copies assets byte-for-byte. Source byte encoding is not retained. Existing output files are not overwritten; an interrupted/failed export can leave a partial destination, reported to the user. The current feature preserves imported legacy layouts; it does not automatically assign deployment destinations to arbitrary new loose files or create a modern bundle manifest.

## Autodesk guidance

- [File access search behavior](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Tools-and-Interaction/File-Access/GUID-F9363BDCD-AE10-4D5D-B316-C91EE7539CB1.html): since 2022.1, `fileIn` and `include` search controlled locations including the current script directory and system/user script directories. MAXForge's project candidates do not reproduce every version's runtime search configuration.
- [Startup scripts and loading order](https://help.autodesk.com/cloudhelp/2026/ENU/MAXScript-Help/files/MAXScript-Introduction/General-MAXScript-Topics/GUID-615D14FB-0F2D-4801-B381-1128C4128C70.html): `UI/MacroScripts` is evaluated during the macro stage; startup scripts run later when the scene and UI exist. This supports retaining NWMax's separate script/macro locations rather than marking every imported helper as a startup script.
- [Packaging plug-ins](https://help.autodesk.com/cloudhelp/2026/ENU/MAXDEV-Developer/files/writing_plug-ins/plugin_package/packaging_plugins.html): modern Application Plug-in Packages use `PackageContents.xml` and ApplicationPlugins locations. A legacy scripts/UI export is not automatically an ApplicationPlugins bundle. Modern bundle generation, version requirements and startup component registration remain separate work.

## Changes and validation

Created: `MAXForge.Core/ScriptPackage.cs` and this document. Modified: `ProjectSources.cs`, `ScriptSourceReader.cs`, Core project registration, MainForm source opening/export and persistence, editor linked-file navigation, shared ToolStrip overflow rendering, both NWMax test runners, and opening/implementation documentation. No form layout or Designer file changed. Existing editor, designer and project workflows remain in place.

Debug/x64 full solution build passed using the serviced framework compiler and .NET Framework 4 reference assemblies, with no reported compiler warnings/errors. The suite passed 14 smoke groups, 191 editor assertions and 63 feature checks. Real NWMax integration tests passed: all 25 loader references resolved, linked-tab selection opened a nested designer, format-4 save/reopen retained the package, and export retained 51 source texts and 129 byte-identical assets (180 files). Loader, helper and macro each parsed with zero errors; original input bytes remained unchanged. The broad editor suite passed in two runs but also intermittently exceeded its 60-second harness limit; this inconsistency is recorded separately from the consistently passing focused package tests.

3ds Max execution/install validation and actual VS2010 compiler/Designer validation have not been performed. No NWMax script or bundled executable was run. Manual target-version testing in 3ds Max is still required before distributing a working plugin.

Successful complete suite logs: G:\AppData\Temp\MAXForge-build-21626ac8021a4341826f9410f0002c93 (62 checks before the final incomplete-literal regression was added). Final build/real-NWMax logs: G:\AppData\Temp\MAXForge-build-52e20bbc87e3417cb26cef8680103766 (broad editor suite timed out in this run). Final focused run: MAXForge/bin/x64/Debug/package-feature-tests.log (63 checks). Workspace Debug/x64 and Debug/x86 executables rebuilt successfully. [Linked-file UI](nwmax-linked-files.png).

Final independent run against the rebuilt workspace executable passed all 191 editor assertions (MAXForge/bin/x64/Debug/package-editor-tests.log); final focused checks passed 63 assertions. Concurrent UI test runs can interfere with native window/capture gestures, so future UI suites should run serially.
