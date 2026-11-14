using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using MAXForge;
using MAXForge.Controls;
using MAXForge.Core;
using MAXForge.Designer;
using MaxForge.Language;

internal static class FloaterPreviewTests
{
    private static int checks;
    private static void Check(bool condition, string message)
    { if (!condition) throw new Exception(message); checks++; }
    private static object Field(object value, string name)
    { return value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value); }
    private static object Call(object value, string name, params object[] args)
    { return value.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(value, args); }
    private static void Wait(Func<bool> condition)
    {
        DateTime limit = DateTime.UtcNow.AddSeconds(30);
        while (!condition()) { Application.DoEvents(); Thread.Sleep(10); if (DateTime.UtcNow > limit) throw new TimeoutException(); }
        Application.DoEvents();
    }
    private static int CountImages(Control control)
    { int count = control is PictureBox ? 1 : 0; foreach (Control child in control.Controls) count += CountImages(child); return count; }
    private static bool HasVersionLabel(Control control)
    { if (control is Label && control.Text == "0.8 b61") return true; foreach (Control child in control.Controls) if (HasVersionLabel(child)) return true; return false; }
    private static Button FindPanelButton(Control control, string name, bool edit)
    {
        ProjectFloaterPanel panel = control.Tag as ProjectFloaterPanel;
        if (panel != null && panel.Name == name && control is Button && (control.Text == "Edit") == edit) return (Button)control;
        foreach (Control child in control.Controls) { Button found = FindPanelButton(child, name, edit); if (found != null) return found; }
        return null;
    }
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            Control.CheckForIllegalCrossThreadCalls = true;
            ProjectSources fixture = new ProjectSources();
            fixture.Add("main.ms", "fileIn \"panels.ms\"\nf = newRolloutFloater \"Tool\" (220) 400\naddRollout a f rolledUp:(true)\naddRollout missing f");
            fixture.Add("panels.ms", "rollout a \"Panel\" (button b \"Go\")");
            ProjectFloaterProjection result = ProjectFloaterProjection.Create(fixture);
            Check(result.Floaters.Count == 1 && result.Floaters[0].Width == 220, "Floater dimension projection");
            Check(result.Floaters[0].Panels[0].Collapsed && result.Floaters[0].Panels[0].SourcePath == "panels.ms", "Linked panel/state projection");
            Check(result.Floaters[0].Panels[1].Diagnostic != null, "Missing panel silently dropped");
            fixture.Add("unrelated.ms", "rollout a \"Wrong panel\" ()");
            Check(ProjectFloaterProjection.Create(fixture).Floaters[0].Panels[0].Rollout.Title == "Panel", "Unlinked source contaminated preview");
            fixture.Find("main.ms").Text += "\nfileIn \"unrelated.ms\"";
            Check(ProjectFloaterProjection.Create(fixture).Floaters[0].Panels[0].Diagnostic.Contains("Ambiguous"), "Ambiguous rollout chosen");
            fixture.Find("main.ms").Text += "\n(";
            Check(ProjectFloaterProjection.Create(fixture).Floaters.Count == 0, "Malformed host projected");

            string path = Path.Combine(args[0], "scripts/NWmax/nwmax.ms");
            LoadedScriptSource loaded = ScriptPackage.Read(path);
            string originalGeneralSource = loaded.Sources.Find("scripts/NWmax/nw_ie_inc/aurora_gui_speedbtns.ms").Text;
            using (MainForm main = new MainForm())
            {
                main.ShowInTaskbar = false; main.Opacity = 0; main.Size = new Size(1420, 1000); main.Show();
                Call(main, "LoadScriptSource", loaded);
                Call(main, "SetEditorSideBySide", true);
                MAXForgeRolloutCanvas canvas = (MAXForgeRolloutCanvas)Field(main, "rolloutCanvas");
                MAXForgeCodeEditor editor = (MAXForgeCodeEditor)Field(main, "richTextBoxScript");
                Wait(delegate { return canvas.FloaterPreview != null; });
                ProjectFloater floater = canvas.FloaterPreview.Floaters[0];
                Check(floater.Title == "NWmax" && floater.Panels.Count == 8, "NWMax floater missing panels");
                string[] names = { "nx_util1", "nx_util2", "nx_util3", "nx_util4", "nx_util5", "ImportRollout", "nx_prefs", "AboutRollout" };
                for (int i = 0; i < names.Length; i++)
                    Check(floater.Panels[i].Name == names[i] && floater.Panels[i].Collapsed == (i < 7) && floater.Panels[i].Rollout != null, "NWMax panel order/collapse/definition: " + names[i]);
                Check(CountImages(canvas) == 1, "Packaged logo not displayed");
                Check(floater.Panels[7].Rollout.FindControl("lbl_ver").Text == "0.8 b61", "Static open-handler text was not projected");
                string source = editor.Text;
                FindPanelButton(canvas, "nx_util1", false).PerformClick();
                Check(!((Button)FindPanelButton(canvas, "nx_util1", false)).Text.StartsWith("▸"), "Panel did not expand");
                Check(editor.Text == source, "Expanding preview changed authored source");
                Control parentButton = canvas.Controls.Find("btn_sel_parent", true)[0];
                Control childButton = canvas.Controls.Find("btn_sel_child", true)[0];
                Check(parentButton.Top == childButton.Top && parentButton.Right <= childButton.Left, "Across layout stacked or overlapped paired buttons");
                Check(parentButton.Width == 68 && parentButton.Height == 18, "Literal dimensions are not 1:1 at 100 percent");
                Check(parentButton.Parent.Controls["btn_make_dummy_helper"].Top - parentButton.Top == 22, "Button row spacing");
                Check(parentButton.Parent.Controls.Find("btn_resetdir", false).Length == 1 &&
                    parentButton.Parent.Controls.Find("box_AuraEmitterCheck", false).Length == 1, "Grouped controls missing");
                typeof(Control).GetMethod("OnMouseDown", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(parentButton,
                    new object[] { new MouseEventArgs(MouseButtons.Right, 1, 3, 3, 0) });
                Check(canvas.SelectedFloaterControl.Name == "btn_sel_parent", "Preview control selection");
                Check(parentButton.ContextMenuStrip.Items[0].Text == "Edit Control" && parentButton.ContextMenuStrip.Items[2].Text == "Edit Code", "Control menu commands missing");
                ToolStripMenuItem handlerMenu = (ToolStripMenuItem)parentButton.ContextMenuStrip.Items[1];
                Check(handlerMenu.Enabled && handlerMenu.DropDownItems.Count > 0, "Existing handlers not offered");
                using (Bitmap image = new Bitmap(main.Width, main.Height))
                { main.DrawToBitmap(image, new Rectangle(Point.Empty, main.Size)); image.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "nwmax-layout-ui.png")); }
                ((ToolStripMenuItem)handlerMenu.DropDownItems[0]).PerformClick();
                Wait(delegate { return canvas.FloaterPreview == null && canvas.SelectedDefinition != null && canvas.SelectedDefinition.Name == "btn_sel_parent"; });
                object engine = Field(editor, "engine");
                string selectedSource = (string)engine.GetType().GetProperty("SelectedText").GetValue(engine, null);
                Check(selectedSource.StartsWith("on btn_sel_parent", StringComparison.OrdinalIgnoreCase), "Handler navigation did not highlight source span");
                PropertyGrid events = (PropertyGrid)Field(main, "propertyGridEvents");
                Wait(delegate { return events.SelectedObject != null && System.ComponentModel.TypeDescriptor.GetProperties(events.SelectedObject)["pressed"] != null; });
                Check((string)System.ComponentModel.TypeDescriptor.GetProperties(events.SelectedObject)["pressed"].GetValue(events.SelectedObject) == "Defined", "Linked NWMax handler missing in Events");
                GridItem eventRoot = events.SelectedGridItem;
                while (eventRoot.Parent != null) eventRoot = eventRoot.Parent;
                foreach (GridItem row in eventRoot.GridItems)
                    if (row.PropertyDescriptor != null && row.PropertyDescriptor.Name == "rightclick") events.SelectedGridItem = row;
                ((Button)Field(main, "buttonEditEvent")).PerformClick();
                Wait(delegate { return editor.Text.Contains("on btn_sel_parent rightclick do") && events.SelectedObject != null; });
                MAXForgeProject eventProject = (MAXForgeProject)Field(main, "currentProject");
                Check(eventProject.Sources.ActiveFile.Path.EndsWith("aurora_gui_speedbtns.ms") && eventProject.Sources.Find("scripts/NWmax/nwmax.ms").Text == source, "Handler edit changed the wrong project file");
                engine.GetType().GetMethod("Undo").Invoke(engine, null);
                Wait(delegate { return editor.Text == originalGeneralSource && events.SelectedObject != null; });
                Check(editor.Text == originalGeneralSource, "Linked handler undo did not restore exact source");
                TabControl designTabs = (TabControl)Field(main, "tabControlDesignDocuments");
                Check(designTabs.TabCount == 2 && designTabs.SelectedTab.Text == "General Utils", "Rollout did not open a separate design tab");
                Panel rolloutPanel = (Panel)Field(canvas, "panelRollout");
                int bottom = 0;
                foreach (MAXForgeControlDefinition item in canvas.Rollout.Controls) bottom = Math.Max(bottom, item.Y + item.Height);
                Check(canvas.Rollout.Height == 68 && rolloutPanel.Height > bottom, "Rollout clipped controls or changed authored height");
                Check(canvas.Rollout.FindControl("btn_sel_parent").Y == canvas.Rollout.FindControl("btn_sel_child").Y, "Editable rollout lost across layout");
                ContextMenuStrip controlMenu = canvas.ContextMenuStrip;
                System.ComponentModel.CancelEventArgs opening = new System.ComponentModel.CancelEventArgs();
                typeof(ContextMenuStrip).GetMethod("OnOpening", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(controlMenu, new object[] { opening });
                Check(!opening.Cancel && controlMenu.Items[0].Text == "Edit Control", "Editable canvas lacks control menu");
                ((ToolStripMenuItem)controlMenu.Items[controlMenu.Items.Count - 1]).PerformClick();
                Wait(delegate { return ((string)engine.GetType().GetProperty("SelectedText").GetValue(engine, null)).StartsWith("button btn_sel_parent"); });
                Check(designTabs.TabCount == 2, "Editing code duplicated the rollout design tab");
                using (Bitmap image = new Bitmap(main.Width, main.Height))
                { main.DrawToBitmap(image, new Rectangle(Point.Empty, main.Size)); image.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "nwmax-editable-rollout.png")); }
                designTabs.SelectedIndex = 0;
                Wait(delegate { return canvas.FloaterPreview != null; });
                Check(designTabs.TabCount == 2, "Returning to Project UI discarded rollout tab");
                designTabs.SelectedIndex = 1;
                Wait(delegate { return canvas.FloaterPreview == null && canvas.Rollout != null && canvas.Rollout.Name == "nx_util1"; });
                Check(editor.Text == originalGeneralSource, "Design tab navigation changed authored rollout source");
                Check(canvas.ControlCount > 25, "Reopening rollout tab lost controls");
                designTabs.SelectedIndex = 0;
                Wait(delegate { return canvas.FloaterPreview != null; });
                Call(main, "ActivateSourceFile", "scripts/NWmax/nwmax.ms");
                Wait(delegate { return canvas.FloaterPreview != null; });
                FindPanelButton(canvas, "nx_util1", false).PerformClick();
                FindPanelButton(canvas, "nx_util1", false).PerformClick();
                using (Bitmap image = new Bitmap(main.Width, main.Height))
                { main.DrawToBitmap(image, new Rectangle(Point.Empty, main.Size)); image.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "nwmax-assembled-ui.png")); }
                ((ToolStripMenuItem)FindPanelButton(canvas, "AboutRollout", false).ContextMenuStrip.Items[0]).PerformClick();
                Wait(delegate { return canvas.FloaterPreview == null && canvas.Rollout != null && canvas.Rollout.Name == "AboutRollout"; });
                MAXForgeProject project = (MAXForgeProject)Field(main, "currentProject");
                Check(project.Sources.ActiveFile.Path.EndsWith("nwn_gui_about.ms"), "Edit opened wrong source");
                Wait(delegate { return CountImages(canvas) == 1; });
                Check(canvas.Rollout.FindControl("lbl_ver").Text == "" && canvas.Rollout.FindControl("lbl_ver").PreviewText == "0.8 b61", "Version preview missing or authored text changed");
                Check(HasVersionLabel(canvas), "Version label was not rendered in editable designer");
                MAXForgeControlDefinition logo = canvas.Rollout.FindControl("btn_nwmax");
                canvas.SelectControl(logo.Id);
                Check(logo.PreviewImagePath.EndsWith("nwmax_v1.bmp") && logo.PreviewMaskPath.EndsWith("nwmax_v1_mask.bmp"), "Editable image/mask references missing");
                Check(logo.Images.Contains("bmap") && logo.Images.Contains("maskmap"), "Asset resolution replaced source expressions");
                Check(System.ComponentModel.TypeDescriptor.GetProperties(logo)["Images"].IsBrowsable &&
                    System.ComponentModel.TypeDescriptor.GetProperties(logo)["PreviewImagePath"].IsReadOnly, "Asset properties unavailable");
                string originalAbout = editor.Text;
                logo.Images = "#(\"nw_ie_inc/nwmax_v1_mask.bmp\", undefined, 1, 1, 1, 1, 1)";
                Call(main, "QueueDesignerChange"); Call(main, "FlushDesignerChanges");
                Wait(delegate { return logo.PreviewImagePath.EndsWith("nwmax_v1_mask.bmp") && CountImages(canvas) == 1; });
                Check(editor.Text.Contains(logo.Images) && editor.Text.Contains("local maskmap ="), "Image property edit did not preserve local source");
                engine.GetType().GetMethod("Undo").Invoke(engine, null);
                Wait(delegate { return editor.Text == originalAbout && CountImages(canvas) == 1 && canvas.Rollout.FindControl("btn_nwmax").PreviewImagePath.EndsWith("nwmax_v1.bmp"); });
                Check(canvas.SelectedDefinition != null && canvas.SelectedDefinition.Name == "btn_nwmax", "Asset refresh lost control selection");
                using (Bitmap assetImage = new Bitmap(main.Width, main.Height))
                { main.DrawToBitmap(assetImage, new Rectangle(Point.Empty, main.Size)); assetImage.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "nwmax-editable-assets.png")); }
                Check(project.Sources.Find("scripts/NWmax/nwmax.ms").Text == source, "Navigation changed main source");
                Call(main, "ActivateSourceFile", "scripts/NWmax/nwmax.ms");
                Wait(delegate { return canvas.FloaterPreview != null; });
                Check(CountImages(canvas) == 1, "Returning to loader lost assembled UI");
                canvas.ZoomPercentage = 125;
                Check(canvas.FloaterPreview != null && CountImages(canvas) == 1, "Zoom lost preview/images");
                MAXForgeProject inline = new MAXForgeProject();
                inline.Sources.Add("inline.ms", "rollout a \"Inline panel\" (button b \"Go\")\nf = newRolloutFloater \"Inline\" 220 400\naddRollout a f");
                Call(main, "LoadProjectIntoWorkspace", inline, null);
                Wait(delegate { return canvas.FloaterPreview != null; });
                ((ToolStripMenuItem)FindPanelButton(canvas, "a", false).ContextMenuStrip.Items[0]).PerformClick();
                Wait(delegate { return canvas.FloaterPreview == null && canvas.Rollout != null && canvas.Rollout.Name == "a"; });
                editor.ApplySourceChange(editor.Text, editor.Text.Replace("Inline panel", "Edited inline panel"));
                Wait(delegate { return editor.LatestAnalysis != null && editor.LatestAnalysis.Tree.Source.Text == editor.Text; });
                Check(canvas.FloaterPreview == null && canvas.Rollout.Title == "Edited inline panel", "Editing an inline panel returned to assembled preview");
                Call(main, "ActivateSourceFile", "inline.ms");
                Wait(delegate { return canvas.FloaterPreview != null; });
                Check(canvas.FloaterPreview.Floaters[0].Panels[0].Rollout.Title == "Edited inline panel", "Reassembled preview lost inline edit");
                typeof(MainForm).GetField("projectModified", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(main, false);
                main.Close();
            }
            Console.WriteLine("PASS: " + checks + " floater preview checks; NWMax source remains unexecuted."); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}

