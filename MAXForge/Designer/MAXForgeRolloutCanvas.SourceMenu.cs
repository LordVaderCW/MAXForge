using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MAXForge.Controls;
using MaxForge.Language;

namespace MAXForge.Designer
{
    public partial class MAXForgeRolloutCanvas
    {
        private SyntaxTree sourceContextTree;
        private string sourceContextPath;
        private ContextMenuStrip sourceMenu;

        public void SetSourceContext(SyntaxTree tree, string path)
        { sourceContextTree = tree; sourceContextPath = path; }

        private void ConfigureSourceMenu()
        {
            if (components == null) components = new Container();
            sourceMenu = new ContextMenuStrip(components) { Renderer = new MAXForgeToolStripRenderer(), BackColor = MAXForgePalette.MenuBackground };
            ContextMenuStrip = sourceMenu;
            sourceMenu.Opening += delegate(object sender, CancelEventArgs e)
            {
                while (sourceMenu.Items.Count > 0) { ToolStripItem old = sourceMenu.Items[0]; sourceMenu.Items.RemoveAt(0); old.Dispose(); }
                if (floaterProjection != null || rollout == null || sourceContextTree == null) { e.Cancel = true; return; }
                Control hit = sourceMenu.SourceControl;
                while (hit != null && !(hit is MAXForgeDesignerControl)) hit = hit.Parent;
                MAXForgeDesignerControl visual = hit as MAXForgeDesignerControl;
                if (visual == null)
                    foreach (MAXForgeDesignerControl candidate in visualControls.Values)
                        if (candidate.RectangleToScreen(candidate.ClientRectangle).Contains(Cursor.Position)) { visual = candidate; break; }
                if (visual != null) SelectControl(visual.Definition.Id);
                SyntaxNode declaration = RolloutSourceProjection.FindDeclaration(sourceContextTree.Root, rollout.Name, rollout.SourceOwner);
                if (declaration == null) { e.Cancel = true; return; }
                string name = SelectedDefinition == null ? null : SelectedDefinition.Name;
                if (name != null)
                {
                    sourceMenu.Items.Add("Edit Control", null, delegate { RequestSourceEdit(null, name); });
                    ToolStripMenuItem handlers = new ToolStripMenuItem("Edit Handler");
                    AddSourceHandlers(declaration, name, handlers);
                    handlers.Enabled = handlers.DropDownItems.Count > 0;
                    sourceMenu.Items.Add(handlers);
                }
                SyntaxNode target = name == null ? declaration : FindControlNode(declaration, name);
                sourceMenu.Items.Add("Edit Code", null, delegate { RequestSourceEdit(target ?? declaration, name); });
            };
        }
        private void AddSourceHandlers(SyntaxNode node, string name, ToolStripMenuItem menu)
        {
            if (node.Kind == SyntaxKind.EventHandler && String.Equals(node.Name, name, StringComparison.OrdinalIgnoreCase) && node.Children.Count >= 2)
            {
                menu.DropDownItems.Add(node.Children[1].Name, null, delegate { RequestSourceEdit(node, name); });
                return;
            }
            foreach (SyntaxNode child in node.Children) AddSourceHandlers(child, name, menu);
        }
        private void RequestSourceEdit(SyntaxNode node, string name)
        {
            EventHandler<FloaterSourceRequestedEventArgs> handler = FloaterSourceRequested;
            if (handler != null) handler(this, new FloaterSourceRequestedEventArgs {
                Path = sourceContextPath, RolloutName = rollout.Name, SourceOwner = rollout.SourceOwner, ControlName = name,
                ShowCode = node != null, SourceOffset = node == null ? 0 : node.Span.Start, SourceLength = node == null ? 0 : node.Span.Length });
        }
        private void PaintSourceGroups(Graphics graphics)
        {
            if (sourceContextTree == null || rollout == null) return;
            SyntaxNode declaration = RolloutSourceProjection.FindDeclaration(sourceContextTree.Root, rollout.Name, rollout.SourceOwner);
            if (declaration != null) PaintSourceGroups(graphics, declaration);
        }
        private void PaintSourceGroups(Graphics graphics, SyntaxNode node)
        {
            if (node.Kind == SyntaxKind.GroupDefinition)
            {
                Rectangle bounds = Rectangle.Empty;
                FindGroupBounds(node, ref bounds);
                if (!bounds.IsEmpty)
                {
                    string caption = String.Empty;
                    foreach (SyntaxNode child in node.Children) if (child.Kind == SyntaxKind.StringLiteral) caption = child.Text.Trim('"');
                    Rectangle frame = new Rectangle(Scale(bounds.X - 5), Scale(bounds.Y - 14 + TitleBarHeight),
                        Scale(bounds.Width + 10), Scale(bounds.Height + 20));
                    using (Font font = new Font("Segoe UI", 8.25f * zoomPercentage / 100f))
                    using (Pen pen = new Pen(MAXForgePalette.RolloutBorder))
                    {
                        graphics.DrawRectangle(pen, frame);
                        TextRenderer.DrawText(graphics, caption, font, new Point(frame.Left + 4, frame.Top - font.Height / 2),
                            MAXForgePalette.TextPrimary, panelRollout.BackColor);
                    }
                }
            }
            foreach (SyntaxNode child in node.Children)
                if (child.Kind == SyntaxKind.Block || child.Kind == SyntaxKind.GroupDefinition) PaintSourceGroups(graphics, child);
        }
        private void FindGroupBounds(SyntaxNode node, ref Rectangle bounds)
        {
            if (node.Kind == SyntaxKind.ControlDefinition)
            {
                MAXForge.Core.MAXForgeControlDefinition item = rollout.FindControl(node.Name);
                if (item != null)
                {
                    Rectangle current = new Rectangle(item.X, item.Y, item.Width, MAXForgeDesignerControl.PreviewHeight(item));
                    bounds = bounds.IsEmpty ? current : Rectangle.Union(bounds, current);
                }
            }
            foreach (SyntaxNode child in node.Children)
                if (child.Kind == SyntaxKind.Block || child.Kind == SyntaxKind.GroupDefinition || child.Kind == SyntaxKind.ControlDefinition) FindGroupBounds(child, ref bounds);
        }
    }
}
