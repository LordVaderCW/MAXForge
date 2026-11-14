using System;
using System.Collections.Generic;
using MaxForge.Language;

namespace MAXForge.Editor
{
    public interface IMAXForgeSourceEditor
    {
        string Text { get; set; }
        bool ReadOnly { get; set; }
        event EventHandler TextChanged;
        int CaretPosition { get; }
        void SelectSource(int start, int length);
        void GoToSource(int line, int column);
        void DisplayDiagnostics(IEnumerable<LanguageDiagnostic> diagnostics);
        void ClearDiagnostics();
    }
}
