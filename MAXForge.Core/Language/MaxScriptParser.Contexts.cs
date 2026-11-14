using System;
using System.Collections.Generic;

namespace MaxForge.Language
{
    public sealed partial class MaxScriptParser
    {
        private static readonly HashSet<string> ContextNames = new HashSet<string>(
            ("animate undo redraw quiet printAllElements defaultAction MXSCallstackCaptureEnabled " +
             "dontRepeatMessages macroRecorderEmitterEnabled coordsys about").Split(' '), StringComparer.OrdinalIgnoreCase);

        private bool IsContextStart()
        {
            return Word("with") || Word("at") || Word("in") || ContextNames.Contains(Current.Text);
        }

        private SyntaxNode Context()
        {
            int start = Current.Span.Start;
            bool sticky = Word("set");
            if (sticky) Take();
            List<SyntaxNode> parts = new List<SyntaxNode>();
            do
            {
                Lines();
                int clauseStart = Current.Span.Start;
                string prefix = null;
                if (Word("with") || Word("at") || Word("in")) prefix = Take().Text.ToLowerInvariant();
                string context;
                if (prefix == "in" && !Word("coordsys")) context = "in";
                else
                {
                    context = Current.Text.ToLowerInvariant();
                    if (ContextNames.Contains(context) || context == "time" || context == "level") Take();
                    else
                    {
                        parts.Add(Missing("a context name"));
                        break;
                    }
                }
                List<SyntaxNode> values = new List<SyntaxNode>();
                if (context == "undo" && (At(TokenKind.String) || At(TokenKind.VerbatimString))) values.Add(Operand());
                if (context == "coordsys" && (Word("local") || Word("world") || Word("parent") || Word("screen") || Word("grid")))
                {
                    SyntaxToken coordinate = Take();
                    values.Add(Node(SyntaxKind.Literal, coordinate.Span.Start, coordinate.Text, "coordinate system"));
                }
                else values.Add(Expression(9, false));
                parts.Add(Node(SyntaxKind.ContextClause, clauseStart, context, prefix, values.ToArray()));
                if (sticky) break;
                if (!At(TokenKind.Comma)) break;
                Take();
            } while (!At(TokenKind.EndOfFile));
            if (!sticky) parts.Add(Expression(0, true));
            return Node(SyntaxKind.ContextExpression, start, null, sticky ? "set" : null, parts.ToArray());
        }

        private SyntaxNode MaxCommand()
        {
            int start = Take().Span.Start;
            List<SyntaxNode> words = new List<SyntaxNode>();
            while (!At(TokenKind.NewLine) && !At(TokenKind.Semicolon) && !At(TokenKind.CloseParen) && !At(TokenKind.EndOfFile))
            {
                if (Current.Kind != TokenKind.Identifier && Current.Kind != TokenKind.Keyword) break;
                SyntaxToken word = Take();
                words.Add(Node(SyntaxKind.Literal, word.Span.Start, word.Text, "command word"));
            }
            if (words.Count == 0) words.Add(Missing("a MAX command"));
            // The command is represented, never executed or assumed available in the target runtime.
            return NodeList(SyntaxKind.MaxCommand, start, null, words);
        }
    }
}
