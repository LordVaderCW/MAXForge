using System;
using System.Collections.Generic;

namespace MaxForge.Language
{
    /// <summary>An immutable UTF-16 source range; offsets are zero based.</summary>
    public struct SourceSpan : IEquatable<SourceSpan>
    {
        private readonly int start;
        private readonly int length;

        public SourceSpan(int start, int length)
        {
            if (start < 0 || length < 0 || start > Int32.MaxValue - length)
                throw new ArgumentOutOfRangeException("start");
            this.start = start;
            this.length = length;
        }

        public int Start { get { return start; } }
        public int Length { get { return length; } }
        public int End { get { return start + length; } }
        public bool Contains(int offset) { return offset >= Start && offset < End; }
        public bool Equals(SourceSpan other) { return start == other.start && length == other.length; }
        public override bool Equals(object obj) { return obj is SourceSpan && Equals((SourceSpan)obj); }
        public override int GetHashCode() { return start ^ length; }
    }

    /// <summary>A one-based line and UTF-16 column in a source snapshot.</summary>
    public struct SourcePosition
    {
        private readonly int line;
        private readonly int column;
        public SourcePosition(int line, int column)
        {
            if (line < 1 || column < 1) throw new ArgumentOutOfRangeException("line");
            this.line = line;
            this.column = column;
        }
        public int Line { get { return line; } }
        public int Column { get { return column; } }
    }

    /// <summary>Original text, including all whitespace, with a reusable line index.</summary>
    public sealed class SourceText
    {
        private readonly string text;
        private readonly string fileName;
        private readonly int[] lineStarts;

        public SourceText(string text, string fileName)
        {
            if (text == null) throw new ArgumentNullException("text");
            this.text = text;
            this.fileName = fileName;
            List<int> starts = new List<int>();
            starts.Add(0);
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\r')
                {
                    if (i + 1 < text.Length && text[i + 1] == '\n') i++;
                    starts.Add(i + 1);
                }
                else if (text[i] == '\n') starts.Add(i + 1);
            }
            lineStarts = starts.ToArray();
        }

        public string Text { get { return text; } }
        public string FileName { get { return fileName; } }
        public int Length { get { return text.Length; } }
        public int LineCount { get { return lineStarts.Length; } }
        public char this[int offset] { get { return text[offset]; } }
        public string GetText(SourceSpan span)
        {
            if (span.End > Length) throw new ArgumentOutOfRangeException("span");
            return text.Substring(span.Start, span.Length);
        }
        public SourcePosition GetPosition(int offset)
        {
            if (offset < 0 || offset > Length) throw new ArgumentOutOfRangeException("offset");
            int index = Array.BinarySearch(lineStarts, offset);
            if (index < 0) index = ~index - 1;
            return new SourcePosition(index + 1, offset - lineStarts[index] + 1);
        }
    }

    public enum LanguageDiagnosticSeverity { Information, Warning, Error }

    /// <summary>A static analysis finding; never a claim of runtime validation.</summary>
    public sealed class LanguageDiagnostic
    {
        public LanguageDiagnostic(string code, LanguageDiagnosticSeverity severity, string message,
            SourceText source, SourceSpan span, string relatedSymbol, string suggestedCorrection)
        {
            if (String.IsNullOrEmpty(code)) throw new ArgumentException("A diagnostic code is required.", "code");
            if (source == null) throw new ArgumentNullException("source");
            if (span.End > source.Length) throw new ArgumentOutOfRangeException("span");
            Code = code;
            Severity = severity;
            Message = message;
            FileName = source.FileName;
            Span = span;
            Position = source.GetPosition(span.Start);
            RelatedSymbol = relatedSymbol;
            SuggestedCorrection = suggestedCorrection;
        }
        public string Code { get; private set; }
        public LanguageDiagnosticSeverity Severity { get; private set; }
        public string Message { get; private set; }
        public string FileName { get; private set; }
        public SourceSpan Span { get; private set; }
        public SourcePosition Position { get; private set; }
        public string RelatedSymbol { get; private set; }
        public string SuggestedCorrection { get; private set; }
    }
}
