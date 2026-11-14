using System;
using System.Collections.Generic;

namespace MaxForge.Language
{
    public sealed partial class MaxScriptParser
    {
        private static readonly HashSet<string> ControlTypes = new HashSet<string>(
            ("label button edittext combobox dropdownlist listbox multilistbox spinner slider pickbutton " +
             "radiobuttons checkbox checkbutton colorpicker mapbutton materialbutton progressbar timer bitmap " +
             "groupbox hyperlink subrollout dotnetcontrol activexcontrol curvecontrol angle menuitem separator submenu").Split(' '),
            StringComparer.OrdinalIgnoreCase);

        private bool WordAfterLines(string value)
        {
            int look = index;
            while (tokens[look].Kind == TokenKind.NewLine && look < tokens.Count - 1) look++;
            return tokens[look].IsWord(value);
        }

        private SyntaxNode ForLoop()
        {
            int start = Take().Span.Start;
            List<SyntaxNode> parts = new List<SyntaxNode>();
            SyntaxNode variable = Name();
            parts.Add(Node(SyntaxKind.Parameter, variable.Span.Start, variable.Name, "loop", variable));
            if (At(TokenKind.Comma))
            {
                Take(); variable = Name();
                parts.Add(Node(SyntaxKind.Parameter, variable.Span.Start, variable.Name, "loop", variable));
            }
            string sourceKind = Current.Text;
            if (Word("in") || At(TokenKind.Assign)) Take(); else Error("Expected 'in' or '=' after the loop variable.");
            parts.Add(Expression(0, true));
            foreach (string clause in new string[] { "to", "by", "while", "where" })
            {
                if (WordAfterLines(clause))
                {
                    Lines(); int clauseStart = Take().Span.Start;
                    parts.Add(Node(SyntaxKind.NamedArgument, clauseStart, clause, null, Expression(0, true)));
                }
            }
            Lines();
            string mode = Current.Text;
            if (Word("do") || Word("collect")) Take(); else Error("Expected 'do' or 'collect' in the loop.");
            parts.Add(Expression(0, true));
            return Node(SyntaxKind.ForExpression, start, null, sourceKind + " " + mode, parts.ToArray());
        }

        private SyntaxNode CaseExpression()
        {
            int start = Take().Span.Start;
            List<SyntaxNode> parts = new List<SyntaxNode>();
            if (!Word("of")) parts.Add(Expression(0, true));
            Lines(); ExpectWord("of"); Lines();
            if (!Expect(TokenKind.OpenParen)) return NodeList(SyntaxKind.CaseExpression, start, null, parts);
            Separators();
            while (!At(TokenKind.CloseParen) && !At(TokenKind.EndOfFile))
            {
                int before = index;
                int itemStart = Current.Span.Start;
                List<SyntaxNode> item = new List<SyntaxNode>();
                bool fallback = Word("default");
                if (fallback) Take(); else item.Add(Expression(0, true));
                Expect(TokenKind.Colon);
                item.Add(Expression(0, true));
                parts.Add(NodeList(SyntaxKind.CaseItem, itemStart, fallback ? "default" : null, item));
                RecoverProgress(before, parts);
                Separators();
            }
            Expect(TokenKind.CloseParen);
            return NodeList(SyntaxKind.CaseExpression, start, null, parts);
        }

        private bool IsDefinitionStart()
        {
            return Word("struct") || Word("rollout") || Word("utility") || Word("macroscript") ||
                Word("plugin") || Word("attributes") || Word("tool") || Word("rcmenu");
        }

        private SyntaxNode Definition()
        {
            int start = Current.Span.Start;
            string type = Take().Text.ToLowerInvariant();
            SyntaxKind kind;
            switch (type)
            {
                case "struct": kind = SyntaxKind.StructDefinition; break;
                case "rollout": kind = SyntaxKind.RolloutDefinition; break;
                case "utility": kind = SyntaxKind.UtilityDefinition; break;
                case "macroscript": kind = SyntaxKind.MacroScriptDefinition; break;
                case "plugin": kind = SyntaxKind.PluginDefinition; break;
                case "attributes": kind = SyntaxKind.AttributesDefinition; break;
                case "tool": kind = SyntaxKind.ToolDefinition; break;
                default: kind = SyntaxKind.MenuDefinition; break;
            }
            List<SyntaxNode> parts = new List<SyntaxNode>();
            if (type == "plugin") parts.Add(Name()); // superclass is retained, not claimed supported.
            SyntaxNode name = Name(); parts.Add(name);
            if (At(TokenKind.String) || At(TokenKind.VerbatimString)) parts.Add(Operand());
            HeaderArguments(parts);
            Lines();
            parts.Add(DefinitionBody(kind));
            return NodeList(kind, start, name.Name, parts);
        }

        private bool NamedArgumentAhead()
        {
            return (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier) || At(TokenKind.Keyword)) && Next.Kind == TokenKind.Colon;
        }

        private void HeaderArguments(List<SyntaxNode> parts)
        {
            while (true)
            {
                int look = index;
                while (tokens[look].Kind == TokenKind.NewLine && look < tokens.Count - 1) look++;
                if (look + 1 >= tokens.Count || tokens[look + 1].Kind != TokenKind.Colon) break;
                Lines();
                if (!NamedArgumentAhead()) break;
                SyntaxToken key = Take(); Take(); Lines();
                parts.Add(Node(SyntaxKind.NamedArgument, key.Span.Start, key.Text, null, Expression(9, false)));
            }
        }

        private SyntaxNode DefinitionBody(SyntaxKind owner)
        {
            if (++depth > 256)
            {
                depth--;
                int start = Current.Span.Start;
                diagnostics.Add(new LanguageDiagnostic("MXP004", LanguageDiagnosticSeverity.Error,
                    "Definition nesting exceeds the analysis limit; this body is retained as unsupported source.",
                    lex.Source, Current.Span, null, null));
                if (!At(TokenKind.OpenParen)) return Missing("a definition body");
                int nesting = 0;
                do
                {
                    SyntaxToken token = Take();
                    if (token.Kind == TokenKind.OpenParen || token.Kind == TokenKind.ArrayStart) nesting++;
                    else if (token.Kind == TokenKind.CloseParen) nesting--;
                } while (nesting > 0 && !At(TokenKind.EndOfFile));
                return Node(SyntaxKind.Unknown, start, null, null);
            }
            try { return DefinitionBodyCore(owner); }
            finally { depth--; }
        }

        private SyntaxNode DefinitionBodyCore(SyntaxKind owner)
        {
            int start = Current.Span.Start;
            if (!Expect(TokenKind.OpenParen)) return Missing("a definition body");
            List<SyntaxNode> members = new List<SyntaxNode>();
            string visibility = "public";
            Separators();
            while (!At(TokenKind.CloseParen) && !At(TokenKind.EndOfFile))
            {
                int before = index;
                if (owner == SyntaxKind.StructDefinition && (Word("public") || Word("private")))
                {
                    SyntaxToken access = Take(); visibility = access.Text.ToLowerInvariant();
                    members.Add(Node(SyntaxKind.VisibilityClause, access.Span.Start, visibility, null));
                }
                else if (Word("on")) members.Add(Handler(owner));
                else if (Word("parameters")) members.Add(ParameterBlock());
                else if (Word("group") && (owner == SyntaxKind.RolloutDefinition || owner == SyntaxKind.UtilityDefinition))
                {
                    int groupStart = Take().Span.Start;
                    SyntaxNode title = Operand(); Lines();
                    members.Add(Node(SyntaxKind.GroupDefinition, groupStart, null, null, title, DefinitionBody(owner)));
                }
                else if ((owner == SyntaxKind.RolloutDefinition || owner == SyntaxKind.UtilityDefinition || owner == SyntaxKind.MenuDefinition) &&
                    ControlTypes.Contains(Current.Text)) members.Add(Control());
                else if (owner == SyntaxKind.StructDefinition && (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier)) &&
                    !Word("fn") && !Word("function"))
                {
                    SyntaxNode name = Name();
                    List<SyntaxNode> parts = new List<SyntaxNode>(); parts.Add(name);
                    if (At(TokenKind.Assign)) { Take(); parts.Add(Expression(0, true)); }
                    members.Add(Node(SyntaxKind.StructMember, name.Span.Start, name.Name, visibility, parts.ToArray()));
                }
                else if (owner == SyntaxKind.ParameterBlock && (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier)))
                {
                    SyntaxNode name = Name();
                    List<SyntaxNode> parts = new List<SyntaxNode>(); parts.Add(name);
                    HeaderArguments(parts);
                    members.Add(NodeList(SyntaxKind.ParameterDefinition, name.Span.Start, name.Name, parts));
                }
                else members.Add(Expression(0, true));
                RecoverProgress(before, members);
                if (At(TokenKind.Comma)) Take();
                Separators();
            }
            Expect(TokenKind.CloseParen);
            return NodeList(SyntaxKind.Block, start, null, members);
        }

        private void RecoverProgress(int before, List<SyntaxNode> nodes)
        {
            if (before != index || At(TokenKind.EndOfFile)) return;
            SyntaxToken unknown = Take();
            diagnostics.Add(new LanguageDiagnostic("MXP003", LanguageDiagnosticSeverity.Warning,
                "Unsupported or misplaced token retained in source.", lex.Source, unknown.Span, null, null));
            nodes.Add(Node(SyntaxKind.Unknown, unknown.Span.Start, null, null));
        }

        private SyntaxNode ParameterBlock()
        {
            int start = Take().Span.Start;
            SyntaxNode name = Name();
            List<SyntaxNode> parts = new List<SyntaxNode>(); parts.Add(name);
            HeaderArguments(parts); Lines();
            parts.Add(DefinitionBody(SyntaxKind.ParameterBlock));
            return NodeList(SyntaxKind.ParameterBlock, start, name.Name, parts);
        }

        private SyntaxNode Handler(SyntaxKind owner)
        {
            int start = Take().Span.Start;
            List<SyntaxNode> parts = new List<SyntaxNode>();
            while (!Word("do") && !Word("return") && !At(TokenKind.EndOfFile) && !At(TokenKind.CloseParen))
            {
                if (At(TokenKind.NewLine) && DeclarationAfterLines()) break;
                Lines();
                if (Word("do") || Word("return")) break;
                if (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier) || At(TokenKind.Keyword))
                {
                    SyntaxToken identifier = Take();
                    parts.Add(Node(SyntaxKind.Identifier, identifier.Span.Start, identifier.Text, null));
                }
                else break;
            }
            string action = Current.Text;
            bool hasBody = Word("do") || Word("return");
            if (hasBody) Take();
            else Error("Expected 'do' or 'return' after an event header.");
            string name = parts.Count == 0 ? null : parts[0].Name;
            int parameterStart = owner == SyntaxKind.StructDefinition || owner == SyntaxKind.PluginDefinition ||
                owner == SyntaxKind.MacroScriptDefinition || owner == SyntaxKind.ToolDefinition ? 1 : 2;
            for (int i = parameterStart; i < parts.Count; i++)
            {
                SyntaxNode parameter = parts[i];
                parts[i] = new SyntaxNode(SyntaxKind.Parameter, lex.Source, parameter.Span, parameter.Name,
                    "event", new SyntaxNode[] { parameter });
            }
            // A missing header terminator must not consume the next member as this handler's body.
            if (hasBody) parts.Add(Expression(0, true));
            else parts.Add(new SyntaxNode(SyntaxKind.Missing, lex.Source,
                new SourceSpan(Current.Span.Start, 0), "an event body", null, new SyntaxNode[0]));
            return Node(SyntaxKind.EventHandler, start, name, action, parts.ToArray());
        }

        private bool DeclarationAfterLines()
        {
            int look = index;
            while (look < tokens.Count - 1 && tokens[look].Kind == TokenKind.NewLine) look++;
            SyntaxToken token = tokens[look];
            return token.IsWord("on") || token.IsWord("fn") || token.IsWord("function") || token.IsWord("mapped") ||
                token.IsWord("local") || token.IsWord("global") || token.IsWord("persistent") ||
                token.IsWord("parameters") || token.IsWord("rollout") || token.IsWord("struct") ||
                token.IsWord("plugin") || token.IsWord("attributes") || token.IsWord("macroscript") ||
                token.IsWord("utility") || token.IsWord("group") || ControlTypes.Contains(token.Text);
        }

        private SyntaxNode Control()
        {
            int start = Current.Span.Start;
            string type = Take().Text;
            SyntaxNode name = Name();
            List<SyntaxNode> parts = new List<SyntaxNode>(); parts.Add(name);
            if (At(TokenKind.String) || At(TokenKind.VerbatimString)) parts.Add(Operand());
            HeaderArguments(parts);
            if (String.Equals(type, "submenu", StringComparison.OrdinalIgnoreCase))
            {
                Lines(); parts.Add(DefinitionBody(SyntaxKind.MenuDefinition));
            }
            return Node(SyntaxKind.ControlDefinition, start, name.Name, type, parts.ToArray());
        }
    }
}
