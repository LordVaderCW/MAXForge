using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Controls;
using MaxForge.Language;

namespace MAXForge.Designer
{
    public partial class MAXForgeRolloutCanvas
    {
        private sealed class CompactPreviewButton : MAXForgeButton
        {
            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Parent == null ? MAXForgePalette.RolloutBackground : Parent.BackColor);
                Rectangle bounds = new Rectangle(0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1));
                MAXForgePalette.FillRoundedRectangle(e.Graphics, bounds, 2,
                    IsAccent ? MAXForgePalette.Accent : MAXForgePalette.ButtonBackground);
                MAXForgePalette.DrawRoundedRectangle(e.Graphics, bounds, 2, MAXForgePalette.PanelBorder);
                TextRenderer.DrawText(e.Graphics, Text, Font, bounds, MAXForgePalette.TextPrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
        }
        // Layout only: source expressions and runtime handlers are never executed.
        private int LayoutFloaterBody(SyntaxNode block, ProjectFloaterPanel panel, Panel body,
            MAXForgeDesignerControl factory, int left, int width, int y)
        {
            int column = 0, columns = 1, bottom = y;
            foreach (SyntaxNode node in block.Children)
            {
                if (node.Kind == SyntaxKind.GroupDefinition)
                {
                    y = bottom; column = 0;
                    string caption = String.Empty;
                    foreach (SyntaxNode child in node.Children)
                        if (child.Kind == SyntaxKind.StringLiteral) caption = child.Text.Trim('"');
                    int start = y;
                    foreach (SyntaxNode child in node.Children)
                        if (child.Kind == SyntaxKind.Block)
                            y = LayoutFloaterBody(child, panel, body, factory, left + 6, width - 12, y + 16);
                    Rectangle groupBounds = new Rectangle(Scale(left - 4), Scale(start), Scale(width + 8), Scale(y - start + 4));
                    string groupCaption = caption;
                    // Lexical groups are decoration, not opaque sibling controls.
                    body.Paint += delegate(object sender, PaintEventArgs e)
                    {
                        using (Font font = new Font("Segoe UI", 8.25f * zoomPercentage / 100f))
                        using (Pen pen = new Pen(MAXForgePalette.PanelBorder))
                        {
                            Rectangle border = groupBounds; border.Y += font.Height / 2; border.Height -= font.Height / 2;
                            e.Graphics.DrawRectangle(pen, border);
                            Size size = TextRenderer.MeasureText(groupCaption, font);
                            Rectangle textBounds = new Rectangle(groupBounds.X + 4, groupBounds.Y, size.Width, size.Height);
                            TextRenderer.DrawText(e.Graphics, groupCaption, font, textBounds, MAXForgePalette.TextPrimary, body.BackColor);
                        }
                    };
                    bottom = y + 9; y = bottom;
                    continue;
                }
                if (node.Kind != SyntaxKind.ControlDefinition) continue;
                MAXForgeControlDefinition definition = panel.Rollout.FindControl(node.Name);
                if (definition == null || definition.ControlType == "timer") continue;
                if (column == 0) { columns = Math.Max(1, Math.Min(32, LayoutInteger(definition.GetProperty("across"), 1))); y = bottom; }
                int cellWidth = Math.Max(1, width / columns);
                int w = LayoutInteger(definition.GetProperty("width"),
                    definition.ControlType.Contains("button") ? Math.Min(cellWidth, TextRenderer.MeasureText(definition.Text, SystemFonts.MessageBoxFont).Width + 12) : cellWidth);
                int h = LayoutInteger(definition.GetProperty("height"),
                    definition.ControlType == "label" || definition.ControlType == "hyperlink" ? 15 :
                    definition.ControlType == "checkbox" ? 16 : 21);
                if (definition.ControlType == "dropdownlist" || definition.ControlType == "combobox") h = 21;
                if (definition.ControlType == "listbox" || definition.ControlType == "multilistbox") h = MAXForgeDesignerControl.PreviewHeight(definition);
                string align = definition.GetProperty("align");
                if (String.IsNullOrEmpty(align)) align = definition.ControlType == "checkbox" || definition.ControlType == "edittext" ? "#left" : "#center";
                int x = left + column * cellWidth + (align == "#left" ? 0 : align == "#right" ? cellWidth - w : (cellWidth - w) / 2);
                int top = y;
                Point point;
                if (LayoutPoint(definition.GetProperty("pos"), out point)) { x = point.X; top = point.Y; }
                else if (LayoutPoint(definition.GetProperty("offset"), out point)) { x += point.X; top += point.Y; }
                if (definition.Visible)
                {
                    Control preview = MakeFloaterControl(factory, definition);
                    preview.Name = definition.Name;
                    preview.Tag = definition;
                    SetPreviewFont(preview);
                    preview.Bounds = new Rectangle(Scale(x), Scale(top), Math.Max(1, Scale(w)), Math.Max(1, Scale(h)));
                    WireFloaterControl(preview, panel, definition);
                    body.Controls.Add(preview);
                    if (definition.ControlType == "groupbox") preview.SendToBack();
                }
                bottom = Math.Max(bottom, top + h + 4);
                if (++column >= columns) column = 0;
            }
            return bottom;
        }
        private void SetPreviewFont(Control control)
        {
            Font font = new Font("Segoe UI", 8.25f * zoomPercentage / 100f, FontStyle.Regular);
            control.Font = font;
            control.Disposed += delegate { font.Dispose(); };
            foreach (Control child in control.Controls) SetPreviewFont(child);
        }
        private static int LayoutInteger(string text, int fallback)
        { int value; return Int32.TryParse(text, out value) && value >= 0 && value <= 10000 ? value : fallback; }
        private static bool LayoutPoint(string text, out Point point)
        {
            point = Point.Empty;
            if (String.IsNullOrEmpty(text)) return false;
            string[] parts = text.Trim().Trim('[', ']').Split(',');
            int x, y;
            if (parts.Length != 2 || !Int32.TryParse(parts[0], out x) || !Int32.TryParse(parts[1], out y) || Math.Abs((long)x) > 10000 || Math.Abs((long)y) > 10000) return false;
            point = new Point(x, y); return true;
        }
    }
}
