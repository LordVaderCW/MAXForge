using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using MAXForge;
using MAXForge.Core;
using MAXForge.Compiler;
using MAXForge.Controls;
using MAXForge.Designer;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;

internal static class EventHandlerTests
{
    private static int checks;
    private static int waitCount;
    private static void Check(bool value, string message) { if (!value) throw new Exception(message); checks++; }
    private static object Field(object value, string name) { return value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value); }
    private static object Call(object value, string name, params object[] args) { return value.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Invoke(value, args); }
    private static void Wait(Func<bool> ready)
    { int stage = ++waitCount; DateTime end = DateTime.UtcNow.AddSeconds(15); while (!ready()) { Application.DoEvents(); Thread.Sleep(10); if (DateTime.UtcNow > end) throw new TimeoutException("Event UI wait " + stage); } Application.DoEvents(); }
    private static ApiSymbol Template(string type, string name)
    { foreach (ApiSymbol item in BuiltInApiCatalog.Load().FindByName(name)) if (item.Owner == type) return item; return null; }
    private static void Reject(string name, Action action)
    { try { action(); } catch (InvalidOperationException) { checks++; return; } throw new Exception("Unsafe edit was accepted: " + name); }
    private static PropertyDescriptor Row(PropertyGrid grid, string name)
    { return grid.SelectedObject == null ? null : TypeDescriptor.GetProperties(grid.SelectedObject)[name]; }
    private static void SelectRow(PropertyGrid grid, string name)
    {
        GridItem root = grid.SelectedGridItem;
        while (root.Parent != null) root = root.Parent;
        foreach (GridItem item in root.GridItems) if (item.PropertyDescriptor != null && item.PropertyDescriptor.Name == name) { grid.SelectedGridItem = item; return; }
        throw new Exception("Missing event row " + name);
    }
    [STAThread]
    private static int Main()
    {
        try
        {
            Control.CheckForIllegalCrossThreadCalls = true;
            SourceSpan span;
            foreach (ApiSearchResult result in BuiltInApiCatalog.Load().Search("", ApiSymbolKind.Event, null))
            {
                ApiSymbol item = result.Symbol;
                string source = item.Owner == "rollout" ? "rollout r \"Test\" (\n) --tail" : "rollout r \"Test\" (\n    " + item.Owner + " c\n) --tail";
                string target = item.Owner == "rollout" ? "r" : "c";
                string after = MAXForgeEventEditor.OpenOrCreate(source, "r", "", target, item.Name, item, out span);
                Check(after.EndsWith(") --tail") && after.Substring(span.Start, span.Length).StartsWith("on " + target + " " + item.Name), "Invalid event template " + item.Id);
                Check(MAXForgeEventEditor.OpenOrCreate(after, "r", "", target, item.Name.ToUpperInvariant(), null, out span) == after, "Duplicate handler created");
            }
            string fixture = "--header\r\nrollout r \"Test\"\r\n(\r\n button b \"Go\"\r\n checkbox c \"Check\"\r\n on b pressed do (print \"keep\")\r\n)\r\n--tail";
            string added = MAXForgeEventEditor.OpenOrCreate(fixture, "r", "", "c", "changed", Template("checkbox", "changed"), out span);
            Check(added.Contains("on c changed state do") && added.Contains("on b pressed do (print \"keep\")"), "Parameter/source preservation");
            Check(!added.Replace("\r\n", "").Contains("\n"), "Line endings changed");
            Check(MAXForgeEventEditor.OpenOrCreate(fixture, "r", "", "b", "pressed", null, out span) == fixture, "Existing source changed");
            Check(fixture.Substring(span.Start, span.Length) == "on b pressed do (print \"keep\")", "Wrong existing handler span");
            string nested = "macroScript m category:\"Test\" (rollout r \"Test\" (button b))\nrollout r \"Other\" (button b)";
            string owned = MAXForgeEventEditor.OpenOrCreate(nested, "r", "MacroScriptDefinition:m", "b", "pressed", Template("button", "pressed"), out span);
            Check(owned.EndsWith("rollout r \"Other\" (button b)") && span.Start < owned.IndexOf("Other"), "Owner isolation");
            string groups = "rollout r \"Test\" (group \"G\" (button b\non b pressed do undefined))";
            Check(MAXForgeEventEditor.OpenOrCreate(groups, "r", "", "b", "pressed", null, out span) == groups, "Grouped handler not found");
            Reject("malformed", delegate { MAXForgeEventEditor.OpenOrCreate(fixture + "\n(", "r", "", "c", "changed", Template("checkbox", "changed"), out span); });
            Reject("wrong control", delegate { MAXForgeEventEditor.OpenOrCreate(fixture, "r", "", "c", "pressed", Template("button", "pressed"), out span); });
            Reject("duplicates", delegate { MAXForgeEventEditor.OpenOrCreate("rollout r \"\" (button b\non b pressed do 1\non b pressed do 2)", "r", "", "b", "pressed", null, out span); });
            Reject("duplicate rollout", delegate { MAXForgeEventEditor.OpenOrCreate(fixture + "\nrollout r \"Duplicate\" ()", "r", "", "c", "changed", Template("checkbox", "changed"), out span); });
            using (MainForm main = new MainForm())
            {
                main.ShowInTaskbar = false; main.Opacity = 0; main.Size = new Size(1300, 850); main.Show();
                try
                {
                    MAXForgeProject project = new MAXForgeProject(); project.Sources.Add("events.ms", fixture);
                    Call(main, "LoadProjectIntoWorkspace", project, null);
                    MAXForgeRolloutCanvas canvas = (MAXForgeRolloutCanvas)Field(main, "rolloutCanvas");
                    MAXForgeCodeEditor editor = (MAXForgeCodeEditor)Field(main, "richTextBoxScript");
                    PropertyGrid grid = (PropertyGrid)Field(main, "propertyGridEvents");
                    Button edit = (Button)Field(main, "buttonEditEvent");
                    Wait(delegate { return canvas.Rollout != null && Field(main, "eventCatalog") != null; });
                    canvas.SelectControl(canvas.Rollout.FindControl("c").Id);
                    Wait(delegate { return Row(grid, "changed") != null; });
                    Check(Row(grid, "pressed") == null && (string)Row(grid, "changed").GetValue(grid.SelectedObject) == "Not implemented", "Wrong control event list");
                    SelectRow(grid, "changed"); edit.PerformClick();
                    Wait(delegate { return Row(grid, "changed") != null && (string)Row(grid, "changed").GetValue(grid.SelectedObject) == "Defined"; });
                    Check(editor.Text.Contains("on c changed state do"), "UI did not create handler");
                    Check(grid.SelectedGridItem.PropertyDescriptor.Name == "changed" && edit.Text == "Edit Handler", "Created event selection lost after analysis");
                    object engine = Field(editor, "engine");
                    Check(((string)engine.GetType().GetProperty("SelectedText").GetValue(engine, null)).StartsWith("on c changed state do"), "New handler not selected");
                    string once = editor.Text;
                    SelectRow(grid, "changed"); edit.PerformClick();
                    Check(editor.Text == once, "UI created a duplicate handler");
                    engine.GetType().GetMethod("Undo").Invoke(engine, null);
                    Wait(delegate { return editor.Text == fixture && Row(grid, "changed") != null && (string)Row(grid, "changed").GetValue(grid.SelectedObject) == "Not implemented"; });
                    Check(project.SourceDocument == fixture, "Undo did not preserve project source");
                    canvas.SelectControl(canvas.Rollout.FindControl("b").Id);
                    Wait(delegate { return Row(grid, "pressed") != null; });
                    SelectRow(grid, "pressed"); edit.PerformClick();
                    Check((string)engine.GetType().GetProperty("SelectedText").GetValue(engine, null) == "on b pressed do (print \"keep\")", "Existing handler not selected");
                    canvas.ClearSelection();
                    Wait(delegate { return Row(grid, "oktoclose") != null; });
                    SelectRow(grid, "oktoclose"); edit.PerformClick();
                    Wait(delegate { return Row(grid, "oktoclose") != null && (string)Row(grid, "oktoclose").GetValue(grid.SelectedObject) == "Defined"; });
                    Check(editor.Text.Contains("        true"), "oktoclose must allow closing by default");
                    Check(grid.SelectedGridItem.PropertyDescriptor.Name == "oktoclose" && edit.Text == "Edit Handler", "Rollout event selection or status lost after analysis");
                    string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "events-roundtrip.maxforge");
                    Call(main, "WriteProjectFile", project, path);
                    MAXForgeProject reopened = (MAXForgeProject)Call(main, "ReadProjectFile", path);
                    Check(reopened.SourceDocument == project.SourceDocument, "Save/reopen lost handler source");
                    using (Bitmap image = new Bitmap(main.Width, main.Height)) { main.DrawToBitmap(image, new Rectangle(Point.Empty, main.Size)); image.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "events-panel.png")); }
                    ((PropertyGrid)Field(main, "propertyGrid1")).SelectedObject = null;
                    Check(grid.SelectedObject == null && !edit.Enabled, "Cleared selection retained events");
                }
                finally { typeof(MainForm).GetField("projectModified", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(main, false); main.Close(); }
            }
            Console.WriteLine("PASS: " + checks + " event handler checks"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
