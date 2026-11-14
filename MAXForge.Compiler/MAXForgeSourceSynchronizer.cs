using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using MAXForge.Core;
using MaxForge.Language;

namespace MAXForge.Compiler
{
    /// <summary>Patches only changed designer fields in a matching source snapshot.</summary>
    public sealed class MAXForgeSourceSynchronizer
    {
        private sealed class Edit
        {
            internal SourceSpan Span;
            internal string Text;
        }
        private readonly SyntaxTree tree;
        private readonly List<Edit> edits = new List<Edit>();
        private readonly string newline;
        private SemanticModel semantics;
        private MAXForgeSourceSynchronizer(SyntaxTree tree)
        { this.tree = tree; newline = tree.Source.Text.Contains("\r\n") ? "\r\n" : "\n"; }

        public static MAXForgeProject Snapshot(MAXForgeProject project)
        {
            MAXForgeProject copy = project.Clone(); copy.Id = project.Id;
            for (int r = 0; r < copy.Rollouts.Count; r++)
            {
                copy.Rollouts[r].Id = project.Rollouts[r].Id;
                for (int c = 0; c < copy.Rollouts[r].Controls.Count; c++)
                    copy.Rollouts[r].Controls[c].Id = project.Rollouts[r].Controls[c].Id;
            }
            return copy;
        }

        public static string Update(SyntaxTree tree, MAXForgeProject before, MAXForgeProject after)
        {
            if (tree == null || before == null || after == null) throw new ArgumentNullException("tree");
            if (tree.Source.Text != after.SourceDocument || tree.Source.Text != before.SourceDocument)
                throw new InvalidOperationException("Source changed while the designer was editing. Wait for analysis before retrying.");
            foreach (LanguageDiagnostic diagnostic in tree.Diagnostics)
                if (diagnostic.Severity == LanguageDiagnosticSeverity.Error)
                    throw new InvalidOperationException("Finish the incomplete source before applying a designer change.");
            MAXForgeSourceSynchronizer writer = new MAXForgeSourceSynchronizer(tree);
            foreach (MAXForgeRollout old in before.Rollouts)
            {
                MAXForgeRollout current = after.FindRollout(old.Id);
                if (current == null) throw new InvalidOperationException("Remove whole rollouts in source so their custom code can be reviewed.");
                SyntaxNode node = RolloutSourceProjection.FindDeclaration(tree.Root, old.Name, old.SourceOwner);
                if (node == null) throw new InvalidOperationException("This rollout has no directly editable source declaration.");
                writer.Rollout(node, old, current);
            }
            foreach (MAXForgeRollout current in after.Rollouts)
                if (before.FindRollout(current.Id) == null)
                {
                    string declaration = new MAXForgeRolloutGenerator().Generate(current).Replace("\r\n", writer.newline);
                    SyntaxNode generated = MaxScriptParser.Parse(new SourceText(declaration, null)).Root.Children[0];
                    SyntaxNode body = Body(generated);
                    declaration = declaration.Insert(body.Span.Start, "width:" + Number(current.Width) + " height:" + Number(current.Height) + writer.newline);
                    if (after.GenerateCreateDialog) declaration += writer.newline + "createDialog " + current.Name + " " + Number(current.Width) + " " + Number(current.Height) + writer.newline;
                    writer.Replace(new SourceSpan(tree.Source.Length, 0), writer.newline + declaration);
                }
            string result = writer.Apply();
            if (result != tree.Source.Text)
            {
                SyntaxTree check = MaxScriptParser.Parse(new SourceText(result, tree.Source.FileName));
                RolloutSourceProjection projection = RolloutSourceProjection.Create(check);
                if (!projection.CanApply) throw new InvalidOperationException("The designer change could not be represented safely: " + String.Join(" ", new List<string>(projection.Messages).ToArray()));
            }
            return result;
        }

        private void Rollout(SyntaxNode node, MAXForgeRollout old, MAXForgeRollout current)
        {
            bool nested = !String.IsNullOrEmpty(old.SourceOwner);
            if (old.SourceOwner != current.SourceOwner) throw new InvalidOperationException("Change definition ownership in source.");
            if (nested && old.Name != current.Name) throw new InvalidOperationException("Rename plugin rollouts in source with their parameter-block bindings.");
            if (current.Width > 10000 || current.Height > 10000) throw new InvalidOperationException("Designer dimensions must be at most 10,000.");
            if (old.Name != current.Name) Rename(node, old.Name, current.Name, node);
            if (old.Title != current.Title) Caption(node, current.Title);
            if (old.Width != current.Width) { Argument(node, "width", Number(current.Width)); if (!nested) DialogSize(old.Name, "width", 2, current.Width); }
            if (old.Height != current.Height) { Argument(node, "height", Number(current.Height)); if (!nested) DialogSize(old.Name, "height", 3, current.Height); }
            if (old.Enabled != current.Enabled || old.Visible != current.Visible)
                throw new InvalidOperationException("Change rollout enabled/visible behavior in MAXScript; it is not a static layout field.");
            SyntaxNode body = Body(node);
            foreach (MAXForgeControlDefinition previous in old.Controls)
            {
                SyntaxNode control = FindControl(body, previous.Name);
                if (control == null) throw new InvalidOperationException("The control declaration could not be located: " + previous.Name);
                MAXForgeControlDefinition next = current.FindControl(previous.Id);
                if (nested && (next == null || previous.Name != next.Name))
                    throw new InvalidOperationException("Rename or remove plugin controls in source with their parameter-block bindings.");
                if (next == null)
                {
                    Replace(control.Span, String.Empty);
                    foreach (SyntaxNode handler in body.Children)
                        if (handler.Kind == SyntaxKind.EventHandler && Same(handler.Name, previous.Name))
                            Replace(handler.Span, "-- Handler retained for deleted control:" + newline + "-- " + handler.Text.Replace("\r\n", "\n").Replace("\n", newline + "-- ") + newline);
                    continue;
                }
                if (next.X > 10000 || next.Y > 10000 || next.Width > 10000 || next.Height > 10000) throw new InvalidOperationException("Designer layout values must be at most 10,000.");
                if (previous.Name != next.Name) Rename(control, previous.Name, next.Name, node);
                if (Same(previous.ControlType, "timer") && (previous.X != next.X || previous.Y != next.Y || previous.Width != next.Width || previous.Height != next.Height))
                    throw new InvalidOperationException("Timers are nonvisual. Edit their interval and active state in source.");
                if (previous.Text != next.Text) Caption(control, next.Text);
                if (previous.X != next.X || previous.Y != next.Y) Argument(control, "pos", "[" + Number(next.X) + "," + Number(next.Y) + "]");
                if (previous.Width != next.Width) Argument(control, "width", Number(next.Width));
                if (previous.Height != next.Height) Argument(control, "height", Number(next.Height));
                if (previous.Enabled != next.Enabled) Argument(control, "enabled", next.Enabled ? "true" : "false");
                if (previous.Visible != next.Visible) Argument(control, "visible", next.Visible ? "true" : "false");
                foreach (KeyValuePair<string, string> parameter in next.Properties)
                {
                    if (Same(parameter.Key, "pos") || Same(parameter.Key, "width") || Same(parameter.Key, "height") ||
                        Same(parameter.Key, "enabled") || Same(parameter.Key, "visible")) continue;
                    if (previous.GetProperty(parameter.Key) == parameter.Value) continue;
                    if (String.IsNullOrWhiteSpace(parameter.Value))
                    {
                        foreach (SyntaxNode argument in control.Children)
                            if (argument.Kind == SyntaxKind.NamedArgument && Same(argument.Name, parameter.Key)) Replace(argument.Span, String.Empty);
                    }
                    else Argument(control, parameter.Key, parameter.Value);
                }
                if (previous.TabOrder != next.TabOrder) throw new InvalidOperationException("Change control declaration order in MAXScript; Tab Order cannot safely reorder custom code.");
            }
            StringBuilder added = new StringBuilder();
            foreach (MAXForgeControlDefinition control in current.Controls)
                if (old.FindControl(control.Id) == null)
                {
                    MAXForgeRollout temporary = new MAXForgeRollout(); temporary.AddControl(control);
                    SyntaxTree generated = MaxScriptParser.Parse(new SourceText(new MAXForgeRolloutGenerator().Generate(temporary), null));
                    SyntaxNode declaration = FindControl(Body(generated.Root.Children[0]), control.Name);
                    if (declaration == null) throw new InvalidOperationException("Unsupported control declaration: " + control.ControlType);
                    added.Append(newline).Append("    ").Append(declaration.Text);
                }
            // New declarations precede handlers/functions that may reference them.
            if (added.Length > 0) Replace(new SourceSpan(body.Span.Start + 1, 0), added.Append(newline).ToString());
        }

        private void Rename(SyntaxNode declaration, string oldName, string newName, SyntaxNode rollout)
        {
            Replace(declaration.Children[0].Span, newName);
            if (semantics == null) semantics = SemanticModel.Analyze(tree, null, CancellationToken.None);
            foreach (SymbolReference reference in semantics.References)
                if (reference.Resolution == ReferenceResolution.SourceSymbol && reference.Symbol.Declaration.Span.Equals(declaration.Span))
                    Replace(reference.Syntax.Span, newName);
            // Event target names are headers, not semantic expression references.
            foreach (SyntaxNode handler in Body(rollout).Children)
                if (handler.Kind == SyntaxKind.EventHandler && Same(handler.Name, oldName) && handler.Children.Count > 0)
                    Replace(handler.Children[0].Span, newName);
        }
        private void DialogSize(string rollout, string name, int position, int value)
        {
            foreach (SyntaxNode node in tree.Root.Children)
            {
                if (node.Kind != SyntaxKind.CallExpression || node.Children.Count < 2 || !Same(node.Children[0].Name, "createDialog") || !Same(node.Children[1].Name, rollout)) continue;
                SyntaxNode named = Find(node, SyntaxKind.NamedArgument, name);
                if (named != null) Replace(named.Children[0].Span, Number(value));
                else if (node.Children.Count > position && node.Children[position].Kind != SyntaxKind.NamedArgument) Replace(node.Children[position].Span, Number(value));
                else Argument(node, name, Number(value));
            }
        }
        private void Caption(SyntaxNode node, string value)
        {
            foreach (SyntaxNode child in node.Children)
                if (child.Kind == SyntaxKind.StringLiteral) { Replace(child.Span, Quote(value)); return; }
            Replace(new SourceSpan(node.Children[0].Span.End, 0), " " + Quote(value));
        }
        private void Argument(SyntaxNode node, string name, string value)
        {
            bool found = false;
            foreach (SyntaxNode child in node.Children)
                if (child.Kind == SyntaxKind.NamedArgument && Same(child.Name, name))
                { Replace(child.Children[0].Span, value); found = true; }
            if (!found)
            {
                int end = node.Span.End;
                if (node.Kind == SyntaxKind.RolloutDefinition)
                {
                    end = node.Children[0].Span.End;
                    foreach (SyntaxNode child in node.Children) if (child.Kind != SyntaxKind.Block) end = child.Span.End;
                }
                Replace(new SourceSpan(end, 0), " " + name + ":" + value);
            }
        }
        private void Replace(SourceSpan span, string text)
        {
            foreach (Edit edit in edits)
                if (edit.Span.Equals(span))
                { if (span.Length == 0) edit.Text += text; else if (edit.Text != text) throw new InvalidOperationException("Conflicting source edits."); return; }
            edits.Add(new Edit { Span = span, Text = text });
        }
        private string Apply()
        {
            edits.Sort(delegate(Edit a, Edit b) { return b.Span.Start.CompareTo(a.Span.Start); });
            StringBuilder result = new StringBuilder(tree.Source.Text);
            int boundary = tree.Source.Length;
            foreach (Edit edit in edits)
            {
                if (edit.Span.End > boundary) throw new InvalidOperationException("Overlapping source edits were rejected.");
                result.Remove(edit.Span.Start, edit.Span.Length); result.Insert(edit.Span.Start, edit.Text); boundary = edit.Span.Start;
            }
            return result.ToString();
        }
        private static SyntaxNode Find(SyntaxNode parent, SyntaxKind kind, string name)
        { foreach (SyntaxNode node in parent.Children) if (node.Kind == kind && Same(node.Name, name)) return node; return null; }
        private static SyntaxNode FindControl(SyntaxNode parent, string name)
        {
            SyntaxNode direct = Find(parent, SyntaxKind.ControlDefinition, name); if (direct != null) return direct;
            foreach (SyntaxNode group in parent.Children)
                if (group.Kind == SyntaxKind.GroupDefinition) { SyntaxNode found = FindControl(Body(group), name); if (found != null) return found; }
            return null;
        }
        private static SyntaxNode Body(SyntaxNode node)
        { foreach (SyntaxNode child in node.Children) if (child.Kind == SyntaxKind.Block) return child; throw new InvalidOperationException("Missing rollout body."); }
        private static bool Same(string a, string b) { return String.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
        private static string Number(int value) { return value.ToString(CultureInfo.InvariantCulture); }
        private static string Quote(string value) { return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t") + "\""; }
    }
}
