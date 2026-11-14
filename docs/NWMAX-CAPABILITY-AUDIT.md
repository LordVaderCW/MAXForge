# NWMax as a MAXForge capability benchmark

Audit: 2026-11-14. Reference installation: `I:\Knights III\3d Tools\NWMax`.

## Conclusion

MAXForge has a useful source editor and visual-design foundation, but cannot yet manage, visually edit, validate and package this complete NWMax distribution as one development project. The largest gaps are multi-file project support, real-corpus parser correctness, nested scripted-plugin interfaces, host/layout modelling, API coverage and executable regression testing.

Use NWMax as a permanent acceptance corpus. Keep its game-specific import/export and scene-processing algorithms in the authored MAXScript project; MAXForge should provide the general development capabilities those algorithms need. Rebuilding NWMax's algorithms inside MAXForge's C# code would blur that boundary unnecessarily.

This is an implementation audit and static benchmark, not a claim that the legacy distribution runs in a modern 3ds Max release. No NWMax scripts or bundled executables were executed. No application source or NWMax files were modified.

This document records the pre-implementation baseline. See [implementation status](NWMAX-IMPLEMENTATION-STATUS.md) for subsequent changes and validation.

## Measured baseline

The loader identifies this copy as **NWmax 0.8 b61** (`scripts/NWmax/nwmax.ms:56`). Inventory includes optional tools and bundled third-party components, not just startup dependencies.

| Measurement | Result |
|---|---:|
| All files, with SHA-256 inventory | 180 |
| MAXScript source files | 50 `.ms` + 1 `.mcr` |
| Source lines as counted by `SourceText.LineCount`, including terminal empty lines | 25,473 |
| Configuration / scene / external executable assets | 40 `.ini`, 37 `.max`, 2 `.exe` |
| Files completing analysis without exceptions | 51 / 51 |
| Files without analyzer error diagnostics | 37 / 51 |
| Files with analyzer errors | 14 / 51 |
| Error / warning diagnostics | 965 / 942 |
| Parser-recognized rollout nodes | 56 |
| Rollouts returned by designer projection | 27, across 19 files |
| Parser-recognized plugin nodes | 15 |
| Line-anchored plugin-like text matches (includes one commented declaration) | 16 |
| Bundled API signature records | 7 |

These are analyzer observations, not language-support percentages. Cascading diagnostics inflate error counts. A zero-error result does not establish a complete syntax tree or runtime correctness: the second plugin-like text match at `aurora_mod_flex.ms:201` is inside a block comment, so its one parsed plugin is correct. The earlier interpretation of this regex count as silent parser loss was incorrect. Rollout and control counts may similarly undercount recovered syntax. A projected rollout is not proof of faithful preview, safe edits or native runtime behaviour.

Evidence: [file inventory](nwmax-audit-2026-11-14/inventory.tsv), [per-file results](nwmax-audit-2026-11-14/analysis.tsv), [positioned diagnostics](nwmax-audit-2026-11-14/diagnostics.tsv), [syntax counts](nwmax-audit-2026-11-14/syntax-counts.tsv).

## Capabilities and implementation gaps

| Area | Existing MAXForge capability | NWMax evidence and remaining implementation |
|---|---|---|
| Multi-file authoring | One authoritative `MAXForgeProject.SourceDocument`; source-preserving save and editor integration | Loader uses ordered and conditional `filein` calls (`nwmax.ms:275,426–479,576`); startup and macro scripts are separate. Add project source/resource items, active-document editing, relative paths, per-file dirty/undo state, encoding preservation and safe versioned persistence. |
| Dependency and symbol navigation | `LanguageAnalysis` and `SemanticModel` analyze one source snapshot; completion sees its source declarations and catalogue | NWMax shares globals and functions across modules. Add project indexing, references/definitions across files, load-order information and unresolved/dynamic dependency reporting. Do not execute `filein` or concatenate every source file to infer scope. Preserve conditional and dynamically constructed paths. |
| Language correctness | Lexer, parser, syntax trees, scopes, diagnostics and recovery already exist | Actual NWMax source exposes contextual keyword defects. Correct these in the existing parser and add corpus/minimal fixtures; do not replace the subsystem. |
| Source preservation | Version 2 saves the authored source as base64 UTF-8; visual operations patch source spans | Extend preservation to a complete file tree and verify every edit/save/reopen/export against original bytes or explicitly chosen encoding conversions. Never regenerate an imported NWMax installation from a rollout-only model. |
| Scripted plugin editing | Syntax kinds already include plugins, parameter blocks, handlers and nested rollouts | `aurora_helper_base`, emitter/light/reference helpers and modifier files require plugin-local UI, parameter-to-control bindings, class identity and handlers. Add owner-qualified navigation and source-safe editing of nested rollouts. Generic plugin generation/validation is not established by merely recognizing syntax. |
| Visual designer | Top-level rollouts and common controls; source synchronization and Undo/Redo | `RolloutSourceProjection.Create` deliberately skips nested rollouts. Emitter parses five rollout nodes but previews none; light parses four but previews none. Add nested ownership without lifting plugin UI into global scope. |
| Floater and layout authoring | Existing generator creates the primary rollout dialog; preview understands limited literal `createDialog` dimensions | `nwmax.ms:519–527` creates one floater and adds eight panels; `:557–561` registers/docks it. Add explicit host, panel order, collapsed state and supported layout metadata. MAXForge's own WinForms docking is distinct from generated NWMax runtime hosting. Dynamic layout must remain authored source when it cannot be represented statically. |
| Control coverage | Common controls have previews; some other controls are placeholders or omitted from the toolbox | Parser finds checkbutton, bitmap, hyperlink, multilistbox, progressbar and timer usage in NWMax. Complete the needed properties/events, toolbox exposure and previews. Also test automatic/group layout and expressions. Existing control audit documents the partial coverage. |
| API intelligence | Evidence-aware registry, version metadata, catalogue browser, completion and signatures already exist | Seven bundled records are insufficient for NWMax's mesh, skin, animation, material, file/stream, viewport and `cui` usage. Expand verified metadata based on the corpus, separate NWMax-defined symbols from host APIs, and add receiver-aware member support. Current completion only resolves selected catalogue interface receivers, not arbitrary object types. |
| Target compatibility | Registry supports availability evidence; discovery has runtime metadata | `MAXForgeProject.Version` is the tool's version, not a 3ds Max target. Add explicit target release/plugin requirements and project compatibility diagnostics. Preserve unknown availability; do not infer modern support from NWMax's legacy Max/gmax branches. |
| Export and packaging | Compiler has `.ms`/`.mcr` strategies; authored source passes through; UI export currently offers `.ms` only | Fix UI output selection and add directory/package output retaining startup script, macros, modules, images, `.ini`, `.nam`, scene resources and external tools. Preserve relative paths and separate generated files from authored ones. Do not bundle everything indiscriminately: model optional components. |
| Runtime validation | `MaxDiscoveryService` supports explicit inspection, batch invocation, logs, cancellation and report import | This is discovery infrastructure, not an NWMax project test runner. Add explicit test runs in a chosen 3ds Max installation, working-directory/deployment configuration, result/log capture and isolated scenes. Interactive floater behaviour also needs manual checks. |
| External tools and resources | No project-level build/resource manifest in the inspected model | Exporter references `nwnmdlcomp.exe` and executes a batch file (`aurora_fn_export.ms:2746`); distribution also contains `processtextures.exe`. Track tools, arguments, input/output paths, exit codes and optional dependencies. Validate their actual compatibility separately. |

Source integration points: `MAXForge.Core/MAXForgeProject.cs`, `MAXForge.Core/Language/LanguageAnalysis.cs`, `SemanticModel.cs`, `RolloutSourceProjection.cs`, `MAXForge.Compiler/MAXForgeSourceSynchronizer.cs`, `MAXForgeScriptGenerator.cs`, `MAXForge/Forms/MAXForgeMainForm.Source.cs`, `MAXForgeMainForm.cs`, `MAXForge/Editor/MAXScriptCompletionProvider.cs`, and `MAXForge.Core/Runtime/MaxDiscoveryService.cs`.

## First parser work: concrete reproductions

### Stream output keyword

```maxscript
format "%" value to:outputStream
```

Fresh analyzer result: two errors and two warnings; removing `to:outputStream` produces none. `to` is lexed as a keyword, but call-argument parsing admits only identifier/quoted-identifier named argument labels. Autodesk documents `format` with an optional `to:<stream>` argument: [Value common methods](https://help.autodesk.com/cloudhelp/2024/ENU/MAXScript-Help/files/MAXScript-Language-Reference/Values/GUID-560852AE-1A09-4464-9E96-14C643EA5C6C.html). This establishes the syntax issue, not runtime compatibility for the complete NWMax source.

Examples: `aurora_fn_export.ms:255`, `aurora_fn_sanity.ms:68`, `aurora_fn_import.ms:864`, `aurora_helper_base.ms:216`, and numerous other files. Export produces 591 errors and sanity checking 208, with this pattern appearing at their first errors. Do not assume every diagnostic shares that cause before rerunning after a correction.

### Keyword-shaped member name

```maxscript
height = selection.max.z - selection.min.z
```

Fresh analyzer result: three errors and one warning, starting at `.max`. `Name()` only accepts identifier/quoted-identifier tokens, while `max` is a keyword. The parser subsequently treats it as a MAX command. Source occurrences include `nx_minimap_maker.ms:393` and `TileSlicer/tile-slicer.ms:556`. Correct contextual member parsing and verify the target runtime semantics separately.

Minimal [probe results](nwmax-audit-2026-11-14/probes/analysis.tsv) and [probe diagnostics](nwmax-audit-2026-11-14/probes/diagnostics.tsv) are retained. Add regressions that also protect `for ... to ...` and actual MAX commands.

### Definition inventory correction

Count active definitions with comment awareness: `aurora_mod_flex.ms:46` is active; the match at line 201 is commented out. A useful parser acceptance test asserts names, ownership, spans and source preservation, not just zero diagnostics. This prevents the corpus benchmark from rewarding recovery that silently misses declarations.

## Implementation sequence and acceptance gates

1. **Make the corpus trustworthy.** Fix the demonstrated parser issues; minimize remaining errors; independently check definition inventories. Preserve every source character and unrelated syntax. Keep findings classified as parser defects, unsupported analysis or actual source defects only when evidence supports the classification.
2. **Open NWMax as a project.** Import its file tree without executing it; add a versioned manifest, multiple source documents, resources and entry points. Save/reopen/export an unchanged project without losing files or source. Older single-document projects must remain readable.
3. **Edit one real plugin interface.** Use a bounded helper such as `aurora_helper_reference.ms`. Select its nested rollout, move a control, undo/redo, save/reopen and confirm plugin identity, parameters and handlers remain intact. Then expand to the emitter and base helper.
4. **Support the NWMax shell.** Represent its floater/panels and complete the controls actually used. Keep computed layout/source intact and label approximations. Verify startup and macros in the target runtime.
5. **Develop across modules.** Add load-aware indexing and verified API packs prioritizing file/stream, node/mesh, skin/animation and UI hosting. Demonstrate cross-file definition navigation and contextual signatures without fabricated resolutions.
6. **Package and test a complete vertical slice.** Start with a small representative model import/export round trip, then skin weights, animation, materials and walkmesh fixtures. Compare semantic results with agreed expectations, not only file bytes. Add external compiler and resource deployment tests, then expand to optional tools.

Target 3ds Max release(s), intended game/model-format variant(s), desired NWMax modernization and gmax support policy remain product decisions. The folder's location does not establish these requirements. They are not prerequisites for the parser/project foundations, but must be settled before compatibility claims or rewritten import/export behaviour.

## Validation and reproducibility

Executed `build/Verify-Build.ps1 -Configuration Debug -Platform x64 -Startup` against a fresh temporary source copy. All three projects built; no compiler warnings/errors reported. All 14 listed smoke groups passed, including startup/API-browser checks; 191 editor assertions passed. Compiler/MSBuild version: 4.8.9037.0, using installed .NET Framework 4 references. This does not establish original Visual Studio 2010 IDE/compiler or Designer validation. Other build configurations were not rerun for this audit.

Build logs: `G:\AppData\Temp\MAXForge-build-7843b586b1804ef2b667499bc23f384c`.

The standalone C# audit runner is [build/Audit-NWMax.cs](../build/Audit-NWMax.cs). Compile it with the framework `csc.exe`, referencing the freshly built `MAXForge.Core.dll`, and place its executable beside that DLL. Run:

```text
Audit-NWMax.exe "I:\Knights III\3d Tools\NWMax" "<new output directory>"
```

It hashes all input files, analyzes each `.ms`/`.mcr` independently with the bundled registry, and records diagnostics and projection results. It uses Windows-1252 fallback with BOM detection for legacy text. A separate strict UTF-8 check of this corpus found no decoding failures. It does not follow imports, inspect binary asset contents or execute scripts/tools. Timings are one-run observations, not a performance benchmark.

Actual 3ds Max execution, NWMax model fidelity, external executable compatibility, full UI interaction and VS 2010 Designer validation were not performed. Read-only static analysis cannot establish those outcomes.

Files created: this report, `build/Audit-NWMax.cs`, four corpus evidence TSVs and four probe evidence TSVs. Existing application functionality and files were unchanged. The only compiled addition was the standalone audit executable in the temporary build output.
