using System;
using System.Collections.Generic;
using System.Threading;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;

namespace MAXForge.Editor
{
    public enum MAXScriptStyle
    {
        Default, Keyword, FunctionDeclaration, FunctionCall, Variable, GlobalDeclaration,
        LocalDeclaration, StructDeclaration, RolloutDeclaration, MacroScriptDeclaration,
        ControlDeclaration, EventHandler, String, Number, Comment, Operator, Parenthesis,
        Bracket, Property, Name, ApiSymbol
    }

    public sealed class MAXScriptStyleSnapshot
    {
        internal MAXScriptStyleSnapshot(LanguageAnalysis analysis, byte[] styles, int[] levels,
            bool[] headers, Dictionary<int, int> brackets)
        { Analysis = analysis; Styles = styles; FoldLevels = levels; FoldHeaders = headers; Brackets = brackets; }
        public LanguageAnalysis Analysis { get; private set; }
        internal byte[] Styles { get; private set; }
        internal int[] FoldLevels { get; private set; }
        internal bool[] FoldHeaders { get; private set; }
        internal Dictionary<int, int> Brackets { get; private set; }
        public MAXScriptStyle StyleAt(int position)
        { return position >= 0 && position < Styles.Length ? (MAXScriptStyle)Styles[position] : MAXScriptStyle.Default; }
        public int MatchingBracket(int position)
        { int match; return Brackets.TryGetValue(position, out match) ? match : -1; }
    }

    /// <summary>Pure snapshot classification; never accesses a control or executes source.</summary>
    public static class MAXScriptSyntaxHighlighter
    {
        internal static IList<SourceSpan> ChangedStyles(MAXScriptStyleSnapshot previous, MAXScriptStyleSnapshot next, CancellationToken cancellation)
        {
            string text = next.Analysis.Tree.Source.Text;
            string old = previous == null ? String.Empty : previous.Analysis.Tree.Source.Text;
            int prefix = 0, suffix = 0;
            if (previous != null)
            {
                while (prefix < old.Length && prefix < text.Length && old[prefix] == text[prefix]) prefix++;
                while (suffix < old.Length - prefix && suffix < text.Length - prefix &&
                    old[old.Length - suffix - 1] == text[text.Length - suffix - 1]) suffix++;
            }
            List<SourceSpan> changed = new List<SourceSpan>();
            int run = -1;
            for (int i = 0; i <= text.Length; i++)
            {
                if ((i & 1023) == 0) cancellation.ThrowIfCancellationRequested();
                int oldIndex = i < prefix ? i : i >= text.Length - suffix ? i + old.Length - text.Length : -1;
                bool dirty = i < text.Length && (previous == null || oldIndex < 0 ||
                    next.Styles[i] != previous.Styles[oldIndex]);
                if (run >= 0 && (!dirty || next.Styles[i] != next.Styles[run]))
                { changed.Add(new SourceSpan(run, i - run)); run = -1; }
                if (dirty && run < 0) run = i;
            }
            return changed;
        }

        public static MAXScriptStyleSnapshot Analyze(string text, ApiRegistry registry, CancellationToken cancellation)
        {
            LanguageAnalysis analysis = LanguageAnalysis.Analyze(new SourceText(text, "Editor"), registry, cancellation);
            byte[] styles = new byte[text.Length];
            int count = analysis.Tree.Source.GetPosition(text.Length).Line;
            int[] deltas = new int[count + 1];
            bool[] headers = new bool[count];
            Dictionary<int, int> brackets = new Dictionary<int, int>();
            Stack<SyntaxToken> opens = new Stack<SyntaxToken>();
            foreach (SyntaxToken token in analysis.Tree.Tokens)
            {
                cancellation.ThrowIfCancellationRequested();
                MAXScriptStyle style = LexicalStyle(token.Kind);
                Paint(styles, token.Span, style);
                if (token.Kind == TokenKind.BlockComment)
                    Fold(analysis.Tree.Source, token.Span.Start, token.Span.End, deltas, headers);
                if (IsOpen(token.Kind)) opens.Push(token);
                else if (IsClose(token.Kind))
                {
                    int close = token.Span.Start;
                    brackets[close] = -1;
                    if (opens.Count != 0 && Matches(opens.Peek().Kind, token.Kind))
                    {
                        SyntaxToken open = opens.Pop();
                        int start = open.Span.End - 1; // #( and #{ point at the delimiter itself.
                        brackets[start] = close; brackets[close] = start;
                        Fold(analysis.Tree.Source, start, close, deltas, headers);
                    }
                }
            }
            foreach (SyntaxToken open in opens) brackets[open.Span.End - 1] = -1;
            Classify(analysis.Tree.Root, styles, cancellation);
            foreach (SymbolReference reference in analysis.Semantics.References)
                if (reference.Resolution == ReferenceResolution.ApiCandidates)
                    foreach (ApiSymbol api in reference.ApiCandidates)
                        if (MAXScriptCompletionProvider.HasEvidence(api))
                        { Paint(styles, reference.Syntax.Span, MAXScriptStyle.ApiSymbol); break; }
            int level = 0;
            int[] levels = new int[count];
            for (int i = 0; i < count; i++) { level += deltas[i]; levels[i] = Math.Max(0, level); }
            return new MAXScriptStyleSnapshot(analysis, styles, levels, headers, brackets);
        }

        private static void Fold(SourceText source, int start, int end, int[] deltas, bool[] headers)
        {
            int first = source.GetPosition(start).Line - 1;
            int last = source.GetPosition(Math.Max(start, end - 1)).Line - 1;
            if (last <= first) return;
            headers[first] = true; deltas[first + 1]++; deltas[last + 1]--;
        }
        private static bool IsOpen(TokenKind kind)
        { return kind == TokenKind.OpenParen || kind == TokenKind.OpenBracket || kind == TokenKind.ArrayStart || kind == TokenKind.BitArrayStart; }
        private static bool IsClose(TokenKind kind)
        { return kind == TokenKind.CloseParen || kind == TokenKind.CloseBracket || kind == TokenKind.CloseBrace; }
        private static bool Matches(TokenKind open, TokenKind close)
        { return close == TokenKind.CloseParen ? open == TokenKind.OpenParen || open == TokenKind.ArrayStart :
            close == TokenKind.CloseBracket ? open == TokenKind.OpenBracket : open == TokenKind.BitArrayStart; }
        private static MAXScriptStyle LexicalStyle(TokenKind kind)
        {
            switch (kind)
            {
                case TokenKind.Identifier: case TokenKind.QuotedIdentifier: return MAXScriptStyle.Variable;
                case TokenKind.Keyword: case TokenKind.PredefinedValue: return MAXScriptStyle.Keyword;
                case TokenKind.String: case TokenKind.VerbatimString: return MAXScriptStyle.String;
                case TokenKind.Number: case TokenKind.Time: return MAXScriptStyle.Number;
                case TokenKind.LineComment: case TokenKind.BlockComment: return MAXScriptStyle.Comment;
                case TokenKind.Name: return MAXScriptStyle.Name;
                case TokenKind.OpenParen: case TokenKind.CloseParen: case TokenKind.ArrayStart: return MAXScriptStyle.Parenthesis;
                case TokenKind.OpenBracket: case TokenKind.CloseBracket: case TokenKind.BitArrayStart: case TokenKind.CloseBrace: return MAXScriptStyle.Bracket;
                case TokenKind.Whitespace: case TokenKind.NewLine: case TokenKind.EndOfFile: case TokenKind.Path: return MAXScriptStyle.Default;
                default: return MAXScriptStyle.Operator;
            }
        }
        private static void Paint(byte[] styles, SourceSpan span, MAXScriptStyle style)
        { for (int i = span.Start; i < span.End && i < styles.Length; i++) styles[i] = (byte)style; }
        private static void Classify(SyntaxNode node, byte[] styles, CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            foreach (SyntaxNode child in node.Children) Classify(child, styles, cancellation);
            MAXScriptStyle style;
            switch (node.Kind)
            {
                case SyntaxKind.FunctionDefinition: style = MAXScriptStyle.FunctionDeclaration; break;
                case SyntaxKind.StructDefinition: style = MAXScriptStyle.StructDeclaration; break;
                case SyntaxKind.RolloutDefinition: style = MAXScriptStyle.RolloutDeclaration; break;
                case SyntaxKind.MacroScriptDefinition: style = MAXScriptStyle.MacroScriptDeclaration; break;
                case SyntaxKind.ControlDefinition:
                    style = MAXScriptStyle.ControlDeclaration;
                    if (node.Operation != null) Paint(styles, new SourceSpan(node.Span.Start, node.Operation.Length), style);
                    break;
                case SyntaxKind.CallExpression: style = MAXScriptStyle.FunctionCall; break;
                case SyntaxKind.PropertyExpression:
                    if (node.Children.Count > 1) Paint(styles, node.Children[1].Span, MAXScriptStyle.Property);
                    return;
                case SyntaxKind.EventHandler:
                    foreach (SyntaxNode child in node.Children)
                        if (child.Kind == SyntaxKind.Identifier) Paint(styles, child.Span, MAXScriptStyle.EventHandler);
                    return;
                case SyntaxKind.Declaration:
                    foreach (SyntaxNode variable in node.Children)
                        if (variable.Children.Count != 0) Paint(styles, variable.Children[0].Span,
                            node.Operation == "local" ? MAXScriptStyle.LocalDeclaration : MAXScriptStyle.GlobalDeclaration);
                    return;
                default: return;
            }
            if (node.Children.Count != 0 && node.Children[0].Kind == SyntaxKind.Identifier)
                Paint(styles, node.Children[0].Span, style);
        }
    }
}
