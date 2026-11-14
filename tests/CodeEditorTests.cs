using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;
using MAXForge;
using MAXForge.Controls;
using MAXForge.Editor;
using MAXForge.Core;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;
using ScintillaNET;

internal static class CodeEditorTests
{
    private static int assertions;
    private static void Check(bool condition, string message)
    { if (!condition) throw new Exception(message); assertions++; }
    private static void WaitFor(Func<bool> condition)
    {
        Stopwatch watch = Stopwatch.StartNew();
        while (!condition()) { Application.DoEvents(); Thread.Sleep(10); if (watch.ElapsedMilliseconds > 15000) throw new Exception("Editor analysis timed out."); }
    }
    [STAThread]
    private static int Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        try
        {
            ApiRegistry registry = new ApiRegistry(new ApiCatalog());
            string source = "-- 😀 α\r\nrollout example \"Caption (ignored)\"\r\n(\r\n button go \"Go\"\r\n on go pressed do (local x = #(1, [2,3]); print x)\r\n)\r\n/* multiline\r\n [ignored]\r\n*/";
            MAXScriptStyleSnapshot styles = MAXScriptSyntaxHighlighter.Analyze(source, registry, CancellationToken.None);
            Check(styles.StyleAt(3) == MAXScriptStyle.Comment, "Unicode comment style");
            Check(styles.StyleAt(source.IndexOf("example")) == MAXScriptStyle.RolloutDeclaration, "Rollout declaration style");
            Check(styles.StyleAt(source.IndexOf("pressed")) == MAXScriptStyle.EventHandler, "Event style");
            Check(styles.StyleAt(source.IndexOf("[2")) == MAXScriptStyle.Bracket, "Bracket style");
            Check(styles.MatchingBracket(source.IndexOf("(ignored")) == -1, "String delimiter ignored");
            int opening = source.IndexOf("(\r\n");
            Check(styles.MatchingBracket(opening) > opening, "Multiline delimiter pair");
            Check(styles.MatchingBracket(source.IndexOf("[ignored")) == -1, "Comment delimiter ignored");
            Check(styles.Analysis.Tree.Source.Text == source, "Lexical source preservation");
            string strings = "local text = \"escaped \\\" ( [\"\nlocal incomplete = \"still open\nsecond line";
            MAXScriptStyleSnapshot stringStyles = MAXScriptSyntaxHighlighter.Analyze(strings, registry, CancellationToken.None);
            Check(stringStyles.StyleAt(strings.IndexOf("escaped")) == MAXScriptStyle.String, "Escaped quote remains inside string");
            Check(stringStyles.StyleAt(strings.IndexOf("second line")) == MAXScriptStyle.String, "Incomplete multiline string style");
            Check(stringStyles.Analysis.Tree.Source.Text == strings, "Incomplete source preserved");
            string projected = "rollout r \"Example\" (button b \"Go\" pos:[10,20] width:100 height:25)\ncreateDialog r 420 310";
            RolloutSourceProjection projection = RolloutSourceProjection.Create(MAXScriptSyntaxHighlighter.Analyze(projected, registry, CancellationToken.None).Analysis.Tree);
            Check(projection.CanApply && projection.Rollouts[0].Width == 420 && projection.Rollouts[0].Height == 310, "Literal createDialog dimensions projected without execution");
            projection = RolloutSourceProjection.Create(MAXScriptSyntaxHighlighter.Analyze("rollout r \"R\" (button b \"One\"; button b \"Two\")", registry, CancellationToken.None).Analysis.Tree);
            Check(!projection.CanApply, "Duplicate control declarations do not replace valid canvas");
            projection = RolloutSourceProjection.Create(MAXScriptSyntaxHighlighter.Analyze("rollout r \"R\" (button b \"Go\" width:(getWidth()))", registry, CancellationToken.None).Analysis.Tree);
            Check(projection.CanApply && projection.Messages.Count > 0 && projection.Rollouts[0].Controls[0].Width == 120, "Computed layout is preserved and reported, never executed");

            MAXScriptCompletionProvider provider = new MAXScriptCompletionProvider();
            LanguageAnalysis analysis = LanguageAnalysis.Analyze(new SourceText("fn hello arg = arg\nhel", "test"), registry, CancellationToken.None);
            bool functionFound = false;
            foreach (MAXScriptCompletionItem item in provider.GetCompletions(analysis, registry, analysis.Tree.Source.Length, "hel", CancellationToken.None))
                if (item.Text == "hello" && item.Category == "Function") functionFound = true;
            Check(functionFound, "Source function completion");
            ApiCatalog catalogue = new ApiCatalog();
            catalogue.Symbols.Add(new ApiSymbol { Id = "unverified", Name = "notARealFunction", Kind = ApiSymbolKind.Function });
            Check(provider.GetCompletions(analysis, new ApiRegistry(catalogue), analysis.Tree.Source.Length, "notAReal", CancellationToken.None).Count == 0,
                "No authoritative unverified API completion");
            LanguageAnalysis commentAnalysis = LanguageAnalysis.Analyze(new SourceText("-- hel", "test"), registry, CancellationToken.None);
            Check(provider.GetCompletions(commentAnalysis, registry, 6, "hel", CancellationToken.None).Count == 0, "No completion in end-of-file comment");
            ApiRegistry builtIns = BuiltInApiCatalog.Load();
            LanguageAnalysis callAnalysis = LanguageAnalysis.Analyze(new SourceText("classOf undefined", "test"), builtIns, CancellationToken.None);
            string signature = provider.GetSignature(callAnalysis, builtIns, callAnalysis.Tree.Source.Length, CancellationToken.None);
            Check(signature != null && signature.Contains("classOf <value>") && signature.Contains("help.autodesk.com"), "Signature uses documented catalogue metadata");

            using (Form host = new Form())
            using (MAXForgeCodeEditor editor = new MAXForgeCodeEditor())
            {
                host.ShowInTaskbar = false; host.Opacity = 0; host.ClientSize = new Size(800, 500);
                editor.Dock = DockStyle.Fill; host.Controls.Add(editor); host.Show();
                editor.SetGeneratedSource(source);
                WaitFor(delegate { return editor.LatestAnalysis != null; });
                Scintilla native = (Scintilla)typeof(MAXForgeCodeEditor).GetField("engine", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(editor);
                Check(native != null && native.IsHandleCreated, "Native engine handle");
                Check(native.Text == source, "Native Unicode source preserved");
                Check(native.GetStyleAt(source.IndexOf("example")) == (int)MAXScriptStyle.RolloutDeclaration, "Native style applied");
                Check(native.Styles[Style.Default].BackColor == MAXForgePalette.EditorBackground, "Graphite background");
                Check(native.Margins[0].Width > 0 && native.Margins[1].Width > 0, "Native margins");
                string original = editor.Text;
                editor.SelectAll(); editor.Cut(); editor.ToggleComment(); editor.IndentSelection(false); editor.ReplaceAll("rollout", "bad", false);
                Check(editor.Text == original, "Read-only commands preserve generated source");
                editor.ToggleFoldAtLine(3); Check(editor.Text == original, "Fold preserves source");
                Check(!native.Lines[3].Visible, "Native fold hides body");
                editor.ToggleFoldAtLine(3);
                Check(native.Lines[3].Visible, "Native fold expands body");
                LanguageAnalysis beforeRefresh = editor.LatestAnalysis;
                editor.RefreshSyntaxStyles();
                WaitFor(delegate { return editor.LatestAnalysis != null; });
                Check(!Object.ReferenceEquals(beforeRefresh, editor.LatestAnalysis), "Explicit refresh invalidates cached analysis");
                editor.ReadOnly = false;
                native.InsertText(0, "/*\n");
                WaitFor(delegate { return editor.LatestAnalysis != null; });
                Check(native.GetStyleAt(editor.Text.IndexOf("example")) == (int)MAXScriptStyle.Comment, "Inserted comment restyles changed lexical context");
                native.DeleteRange(0, 3);
                WaitFor(delegate { return editor.LatestAnalysis != null; });
                Check(native.GetStyleAt(editor.Text.IndexOf("example")) == (int)MAXScriptStyle.RolloutDeclaration, "Deletion restores shifted native styles");
                editor.Text = "alpha\r\n  beta\r\n";
                editor.SelectSource(0, editor.Text.Length);
                editor.ToggleComment(); Check(editor.Text.StartsWith("--alpha\r\n  --beta"), "Comment selected lines");
                editor.Undo(); Check(editor.Text == "alpha\r\n  beta\r\n", "Grouped comment undo");
                editor.Redo(); Check(editor.Text.StartsWith("--alpha"), "Redo"); editor.Undo();
                Check(editor.ReplaceAll("alpha", "alphaalpha", true) == 1, "Replace all advances past inserted text");
                Check(editor.Text.StartsWith("alphaalpha"), "Replacement applied");
                editor.Undo(); Check(editor.Text.StartsWith("alpha\r"), "Replace undo");
                Check(editor.FindNext("BETA", false), "Case-insensitive find");
                Check(native.SelectedText == "beta", "Find selects match");
                editor.GoToSource(2, 3); Check(editor.CaretPosition == 9, "Go to UTF16 line/column");
                editor.IndentSelection(false); Check(native.Lines[1].Indentation == 6, "Indent selection");
                editor.IndentSelection(true); Check(native.Lines[1].Indentation == 2, "Unindent selection");
                editor.Text = source;
                WaitFor(delegate { return editor.LatestAnalysis != null; });
                SourceText diagnosticSource = new SourceText(editor.Text, "test");
                editor.DisplayDiagnostics(new[] { new LanguageDiagnostic("TEST", LanguageDiagnosticSeverity.Error, "Test", diagnosticSource, new SourceSpan(3, 2), null, null) });
                Check((native.IndicatorAllOnFor(3) & (1u << 8)) != 0, "Diagnostic offset");
                editor.ClearDiagnostics(); Check((native.IndicatorAllOnFor(3) & (1u << 8)) == 0, "Clear obsolete diagnostics");
                MAXForgeSettings settings = new MAXForgeSettings(); settings.ShowLineNumbers = false; settings.ShowFoldingMargin = false;
                editor.ApplySettings(settings); Check(native.Margins[0].Width == 0 && native.Margins[1].Width == 0, "Settings applied");
                string path = Path.Combine(Path.GetTempPath(), "MAXForge-editor-" + Guid.NewGuid().ToString("N") + ".ms");
                try { editor.SaveSourceFile(path); editor.Text = "changed"; editor.LoadSourceFile(path); Check(editor.Text == source, "Source file round trip"); }
                finally { if (File.Exists(path)) File.Delete(path); }
                bool rejected = false;
                try { editor.SetGeneratedSource("replacement"); } catch (InvalidOperationException) { rejected = true; }
                Check(rejected && editor.Text == source, "Generated refresh cannot replace editable buffer");
                System.Text.StringBuilder large = new System.Text.StringBuilder();
                for (int i = 0; i < 3000; i++) large.Append("print \"large source\" -- preserved\r\n");
                Stopwatch largeWatch = Stopwatch.StartNew();
                editor.Text = large.ToString();
                WaitFor(delegate { return editor.LatestAnalysis != null; });
                Check(native.Lines.Count == 3001 && native.TextLength == large.Length, "Large document line and character counts");
                Check(native.GetStyleAt(native.Lines[2999].Position + 7) == (int)MAXScriptStyle.String, "Large document final-line styling");
                Console.WriteLine("3000-line analysis and native styling: " + largeWatch.ElapsedMilliseconds + " ms (includes debounce).");
                host.Close();
            }
            using (OptionsForm options = new OptionsForm(new MAXForgeSettings()))
            {
                options.ShowInTaskbar = false; options.Opacity = 0; options.Show();
                foreach (string button in new[] { "buttonOK", "buttonCancel", "buttonApply" })
                {
                    Control control = (Control)Field(options, button);
                    Check(control.Parent.ClientRectangle.Contains(control.Bounds), "Options action is inside its panel: " + button);
                }
                Check(((CheckBox)Field(options, "checkBoxFolding")).Checked, "Folding setting displayed");
                options.Close();
            }
            using (MainForm main = new MainForm())
            {
                // User startup presets must not change the baseline of regression tests.
                typeof(MainForm).GetField("settings", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(main, new MAXForgeSettings());
                main.ShowInTaskbar = false; main.Opacity = 0; main.Show();
                MAXForgeCodeEditor preview = (MAXForgeCodeEditor)Field(main, "richTextBoxScript");
                Check(Field(main, "richTextBoxOutput") is RichTextBox, "Output console remains RichTextBox");
                MAXForgeProject project = new MAXForgeProject(); project.Name = "EditorRegression";
                MAXForgeRollout rollout = new MAXForgeRollout(); rollout.Name = "example";
                rollout.Declarations = "fn localFunction value = value";
                rollout.OpenHandler = "print \"opened\"";
                MAXForgeControlDefinition control = new MAXForgeControlDefinition(); control.Name = "go"; control.ControlType = "button";
                control.EventHandlers["pressed"] = "print \"preserved\""; rollout.AddControl(control); project.AddRollout(rollout);
                Invoke(main, "LoadProjectIntoWorkspace", project, null);
                Invoke(main, "ShowScript", null, EventArgs.Empty);
                WaitFor(delegate { return preview.LatestAnalysis != null; });
                Check(!preview.ReadOnly && preview.Text.Contains("rollout example"), "MainForm generated preview");
                SplitContainer views = (SplitContainer)Field(main, "splitContainerViews");
                TabControl leftViews = (TabControl)Field(main, "tabControlEditor");
                TabControl rightViews = (TabControl)Field(main, "tabControlScriptDock");
                Control canvasBeforeLayout = (Control)Field(main, "rolloutCanvas");
                Scintilla nativeBeforeLayout = (Scintilla)Field(preview, "engine");
                IntPtr editorHandle = nativeBeforeLayout.Handle;
                string layoutSource = preview.Text;
                nativeBeforeLayout.SetSelection(10, 3);
                Check(views.Panel2Collapsed && leftViews.TabCount == 2, "Default workspace uses tabs");
                for (int layoutCycle = 0; layoutCycle < 3; layoutCycle++)
                {
                    ((ToolStripMenuItem)Field(main, "editorLayoutToolStripMenuItem")).PerformClick();
                    Application.DoEvents();
                    Check(!views.Panel2Collapsed && leftViews.TabCount == 1 && rightViews.TabCount == 1 && preview.Visible && canvasBeforeLayout.Visible, "Both views visible side by side");
                    Check(nativeBeforeLayout.Handle == editorHandle && preview.Text == layoutSource && nativeBeforeLayout.CurrentPosition == 10 && nativeBeforeLayout.AnchorPosition == 3, "Layout preserves editor handle, source and selection");
                    Invoke(main, "ShowScript", null, EventArgs.Empty);
                    ((ToolStripMenuItem)Field(main, "editorLayoutContextItem")).PerformClick();
                    Check(views.Panel2Collapsed && leftViews.TabCount == 2 && rightViews.TabCount == 0 && leftViews.SelectedTab == Field(main, "tabPageScript"), "Context command restores tabs and active script");
                }
                Invoke(main, "SetEditorSideBySide", true);
                views.SplitterDistance = Math.Max(50, views.Width / 3);
                int savedDivider = views.SplitterDistance;
                Invoke(main, "SetEditorSideBySide", false);
                Invoke(main, "SetEditorSideBySide", true);
                Check(views.SplitterDistance == savedDivider, "Divider position restored within session");
                Invoke(main, "SetEditorSideBySide", false);
                TabPage scriptPage = (TabPage)Field(main, "tabPageScript");
                TabPage designPage = (TabPage)Field(main, "tabPageDesigner");
                Point dockLeft = views.PointToScreen(new Point(5, views.Height / 2));
                Point dockRight = views.PointToScreen(new Point(views.Width - 5, views.Height / 2));
                DragEditorTab(leftViews, scriptPage, dockLeft, true);
                Check(!views.Panel2Collapsed && leftViews.TabPages.Contains(scriptPage) && rightViews.TabPages.Contains(designPage), "Drag script to left edge creates reversed split");
                DragEditorTab(leftViews, scriptPage, dockRight, true);
                Check(leftViews.TabPages.Contains(designPage) && rightViews.TabPages.Contains(scriptPage), "Drag to opposite edge swaps panes");
                Point combine = leftViews.PointToScreen(new Point(leftViews.GetTabRect(0).Left + 15, 12));
                DragEditorTab(rightViews, scriptPage, combine, true);
                Check(views.Panel2Collapsed && leftViews.TabCount == 2 && leftViews.SelectedTab == scriptPage, "Drop on other tab strip combines tabs");
                DragEditorTab(leftViews, designPage, dockRight, false);
                Check((bool)Field(main, "editorTabDragging") && !((Rectangle)Field(main, "editorDockPreview")).IsEmpty, "Dragging shows a docking preview before changing layout");
                Check(!((Control)Field(main, "dockTargets")).Visible, "Docking guide remains hidden during drag");
                Form border = (Form)Field(main, "dockPreviewWindow");
                Check(border.Visible && border.FormBorderStyle == FormBorderStyle.None && border.BackColor == MAXForgePalette.Accent, "Docking preview uses solid themed border window");
                Check(border.Region.IsVisible(1, 1) && !border.Region.IsVisible(border.Width / 2, border.Height / 2), "Preview border has hollow centre");
                IntPtr borderHandle = border.Handle;
                int borderVisibilityChanges = 0;
                border.VisibleChanged += delegate { borderVisibilityChanges++; };
                Point sameEdge = views.PointToScreen(new Point(views.Width - 6, views.Height / 2 + 1));
                for (int move = 0; move < 10; move++) SendMouse(leftViews, 0x0200, leftViews.PointToClient(sameEdge), true);
                Check(border.Visible && border.Handle == borderHandle && borderVisibilityChanges == 0, "Mouse movement retains border without hide/show flicker");
                Check((bool)Invoke(main, "ProcessCmdKey", new Message(), Keys.Escape), "Escape consumes active docking gesture");
                Check(views.Panel2Collapsed && Field(main, "draggedTabHost") == null && ((Rectangle)Field(main, "editorDockPreview")).IsEmpty, "Escape clears preview and preserves layout");
                DragEditorTab(leftViews, designPage, views.PointToScreen(new Point(-20, -20)), true);
                Check(designPage.FindForm() is MAXForge.Forms.MAXForgeFloatingEditorForm, "Drop outside workspace keeps a live floating designer");
                MAXForge.Forms.MAXForgeFloatingEditorForm floatingDesigner = (MAXForge.Forms.MAXForgeFloatingEditorForm)designPage.FindForm();
                Check(floatingDesigner.Visible && canvasBeforeLayout.Visible, "Floating designer hosts the original live canvas");
                floatingDesigner.Close();
                Application.DoEvents();
                Check(views.Panel2Collapsed && leftViews.TabCount == 2 && main.OwnedForms.Length == 0, "Closing floating editor redocks without disposing its content");
                DragEditorTab(leftViews, designPage, dockRight, true);
                Check(rightViews.TabPages.Contains(designPage), "Designer tab can dock on the right");
                ((ToolStripMenuItem)Field(main, "editorLayoutToolStripMenuItem")).PerformClick();
                Check(views.Panel2Collapsed && leftViews.TabCount == 2 && rightViews.TabCount == 0, "Menu restores tabs from reversed split");
                Check(nativeBeforeLayout.Handle == editorHandle && preview.Text == layoutSource && nativeBeforeLayout.CurrentPosition == 10 && nativeBeforeLayout.AnchorPosition == 3, "Drag gestures preserve native editor and source selection");
                Invoke(main, "SetEditorSideBySide", true);
                DragEditorTab(rightViews, scriptPage, views.PointToScreen(new Point(-40, 150)), true);
                MAXForge.Forms.MAXForgeFloatingEditorForm floatingScript = scriptPage.FindForm() as MAXForge.Forms.MAXForgeFloatingEditorForm;
                Check(floatingScript != null && !preview.ReadOnly, "MAXScript remains editable in floating window");
                nativeBeforeLayout.InsertText(0, "-- floating edit\r\n");
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == preview.Text; });
                Check(project.SourceDocument == preview.Text && preview.Text.StartsWith("-- floating edit"), "Floating source edits persist to project");
                preview.Undo();
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == layoutSource; });
                Check(preview.Text == layoutSource, "Floating editor preserves undo history");
                DragEditorTab(floatingScript.TabHost, scriptPage, dockRight, true);
                Check(rightViews.TabPages.Contains(scriptPage) && main.OwnedForms.Length == 0 && nativeBeforeLayout.Handle == editorHandle, "Floating tab redocks with original editor handle");
                using (MAXForge.Designer.MAXForgeRolloutCanvas narrowCanvas = new MAXForge.Designer.MAXForgeRolloutCanvas())
                using (Form chromeHost = new Form())
                {
                    chromeHost.ShowInTaskbar = false; chromeHost.Opacity = 0;
                    chromeHost.Controls.Add(narrowCanvas); chromeHost.Show();
                    narrowCanvas.Rollout = new MAXForgeRollout();
                    narrowCanvas.Rollout.Title = "Very long rollout name that must never cover the zoom selector";
                    narrowCanvas.RefreshFromModel();
                    Control zoom = (Control)Field(narrowCanvas, "comboBoxZoom");
                    Control title = (Control)Field(narrowCanvas, "labelRolloutName");
                    Control dimensions = (Control)Field(narrowCanvas, "labelDimensions");
                    foreach (int width in new[] { 120, 180, 250, 340, 700 })
                    {
                        narrowCanvas.Size = new Size(width, 400); Application.DoEvents();
                        Check(zoom.Parent.ClientRectangle.Contains(zoom.Bounds), "Zoom remains inside header at width " + width);
                        Check(!title.Bounds.IntersectsWith(zoom.Bounds) && (!dimensions.Visible || !dimensions.Bounds.IntersectsWith(zoom.Bounds)), "Header labels cannot overlap zoom at width " + width);
                    }
                    ((ComboBox)zoom).SelectedItem = "150%";
                    Check(narrowCanvas.ZoomPercentage == 150, "Zoom selector still updates the canvas");
                    chromeHost.Close();
                }
                // Continue source/design integration and Undo/Redo checks with both panes visible.
                string expected = (string)Invoke(main, "GenerateScript");
                Check(preview.Text == expected, "Existing generator output unchanged");
                Invoke(main, "ShowDesigner", null, EventArgs.Empty);
                Invoke(main, "ShowScript", null, EventArgs.Empty);
                Check(preview.Text == expected, "Tab switching preserves source");
                main.Activate();
                rollout = project.PrimaryRollout; rollout.Title = "Updated title"; Invoke(main, "MarkModified"); Invoke(main, "RefreshScript");
                Check(preview.Text.Contains("Updated title"), "Designer refresh reaches new editor");
                string path = Path.Combine(Path.GetTempPath(), "MAXForge-project-" + Guid.NewGuid().ToString("N") + ".maxforge");
                try
                {
                    Invoke(main, "WriteProjectFile", project, path);
                    MAXForgeProject loaded = (MAXForgeProject)Invoke(main, "ReadProjectFile", path);
                    Check(loaded.PrimaryRollout.Declarations == rollout.Declarations, "Declarations round trip");
                    Check(loaded.PrimaryRollout.Controls[0].EventHandlers["pressed"] == control.EventHandlers["pressed"], "User event source round trip");
                    Invoke(main, "LoadProjectIntoWorkspace", loaded, path);
                    Check(preview.Text.Contains("Updated title"), "Existing project reopen");
                }
                finally { if (File.Exists(path)) File.Delete(path); }
                Check(((Control)Field(main, "rolloutCanvas")).Enabled && ((Control)Field(main, "propertyGrid1")).Enabled, "Designer remains editable");
                Check(!preview.ReadOnly && loadedSource(main) != null, "Source editing enabled by default");
                TabControl toolTabs = (TabControl)Field(main, "tabControlLeft");
                TabControl projectTabs = (TabControl)Field(main, "tabControlProjectDock");
                SplitContainer toolRegion = (SplitContainer)Field(main, "splitContainerTools");
                TabPage toolboxPage = (TabPage)Field(main, "tabPageToolbox");
                TabPage projectPage = (TabPage)Field(main, "tabPageProject");
                ListBox toolboxList = (ListBox)Field(main, "listBoxToolbox");
                TreeView explorer = (TreeView)Field(main, "treeViewProject");
                toolboxList.SelectedItem = "Button";
                TreeNode selectionBeforeDock = explorer.Nodes.Count > 0 ? explorer.Nodes[0] : null;
                explorer.SelectedNode = selectionBeforeDock;
                Point toolsRight = toolRegion.PointToScreen(new Point(toolRegion.Width - 4, toolRegion.Height / 2));
                // Reuse the editor outline for the narrow sidebar, then deliver a
                // mouse event from a different host (as can happen during capture).
                DragEditorTab(toolTabs, toolboxPage, toolsRight, false);
                Form reusedBorder = (Form)Field(main, "dockPreviewWindow");
                Check(reusedBorder.Visible && reusedBorder.Bounds.Width < toolRegion.Width &&
                    reusedBorder.Region.IsVisible(1, 1), "Editor outline is reused for Toolbox at sidebar size: visible=" + reusedBorder.Visible +
                    ", border=" + reusedBorder.Bounds + ", region=" + toolRegion.Bounds + ", dragging=" + Field(main, "editorTabDragging") +
                    ", capture=" + toolTabs.Capture + ", preview=" + Field(main, "editorDockPreview"));
                Check((GetWindowLong(reusedBorder.Handle, -20) & 8) != 0,
                    "Reused outline stays above floating panes without activation");
                Point otherHostPoint = rightViews.PointToClient(toolsRight);
                SendMouse(rightViews, 0x0200, otherHostPoint, true);
                Form draggingTools = toolboxPage.FindForm();
                Check(draggingTools.Location == (Point)Invoke(main, "FloatingDragLocation", toolsRight),
                    "Mouse event from another host retains correct screen position");
                Check(((Rectangle)Field(main, "editorDockPreview")).Contains(toolsRight),
                    "Mixed-host mouse movement retains Toolbox docking target");
                SendMouse(rightViews, 0x0202, rightViews.PointToClient(toolsRight), false);
                Check(projectTabs.TabPages.Contains(toolboxPage) && !(bool)Field(main, "editorTabDragging") && !reusedBorder.Visible,
                    "Mixed-host release docks Toolbox and clears drag preview");
                Invoke(main, "SetToolsSideBySide", false);
                DragEditorTab(toolTabs, toolboxPage, toolsRight, true);
                Check(!toolRegion.Panel2Collapsed && projectTabs.TabPages.Contains(toolboxPage) && toolTabs.TabPages.Contains(projectPage), "Toolbox and Project dock side by side in either order");
                Check(toolboxList.SelectedItem.ToString() == "Button" && explorer.SelectedNode == selectionBeforeDock, "Tool selections survive docking");
                Check(!views.Panel2Collapsed && rightViews.TabPages.Contains(scriptPage), "Sidebar docking leaves editor layout unchanged");
                ((ToolStripMenuItem)Field(main, "toolsLayoutContextItem")).PerformClick();
                Check(toolRegion.Panel2Collapsed && toolTabs.TabCount == 2 && projectTabs.TabCount == 0, "Sidebar context command returns both tools to tabs");
                Point outsideTools = toolRegion.PointToScreen(new Point(toolRegion.Width + 50, 150));
                DragEditorTab(toolTabs, toolboxPage, outsideTools, false);
                Invoke(main, "ProcessCmdKey", new Message(), Keys.Escape);
                Check(toolTabs.TabCount == 2 && toolboxPage.FindForm() == main, "Toolbox floating drag cancels safely");
                DragEditorTab(toolTabs, toolboxPage, outsideTools, true);
                MAXForge.Forms.MAXForgeFloatingEditorForm floatingToolbox = toolboxPage.FindForm() as MAXForge.Forms.MAXForgeFloatingEditorForm;
                Check(floatingToolbox != null && toolboxList.Visible, "Toolbox floats with original live list");
                MAXForgeProject toolboxProject = (MAXForgeProject)Field(main, "currentProject");
                int controlsBeforeToolbox = toolboxProject.PrimaryRollout.Controls.Count;
                Invoke(main, "Toolbox_DoubleClick", null, EventArgs.Empty);
                Check(toolboxProject.PrimaryRollout.Controls.Count == controlsBeforeToolbox + 1, "Floating toolbox still inserts designer controls");
                DragEditorTab(floatingToolbox.TabHost, toolboxPage, toolsRight, true);
                Check(projectTabs.TabPages.Contains(toolboxPage) && toolboxPage.FindForm() == main, "Floating toolbox redocks");
                DragEditorTab(toolTabs, projectPage, outsideTools, true);
                MAXForge.Forms.MAXForgeFloatingEditorForm floatingProject = projectPage.FindForm() as MAXForge.Forms.MAXForgeFloatingEditorForm;
                Check(floatingProject != null && explorer.Visible, "Project Explorer floats with original tree");
                DragEditorTab(rightViews, scriptPage, views.PointToScreen(new Point(-30, 150)), true);
                Form independentScriptWindow = scriptPage.FindForm();
                floatingProject.Close(); Application.DoEvents();
                Check(toolTabs.TabCount == 2 && toolRegion.Panel2Collapsed && projectPage.FindForm() == main, "Closing Project returns sidebar tabs");
                Check(scriptPage.FindForm() == independentScriptWindow && independentScriptWindow != main, "Closing floating Project does not redock floating script");
                Invoke(main, "SetEditorSideBySide", true);
                DragEditorTabToTarget(main, scriptPage, "dockTopLabel");
                Check(views.Orientation == Orientation.Horizontal && leftViews.TabPages.Contains(scriptPage) && views.Panel2.Top > views.Panel1.Top, "Top target stacks MAXScript above Design");
                views.SplitterDistance = Math.Max(60, views.Height / 3);
                int stackedDivider = views.SplitterDistance;
                DragEditorTabToTarget(main, scriptPage, "dockBottomLabel");
                Check(views.Orientation == Orientation.Horizontal && rightViews.TabPages.Contains(scriptPage) && views.SplitterDistance == stackedDivider, "Bottom target swaps stacked views and preserves divider");
                Check(nativeBeforeLayout.Handle == editorHandle, "Stacked docking preserves native editor");
                DragEditorTabToTarget(main, scriptPage, "dockTabsLabel");
                Check(views.Panel2Collapsed && leftViews.TabCount == 2, "Stacked editor panes return to tabs");
                DragEditorTabToTarget(main, scriptPage, "dockTopLabel");
                Check(views.SplitterDistance == stackedDivider, "Stack height restored after tabbed layout");
                Invoke(main, "SetEditorSideBySide", true);
                Check(views.Orientation == Orientation.Vertical && rightViews.TabPages.Contains(scriptPage), "Side-by-side command switches from stacked orientation");
                DragEditorTabToTarget(main, toolboxPage, "dockBottomLabel");
                Check(toolRegion.Orientation == Orientation.Horizontal && projectTabs.TabPages.Contains(toolboxPage), "Toolbox docks below Project");
                DragEditorTabToTarget(main, toolboxPage, "dockTopLabel");
                Check(toolRegion.Orientation == Orientation.Horizontal && toolTabs.TabPages.Contains(toolboxPage), "Toolbox docks above Project");
                DragEditorTab(projectTabs, projectPage, toolRegion.PointToScreen(new Point(toolRegion.Width / 2, toolRegion.Height - 3)), true);
                Check(toolRegion.Orientation == Orientation.Horizontal && projectTabs.TabPages.Contains(projectPage), "Bottom edge supports stacked sidebar docking");
                ((ToolStripMenuItem)Field(main, "toolsLayoutContextItem")).PerformClick();
                Check(toolRegion.Panel2Collapsed && toolTabs.TabCount == 2 && views.Orientation == Orientation.Vertical, "Sidebar stack returns to tabs without changing editor orientation");
                string authored = "-- exact source 😀\r\nrollout fromCode \"From code\" width:320 height:240\r\n(\r\n button added \"Added\" pos:[25,40] width:130 height:28\r\n spinner amount \"Amount\" pos:[25,80] width:100 height:24 range:[0,100,10]\r\n on added pressed do print \"Keep handler\"\r\n)\r\n";
                preview.Text = authored;
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == authored; });
                MAXForgeProject sourceProject = (MAXForgeProject)Field(main, "currentProject");
                Check(sourceProject.PrimaryRollout.Name == "fromCode" && sourceProject.PrimaryRollout.Controls.Count == 2, "Code declarations projected into project");
                MAXForgeControlDefinition added = sourceProject.PrimaryRollout.FindControl("added");
                Check(added.X == 25 && added.Y == 40 && added.Width == 130 && added.Height == 28 && added.Text == "Added", "Literal control layout projected");
                Check(sourceProject.PrimaryRollout.Width == 320 && sourceProject.PrimaryRollout.Height == 240, "Rollout dimensions projected");
                Check(Object.ReferenceEquals(((MAXForge.Designer.MAXForgeRolloutCanvas)Field(main, "rolloutCanvas")).Rollout, sourceProject.PrimaryRollout), "Canvas displays code projection");
                Invoke(main, "RefreshScript"); Invoke(main, "BuildScript", null, EventArgs.Empty);
                Check(preview.Text == authored && loadedSource(main) == authored, "Build and refresh preserve authored source exactly");
                // Exercise visual edits against authored code, including native undo.
                added.X = 72; added.Y = 96; added.Width = 155;
                Invoke(main, "PropertyGrid_PropertyValueChanged", null, null);
                Check(preview.Text.Contains("pos:[72,96] width:155") && preview.Text.Contains("on added pressed do print \"Keep handler\""), "Designer patches layout while preserving handler");
                string movedSource = preview.Text;
                preview.Undo();
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == preview.Text; });
                Check(preview.Text == authored && sourceProject.PrimaryRollout.FindControl("added").X == 25, "Undo designer edit restores source and canvas");
                preview.Redo();
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == preview.Text; });
                Check(preview.Text == movedSource && sourceProject.PrimaryRollout.FindControl("added").X == 72, "Redo designer edit restores source and canvas");
                added = sourceProject.PrimaryRollout.FindControl("added"); added.Name = "visualRename";
                Invoke(main, "PropertyGrid_PropertyValueChanged", null, null);
                Check(preview.Text.Contains("button visualRename") && preview.Text.Contains("on visualRename pressed"), "Designer rename updates declaration and event target");
                ((ListBox)Field(main, "listBoxToolbox")).SelectedItem = "Button";
                Invoke(main, "Toolbox_DoubleClick", null, EventArgs.Empty);
                Check(sourceProject.PrimaryRollout.Controls.Count == 3 && preview.Text.Contains("button button"), "Toolbox insertion adds source declaration");
                Check(preview.Text.Contains("-- exact source") && preview.Text.Contains("print \"Keep handler\""), "Toolbox insertion preserves authored code");
                Invoke(main, "AddRollout", null, EventArgs.Empty);

                Check(sourceProject.Rollouts.Count == 2 && preview.Text.Contains("rollout Rollout"), "Designer rollout creation adds source");
                Invoke(main, "ShowDesigner", null, EventArgs.Empty);
                Invoke(main, "SelectRollout", sourceProject.FindRollout("fromCode"));
                ((PropertyGrid)Field(main, "propertyGrid1")).SelectedObject = sourceProject.FindRollout("fromCode").FindControl("visualRename");
                ((Control)Field(main, "rolloutCanvas")).Focus();
                Invoke(main, "DeleteSelectedControl", null, EventArgs.Empty);
                Check(!preview.Text.Contains("button visualRename") && preview.Text.Contains("-- Handler retained for deleted control:") && preview.Text.Contains("Keep handler"), "Delete control preserves its handler as commented source");
                preview.Text = authored;
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == authored; });
                string incomplete = authored.Substring(0, authored.LastIndexOf(')'));
                preview.Text = incomplete;
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == incomplete; });
                Check(sourceProject.PrimaryRollout.FindControl("added") != null && sourceProject.SourceDocument == incomplete, "Incomplete edit retains last valid canvas and source");
                sourceProject.PrimaryRollout.FindControl("added").Width = 299;
                Invoke(main, "PropertyGrid_PropertyValueChanged", null, null);
                Check(preview.Text == incomplete && sourceProject.PrimaryRollout.FindControl("added").Width == 130, "Incomplete source rejects visual transaction without changing source");
                string sourcePath = Path.Combine(Path.GetTempPath(), "MAXForge-source-" + Guid.NewGuid().ToString("N") + ".maxforge");
                try
                {
                    Invoke(main, "WriteProjectFile", sourceProject, sourcePath);
                    MAXForgeProject reopened = (MAXForgeProject)Invoke(main, "ReadProjectFile", sourcePath);
                    Check(reopened.SourceDocument == incomplete, "Version 2 preserves incomplete Unicode source and CRLF");
                    Check(reopened.Clone().SourceDocument == incomplete, "Project clone preserves source document");
                    Invoke(main, "LoadProjectIntoWorkspace", reopened, sourcePath);
                    Check(!preview.ReadOnly && preview.Text == incomplete, "Reopened source stays editable");
                }
                finally { if (File.Exists(sourcePath)) File.Delete(sourcePath); }
                preview.Text = authored.Replace("button added", "button renamed");
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == preview.Text; });
                sourceProject = (MAXForgeProject)Field(main, "currentProject");
                Check(sourceProject.PrimaryRollout.FindControl("renamed") != null && sourceProject.PrimaryRollout.FindControl("added") == null, "Code rename reconciles controls");
                preview.Text = "-- no rollout declarations\r\n";
                WaitFor(delegate { return preview.LatestAnalysis != null && preview.LatestAnalysis.Tree.Source.Text == preview.Text; });
                Check(sourceProject.Rollouts.Count == 0, "Deleted declarations remove preview rollouts");
                typeof(MainForm).GetField("projectModified", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(main, false);
                main.Close();
            }
            XmlSerializer serializer = new XmlSerializer(typeof(MAXForgeSettings));
            TestWorkspacePresets();
            Console.WriteLine("Workspace and source checks complete; checking control previews.");
            TestControlPreviews();
            using (StringReader reader = new StringReader("<MAXForgeSettings><EditorFontSize>12</EditorFontSize></MAXForgeSettings>"))
            {
                MAXForgeSettings settings = (MAXForgeSettings)serializer.Deserialize(reader);
                Check(settings.ShowFoldingMargin && settings.EnableAutocomplete && settings.EnableBracketMatching, "Old settings retain defaults");
            }
            Console.WriteLine("PASS: " + assertions + " editor assertions; " + (IntPtr.Size * 8) + "-bit process.");
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

    private static void TestWorkspacePresets()
    {
        MAXForgeSettings saved = new MAXForgeSettings();
        using (MainForm main = new MainForm())
        {
            typeof(MainForm).GetField("settings", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(main, saved);
            main.ShowInTaskbar = false; main.Opacity = 0; main.Show();
            Application.DoEvents();
            MAXForgeProject workspaceProject = new MAXForgeProject();
            workspaceProject.AddRollout(new MAXForgeRollout());
            Invoke(main, "LoadProjectIntoWorkspace", workspaceProject, null);
            Invoke(main, "ShowScript", null, EventArgs.Empty);
            MAXForgeCodeEditor workspaceEditor = (MAXForgeCodeEditor)Field(main, "richTextBoxScript");
            string workspaceSource = workspaceEditor.Text;
            IntPtr workspaceEditorHandle = ((Scintilla)Field(workspaceEditor, "engine")).Handle;
            TabPage design = (TabPage)Field(main, "tabPageDesigner");
            TabPage script = (TabPage)Field(main, "tabPageScript");
            TabPage toolbox = (TabPage)Field(main, "tabPageToolbox");
            TabPage project = (TabPage)Field(main, "tabPageProject");
            SplitContainer tools = (SplitContainer)Field(main, "splitContainerTools");
            SplitContainer editors = (SplitContainer)Field(main, "splitContainerViews");
            Invoke(main, "ArrangeDockViews", true, script, script, Orientation.Vertical);
            Invoke(main, "ArrangeDockViews", true, project, project, Orientation.Horizontal);
            editors.SplitterDistance = editors.Width / 3;
            tools.SplitterDistance = tools.Height / 3;
            MAXForgeWorkspace docked = (MAXForgeWorkspace)Invoke(main, "CaptureWorkspace", "Code and Design");
            saved.Workspaces.Add(docked); saved.StartupWorkspace = docked.Name;
            MAXForgeSettings cloned = saved.Clone();
            cloned.Workspaces[0].Tools.Mode = 0;
            Check(saved.Workspaces[0].Tools.Mode == 2, "Settings clone isolates nested workspace snapshots");
            MAXForgeSettings copied = new MAXForgeSettings(); copied.CopyFrom(saved);
            copied.Workspaces[0].Editors.Mode = 0;
            Check(saved.Workspaces[0].Editors.Mode == 1, "Options settings copy preserves independent presets");
            XmlSerializer serializer = new XmlSerializer(typeof(MAXForgeSettings));
            using (StringWriter writer = new StringWriter())
            {
                serializer.Serialize(writer, saved);
                using (StringReader reader = new StringReader(writer.ToString())) saved = (MAXForgeSettings)serializer.Deserialize(reader);
            }
            Check(saved.StartupWorkspace == docked.Name && saved.Workspaces[0].Tools.SecondFirst && saved.Workspaces[0].Editors.SecondFirst,
                "Workspace name, startup and pane order survive XML round trip");
            for (int cycle = 0; cycle < 3; cycle++)
            {
                Invoke(main, "RestoreWorkspace", Field(main, "defaultWorkspace"));
                Check(tools.Panel2Collapsed && editors.Panel2Collapsed && main.OwnedForms.Length == 0,
                    "Default restores tabbed groups: tools=" + tools.Panel2Collapsed + ", editors=" + editors.Panel2Collapsed + ", owned=" + main.OwnedForms.Length +
                    ", default=" + (((MAXForgeWorkspace)Field(main, "defaultWorkspace")) == null ? "null" : ((MAXForgeWorkspace)Field(main, "defaultWorkspace")).Editors.Mode.ToString()));
                Invoke(main, "RestoreWorkspace", saved.Workspaces[0]);
                Check(!tools.Panel2Collapsed && tools.Orientation == Orientation.Horizontal &&
                    ((TabControl)Field(main, "tabControlLeft")).TabPages[0] == project, "Preset restores reversed top/bottom Toolbox/Project");
                Check(!editors.Panel2Collapsed && editors.Orientation == Orientation.Vertical &&
                    ((TabControl)Field(main, "tabControlEditor")).TabPages[0] == script, "Preset restores reversed side-by-side editor group");
                Check(Math.Abs(editors.SplitterDistance - editors.Width / 3) <= 1 && Math.Abs(tools.SplitterDistance - tools.Height / 3) <= 1,
                    "Preset restores proportional dividers");
            }
            foreach (TabPage page in new[] { design, script, toolbox, project })
                Invoke(main, "FloatWorkspacePage", page, new Rectangle(100, 100, 400, 350));
            MAXForgeWorkspace floating = (MAXForgeWorkspace)Invoke(main, "CaptureWorkspace", "Floating");
            Invoke(main, "RestoreWorkspace", Field(main, "defaultWorkspace"));
            Invoke(main, "RestoreWorkspace", floating);
            Check(main.OwnedForms.Length == 4 && design.FindForm() != main && project.FindForm() != main,
                "Preset restores all four live floating views");
            Check(design.FindForm().Bounds == floating.Editors.FirstBounds, "Preset restores floating window bounds");
            floating.Editors.FirstBounds = new Rectangle(-30000, -30000, 10000, 10000);
            Invoke(main, "RestoreWorkspace", floating);
            Check(Screen.FromControl(design).WorkingArea.Contains(design.FindForm().Bounds), "Offscreen floating preset is clamped to an available monitor");
            Invoke(main, "RestoreWorkspace", Field(main, "defaultWorkspace"));
            Check(main.OwnedForms.Length == 0, "Returning to Default closes empty floating windows");
            Check(workspaceEditor.Text == workspaceSource && ((Scintilla)Field(workspaceEditor, "engine")).Handle == workspaceEditorHandle,
                "Workspace restores preserve source and the existing native editor");
            // This fixture owns an unsaved generated project. Source preservation
            // was checked above; do not block automated cleanup on a Save dialog.
            typeof(MainForm).GetField("projectModified", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(main, false);
            main.Close();
        }
        using (MainForm restarted = new MainForm())
        {
            typeof(MainForm).GetField("settings", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(restarted, saved);
            restarted.ShowInTaskbar = false; restarted.Opacity = 0; restarted.Show();
            Application.DoEvents();
            Check(!((SplitContainer)Field(restarted, "splitContainerViews")).Panel2Collapsed &&
                ((SplitContainer)Field(restarted, "splitContainerTools")).Orientation == Orientation.Horizontal,
                "Shown restores the chosen startup preset from deserialized settings");
            Check(((ToolStripDropDownButton)Field(restarted, "workspaceDropDown")).Text.Contains(saved.StartupWorkspace), "Startup preset appears in toolbar selector");
            typeof(MainForm).GetField("projectModified", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(restarted, false);
            restarted.Close();
        }
    }

    private static void TestControlPreviews()
    {
        TestTransparentButtonBackgrounds();
        TestDesignerGrouping();
        using (Form host = new Form())
        using (MAXForge.Designer.MAXForgeRolloutCanvas canvas = new MAXForge.Designer.MAXForgeRolloutCanvas())
        {
            host.ShowInTaskbar = false; host.Opacity = 0; host.ClientSize = new Size(760, 650);
            canvas.Dock = DockStyle.Fill; canvas.ShowGrid = false; host.Controls.Add(canvas); host.Show();
            MAXForgeRollout rollout = new MAXForgeRollout { Width = 620, Height = 490, Title = "Control reference preview" };
            string[] kinds = { "button", "edittext", "spinner", "checkbox", "radiobuttons", "slider", "colorpicker", "materialbutton", "mapbutton", "dropdownlist", "combobox", "listbox", "groupbox" };
            for (int i = 0; i < kinds.Length; i++)
            {
                MAXForgeControlDefinition item = new MAXForgeControlDefinition { Name = "preview" + i, ControlType = kinds[i], Text = kinds[i],
                    X = 16 + (i % 3) * 200, Y = 16 + (i / 3) * 90, Width = 180, Height = 48 };
                if (kinds[i] == "radiobuttons") { item.Labels = "#(\"Small\", \"Large\")"; item.SetProperty("default", "2"); }
                if (kinds[i] == "combobox" || kinds[i] == "listbox" || kinds[i] == "dropdownlist") { item.Items = "#(\"Alpha\", \"Beta\")"; item.Height = 3; }
                if (kinds[i] == "edittext") item.SetProperty("text", "\"Contents\"");
                rollout.AddControl(item);
            }
            canvas.Rollout = rollout; Application.DoEvents();
            // Simulate the translated partial repaint used for transparent children.
            // Grid painting must not expand Windows' incoming invalidation clip.
            using (Bitmap clipped = new Bitmap(96, 96))
            using (Graphics graphics = Graphics.FromImage(clipped))
            {
                graphics.Clear(Color.Magenta);
                graphics.TranslateTransform(-8, -8);
                graphics.SetClip(new Rectangle(24, 24, 16, 16));
                Invoke(canvas, "DrawRolloutGrid", graphics, new Rectangle(0, 0, 96, 96), 8);
                bool outsideUntouched = true;
                int gridPixels = 0;
                for (int y = 0; y < 96; y++)
                    for (int x = 0; x < 96; x++)
                    {
                        bool changed = clipped.GetPixel(x, y).ToArgb() != Color.Magenta.ToArgb();
                        if (x >= 16 && x < 32 && y >= 16 && y < 32) { if (changed) gridPixels++; }
                        else if (changed) outsideUntouched = false;
                    }
                Check(outsideUntouched && gridPixels > 0, "Grid respects translated partial repaint clip");
            }
            foreach (MAXForgeControlDefinition item in rollout.Controls)
            {
                using (MAXForge.Designer.MAXForgeDesignerControl visual = new MAXForge.Designer.MAXForgeDesignerControl())
                {
                    visual.Definition = item; visual.Size = new Size(180, 80);
                    Control actual = (Control)Field(visual, "previewControl");
                    if (item.ControlType == "radiobuttons")
                        Check(actual.Controls.Count == 2 && actual.Controls[0].Text == "Small" && ((RadioButton)actual.Controls[1]).Checked, "Radio preview uses literal labels and default state");
                    if (item.ControlType == "materialbutton" || item.ControlType == "mapbutton") Check(actual.Text == item.Text, "Object button preserves actual caption");
                    if (item.ControlType == "edittext")
                        Check(actual.Controls["caption"].Text == "edittext" && actual.Controls["field"].Text == "Contents", "Edittext separates caption and text");
                    if (item.ControlType == "spinner")
                        Check(((NumericUpDown)actual.Controls["field"]).Value == 0 && ((NumericUpDown)actual.Controls["field"]).DecimalPlaces == 1, "Spinner defaults to float zero");
                    if (item.ControlType == "slider")
                        Check(((TrackBar)actual.Controls["field"]).Value == 0 && ((TrackBar)actual.Controls["field"]).TickStyle != TickStyle.None, "Slider defaults to zero with ticks");
                    if (item.ControlType == "combobox") Check(actual.Controls["field"].Controls.Count == 2, "Combobox has edit field and permanently visible list");
                    if (item.ControlType == "listbox") Check(MAXForge.Designer.MAXForgeDesignerControl.SourceHeight(item, MAXForge.Designer.MAXForgeDesignerControl.PreviewHeight(item)) == 3, "List height rows survive canvas conversion");
                    if (item.ControlType == "groupbox") Check(actual.BackColor.A == 255 && actual.BackColor == MAXForge.Controls.MAXForgePalette.PanelBackground, "Group box has solid graphite fill");
                }
            }
            canvas.ShowGrid = true;
            canvas.Invalidate(true); canvas.Update(); Application.DoEvents();
            using (Bitmap bitmap = new Bitmap(canvas.Width, canvas.Height))
            {
                canvas.DrawToBitmap(bitmap, canvas.ClientRectangle);
                bitmap.Save(Path.Combine(Path.GetTempPath(), "MAXForge-control-preview-" + (IntPtr.Size * 8) + ".png"));
            }
            host.Close();
        }
    }
    private static void TestDesignerGrouping()
    {
        using (Form host = new Form())
        using (MAXForge.Designer.MAXForgeRolloutCanvas canvas = new MAXForge.Designer.MAXForgeRolloutCanvas())
        {
            host.ShowInTaskbar = false; host.Opacity = 0; host.ClientSize = new Size(700, 500);
            canvas.Dock = DockStyle.Fill; canvas.SnapToGrid = false; host.Controls.Add(canvas); host.Show();
            MAXForgeRollout model = new MAXForgeRollout { Width = 600, Height = 400 };
            MAXForgeControlDefinition frame = new MAXForgeControlDefinition { Name = "frame", ControlType = "groupbox", X = 20, Y = 20, Width = 220, Height = 180 };
            MAXForgeControlDefinition child = new MAXForgeControlDefinition { Name = "child", X = 40, Y = 60, Width = 80, Height = 24 };
            MAXForgeControlDefinition outsider = new MAXForgeControlDefinition { Name = "outside", X = 300, Y = 60, Width = 80, Height = 24 };
            model.AddControl(frame); model.AddControl(child); model.AddControl(outsider); canvas.Rollout = model;
            Check(MAXForge.Designer.MAXForgeRolloutCanvas.FindContainingGroup(model, child) == frame, "Control inside group frame is attached");
            IDictionary<Guid, MAXForge.Designer.MAXForgeDesignerControl> visuals = (IDictionary<Guid, MAXForge.Designer.MAXForgeDesignerControl>)Field(canvas, "visualControls");
            MAXForge.Designer.MAXForgeDesignerControl visual = visuals[frame.Id];
            Rectangle dirty = Rectangle.Empty;
            visual.Parent.Invalidated += delegate(object sender, InvalidateEventArgs e) { dirty = dirty.IsEmpty ? e.InvalidRect : Rectangle.Union(dirty, e.InvalidRect); };
            Rectangle oldBounds = visual.Bounds;
            Invoke(visual, "Surface_MouseDown", visual, new MouseEventArgs(MouseButtons.Left, 1, 2, 2, 0));
            Invoke(visual, "ApplyUserBounds", new Rectangle(oldBounds.X + 30, oldBounds.Y + 20, oldBounds.Width, oldBounds.Height));
            Invoke(visual, "EndInteraction");
            Check(child.X == 70 && child.Y == 80 && outsider.X == 300, "Moving group carries its children only");
            Check(dirty.Contains(oldBounds) && dirty.Contains(visual.Bounds), "Dragging invalidates old and new parent regions");
            Check(visual.Parent.Controls.GetChildIndex(visual) > visual.Parent.Controls.GetChildIndex(visuals[child.Id]), "Selected solid group stays behind children");
            child.X = 400;
            Check(MAXForge.Designer.MAXForgeRolloutCanvas.FindContainingGroup(model, child) == null, "Moving outside frame detaches child");
            child.X = 80;
            MAXForgeControlDefinition inner = new MAXForgeControlDefinition { Name = "inner", ControlType = "groupbox", X = 60, Y = 60, Width = 140, Height = 100 };
            model.AddControl(inner);
            Check(MAXForge.Designer.MAXForgeRolloutCanvas.FindContainingGroup(model, child) == inner &&
                MAXForge.Designer.MAXForgeRolloutCanvas.FindContainingGroup(model, inner) == frame, "Smallest containing frame defines nested designer groups");
            host.Close();
        }
    }
    private static void TestTransparentButtonBackgrounds()
    {
        using (Form host = new Form())
        using (Panel parent = new Panel())
        {
            host.ShowInTaskbar = false; host.Opacity = 0;
            parent.BackColor = Color.FromArgb(31, 87, 123);
            parent.Dock = DockStyle.Fill; host.Controls.Add(parent); host.Show();
            foreach (ButtonBase control in new ButtonBase[] { new MAXForgeCheckBox(), new MAXForgeRadioButton() })
            using (control)
            {
                control.AutoSize = false; control.Size = new Size(160, 32);
                control.Text = "Choice"; control.BackColor = Color.Transparent;
                parent.Controls.Add(control); control.CreateControl();
                using (Bitmap bitmap = new Bitmap(control.Width, control.Height))
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Seed the target with unrelated pixels as happens when a
                    // buffered surface is reused after moving another control.
                    graphics.Clear(Color.Magenta);
                    IntPtr dc = graphics.GetHdc();
                    try { SendMessage(control.Handle, 0x0318, dc, new IntPtr(0x0C)); } // WM_PRINTCLIENT, CLIENT | ERASEBKGND
                    finally { graphics.ReleaseHdc(dc); }
                    Check(bitmap.GetPixel(150, 28).ToArgb() == parent.BackColor.ToArgb(),
                        control.GetType().Name + " native painting replaces stale pixels with parent background");
                }
                parent.Controls.Remove(control);
            }
            host.Close();
        }
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr window, int index);
    private static void SendMouse(Control host, int message, Point point, bool pressed)
    {
        int packed = (point.X & 0xffff) | ((point.Y & 0xffff) << 16);
        SendMessage(host.Handle, message, new IntPtr(pressed ? 1 : 0), new IntPtr(packed));
    }
    private static void DragEditorTabToTarget(MainForm main, TabPage page, string targetName)
    {
        TabControl host = (TabControl)page.Parent;
        DragEditorTab(host, page, main.PointToScreen(new Point(-30, 200)), false);
        SplitContainer region = (SplitContainer)Invoke(main, "DockWorkspace", page);
        Point point;
        if (targetName == "dockTabsLabel")
        {
            TabControl first = (TabControl)Invoke(main, "DockFirstHost", page);
            TabControl second = (TabControl)Invoke(main, "DockSecondHost", page);
            TabControl other = host == first ? second : first;
            point = other.PointToScreen(new Point(other.Width / 2, 12));
        }
        else point = region.PointToScreen(new Point(region.Width / 2, targetName == "dockTopLabel" ? 2 : region.Height - 2));
        SendMouse(host, 0x0200, host.PointToClient(point), true);
        SendMouse(host, 0x0202, host.PointToClient(point), false);
        Application.DoEvents();
    }
    private static void DragEditorTab(TabControl host, TabPage page, Point destination, bool release)
    {
        Rectangle tab = host.GetTabRect(host.TabPages.IndexOf(page));
        Point origin = new Point(tab.Left + tab.Width / 2, tab.Top + tab.Height / 2);
        SendMouse(host, 0x0201, origin, true);
        Point local = host.PointToClient(destination);
        SendMouse(host, 0x0200, local, true);
        if (release) SendMouse(host, 0x0202, host.PointToClient(destination), false);
        Application.DoEvents();
        // Showing a window can queue a native mouse-move at the real desktop
        // cursor. These tests supply synthetic coordinates without moving that
        // cursor, so finish an open gesture at its explicit test destination.
        if (!release) SendMouse(host, 0x0200, host.PointToClient(destination), true);
    }
    private static object Field(object target, string name)
    { return target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target); }
    private static string loadedSource(MainForm main) { return ((MAXForgeProject)Field(main, "currentProject")).SourceDocument; }
    private static object Invoke(object target, string name, params object[] arguments)
    { return target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Invoke(target, arguments); }
}
