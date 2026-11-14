using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MaxForge.Language
{
    public enum TokenKind
    {
        EndOfFile, Unknown, Whitespace, NewLine, LineContinuation, LineComment, BlockComment,
        Identifier, QuotedIdentifier, Keyword, Number, Time, String, VerbatimString, Name, Path,
        OpenParen, CloseParen, OpenBracket, CloseBracket, OpenBrace, CloseBrace,
        ArrayStart, BitArrayStart, Comma, Semicolon, Colon, GlobalScope, Dot, Range,
        Plus, Minus, Star, Slash, Power, Assign, PlusAssign, MinusAssign, MultiplyAssign, DivideAssign,
        Equal, NotEqual, Less, LessEqual, Greater, GreaterEqual, Reference, ListenerResult,
        PredefinedValue
    }

    public sealed class SyntaxToken
    {
        internal SyntaxToken(TokenKind kind, SourceText source, SourceSpan span, bool incomplete)
        {
            Kind = kind;
            Source = source;
            Span = span;
            IsIncomplete = incomplete;
        }
        public TokenKind Kind { get; private set; }
        public SourceText Source { get; private set; }
        public SourceSpan Span { get; private set; }
        public string Text { get { return Source.GetText(Span); } }
        public bool IsIncomplete { get; private set; }
        public bool IsTrivia
        {
            get { return Kind == TokenKind.Whitespace || Kind == TokenKind.LineContinuation ||
                Kind == TokenKind.LineComment || Kind == TokenKind.BlockComment; }
        }
        public bool IsWord(string value) { return String.Equals(Text, value, StringComparison.OrdinalIgnoreCase); }
    }

    public sealed class LexResult
    {
        internal LexResult(SourceText source, List<SyntaxToken> tokens, List<LanguageDiagnostic> diagnostics)
        {
            Source = source;
            Tokens = new ReadOnlyCollection<SyntaxToken>(tokens.ToArray());
            Diagnostics = new ReadOnlyCollection<LanguageDiagnostic>(diagnostics.ToArray());
        }
        public SourceText Source { get; private set; }
        public ReadOnlyCollection<SyntaxToken> Tokens { get; private set; }
        public ReadOnlyCollection<LanguageDiagnostic> Diagnostics { get; private set; }
    }
}
