using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Controls;
using MaxForge.Language;

namespace MAXForge.Designer
{
    public sealed class FloaterSourceRequestedEventArgs : EventArgs
    {
        public string Path { get; internal set; }
        public string RolloutName { get; internal set; }
        public string ControlName { get; internal set; }
        public int SourceOffset { get; internal set; }
        public int SourceLength { get; internal set; }
        public string SourceOwner { get; internal set; }
        public bool ShowCode { get; internal set; }
    }
    public partial class MAXForgeRolloutCanvas
    {
        private ProjectFloaterProjection floaterProjection;
        private ProjectSources floaterSources;
        private Control selectedFloaterVisual;
        [Browsable(false)]
        public MAXForgeControlDefinition SelectedFloaterControl { get; private set; }
        private readonly List<Control> floaterWindows = new List<Control>();
        private readonly Dictionary<ProjectFloaterPanel, bool> collapsedPanels = new Dictionary<ProjectFloaterPanel, bool>();
        public event EventHandler<FloaterSourceRequestedEventArgs> FloaterSourceRequested;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ProjectFloaterProjection FloaterPreview { get { return floaterProjection; } }

        public void ShowFloaters(ProjectFloaterProjection projection, ProjectSources sources)
        {
            ClearFloaterPreview();
            if (projection == null || projection.Floaters.Count == 0) { UpdateRolloutLayout(); return; }
            floaterProjection = projection; floaterSources = sources;
            foreach (ProjectFloater host in projection.Floaters)
                foreach (ProjectFloaterPanel panel in host.Panels) collapsedPanels[panel] = panel.Collapsed;
            BuildFloaterWindows();
        }
        private void ClearFloaterPreview()
        {
            selectedFloaterVisual = null; SelectedFloaterControl = null;
            floaterProjection = null; floaterSources = null; collapsedPanels.Clear();
            foreach (Control window in floaterWindows) { panelWorkspace.Controls.Remove(window); window.Dispose(); }
            floaterWindows.Clear(); panelRollout.Visible = true;
        }
        private void BuildFloaterWindows()
        {
            selectedFloaterVisual = null; SelectedFloaterControl = null;
            foreach (Control window in floaterWindows) { panelWorkspace.Controls.Remove(window); window.Dispose(); }
            floaterWindows.Clear(); panelRollout.Visible = false;
            using (MAXForgeDesignerControl factory = new MAXForgeDesignerControl())
            foreach (ProjectFloater host in floaterProjection.Floaters)
            {
                Panel frame = new Panel { BackColor = MAXForgePalette.RolloutBackground, BorderStyle = BorderStyle.FixedSingle,
                    Size = new Size(Scale(host.Width + 2), Scale(host.Height + 28)) };
                Label title = new Label { Text = host.Title, BackColor = MAXForgePalette.RolloutHeader, ForeColor = MAXForgePalette.TextPrimary,
                    Dock = DockStyle.Top, Height = Scale(26), TextAlign = ContentAlignment.MiddleLeft };
                Panel contents = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = MAXForgePalette.RolloutBackground };
                frame.Controls.Add(contents); frame.Controls.Add(title);
                int y = 4, width = Math.Max(32, host.Width - 8 - SystemInformation.VerticalScrollBarWidth);
                foreach (ProjectFloaterPanel panel in host.Panels)
                {
                    ProjectFloaterPanel captured = panel;
                    bool collapsed = collapsedPanels[panel];
                    string caption = panel.Rollout == null ? panel.Name : panel.Rollout.Title;
                    Button header = new Button { Text = (collapsed ? "▸  " : "▾  ") + caption, TextAlign = ContentAlignment.MiddleLeft,
                        Tag = panel,
                        FlatStyle = FlatStyle.Flat, BackColor = MAXForgePalette.RolloutHeader, ForeColor = MAXForgePalette.TextPrimary,
                        Bounds = new Rectangle(Scale(4), Scale(y), Scale(width), Scale(20)), TabStop = true,
                        AccessibleDescription = "Click to expand or collapse; right-click to edit this rollout." };
                    header.FlatAppearance.BorderSize = 0;
                    ContextMenuStrip menu = new ContextMenuStrip { Renderer = new MAXForgeToolStripRenderer(), BackColor = MAXForgePalette.MenuBackground };
                    ToolStripMenuItem edit = new ToolStripMenuItem("Edit rollout source") { Enabled = panel.Rollout != null };
                    edit.Click += delegate { RequestFloaterSource(captured, null); };
                    menu.Items.Add(edit); header.ContextMenuStrip = menu;
                    header.Disposed += delegate { menu.Dispose(); };
                    header.Click += delegate { collapsedPanels[captured] = !collapsedPanels[captured]; BuildFloaterWindows(); };
                    contents.Controls.Add(header);
                    y += 22;
                    if (collapsed) continue;
                    if (panel.Rollout == null)
                    {
                        contents.Controls.Add(new Label { Text = panel.Diagnostic, ForeColor = MAXForgePalette.TextSecondary,
                            Bounds = new Rectangle(Scale(8), Scale(y), Scale(width - 8), Scale(44)) }); y += 48; continue;
                    }
                    Panel body = new Panel { BackColor = MAXForgePalette.RolloutBackground, Location = new Point(Scale(4), Scale(y)), Width = Scale(width) };
                    body.Paint += delegate(object sender, PaintEventArgs e)
                    {
                        if (selectedFloaterVisual != null && selectedFloaterVisual.Parent == body)
                            using (Pen pen = new Pen(MAXForgePalette.Accent, 2))
                                e.Graphics.DrawRectangle(pen, Rectangle.Inflate(selectedFloaterVisual.Bounds, 2, 2));
                    };
                    int height = 8;
                    foreach (SyntaxNode block in panel.Declaration.Children)
                        if (block.Kind == SyntaxKind.Block)
                            height = LayoutFloaterBody(block, panel, body, factory, 8, width - 16, height);
                    height += 4;
                    body.Height = Scale(height); contents.Controls.Add(body); y += height + 4;
                }
                contents.AutoScrollMinSize = new Size(Scale(width), Scale(y + 4));
                floaterWindows.Add(frame); panelWorkspace.Controls.Add(frame);
            }
            labelRolloutName.Text = floaterProjection.Floaters.Count == 1 ? floaterProjection.Floaters[0].Title : "Script floaters";
            labelDimensions.Text = "";
            labelDesignerStatus.Text = "Select a control; right-click to edit";
            labelGridStatus.Text = "Static preview | Grid: " + (showGrid ? "On" : "Off");
            ArrangeFloaterWindows();
        }
        private Control MakeFloaterControl(MAXForgeDesignerControl factory, MAXForgeControlDefinition definition)
        {
            string path;
            if (floaterProjection.ImagePaths.TryGetValue(definition.Id, out path))
                foreach (ProjectPackageAsset asset in floaterSources.Assets)
                    if (String.Equals(asset.Path, path, StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            using (MemoryStream stream = new MemoryStream(asset.GetBytes(), false))
                            using (Image decoded = Image.FromStream(stream, false, true))
                            {
                                if ((long)decoded.Width * decoded.Height > 16000000) break;
                                PictureBox picture = new PictureBox { Image = new Bitmap(decoded), SizeMode = PictureBoxSizeMode.Zoom };
                                picture.Disposed += delegate { if (picture.Image != null) { picture.Image.Dispose(); picture.Image = null; } };
                                return picture;
                            }
                        }
                        catch (ArgumentException) { break; }
                        catch (OutOfMemoryException) { break; } // GDI+ uses this for invalid image data.
                    }
            Control preview;
            if (definition.ControlType == "button" || definition.ControlType == "checkbutton" || definition.ControlType == "pickbutton")
                preview = new CompactPreviewButton { Text = definition.Text, IsAccent = definition.GetProperty("checked") == "true" };
            else preview = factory.CreatePreviewControl(definition);
            Label label = preview as Label;
            if (label != null && (String.IsNullOrEmpty(definition.GetProperty("pos")) || definition.GetProperty("align") == "#center")) label.TextAlign = ContentAlignment.MiddleCenter;
            return preview;
        }
        private static void WireSourceNavigation(Control control, EventHandler handler)
        {
            control.DoubleClick += handler;
            foreach (Control child in control.Controls) WireSourceNavigation(child, handler);
        }
        private void WireFloaterControl(Control preview, ProjectFloaterPanel panel, MAXForgeControlDefinition definition)
        {
            ContextMenuStrip menu = new ContextMenuStrip { Renderer = new MAXForgeToolStripRenderer(), BackColor = MAXForgePalette.MenuBackground };
            ToolStripMenuItem edit = new ToolStripMenuItem("Edit Control");
            edit.Click += delegate { RequestFloaterSource(panel, definition.Name); };
            menu.Items.Add(edit);
            ToolStripMenuItem handlers = new ToolStripMenuItem("Edit Handler");
            AddHandlerItems(panel.Declaration, panel, definition.Name, handlers);
            handlers.Enabled = handlers.DropDownItems.Count > 0;
            if (!handlers.Enabled) handlers.ToolTipText = "This control has no declared handlers.";
            menu.Items.Add(handlers);
            ToolStripMenuItem code = new ToolStripMenuItem("Edit Code");
            SyntaxNode declaration = FindControlNode(panel.Declaration, definition.Name);
            code.Click += delegate { RequestFloaterCode(panel, definition.Name, declaration ?? panel.Declaration); };
            menu.Items.Add(code);
            WireFloaterMouse(preview, preview, menu, definition);
            preview.Disposed += delegate { menu.Dispose(); };
            preview.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (selectedFloaterVisual == preview)
                    using (Pen pen = new Pen(MAXForgePalette.Accent, 2))
                        e.Graphics.DrawRectangle(pen, 1, 1, Math.Max(0, preview.Width - 3), Math.Max(0, preview.Height - 3));
            };
            WireSourceNavigation(preview, delegate { RequestFloaterSource(panel, definition.Name); });
        }
        private void WireFloaterMouse(Control control, Control visual, ContextMenuStrip menu, MAXForgeControlDefinition definition)
        {
            control.ContextMenuStrip = menu;
            control.MouseDown += delegate
            {
                Control previous = selectedFloaterVisual;
                selectedFloaterVisual = visual; SelectedFloaterControl = definition;
                if (previous != null && !previous.IsDisposed) previous.Parent.Invalidate();
                visual.Parent.Invalidate();
                labelDesignerStatus.Text = "Selected: " + definition.Name + " — right-click to edit";
            };
            foreach (Control child in control.Controls) WireFloaterMouse(child, visual, menu, definition);
        }
        private static SyntaxNode FindControlNode(SyntaxNode node, string name)
        {
            if (node.Kind == SyntaxKind.ControlDefinition && String.Equals(node.Name, name, StringComparison.OrdinalIgnoreCase)) return node;
            foreach (SyntaxNode child in node.Children) { SyntaxNode found = FindControlNode(child, name); if (found != null) return found; }
            return null;
        }
        private void AddHandlerItems(SyntaxNode node, ProjectFloaterPanel panel, string name, ToolStripMenuItem menu)
        {
            if (node.Kind == SyntaxKind.EventHandler && String.Equals(node.Name, name, StringComparison.OrdinalIgnoreCase) && node.Children.Count >= 2)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(node.Children[1].Name);
                item.Click += delegate { RequestFloaterCode(panel, name, node); };
                menu.DropDownItems.Add(item);
                return;
            }
            foreach (SyntaxNode child in node.Children) AddHandlerItems(child, panel, name, menu);
        }
        private void RequestFloaterCode(ProjectFloaterPanel panel, string name, SyntaxNode node)
        {
            EventHandler<FloaterSourceRequestedEventArgs> handler = FloaterSourceRequested;
            if (handler != null) handler(this, new FloaterSourceRequestedEventArgs {
                Path = panel.SourcePath, RolloutName = panel.Name, ControlName = name, ShowCode = true, SourceOffset = node.Span.Start, SourceLength = node.Span.Length });
        }
        private void FloaterWorkspacePaint(object sender, PaintEventArgs e)
        {
            if (floaterProjection != null && showGrid)
                DrawRolloutGrid(e.Graphics, panelWorkspace.ClientRectangle, Math.Max(4, Scale(gridSize)));
        }
        private void RequestFloaterSource(ProjectFloaterPanel panel, string controlName)
        {
            EventHandler<FloaterSourceRequestedEventArgs> handler = FloaterSourceRequested;
            if (handler != null && panel.SourcePath != null)
                handler(this, new FloaterSourceRequestedEventArgs { Path = panel.SourcePath, RolloutName = panel.Name, ControlName = controlName });
        }
        private void ArrangeFloaterWindows()
        {
            if (updatingLayout) return;
            updatingLayout = true;
            try
            {
            int totalWidth = 0, maxHeight = 0;
            foreach (Control window in floaterWindows) { totalWidth += window.Width + WorkspaceMargin; maxHeight = Math.Max(maxHeight, window.Height); }
            totalWidth = Math.Max(0, totalWidth - WorkspaceMargin);
            panelWorkspace.AutoScrollMinSize = Size.Empty;
            int x = Math.Max(WorkspaceMargin, (panelWorkspace.ClientSize.Width - totalWidth) / 2);
            int y = Math.Max(WorkspaceMargin, (panelWorkspace.ClientSize.Height - maxHeight) / 2);
            foreach (Control window in floaterWindows)
            {
                window.Location = new Point(x, y);
                x += window.Width + WorkspaceMargin; maxHeight = Math.Max(maxHeight, window.Height);
            }
            panelWorkspace.AutoScrollMinSize = new Size(x, y + maxHeight + WorkspaceMargin);
            panelWorkspace.Invalidate();
            }
            finally { updatingLayout = false; }
        }
    }
}
