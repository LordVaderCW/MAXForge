using System;
using System.Collections.Generic;
using System.Threading;

namespace MaxForge.Language
{
    /// <summary>Lossless lexical analysis. Literal values are never executed or normalized.</summary>
    public sealed class MaxScriptLexer
    {
        private static readonly HashSet<string> Keywords = new HashSet<string>(
            ("local global persistent fn function mapped if then else do while for in to by where collect " +
             "exit with continue case of struct try catch return and or not as " +
             "rollout utility macroscript plugin attributes parameters on tool rcmenu " +
             "at coordsys about animate undo set max off from throw when").Split(' '),
            StringComparer.OrdinalIgnoreCase);

        // Contextual words such as group, default, time and level remain identifiers.
        // Predefined values are distinct from the language's reserved keywords.
        private static readonly HashSet<string> PredefinedValues = new HashSet<string>(
            "true false ok undefined unsupplied".Split(' '), StringComparer.OrdinalIgnoreCase);

        private readonly SourceText source;
        private readonly CancellationToken cancellation;
        private readonly List<SyntaxToken> tokens = new List<SyntaxToken>();
        private readonly List<LanguageDiagnostic> diagnostics = new List<LanguageDiagnostic>();
        private int position;

        private MaxScriptLexer(SourceText source, CancellationToken cancellation)
        {
            if (source == null) throw new ArgumentNullException("source");
            this.source = source;
            this.cancellation = cancellation;
        }

        public static LexResult Lex(SourceText source) { return Lex(source, CancellationToken.None); }
        public static LexResult Lex(SourceText source, CancellationToken cancellation)
        {
            return new MaxScriptLexer(source, cancellation).Scan();
        }

        private char Peek(int distance)
        {
            int index = position + distance;
            return index < source.Length ? source[index] : '\0';
        }
        private bool End { get { return position >= source.Length; } }
        private void Advance()
        {
            position++;
            if ((position & 1023) == 0) cancellation.ThrowIfCancellationRequested();
        }
        private void Add(TokenKind kind, int start, bool incomplete)
        {
            tokens.Add(new SyntaxToken(kind, source, new SourceSpan(start, position - start), incomplete));
        }
        private void Report(string code, string message, int start, LanguageDiagnosticSeverity severity)
        {
            diagnostics.Add(new LanguageDiagnostic(code, severity, message, source,
                new SourceSpan(start, position - start), null, null));
        }

        private LexResult Scan()
        {
            cancellation.ThrowIfCancellationRequested();
            while (!End)
            {
                int start = position;
                char c = Peek(0);
                if (c == '\r' || c == '\n')
                {
                    Advance();
                    if (c == '\r' && Peek(0) == '\n') Advance();
                    Add(TokenKind.NewLine, start, false);
                }
                else if (Char.IsWhiteSpace(c))
                {
                    do { Advance(); } while (!End && Char.IsWhiteSpace(Peek(0)) && Peek(0) != '\r' && Peek(0) != '\n');
                    Add(TokenKind.Whitespace, start, false);
                }
                else if (c == '-' && Peek(1) == '-')
                {
                    while (!End && Peek(0) != '\r' && Peek(0) != '\n') Advance();
                    Add(TokenKind.LineComment, start, false);
                }
                else if (c == '/' && Peek(1) == '*')
                {
                    Advance(); Advance();
                    while (!End && !(Peek(0) == '*' && Peek(1) == '/')) Advance();
                    bool incomplete = End;
                    if (!End) { Advance(); Advance(); }
                    Add(TokenKind.BlockComment, start, incomplete);
                    // Autodesk permits a bracketing comment to extend to EOF.
                }
                else if (c == '"' || (c == '@' && Peek(1) == '"'))
                {
                    bool verbatim = c == '@';
                    if (verbatim) Advance();
                    ScanQuoted('"', !verbatim, start, verbatim ? TokenKind.VerbatimString : TokenKind.String);
                }
                else if (c == '\'') ScanQuoted('\'', false, start, TokenKind.QuotedIdentifier);
                else if (c == '#')
                {
                    Advance();
                    if (Peek(0) == '(') { Advance(); Add(TokenKind.ArrayStart, start, false); }
                    else if (Peek(0) == '{') { Advance(); Add(TokenKind.BitArrayStart, start, false); }
                    else if (Peek(0) == '\'') ScanQuoted('\'', false, start, TokenKind.Name);
                    else if (IsNamePart(Peek(0)))
                    {
                        while (!End && IsNamePart(Peek(0))) Advance();
                        Add(TokenKind.Name, start, false);
                    }
                    else
                    {
                        Add(TokenKind.Name, start, true);
                        Report("MXL001", "Expected a name, array or BitArray after '#'.", start, LanguageDiagnosticSeverity.Error);
                    }
                }
                else if (c == '$') ScanPath(start);
                else if (IsDigit(c) || (c == '.' && IsDigit(Peek(1)))) ScanNumber(start);
                else if (Char.IsLetter(c) || c == '_')
                {
                    do { Advance(); } while (!End && IsNamePart(Peek(0)));
                    string word = source.GetText(new SourceSpan(start, position - start));
                    Add(Keywords.Contains(word) ? TokenKind.Keyword :
                        PredefinedValues.Contains(word) ? TokenKind.PredefinedValue : TokenKind.Identifier, start, false);
                }
                else if (c == '\\')
                {
                    Advance();
                    // The parser suppresses the following newline after intervening trivia.
                    Add(TokenKind.LineContinuation, start, false);
                }
                else ScanPunctuation(start, c);
            }
            Add(TokenKind.EndOfFile, position, false);
            return new LexResult(source, tokens, diagnostics);
        }

        private void ScanQuoted(char quote, bool escapes, int start, TokenKind kind)
        {
            Advance();
            while (!End)
            {
                char c = Peek(0);
                Advance();
                if (c == quote) { Add(kind, start, false); return; }
                if (escapes && c == '\\' && !End) Advance();
            }
            Add(kind, start, true);
            Report("MXL002", "Unterminated quoted literal or identifier.", start, LanguageDiagnosticSeverity.Error);
        }

        private void ScanPath(int start)
        {
            Advance();
            bool quoted = false;
            while (!End)
            {
                char c = Peek(0);
                if (c == '\'') { quoted = !quoted; Advance(); }
                else if (quoted)
                {
                    Advance();
                    if (c == '\\' && !End && (Peek(0) == '*' || Peek(0) == '?' || Peek(0) == '\\')) Advance();
                }
                else if (IsNamePart(c) || c == '*' || c == '?' || c == '/' || c == '\\') Advance();
                else break;
            }
            Add(TokenKind.Path, start, quoted);
            if (quoted) Report("MXL003", "Unterminated quoted path component.", start, LanguageDiagnosticSeverity.Error);
        }

        private static bool IsDigit(char c) { return c >= '0' && c <= '9'; }
        private static bool IsNamePart(char c) { return Char.IsLetterOrDigit(c) || c == '_'; }
        private static bool IsHex(char c)
        {
            return IsDigit(c) || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
        }
        private static bool IsTimeUnit(char c)
        {
            c = Char.ToLowerInvariant(c);
            return c == 'm' || c == 's' || c == 'f' || c == 't' || c == 'n';
        }
        private void DecimalPart()
        {
            while (IsDigit(Peek(0))) Advance();
            if (Peek(0) == '.' && Peek(1) != '.')
            {
                Advance();
                while (IsDigit(Peek(0))) Advance();
            }
        }
        private void ScanNumber(int start)
        {
            bool incomplete = false;
            TokenKind kind = TokenKind.Number;
            if (Peek(0) == '0' && (Peek(1) == 'x' || Peek(1) == 'X'))
            {
                Advance(); Advance();
                int digits = position;
                while (IsHex(Peek(0))) Advance();
                incomplete = digits == position;
            }
            else
            {
                DecimalPart();
                char exponent = Char.ToLowerInvariant(Peek(0));
                if (exponent == 'e' || exponent == 'd')
                {
                    Advance();
                    if (Peek(0) == '+' || Peek(0) == '-') Advance();
                    int digits = position;
                    while (IsDigit(Peek(0))) Advance();
                    incomplete = digits == position;
                }
                if (IsTimeUnit(Peek(0)))
                {
                    kind = TokenKind.Time;
                    do
                    {
                        Advance();
                        if (!IsDigit(Peek(0)) && !(Peek(0) == '.' && IsDigit(Peek(1)))) break;
                        DecimalPart();
                        if (!IsTimeUnit(Peek(0))) { incomplete = true; break; }
                    } while (!End);
                }
                else if (Peek(0) == ':' && IsDigit(Peek(1)))
                {
                    kind = TokenKind.Time;
                    Advance();
                    DecimalPart();
                }
            }
            if (kind == TokenKind.Number && (Char.ToLowerInvariant(Peek(0)) == 'l' || Char.ToLowerInvariant(Peek(0)) == 'p')) Advance();
            Add(kind, start, incomplete);
            if (incomplete) Report("MXL004", "Incomplete numeric or time literal.", start, LanguageDiagnosticSeverity.Error);
        }

        private void ScanPunctuation(int start, char c)
        {
            Advance();
            TokenKind kind;
            bool assignment = Peek(0) == '=';
            switch (c)
            {
                case '(': kind = TokenKind.OpenParen; break;
                case ')': kind = TokenKind.CloseParen; break;
                case '[': kind = TokenKind.OpenBracket; break;
                case ']': kind = TokenKind.CloseBracket; break;
                case '{': kind = TokenKind.OpenBrace; break;
                case '}': kind = TokenKind.CloseBrace; break;
                case ',': kind = TokenKind.Comma; break;
                case ';': kind = TokenKind.Semicolon; break;
                case ':': kind = Peek(0) == ':' ? TokenKind.GlobalScope : TokenKind.Colon;
                    if (kind == TokenKind.GlobalScope) Advance(); break;
                case '.': kind = Peek(0) == '.' ? TokenKind.Range : TokenKind.Dot;
                    if (kind == TokenKind.Range) Advance(); break;
                case '+': kind = assignment ? TokenKind.PlusAssign : TokenKind.Plus; if (assignment) Advance(); break;
                case '-': kind = assignment ? TokenKind.MinusAssign : TokenKind.Minus; if (assignment) Advance(); break;
                case '*': kind = assignment ? TokenKind.MultiplyAssign : TokenKind.Star; if (assignment) Advance(); break;
                case '/': kind = assignment ? TokenKind.DivideAssign : TokenKind.Slash; if (assignment) Advance(); break;
                case '=': kind = assignment ? TokenKind.Equal : TokenKind.Assign; if (assignment) Advance(); break;
                case '<': kind = assignment ? TokenKind.LessEqual : TokenKind.Less; if (assignment) Advance(); break;
                case '>': kind = assignment ? TokenKind.GreaterEqual : TokenKind.Greater; if (assignment) Advance(); break;
                case '!': kind = assignment ? TokenKind.NotEqual : TokenKind.Unknown; if (assignment) Advance(); break;
                case '^': kind = TokenKind.Power; break;
                case '&': kind = TokenKind.Reference; break;
                case '?': kind = TokenKind.ListenerResult; break;
                default: kind = TokenKind.Unknown; break;
            }
            Add(kind, start, false);
            if (kind == TokenKind.Unknown) Report("MXL005", "Unrecognized character retained in source.", start, LanguageDiagnosticSeverity.Warning);
        }
    }
}
