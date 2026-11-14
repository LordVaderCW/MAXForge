using System;
using System.Collections.Generic;
using System.Threading;

namespace MaxForge.Language
{
    /// <summary>Recoverable expression parser. Parsing never evaluates source or resolves file inclusion.</summary>
    public sealed partial class MaxScriptParser
    {
        private readonly LexResult lex;
        private readonly List<SyntaxToken> tokens = new List<SyntaxToken>();
        private readonly List<LanguageDiagnostic> diagnostics;
        private readonly CancellationToken cancellation;
        private int index;
        private int depth;
        private int lastEnd;

        private MaxScriptParser(LexResult lex, CancellationToken cancellation)
        {
            this.lex = lex;
            this.cancellation = cancellation;
            diagnostics = new List<LanguageDiagnostic>(lex.Diagnostics);
            bool continuation = false;
            foreach (SyntaxToken token in lex.Tokens)
            {
                if (token.Kind == TokenKind.LineContinuation) { continuation = true; continue; }
                if (token.IsTrivia) continue;
                if (continuation && token.Kind == TokenKind.NewLine) { continuation = false; continue; }
                if (continuation)
                {
                    diagnostics.Add(new LanguageDiagnostic("MXP001", LanguageDiagnosticSeverity.Error,
                        "A line continuation must be followed only by whitespace or comments before the line ends.",
                        lex.Source, token.Span, null, null));
                    continuation = false;
                }
                tokens.Add(token);
            }
        }

        public static SyntaxTree Parse(SourceText source) { return Parse(source, CancellationToken.None); }
        public static SyntaxTree Parse(SourceText source, CancellationToken cancellation)
        {
            LexResult lex = MaxScriptLexer.Lex(source, cancellation);
            MaxScriptParser parser = new MaxScriptParser(lex, cancellation);
            List<SyntaxNode> children = parser.Sequence(TokenKind.EndOfFile);
            SyntaxNode root = new SyntaxNode(SyntaxKind.CompilationUnit, source,
                new SourceSpan(0, source.Length), null, null, children);
            return new SyntaxTree(lex, root, parser.diagnostics);
        }

        private SyntaxToken Current { get { return tokens[index]; } }
        private SyntaxToken Next { get { return tokens[Math.Min(index + 1, tokens.Count - 1)]; } }
        private bool At(TokenKind kind) { return Current.Kind == kind; }
        private bool Word(string word) { return Current.IsWord(word); }
        private SyntaxToken Take()
        {
            cancellation.ThrowIfCancellationRequested();
            SyntaxToken result = Current;
            lastEnd = result.Span.End;
            if (index < tokens.Count - 1) index++;
            return result;
        }
        private void Lines() { while (At(TokenKind.NewLine)) Take(); }
        private void Separators() { while (At(TokenKind.NewLine) || At(TokenKind.Semicolon)) Take(); }
        private SyntaxNode Node(SyntaxKind kind, int start, string name, string operation, params SyntaxNode[] children)
        {
            return new SyntaxNode(kind, lex.Source, new SourceSpan(start, Math.Max(0, lastEnd - start)), name, operation, children);
        }
        private SyntaxNode NodeList(SyntaxKind kind, int start, string name, List<SyntaxNode> children)
        {
            return Node(kind, start, name, null, children.ToArray());
        }
        private void Error(string message)
        {
            diagnostics.Add(new LanguageDiagnostic("MXP002", LanguageDiagnosticSeverity.Error,
                message, lex.Source, Current.Span, null, null));
        }
        private SyntaxNode Missing(string expected)
        {
            Error("Expected " + expected + ".");
            return new SyntaxNode(SyntaxKind.Missing, lex.Source, new SourceSpan(Current.Span.Start, 0), expected, null, new SyntaxNode[0]);
        }
        private bool Expect(TokenKind kind)
        {
            if (At(kind)) { Take(); return true; }
            Error("Expected " + kind + "."); return false;
        }
        private void ExpectWord(string word)
        {
            if (Word(word)) Take(); else Error("Expected '" + word + "'.");
        }
        private SyntaxNode Name()
        {
            return Name(false);
        }

        private SyntaxNode Name(bool member)
        {
            if (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier) || (member && At(TokenKind.Keyword)))
            {
                SyntaxToken token = Take();
                return Node(SyntaxKind.Identifier, token.Span.Start, token.Text, null);
            }
            return Missing("an identifier");
        }

        private List<SyntaxNode> Sequence(TokenKind closing)
        {
            List<SyntaxNode> nodes = new List<SyntaxNode>();
            Separators();
            while (!At(closing) && !At(TokenKind.EndOfFile))
            {
                int before = index;
                nodes.Add(Expression(0, true));
                if (before == index)
                {
                    SyntaxToken unknown = Take();
                    diagnostics.Add(new LanguageDiagnostic("MXP003", LanguageDiagnosticSeverity.Warning,
                        "Unsupported or misplaced token retained in source.", lex.Source, unknown.Span, null, null));
                    nodes.Add(Node(SyntaxKind.Unknown, unknown.Span.Start, null, null));
                }
                if (At(TokenKind.Comma)) Take();
                Separators();
            }
            return nodes;
        }

        private SyntaxNode Expression(int minimum, bool allowCall)
        {
            if (++depth > 256)
            {
                depth--;
                Error("Expression nesting exceeds the analysis limit; remaining source is preserved.");
                SyntaxToken token = Take();
                return Node(SyntaxKind.Unknown, token.Span.Start, null, null);
            }
            try
            {
                SyntaxNode left = Prefix();
                if (allowCall && CanCall(left))
                {
                    List<SyntaxNode> arguments = new List<SyntaxNode>();
                    arguments.Add(left);
                    bool emptyCall = At(TokenKind.OpenParen) && Next.Kind == TokenKind.CloseParen;
                    if (emptyCall) { Take(); Take(); }
                    else
                    {
                        while (StartsArgument())
                        {
                            int before = index;
                            if (NamedArgumentAhead())
                            {
                                SyntaxToken name = Take(); Take(); Lines();
                                arguments.Add(Node(SyntaxKind.NamedArgument, name.Span.Start, name.Text, null, Expression(9, false)));
                            }
                            else arguments.Add(Expression(9, false));
                            if (index == before) break;
                        }
                    }
                    if (emptyCall || arguments.Count > 1) left = NodeList(SyntaxKind.CallExpression, left.Span.Start, null, arguments);
                }
                while (true)
                {
                    int precedence = Precedence(Current);
                    if (precedence < minimum) break;
                    SyntaxToken op = Take();
                    Lines();
                    bool assignment = precedence == 0;
                    SyntaxNode right = Expression(assignment || op.Kind == TokenKind.Power ? precedence : precedence + 1, true);
                    left = Node(assignment ? SyntaxKind.AssignmentExpression : SyntaxKind.BinaryExpression,
                        left.Span.Start, null, op.Text, left, right);
                }
                return left;
            }
            finally { depth--; }
        }

        private static int Precedence(SyntaxToken token)
        {
            switch (token.Kind)
            {
                case TokenKind.Assign: case TokenKind.PlusAssign: case TokenKind.MinusAssign:
                case TokenKind.MultiplyAssign: case TokenKind.DivideAssign: return 0;
                case TokenKind.Equal: case TokenKind.NotEqual: case TokenKind.Less: case TokenKind.LessEqual:
                case TokenKind.Greater: case TokenKind.GreaterEqual: return 3;
                case TokenKind.Range: return 4;
                case TokenKind.Plus: case TokenKind.Minus: return 5;
                case TokenKind.Star: case TokenKind.Slash: return 6;
                case TokenKind.Power: return 7;
            }
            if (token.IsWord("or")) return 1;
            if (token.IsWord("and")) return 2;
            if (token.IsWord("as")) return 8;
            return -1;
        }

        private static bool CanCall(SyntaxNode node)
        {
            return node.Kind == SyntaxKind.Identifier || node.Kind == SyntaxKind.GlobalReference ||
                node.Kind == SyntaxKind.PropertyExpression || node.Kind == SyntaxKind.IndexExpression || node.Kind == SyntaxKind.Block;
        }

        private bool StartsArgument()
        {
            // Keyword-shaped labels (for example format's to:) are contextual.
            // A bare 'to' still terminates the expression in a for-loop header.
            if (NamedArgumentAhead()) return true;
            switch (Current.Kind)
            {
                case TokenKind.Identifier: case TokenKind.QuotedIdentifier: case TokenKind.Number:
                case TokenKind.Time: case TokenKind.String: case TokenKind.VerbatimString: case TokenKind.Name:
                case TokenKind.Path: case TokenKind.OpenParen: case TokenKind.OpenBracket: case TokenKind.ArrayStart:
                case TokenKind.BitArrayStart: case TokenKind.GlobalScope: case TokenKind.Reference: return true;
            }
            // An adjacent sign belongs to an argument only when separated from the callee.
            if ((At(TokenKind.Minus) || At(TokenKind.Plus)) && Current.Span.Start > lastEnd &&
                Next.Span.Start == Current.Span.End) return true;
            return Word("true") || Word("false") || Word("on") || Word("off") || Word("ok") || Word("undefined") || Word("unsupplied");
        }

        private SyntaxNode Prefix()
        {
            Lines();
            int start = Current.Span.Start;
            if (Word("local") || Word("global") || Word("persistent")) return Declaration();
            if (Word("fn") || Word("function") || Word("mapped")) return Function();
            if (Word("for")) return ForLoop();
            if (Word("case")) return CaseExpression();
            if (Word("when")) return ChangeHandler();
            if (IsDefinitionStart()) return Definition();
            if (IsContextStart() || Word("set")) return Context();
            if (Word("max")) return MaxCommand();
            if (Word("if"))
            {
                Take(); SyntaxNode condition = Expression(0, true); Lines();
                string form = Current.Text;
                if (Word("then") || Word("do")) Take(); else Error("Expected 'then' or 'do'.");
                SyntaxNode yes = Expression(0, true);
                List<SyntaxNode> children = new List<SyntaxNode>(new SyntaxNode[] { condition, yes });
                if (WordAfterLines("else")) { Lines(); Take(); children.Add(Expression(0, true)); }
                return Node(SyntaxKind.IfExpression, start, null, form, children.ToArray());
            }
            if (Word("while"))
            {
                Take(); SyntaxNode condition = Expression(0, true); Lines(); ExpectWord("do");
                return Node(SyntaxKind.WhileExpression, start, null, null, condition, Expression(0, true));
            }
            if (Word("do"))
            {
                Take(); SyntaxNode body = Expression(0, true); Lines(); ExpectWord("while");
                return Node(SyntaxKind.DoWhileExpression, start, null, null, body, Expression(0, true));
            }
            if (Word("try"))
            {
                Take(); SyntaxNode body = Expression(0, true); Lines(); ExpectWord("catch");
                return Node(SyntaxKind.TryExpression, start, null, null, body, Expression(0, true));
            }
            if (Word("return")) { Take(); return Node(SyntaxKind.ReturnExpression, start, null, null, Expression(0, true)); }
            if (Word("continue")) { Take(); return Node(SyntaxKind.ContinueExpression, start, null, null); }
            if (Word("exit"))
            {
                Take();
                if (Word("with")) { Take(); return Node(SyntaxKind.ExitExpression, start, null, null, Expression(0, true)); }
                return Node(SyntaxKind.ExitExpression, start, null, null);
            }
            if (At(TokenKind.Minus) || At(TokenKind.Plus) || At(TokenKind.Reference) || Word("not"))
            {
                string operation = Take().Text;
                return Node(SyntaxKind.UnaryExpression, start, null, operation, Expression(operation == "not" ? 3 : 9, operation == "not"));
            }
            return Operand();
        }

        private SyntaxNode Operand()
        {
            int start = Current.Span.Start;
            SyntaxNode node;
            if (At(TokenKind.OpenParen))
            {
                Take(); List<SyntaxNode> children = Sequence(TokenKind.CloseParen); Expect(TokenKind.CloseParen);
                node = NodeList(SyntaxKind.Block, start, null, children);
            }
            else if (At(TokenKind.ArrayStart) || At(TokenKind.BitArrayStart) || At(TokenKind.OpenBracket))
            {
                TokenKind open = Take().Kind;
                TokenKind close = open == TokenKind.ArrayStart ? TokenKind.CloseParen :
                    open == TokenKind.BitArrayStart ? TokenKind.CloseBrace : TokenKind.CloseBracket;
                List<SyntaxNode> children = new List<SyntaxNode>();
                Lines();
                while (!At(close) && !At(TokenKind.EndOfFile))
                {
                    int before = index;
                    children.Add(Expression(0, true)); Lines();
                    if (!At(TokenKind.Comma) || before == index) break;
                    Take(); Lines();
                }
                Expect(close);
                node = NodeList(open == TokenKind.ArrayStart ? SyntaxKind.ArrayExpression :
                    open == TokenKind.BitArrayStart ? SyntaxKind.BitArrayExpression : SyntaxKind.PointExpression, start, null, children);
            }
            else if (At(TokenKind.GlobalScope)) { Take(); node = Node(SyntaxKind.GlobalReference, start, null, null, Name()); }
            else if (Word("throw"))
            {
                // throw is reserved but uses the documented function-call syntax.
                SyntaxToken token = Take();
                node = Node(SyntaxKind.Identifier, start, token.Text, "reserved function");
            }
            else if (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier)) node = Name();
            else if (At(TokenKind.Number) || At(TokenKind.Time) || At(TokenKind.Name) || At(TokenKind.Path) ||
                At(TokenKind.String) || At(TokenKind.VerbatimString) || At(TokenKind.ListenerResult) ||
                Word("true") || Word("false") || Word("on") || Word("off") || Word("ok") || Word("undefined") || Word("unsupplied"))
            {
                SyntaxToken token = Take();
                SyntaxKind kind = token.Kind == TokenKind.Name ? SyntaxKind.NameLiteral : token.Kind == TokenKind.Path ?
                    SyntaxKind.PathExpression : token.Kind == TokenKind.String || token.Kind == TokenKind.VerbatimString ?
                    SyntaxKind.StringLiteral : SyntaxKind.Literal;
                node = Node(kind, start, null, token.Kind.ToString());
            }
            else return Missing("an expression");
            while (true)
            {
                if (At(TokenKind.Dot)) { Take(); node = Node(SyntaxKind.PropertyExpression, start, null, null, node, Name(true)); }
                else if (At(TokenKind.OpenBracket) && !PointArgumentAhead())
                {
                    Take(); SyntaxNode subscript = Expression(0, true); Expect(TokenKind.CloseBracket);
                    node = Node(SyntaxKind.IndexExpression, start, null, null, node, subscript);
                }
                else break;
            }
            return node;
        }

        private bool PointArgumentAhead()
        {
            // A comma at the bracket's own level distinguishes a point operand from
            // a subscript, as in 'move object1 [10,20,30]'. Nested commas do not.
            int nesting = 0;
            for (int look = index + 1; look < tokens.Count; look++)
            {
                cancellation.ThrowIfCancellationRequested();
                TokenKind kind = tokens[look].Kind;
                if (kind == TokenKind.EndOfFile) return false;
                if (kind == TokenKind.Comma && nesting == 0) return true;
                if (kind == TokenKind.OpenParen || kind == TokenKind.ArrayStart ||
                    kind == TokenKind.OpenBracket || kind == TokenKind.BitArrayStart || kind == TokenKind.OpenBrace) nesting++;
                else if (kind == TokenKind.CloseParen || kind == TokenKind.CloseBracket || kind == TokenKind.CloseBrace)
                {
                    if (nesting == 0) return false;
                    nesting--;
                }
            }
            return false;
        }

        private SyntaxNode Declaration()
        {
            int start = Current.Span.Start;
            string scope = Take().Text.ToLowerInvariant();
            if (scope == "persistent") { ExpectWord("global"); scope = "persistent global"; }
            List<SyntaxNode> declarations = new List<SyntaxNode>();
            do
            {
                Lines();
                SyntaxNode name = Name();
                List<SyntaxNode> children = new List<SyntaxNode>(); children.Add(name);
                if (At(TokenKind.Assign)) { Take(); children.Add(Expression(0, true)); }
                declarations.Add(NodeList(SyntaxKind.VariableDeclarator, name.Span.Start, name.Name, children));
                if (!At(TokenKind.Comma)) break;
                Take();
            } while (!At(TokenKind.EndOfFile));
            return Node(SyntaxKind.Declaration, start, null, scope, declarations.ToArray());
        }

        private SyntaxNode Function()
        {
            int start = Current.Span.Start;
            bool mapped = Word("mapped");
            if (mapped) Take();
            if (Word("function") || Word("fn")) Take(); else Error("Expected function definition.");
            SyntaxNode name = Name();
            List<SyntaxNode> children = new List<SyntaxNode>(); children.Add(name);
            bool sawNamedParameter = false;
            HashSet<string> parameterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (At(TokenKind.Identifier) || At(TokenKind.QuotedIdentifier))
            {
                SyntaxNode parameter = Name();
                List<SyntaxNode> parts = new List<SyntaxNode>(); parts.Add(parameter);
                bool named = At(TokenKind.Colon);
                string parameterName = parameter.Name;
                if (parameterName != null && parameterName.Length >= 2 && parameterName[0] == '\'')
                    parameterName = parameterName.Substring(1, parameterName.Length - 2);
                if (!parameterNames.Add(parameterName))
                    diagnostics.Add(new LanguageDiagnostic("MXP005", LanguageDiagnosticSeverity.Error,
                        "Duplicate function parameter.", lex.Source, parameter.Span, parameter.Name, "Use a distinct parameter name."));
                if (!named && sawNamedParameter)
                    diagnostics.Add(new LanguageDiagnostic("MXP006", LanguageDiagnosticSeverity.Error,
                        "Positional parameters must precede named parameters.", lex.Source, parameter.Span,
                        parameter.Name, "Move this positional parameter before the named parameters."));
                if (named) sawNamedParameter = true;
                if (named)
                {
                    Take();
                    if (!At(TokenKind.Assign) && !At(TokenKind.NewLine) && !NamedArgumentAhead()) parts.Add(Expression(9, false));
                }
                children.Add(Node(SyntaxKind.Parameter, parameter.Span.Start, parameter.Name, named ? "named" : "positional", parts.ToArray()));
            }
            Lines(); Expect(TokenKind.Assign);
            children.Add(Expression(0, true));
            return Node(SyntaxKind.FunctionDefinition, start, name.Name, mapped ? "mapped" : null, children.ToArray());
        }
    }
}
