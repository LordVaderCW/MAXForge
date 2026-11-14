using System;
using System.IO;
using System.Text;
using System.Reflection;
using System.Threading;
using System.Drawing;
using System.Windows.Forms;
using MAXForge;
using MAXForge.Core;
using MAXForge.Compiler;
using MAXForge.Controls;
using MaxForge.Language;

internal static class NWMaxFeatureTests
{
    private static int checks;
    private static void Check(bool condition, string message)
    { checks++; if (!condition) throw new InvalidOperationException(message); }
    private static object Call(object target, string method, params object[] args)
    { return typeof(MainForm).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static).Invoke(target, args); }
    private static object Field(object target, string name)
    { return target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target); }
    private static void Valid(SyntaxTree tree)
    { foreach (LanguageDiagnostic d in tree.Diagnostics) Check(d.Severity != LanguageDiagnosticSeverity.Error, d.Message + " at " + d.Position.Line); }
    private static SyntaxTree Parse(string text) { return MaxScriptParser.Parse(new SourceText(text, "fixture.ms")); }
    private static int Nodes(SyntaxNode node, SyntaxKind kind)
    { int count = node.Kind == kind ? 1 : 0; foreach (SyntaxNode child in node.Children) count += Nodes(child, kind); return count; }
    private static void Wait(MAXForgeCodeEditor editor)
    {
        DateTime end = DateTime.UtcNow.AddSeconds(8);
        while (editor.LatestAnalysis == null || editor.LatestAnalysis.Tree.Source.Text != editor.Text)
        { Application.DoEvents(); Thread.Sleep(10); if (DateTime.UtcNow > end) throw new TimeoutException("Editor analysis timed out."); }
        Application.DoEvents();
    }
    [STAThread]
    private static int Main()
    {
        try
        {
            string parser = "for i = 1 to 3 do format \"%\" i to:outputStream\nheight = selection.max.z - selection.min.z\nmax select all\n";
            SyntaxTree tree = Parse(parser); Valid(tree);
            Check(Nodes(tree.Root, SyntaxKind.ForExpression) == 1, "Loop boundary lost");
            Check(Nodes(tree.Root, SyntaxKind.NamedArgument) == 2, "Loop to and call to: not distinguished");
            Check(Nodes(tree.Root, SyntaxKind.MaxCommand) == 1, "Member keyword parsed as MAX command");
            Check(tree.Source.Text == parser, "Parser rewrote source");
            tree = Parse("plugin helper live classID:#(1,2) ()\n/* plugin helper commented classID:#(3,4) () */");
            Check(Nodes(tree.Root, SyntaxKind.PluginDefinition) == 1, "Commented plugin counted as a declaration");

            string nested = "plugin helper first classID:#(1,2) (parameters p rollout:ui (v type:#float ui:b)\nrollout ui \"One\" (spinner b \"Value\" pos:[10,20] range:[0,10,1]))\n" +
                "plugin helper second classID:#(3,4) (rollout ui \"Two\" (button b \"Keep\" pos:[10,20]))\n";
            tree = Parse(nested); Valid(tree);
            RolloutSourceProjection projection = RolloutSourceProjection.Create(tree);
            Check(projection.CanApply && projection.Rollouts.Count == 2, "Nested duplicate names not projected");
            MAXForgeProject before = new MAXForgeProject { SourceDocument = nested };
            foreach (MAXForgeRollout r in projection.Rollouts) before.AddRollout(r);
            MAXForgeProject after = MAXForgeSourceSynchronizer.Snapshot(before);
            after.Rollouts[0].Controls[0].X = 65;
            string edited = MAXForgeSourceSynchronizer.Update(tree, before, after);
            Check(edited == nested.Replace("spinner b \"Value\" pos:[10,20]", "spinner b \"Value\" pos:[65,20]"), "Nested layout edit touched unrelated source or binding");
            after.Rollouts[0].Controls[0].Name = "renamed";
            bool rejected = false;
            try { MAXForgeSourceSynchronizer.Update(tree, before, after); } catch (InvalidOperationException) { rejected = true; }
            Check(rejected, "Unsafe bound-control rename accepted");

            string hosting = "rollout firstUI \"First\" ()\nrollout secondUI \"Second\" ()\nif ready do (floater = newRolloutFloater title 220 (baseHeight + 80)\naddRollout firstUI floater rolledUp:false\naddRollout secondUI floater)\ncui.RegisterDialogBar floater";
            tree = Parse(hosting); Valid(tree);
            var floaters = FloaterSourceProjection.Find(tree);
            Check(floaters.Count == 1 && floaters[0].Name == "floater", "Conditional floater creation missing");
            floaters[0].WidthExpression = "320";
            string hosted = floaters[0].Apply(hosting);
            Check(hosted == hosting.Replace("title 220", "title (320)"), "Floater edit changed docking or dynamic height");
            var panels = FloaterSourceProjection.FindPanels(tree);
            Check(panels.Count == 2 && panels[0].Rollout == "firstUI" && panels[1].Host == "floater", "Panel call order lost");
            panels[1].RolledUpExpression = "true";
            Check(panels[1].Apply(hosting) == hosting.Replace("addRollout secondUI floater", "addRollout secondUI floater rolledUp:(true)"), "Panel state edit did not preserve source");
            rejected = false; try { floaters[0].Apply(hosting + "\n"); } catch (InvalidOperationException) { rejected = true; }
            Check(rejected, "Stale floater edit accepted");
            MAXForgeRollout controls = new MAXForgeRollout();
            foreach (string type in new[] { "checkbutton", "hyperlink", "bitmap", "multilistbox", "progressbar", "timer" })
            {
                MAXForgeControlDefinition item = new MAXForgeControlDefinition { Name = type + "Test", ControlType = type, Text = "Caption" };
                if (type == "checkbutton") item.SetProperty("checked", "true");
                if (type == "progressbar") item.SetProperty("value", "75");
                if (type == "timer") { item.SetProperty("interval", "1000"); item.SetProperty("active", "false"); }
                controls.AddControl(item);
                using (MAXForge.Designer.MAXForgeDesignerControl visual = new MAXForge.Designer.MAXForgeDesignerControl())
                {
                    visual.Definition = item;
                    Control preview = (Control)Field(visual, "previewControl");
                    Check(!preview.Text.StartsWith("[Unknown:"), "Missing preview for " + type);
                    if (type == "checkbutton") Check(((MAXForgeButton)preview).IsAccent, "Checkbutton state not previewed");
                    if (type == "progressbar") Check(((ProgressBar)preview).Value == 75, "Progress value not previewed");
                }
            }
            string generated = new MAXForgeRolloutGenerator().Generate(controls);
            Valid(Parse(generated));
            Check(generated.Contains("checkbutton checkbuttonTest \"Caption\"") && generated.Contains("hyperlink hyperlinkTest \"Caption\""), "Control captions lost in generation");
            string timerLine = Array.Find(generated.Split('\n'), delegate(string line) { return line.Contains("timer timerTest"); });
            Check(!timerLine.Contains("pos:") && timerLine.Contains("interval:1000"), "Timer generated visual layout");

            ProjectSources sources = new ProjectSources();
            sources.Add("main.ms", "fileIn \"lib/helper.ms\"\ninclude \"lib/other.ms\"\nfileIn (scriptsPath + \"computed.ms\")\n-- fileIn \"ignored.ms\"");
            sources.Add("lib/helper.ms", "-- unicode: \u03bb\r\n"); sources.Add("lib/other.ms", "-- other");
            var links = SourceFileLinks.Find(Parse(sources.ActiveFile.Text), "main.ms");
            Check(links.Count == 3 && links[0].TargetPath == "lib/helper.ms" && links[2].TargetPath == null, "Linked-file discovery guessed or omitted paths");
            rejected = false; try { sources.Add("../outside.ms", ""); } catch (ArgumentException) { rejected = true; }
            Check(rejected, "Escaping project path accepted");
            rejected = false; try { sources.Add("MAIN.MS", ""); } catch (InvalidOperationException) { rejected = true; }
            Check(rejected, "Case-insensitive duplicate source accepted");
            MAXForgeProject project = new MAXForgeProject(); project.RestoreSources(sources);
            sources.Activate("lib/helper.ms");
            MAXForgeProject clone = project.Clone(); clone.SourceDocument = "changed";
            Check(project.SourceDocument == "-- unicode: \u03bb\r\n", "Clone modified original source");
            string path = Path.Combine(Path.GetTempPath(), "MAXForge-sources-" + Guid.NewGuid().ToString("N") + ".maxforge");
            try
            {
                Call(null, "WriteProjectFile", project, path);
                MAXForgeProject restored = (MAXForgeProject)Call(null, "ReadProjectFile", path);
                Check(restored.Sources.Files.Count == 3 && restored.SourceDocument == project.SourceDocument, "Source set round trip lost data");
                Check(restored.Sources.EntryPath == "main.ms" && restored.Sources.ActiveFile.Path == "lib/helper.ms", "Entry/active file lost");
                string xml = File.ReadAllText(path); Check(xml.Contains("formatVersion=\"3\""), "Multi-file project lacks version 3");
                File.WriteAllText(path, xml.Replace("<Sources ", "<Sources future=\"x\" "));
                rejected = false; try { Call(null, "ReadProjectFile", path); } catch (TargetInvocationException error) { rejected = error.InnerException is InvalidDataException; }
                Check(rejected, "Unknown source metadata silently discarded");
            }
            finally { if (File.Exists(path)) File.Delete(path); }

            using (MainForm main = new MainForm())
            {
                main.ShowInTaskbar = false; main.Opacity = 0; main.Show();
                project = new MAXForgeProject();
                project.Sources.Add("main.ms", "fileIn \"helper.ms\"\nrollout mainUI \"Main\" (button run \"Run\")");
                project.Sources.Add("helper.ms", "rollout helperUI \"Helper\" (button help \"Help\")");
                Call(main, "LoadProjectIntoWorkspace", project, null);
                MAXForgeCodeEditor editor = (MAXForgeCodeEditor)Field(main, "richTextBoxScript");
                Call(main, "ShowScript", null, EventArgs.Empty); Wait(editor);
                string originalMain = editor.Text;
                editor.ApplySourceChange(originalMain, originalMain + "\n-- main edit"); Wait(editor);
                Call(main, "ActivateSourceFile", "helper.ms"); Wait(editor);
                string originalHelper = editor.Text;
                editor.ApplySourceChange(originalHelper, originalHelper + "\n-- helper edit"); Wait(editor);
                Call(main, "ActivateSourceFile", "main.ms"); Wait(editor);
                Check(editor.Text.EndsWith("-- main edit"), "File switching lost main edit");
                Check(project.PrimaryRollout.Name == "mainUI", "Designer retained another document's rollout");
                editor.Undo(); Wait(editor);
                Check(editor.Text == originalMain, "Undo history crossed files or was cleared");
                Check(project.Sources.Find("helper.ms").Text.EndsWith("-- helper edit"), "Undo altered inactive document");
                ToolStrip related = (ToolStrip)Field(editor, "relatedFiles");
                Check(related.Visible && related.Items.Count == 2, "Related-file row missing");
                ((ToolStripButton)related.Items[1]).PerformClick(); Wait(editor);
                Check(project.Sources.ActiveFile.Path == "helper.ms", "Related-file click did not switch document");
                editor.Undo(); Wait(editor); Check(editor.Text == originalHelper, "Helper undo history was not preserved");
                Call(main, "ActivateSourceFile", "main.ms"); Wait(editor);
                string beforeHost = editor.Text;
                editor.ApplySourceChange(beforeHost, beforeHost + "\nf = newRolloutFloater \"Tools\" 220 400\naddRollout mainUI f"); Wait(editor);
                TreeView explorer = (TreeView)Field(main, "treeViewProject");
                TreeNode hostNode = null;
                foreach (TreeNode node in explorer.Nodes[0].Nodes) if (node.Tag is FloaterSourceDefinition) hostNode = node;
                Check(hostNode != null, "Floater missing from Project Explorer");
                explorer.SelectedNode = hostNode;
                PropertyGrid properties = (PropertyGrid)Field(main, "propertyGrid1");
                ((FloaterSourceDefinition)properties.SelectedObject).WidthExpression = "340";
                Call(main, "PropertyGrid_PropertyValueChanged", null, null); Wait(editor);
                Check(editor.Text.Contains("\"Tools\" (340) 400") && properties.SelectedObject is FloaterSourceDefinition, "Floater property-grid edit failed");
                editor.Undo(); Wait(editor);
                Check(editor.Text.Contains("\"Tools\" 220 400"), "Floater property edit not undoable");
                using (Bitmap bitmap = new Bitmap(main.Width, main.Height))
                { main.DrawToBitmap(bitmap, new Rectangle(Point.Empty, main.Size)); bitmap.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "multi-file-project.png")); }
                typeof(MainForm).GetField("projectModified", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(main, false);
                main.Close();
            }
            Console.WriteLine("PASS: " + checks + " NWMax feature checks."); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
