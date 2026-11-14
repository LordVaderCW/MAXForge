using System;
using System.Windows.Forms;
using ScintillaNET;

namespace MAXForge.Controls
{
    public partial class MAXForgeCodeEditor
    {
        private void EngineCharAdded(object sender, CharAddedEventArgs e)
        {
            if (!preferences.EnableAutocomplete || ReadOnly) return;
            int position = engine.CurrentPosition;
            int length = position - engine.WordStartPosition(position, true);
            if (length >= 2 && MAXForge.Editor.MAXScriptCompletionProvider.IsWord((char)e.Char))
            { wantCompletion = true; ScheduleAnalysis(); }
        }
        private void EngineKeyDown(object sender, KeyEventArgs e)
        {
            bool handled = true;
            switch (e.KeyData)
            {
                case Keys.Control | Keys.Space: TriggerCompletion(); break;
                case Keys.Control | Keys.Shift | Keys.Space: TriggerSignatureHelp(); break;
                case Keys.Control | Keys.F: ShowCommandDialog(false, false); break;
                case Keys.Control | Keys.H: ShowCommandDialog(true, false); break;
                case Keys.Control | Keys.G: ShowCommandDialog(false, true); break;
                case Keys.Control | Keys.OemQuestion: ToggleComment(); break;
                case Keys.Control | Keys.OemCloseBrackets: IndentSelection(false); break;
                case Keys.Control | Keys.OemOpenBrackets: IndentSelection(true); break;
                case Keys.F8: NavigateToNextDiagnostic(); break;
                default: handled = false; break;
            }
            if (handled) { e.Handled = true; e.SuppressKeyPress = true; }
        }
        public void Undo() { if (engine != null && !ReadOnly) engine.Undo(); }
        public void Redo() { if (engine != null && !ReadOnly) engine.Redo(); }
        public void Cut() { if (engine != null && !ReadOnly) engine.Cut(); }
        public void Copy() { if (engine != null) engine.Copy(); }
        public void Paste() { if (engine != null && !ReadOnly) engine.Paste(); }
        public void SelectAll() { if (engine != null) engine.SelectAll(); }
        public bool FindNext(string value, bool matchCase)
        {
            if (engine == null || String.IsNullOrEmpty(value)) return false;
            engine.SearchFlags = matchCase ? SearchFlags.MatchCase : SearchFlags.None;
            int start = engine.SelectionEnd;
            engine.TargetStart = start; engine.TargetEnd = engine.TextLength;
            int found = engine.SearchInTarget(value);
            if (found < 0) { engine.TargetStart = 0; engine.TargetEnd = start; found = engine.SearchInTarget(value); }
            if (found < 0) return false;
            engine.Lines[engine.LineFromPosition(found)].EnsureVisible();
            engine.SetSelection(engine.TargetEnd, engine.TargetStart); engine.ScrollCaret(); return true;
        }
        public bool ReplaceSelection(string find, string replacement, bool matchCase)
        {
            if (engine == null || ReadOnly || String.IsNullOrEmpty(find)) return false;
            if (!String.Equals(engine.SelectedText, find, matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase))
                return FindNext(find, matchCase);
            engine.ReplaceSelection(replacement ?? String.Empty);
            FindNext(find, matchCase); return true;
        }
        public int ReplaceAll(string find, string replacement, bool matchCase)
        {
            if (engine == null || ReadOnly || String.IsNullOrEmpty(find)) return 0;
            int count = 0; engine.BeginUndoAction();
            try
            {
                engine.SearchFlags = matchCase ? SearchFlags.MatchCase : SearchFlags.None;
                engine.TargetStart = 0; engine.TargetEnd = engine.TextLength;
                while (engine.SearchInTarget(find) >= 0)
                {
                    int start = engine.TargetStart;
                    int length = engine.ReplaceTarget(replacement ?? String.Empty); count++;
                    engine.TargetStart = start + length; engine.TargetEnd = engine.TextLength;
                }
            }
            finally { engine.EndUndoAction(); }
            return count;
        }
        private void SelectionLines(out int first, out int last)
        {
            first = engine.LineFromPosition(engine.SelectionStart);
            int end = engine.SelectionEnd;
            last = engine.LineFromPosition(end);
            if (end > engine.SelectionStart && last > first && engine.Lines[last].Position == end) last--;
        }
        public void ToggleComment()
        {
            if (engine == null || ReadOnly) return;
            int first, last; SelectionLines(out first, out last);
            bool remove = true;
            for (int i = first; i <= last; i++)
                if (!engine.Lines[i].Text.TrimStart(' ', '\t').StartsWith("--", StringComparison.Ordinal)) remove = false;
            engine.BeginUndoAction();
            try
            {
                for (int i = last; i >= first; i--)
                {
                    string line = engine.Lines[i].Text;
                    int offset = 0; while (offset < line.Length && (line[offset] == ' ' || line[offset] == '\t')) offset++;
                    engine.TargetStart = engine.Lines[i].Position + offset;
                    engine.TargetEnd = engine.TargetStart + (remove ? 2 : 0);
                    engine.ReplaceTarget(remove ? String.Empty : "--");
                }
            }
            finally { engine.EndUndoAction(); }
        }
        public void IndentSelection(bool unindent)
        {
            if (engine == null || ReadOnly) return;
            int first, last; SelectionLines(out first, out last);
            engine.BeginUndoAction();
            try
            {
                for (int i = first; i <= last; i++)
                    engine.Lines[i].Indentation = Math.Max(0, engine.Lines[i].Indentation + (unindent ? -engine.TabWidth : engine.TabWidth));
            }
            finally { engine.EndUndoAction(); }
        }
        private void ShowCommandDialog(bool replace, bool goTo)
        {
            if (commandForm == null || commandForm.IsDisposed) commandForm = new MAXForge.Forms.MAXForgeEditorCommandForm(this);
            commandForm.Configure(replace, goTo);
            if (!commandForm.Visible) commandForm.Show(FindForm()); else commandForm.Activate();
        }
    }
}
