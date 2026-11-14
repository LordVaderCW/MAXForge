using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MaxForge.Language
{
    public interface ISourcePropertyEdit
    {
        int Offset { get; }
        string OriginalSource { get; }
        string Apply(string currentSource);
    }
    /// <summary>An authored floater call, not an evaluated runtime window.</summary>
    public sealed class FloaterSourceDefinition : ISourcePropertyEdit
    {
        private readonly SyntaxNode call;
        private readonly string source;
        internal FloaterSourceDefinition(SyntaxNode node, string name)
        {
            call = node; source = node.Source.Text; Name = name;
            TitleExpression = node.Children[1].Text;
            WidthExpression = node.Children[2].Text;
            HeightExpression = node.Children[3].Text;
        }
        [Category("Identity"), ReadOnly(true)] public string Name { get; private set; }
        [Category("Source"), Description("MAXScript string or expression. Editing replaces only this argument.")]
        public string TitleExpression { get; set; }
        [Category("Source")] public string WidthExpression { get; set; }
        [Category("Source")] public string HeightExpression { get; set; }
        [Browsable(false)] public int Offset { get { return call.Span.Start; } }
        [Browsable(false)] public string OriginalSource { get { return source; } }
        public string Apply(string currentSource)
        {
            if (currentSource != source) throw new InvalidOperationException("Floater source changed. Select the floater again before editing.");
            string[] values = { TitleExpression, WidthExpression, HeightExpression };
            string result = source;
            for (int index = 2; index >= 0; index--)
            {
                string value = values[index];
                SyntaxNode old = call.Children[index + 1];
                if (value == old.Text) continue;
                SyntaxTree parsed = MaxScriptParser.Parse(new SourceText(value ?? String.Empty, null));
                foreach (LanguageDiagnostic diagnostic in parsed.Diagnostics)
                    if (diagnostic.Severity == LanguageDiagnosticSeverity.Error) throw new InvalidOperationException("Enter a valid MAXScript argument expression.");
                if (parsed.Root.Children.Count != 1 || parsed.Comments.Count != 0)
                    throw new InvalidOperationException("Enter one MAXScript argument expression.");
                // Parentheses preserve argument boundaries for compound expressions.
                string replacement = "(" + value + ")";
                result = result.Remove(old.Span.Start, old.Span.Length).Insert(old.Span.Start, replacement);
            }
            SyntaxTree checkedTree = MaxScriptParser.Parse(new SourceText(result, null));
            foreach (LanguageDiagnostic diagnostic in checkedTree.Diagnostics)
                if (diagnostic.Severity == LanguageDiagnosticSeverity.Error)
                    throw new InvalidOperationException("Floater edit would leave invalid source.");
            return result;
        }
    }

    public sealed class FloaterPanelSourceDefinition : ISourcePropertyEdit
    {
        private readonly SyntaxNode call;
        internal FloaterPanelSourceDefinition(SyntaxNode node)
        {
            call = node;
            Rollout = node.Children[1].Text;
            Host = node.Children.Count > 2 && node.Children[2].Kind != SyntaxKind.NamedArgument ? node.Children[2].Text : "Utility panel";
            SyntaxNode rolled = Argument("rolledUp"), border = Argument("border");
            RolledUpExpression = rolled == null ? "false" : rolled.Text;
            BorderExpression = border == null ? "true" : border.Text;
        }
        [Category("Identity"), ReadOnly(true)] public string Rollout { get; private set; }
        [Category("Identity"), ReadOnly(true)] public string Host { get; private set; }
        [Category("Source")] public string RolledUpExpression { get; set; }
        [Category("Source")] public string BorderExpression { get; set; }
        [Browsable(false)] public int Offset { get { return call.Span.Start; } }
        [Browsable(false)] public string OriginalSource { get { return call.Source.Text; } }
        private SyntaxNode Argument(string name)
        {
            foreach (SyntaxNode child in call.Children)
                if (child.Kind == SyntaxKind.NamedArgument && String.Equals(child.Name, name, StringComparison.OrdinalIgnoreCase) && child.Children.Count == 1)
                    return child.Children[0];
            return null;
        }
        public string Apply(string currentSource)
        {
            if (currentSource != OriginalSource) throw new InvalidOperationException("Panel source changed. Select the panel again before editing.");
            string[] names = { "rolledUp", "border" }, values = { RolledUpExpression, BorderExpression }, defaults = { "false", "true" };
            List<KeyValuePair<SourceSpan, string>> edits = new List<KeyValuePair<SourceSpan, string>>();
            string append = String.Empty;
            for (int i = 0; i < names.Length; i++)
            {
                SyntaxNode old = Argument(names[i]);
                if (values[i] == (old == null ? defaults[i] : old.Text)) continue;
                SyntaxTree parsed = MaxScriptParser.Parse(new SourceText(values[i] ?? String.Empty, null));
                if (parsed.Root.Children.Count != 1 || parsed.Comments.Count != 0 || parsed.Diagnostics.Count != 0)
                    throw new InvalidOperationException("Enter one valid MAXScript argument expression.");
                string expression = "(" + values[i] + ")";
                if (old == null) append += " " + names[i] + ":" + expression;
                else edits.Add(new KeyValuePair<SourceSpan, string>(old.Span, expression));
            }
            string result = currentSource.Insert(call.Span.End, append);
            edits.Sort(delegate(KeyValuePair<SourceSpan, string> a, KeyValuePair<SourceSpan, string> b) { return b.Key.Start.CompareTo(a.Key.Start); });
            foreach (KeyValuePair<SourceSpan, string> edit in edits) result = result.Remove(edit.Key.Start, edit.Key.Length).Insert(edit.Key.Start, edit.Value);
            foreach (LanguageDiagnostic diagnostic in MaxScriptParser.Parse(new SourceText(result, null)).Diagnostics)
                if (diagnostic.Severity == LanguageDiagnosticSeverity.Error) throw new InvalidOperationException("Panel edit would leave invalid source.");
            return result;
        }
    }

    public static class FloaterSourceProjection
    {
        public static ReadOnlyCollection<FloaterPanelSourceDefinition> FindPanels(SyntaxTree tree)
        {
            List<FloaterPanelSourceDefinition> result = new List<FloaterPanelSourceDefinition>();
            VisitPanels(tree.Root, result); return result.AsReadOnly();
        }
        private static void VisitPanels(SyntaxNode node, List<FloaterPanelSourceDefinition> result)
        {
            if (node.Kind == SyntaxKind.CallExpression && node.Children.Count >= 2 && node.Children[0].Kind == SyntaxKind.Identifier &&
                String.Equals(node.Children[0].Name, "addRollout", StringComparison.OrdinalIgnoreCase)) result.Add(new FloaterPanelSourceDefinition(node));
            foreach (SyntaxNode child in node.Children) VisitPanels(child, result);
        }
        public static ReadOnlyCollection<FloaterSourceDefinition> Find(SyntaxTree tree)
        {
            List<FloaterSourceDefinition> result = new List<FloaterSourceDefinition>();
            Visit(tree.Root, null, result);
            return result.AsReadOnly();
        }
        private static void Visit(SyntaxNode node, SyntaxNode parent, List<FloaterSourceDefinition> result)
        {
            if (node.Kind == SyntaxKind.CallExpression && node.Children.Count >= 4 &&
                node.Children[0].Kind == SyntaxKind.Identifier &&
                String.Equals(node.Children[0].Name, "newRolloutFloater", StringComparison.OrdinalIgnoreCase))
            {
                string name = "line " + node.Source.GetPosition(node.Span.Start).Line;
                if (parent != null && (parent.Kind == SyntaxKind.AssignmentExpression || parent.Kind == SyntaxKind.VariableDeclarator) &&
                    parent.Children.Count == 2 && parent.Children[1] == node && parent.Children[0].Kind == SyntaxKind.Identifier)
                    name = parent.Children[0].Name;
                result.Add(new FloaterSourceDefinition(node, name));
            }
            foreach (SyntaxNode child in node.Children) Visit(child, node, result);
        }
    }
}
