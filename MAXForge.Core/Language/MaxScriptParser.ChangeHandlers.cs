using System;
using System.Collections.Generic;

namespace MaxForge.Language
{
    public sealed partial class MaxScriptParser
    {
        private static readonly HashSet<string> ChangeAttributes = new HashSet<string>(
            "topology geometry name names transform select parameters subAnimStructure controller children".Split(' '),
            StringComparer.OrdinalIgnoreCase);

        private SyntaxNode ChangeHandler()
        {
            int start = Take().Span.Start;
            Lines();
            string attribute = null;
            // A contextual attribute name can itself be the deletion target.
            if (ChangeAttributes.Contains(Current.Text) && !Next.IsWord("deleted") &&
                Next.Kind != TokenKind.Dot && Next.Kind != TokenKind.OpenBracket)
                attribute = Take().Text;
            List<SyntaxNode> parts = new List<SyntaxNode>();
            // Object sets, paths, arrays, properties and parenthesized expressions are
            // operands. Do not consume change/deleted as arguments to a target name.
            parts.Add(Expression(9, false));
            Lines();
            string action = null;
            if (attribute != null && (Word("change") || Word("changes"))) action = Take().Text;
            else if (attribute == null && Word("deleted")) action = Take().Text;
            else Error(attribute == null ? "Expected 'deleted' after the watched objects." :
                "Expected 'change' or 'changes' after the watched objects.");

            HashSet<string> options = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (action != null)
            {
                Lines();
                while (NamedArgumentAhead())
                {
                    SyntaxToken option = Take(); Take();
                    if (!option.IsWord("id") && !option.IsWord("handleAt"))
                        diagnostics.Add(new LanguageDiagnostic("MXP007", LanguageDiagnosticSeverity.Warning,
                            "Unrecognized change-handler option retained in source.", lex.Source, option.Span,
                            option.Text, null));
                    if (!options.Add(option.Text))
                        diagnostics.Add(new LanguageDiagnostic("MXP008", LanguageDiagnosticSeverity.Error,
                            "Duplicate change-handler option.", lex.Source, option.Span, option.Text, null));
                    Lines();
                    SyntaxNode value = NamedArgumentAhead() || Word("do") ? Missing("an option value") : Expression(9, false);
                    parts.Add(Node(SyntaxKind.NamedArgument, option.Span.Start, option.Text, null, value));
                    Lines();
                }
                if (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier))
                {
                    SyntaxNode parameter = Name();
                    parts.Add(Node(SyntaxKind.Parameter, parameter.Span.Start, parameter.Name, "change handler", parameter));
                }
                Lines();
            }
            if (Word("do"))
            {
                Take();
                parts.Add(Expression(0, true));
            }
            else parts.Add(Missing("'do' and a change-handler body"));
            return Node(SyntaxKind.ChangeHandler, start, attribute, action, parts.ToArray());
        }
    }
}
