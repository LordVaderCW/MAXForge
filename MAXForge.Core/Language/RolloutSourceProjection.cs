using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using MAXForge.Core;

namespace MaxForge.Language
{
    /// <summary>Static designer projection. Never executes MAXScript or evaluates expressions.</summary>
    public sealed class RolloutSourceProjection
    {
        private readonly List<MAXForgeRollout> rollouts = new List<MAXForgeRollout>();
        private readonly List<string> messages = new List<string>();
        public ReadOnlyCollection<MAXForgeRollout> Rollouts { get { return rollouts.AsReadOnly(); } }
        public ReadOnlyCollection<string> Messages { get { return messages.AsReadOnly(); } }
        public bool CanApply { get; private set; }

        public static RolloutSourceProjection Create(SyntaxTree tree)
        {
            if (tree == null) throw new ArgumentNullException("tree");
            RolloutSourceProjection result = new RolloutSourceProjection();
            foreach (LanguageDiagnostic diagnostic in tree.Diagnostics)
                if (diagnostic.Severity == LanguageDiagnosticSeverity.Error)
                { result.messages.Add("Source has syntax errors; retaining the last valid designer preview."); return result; }
            try
            {
                result.AddDeclarations(tree.Root, String.Empty);
                foreach (SyntaxNode node in tree.Root.Children) result.DialogDimensions(node);
                result.CanApply = true;
            }
            catch (ArgumentException exception) { result.messages.Add("Designer cannot represent this declaration: " + exception.Message); }
            catch (InvalidOperationException exception) { result.messages.Add(exception.Message); }
            return result;
        }

        private static bool ContainsRollout(SyntaxNode node)
        {
            if (node.Kind == SyntaxKind.RolloutDefinition) return true;
            foreach (SyntaxNode child in node.Children) if (ContainsRollout(child)) return true;
            return false;
        }

        private void AddDeclarations(SyntaxNode container, string owner)
        {
            foreach (SyntaxNode node in container.Children)
            {
                if (node.Kind == SyntaxKind.RolloutDefinition) AddRollout(node, owner);
                else if (IsStaticOwner(node))
                {
                    string nested = OwnerPath(owner, node);
                    foreach (SyntaxNode child in node.Children)
                        if (child.Kind == SyntaxKind.Block) AddDeclarations(child, nested);
                }
                else if (ContainsRollout(node)) messages.Add("Runtime-scoped rollout retained in source; preview its enclosing static definition separately.");
            }
        }
        private static bool IsStaticOwner(SyntaxNode node)
        {
            return node.Kind == SyntaxKind.PluginDefinition || node.Kind == SyntaxKind.AttributesDefinition ||
                node.Kind == SyntaxKind.MacroScriptDefinition || node.Kind == SyntaxKind.UtilityDefinition;
        }
        private static string OwnerPath(string owner, SyntaxNode node)
        { return (String.IsNullOrEmpty(owner) ? String.Empty : owner + "/") + node.Kind + ":" + node.Name; }

        public static SyntaxNode FindDeclaration(SyntaxNode container, string name, string owner)
        { return FindDeclaration(container, name, owner ?? String.Empty, String.Empty); }
        private static SyntaxNode FindDeclaration(SyntaxNode container, string name, string wantedOwner, string owner)
        {
            foreach (SyntaxNode node in container.Children)
            {
                if (node.Kind == SyntaxKind.RolloutDefinition && String.Equals(name, node.Name, StringComparison.OrdinalIgnoreCase) &&
                    String.Equals(wantedOwner, owner, StringComparison.OrdinalIgnoreCase)) return node;
                if (!IsStaticOwner(node)) continue;
                foreach (SyntaxNode child in node.Children)
                    if (child.Kind == SyntaxKind.Block)
                    {
                        SyntaxNode found = FindDeclaration(child, name, wantedOwner, OwnerPath(owner, node));
                        if (found != null) return found;
                    }
            }
            return null;
        }

        private void AddRollout(SyntaxNode node, string owner)
        {
            if (rollouts.Count >= 100) throw new InvalidOperationException("Designer preview limit is 100 rollouts; source is preserved.");
            foreach (MAXForgeRollout existing in rollouts)
                if (String.Equals(existing.Name, node.Name, StringComparison.OrdinalIgnoreCase) &&
                    String.Equals(existing.SourceOwner, owner, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Duplicate rollout name; designer preview was not changed: " + node.Name);
            MAXForgeRollout rollout = new MAXForgeRollout();
            rollout.Name = node.Name;
            rollout.SourceOwner = owner;
            rollout.Title = Caption(node, node.Name);
            int value;
            if (Dimension(node, "width", out value)) rollout.Width = Math.Max(1, value);
            if (Dimension(node, "height", out value)) rollout.Height = Math.Max(1, value);
            foreach (SyntaxNode child in node.Children)
                if (child.Kind == SyntaxKind.Block) AddControls(child, rollout, 8, Math.Max(16, rollout.Width - 16), 8);
            rollouts.Add(rollout);
        }

        private void DialogDimensions(SyntaxNode call)
        {
            if (call.Kind != SyntaxKind.CallExpression || call.Children.Count < 2 ||
                !String.Equals(call.Children[0].Name, "createDialog", StringComparison.OrdinalIgnoreCase) ||
                call.Children[1].Kind != SyntaxKind.Identifier) return;
            foreach (MAXForgeRollout rollout in rollouts)
            {
                if (!String.IsNullOrEmpty(rollout.SourceOwner)) continue;
                if (!String.Equals(rollout.Name, call.Children[1].Name, StringComparison.OrdinalIgnoreCase)) continue;
                int width, height;
                if (call.Children.Count >= 4 && Integer(call.Children[2], out width) && Integer(call.Children[3], out height))
                { rollout.Width = Math.Max(1, width); rollout.Height = Math.Max(1, height); }
                if (Dimension(call, "width", out width)) rollout.Width = Math.Max(1, width);
                if (Dimension(call, "height", out height)) rollout.Height = Math.Max(1, height);
            }
        }

        private int AddControls(SyntaxNode body, MAXForgeRollout rollout, int left, int width, int top)
        {
            int bottom = top, column = 0, columns = 1;
            foreach (SyntaxNode node in body.Children)
            {
                if (node.Kind == SyntaxKind.GroupDefinition)
                {
                    messages.Add("Group auto-layout is approximated in the designer: " + rollout.Name);
                    foreach (SyntaxNode child in node.Children)
                        if (child.Kind == SyntaxKind.Block) bottom = AddControls(child, rollout, left + 6, Math.Max(16, width - 12), bottom + 16) + 9;
                    column = 0;
                    continue;
                }
                if (node.Kind != SyntaxKind.ControlDefinition) continue;
                if (rollout.Controls.Count >= 1000) throw new InvalidOperationException("Designer preview limit is 1,000 controls per rollout; source is preserved.");
                MAXForgeControlDefinition control = new MAXForgeControlDefinition();
                control.Name = node.Name; control.ControlType = node.Operation.ToLowerInvariant();
                control.TabOrder = rollout.Controls.Count;
                // Captions are optional; the identifier is not a runtime caption.
                control.Text = Caption(node, String.Empty);
                int value;
                if (column == 0)
                {
                    columns = Dimension(node, "across", out value) ? Math.Max(1, Math.Min(32, value)) : 1;
                    top = bottom;
                }
                int cellWidth = Math.Max(1, width / columns);
                control.Width = Dimension(node, "width", out value) ? value :
                    Argument(node, "width") != null ? control.Width :
                    control.ControlType.Contains("button") ? Math.Min(cellWidth, control.Text.Length * 6 + 12) : cellWidth;
                control.Height = Dimension(node, "height", out value) ? value :
                    control.ControlType == "checkbox" ? 16 : control.ControlType == "label" || control.ControlType == "hyperlink" ? 15 : 21;
                bool rows = control.ControlType == "listbox" || control.ControlType == "combobox" || control.ControlType == "dropdownlist" || control.ControlType == "multilistbox";
                if (rows && Argument(node, "height") == null) control.Height = 10;
                SyntaxNode alignment = Argument(node, "align");
                string align = alignment == null ? (control.ControlType == "checkbox" || control.ControlType == "edittext" ? "#left" : "#center") : alignment.Text;
                int x = left + column * cellWidth + (align == "#left" ? 0 : align == "#right" ? cellWidth - control.Width : (cellWidth - control.Width) / 2);
                int y = top, px, py;
                if (Argument(node, "pos") != null && !Point(Argument(node, "pos"), out px, out py))
                    messages.Add(control.Name + ": computed position uses a preview position; source is unchanged.");
                if (Point(Argument(node, "pos"), out px, out py)) { x = px; y = py; }
                else if (Point(Argument(node, "offset"), out px, out py)) { x += px; y += py; }
                control.X = Math.Max(0, x); control.Y = Math.Max(0, y);
                int pixelHeight = rows ? (control.ControlType == "listbox" || control.ControlType == "multilistbox" ? control.Height * 16 + 4 : 21) : control.Height;
                bottom = Math.Max(bottom, control.Y + pixelHeight + 4);
                if (++column >= columns) column = 0;
                foreach (SyntaxNode child in node.Children)
                    if (child.Kind == SyntaxKind.NamedArgument && child.Children.Count == 1)
                        control.Properties[child.Name] = child.Children[0].Text;
                if (control.ControlType == "radiobuttons" && Argument(node, "labels") == null)
                    messages.Add(control.Name + ": radiobuttons requires labels:#(\"Option 1\", \"Option 2\") or another string array. Set Labels in Properties; source has not been changed.");
                bool flag;
                SyntaxNode enabled = Argument(node, "enabled");
                if (enabled != null && Boolean.TryParse(enabled.Text, out flag)) control.Enabled = flag;
                SyntaxNode visible = Argument(node, "visible");
                if (visible != null && Boolean.TryParse(visible.Text, out flag)) control.Visible = flag;
                rollout.AddControl(control);
            }
            return bottom;
        }
        private static bool Point(SyntaxNode node, out int x, out int y)
        {
            x = y = 0;
            return node != null && node.Kind == SyntaxKind.PointExpression && node.Children.Count == 2 &&
                Int32.TryParse(node.Children[0].Text, out x) && Int32.TryParse(node.Children[1].Text, out y) &&
                Math.Abs((long)x) <= 10000 && Math.Abs((long)y) <= 10000;
        }

        private bool Dimension(SyntaxNode node, string name, out int value)
        {
            SyntaxNode argument = Argument(node, name);
            value = 0;
            if (argument == null) return false;
            if (Integer(argument, out value)) return true;
            messages.Add(node.Name + ": computed " + name + " uses the preview default; source is unchanged.");
            return false;
        }
        private static bool Integer(SyntaxNode node, out int value)
        {
            // Bounds protect WinForms layout, without changing the stored source value.
            return Int32.TryParse(node.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= 0 && value <= 10000;
        }
        private static SyntaxNode Argument(SyntaxNode node, string name)
        {
            foreach (SyntaxNode child in node.Children)
                if (child.Kind == SyntaxKind.NamedArgument && String.Equals(child.Name, name, StringComparison.OrdinalIgnoreCase) && child.Children.Count == 1)
                    return child.Children[0];
            return null;
        }
        private string Caption(SyntaxNode node, string fallback)
        {
            foreach (SyntaxNode child in node.Children)
            {
                if (child.Kind != SyntaxKind.StringLiteral) continue;
                string text = child.Text;
                if (text.StartsWith("@\"", StringComparison.Ordinal)) return text.Substring(2, text.Length - 3);
                StringBuilder decoded = new StringBuilder();
                for (int i = 1; i < text.Length - 1; i++)
                {
                    char c = text[i];
                    if (c == '\\' && i + 1 < text.Length - 1)
                    {
                        c = text[++i];
                        switch (c)
                        {
                            case 'n': c = '\n'; break;
                            case 'r': c = '\r'; break;
                            case 't': c = '\t'; break;
                            case '\\': case '"': break;
                            default: messages.Add(node.Name + ": caption escape is displayed literally in the preview."); decoded.Append('\\'); break;
                        }
                    }
                    decoded.Append(c);
                }
                return decoded.ToString();
            }
            return fallback;
        }
    }
}
