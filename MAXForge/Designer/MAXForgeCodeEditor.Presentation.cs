using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using MAXForge.Editor;
using MaxForge.Language;
using ScintillaNET;

namespace MAXForge.Controls
{
    public partial class MAXForgeCodeEditor
    {
        private void ConfigureTheme()
        {
            engine.StyleResetDefault();
            engine.Styles[Style.Default].Font = preferences.EditorFontName;
            engine.Styles[Style.Default].Size = preferences.EditorFontSize;
            engine.Styles[Style.Default].BackColor = MAXForgePalette.EditorBackground;
            engine.Styles[Style.Default].ForeColor = MAXForgePalette.EditorForeground;
            engine.StyleClearAll();
            SetStyle(MAXScriptStyle.Keyword, MAXForgePalette.AccentHover, true);
            SetStyle(MAXScriptStyle.FunctionDeclaration, MAXForgePalette.Information, true);
            SetStyle(MAXScriptStyle.FunctionCall, MAXForgePalette.Information, false);
            SetStyle(MAXScriptStyle.Variable, MAXForgePalette.EditorForeground, false);
            SetStyle(MAXScriptStyle.GlobalDeclaration, MAXForgePalette.AccentHover, true);
            SetStyle(MAXScriptStyle.LocalDeclaration, MAXForgePalette.TextPrimary, true);
            SetStyle(MAXScriptStyle.StructDeclaration, MAXForgePalette.Warning, true);
            SetStyle(MAXScriptStyle.RolloutDeclaration, MAXForgePalette.AccentHover, true);
            SetStyle(MAXScriptStyle.MacroScriptDeclaration, MAXForgePalette.Warning, true);
            SetStyle(MAXScriptStyle.ControlDeclaration, MAXForgePalette.Information, true);
            SetStyle(MAXScriptStyle.EventHandler, MAXForgePalette.Success, true);
            SetStyle(MAXScriptStyle.String, MAXForgePalette.Success, false);
            SetStyle(MAXScriptStyle.Number, MAXForgePalette.Warning, false);
            SetStyle(MAXScriptStyle.Comment, MAXForgePalette.TextMuted, false);
            engine.Styles[(int)MAXScriptStyle.Comment].Italic = true;
            SetStyle(MAXScriptStyle.Operator, MAXForgePalette.TextPrimary, true);
            SetStyle(MAXScriptStyle.Parenthesis, MAXForgePalette.TextSecondary, false);
            SetStyle(MAXScriptStyle.Bracket, MAXForgePalette.AccentHover, false);
            SetStyle(MAXScriptStyle.Property, MAXForgePalette.TextSecondary, false);
            SetStyle(MAXScriptStyle.Name, MAXForgePalette.Warning, false);
            SetStyle(MAXScriptStyle.ApiSymbol, MAXForgePalette.Information, true);
            engine.Styles[Style.LineNumber].ForeColor = MAXForgePalette.EditorLineNumbers;
            engine.Styles[Style.LineNumber].BackColor = MAXForgePalette.EditorBackground;
            engine.Styles[Style.BraceLight].BackColor = MAXForgePalette.EditorSelection;
            engine.Styles[Style.BraceLight].ForeColor = MAXForgePalette.TextPrimary;
            engine.Styles[Style.BraceBad].ForeColor = MAXForgePalette.Error;
            engine.Styles[Style.CallTip].BackColor = MAXForgePalette.PanelBackground;
            engine.Styles[Style.CallTip].ForeColor = MAXForgePalette.TextPrimary;
            engine.CaretForeColor = MAXForgePalette.TextPrimary;
            engine.CaretLineBackColor = MAXForgePalette.EditorLineHighlight;
            engine.SetSelectionBackColor(true, MAXForgePalette.EditorSelection);
            engine.SetSelectionForeColor(true, MAXForgePalette.TextSelected);
            engine.SetWhitespaceForeColor(true, MAXForgePalette.TextMuted);
            engine.Margins[0].Type = MarginType.Number;
            engine.Margins[1].Type = MarginType.Symbol;
            engine.Margins[1].Mask = Marker.MaskFolders;
            engine.Margins[1].Sensitive = true;
            engine.SetFoldMarginColor(true, MAXForgePalette.EditorBackground);
            engine.SetFoldMarginHighlightColor(true, MAXForgePalette.EditorBackground);
            for (int i = Marker.FolderEnd; i <= Marker.FolderOpen; i++)
            { engine.Markers[i].SetForeColor(MAXForgePalette.EditorBackground); engine.Markers[i].SetBackColor(MAXForgePalette.TextMuted); }
            engine.Markers[Marker.Folder].Symbol = MarkerSymbol.BoxPlus;
            engine.Markers[Marker.FolderOpen].Symbol = MarkerSymbol.BoxMinus;
            engine.Markers[Marker.FolderEnd].Symbol = MarkerSymbol.BoxPlusConnected;
            engine.Markers[Marker.FolderOpenMid].Symbol = MarkerSymbol.BoxMinusConnected;
            engine.Markers[Marker.FolderMidTail].Symbol = MarkerSymbol.TCorner;
            engine.Markers[Marker.FolderTail].Symbol = MarkerSymbol.LCorner;
            engine.Markers[Marker.FolderSub].Symbol = MarkerSymbol.VLine;
            Color[] colors = { MAXForgePalette.Error, MAXForgePalette.Warning, MAXForgePalette.Information };
            for (int i = 0; i < colors.Length; i++)
            { engine.Indicators[8 + i].Style = IndicatorStyle.Squiggle; engine.Indicators[8 + i].ForeColor = colors[i]; }
            string[] labels = { "K", "F", "V", "P", "C", "E", "A" };
            for (int i = 0; i < labels.Length; i++)
                using (Bitmap icon = new Bitmap(16, 16))
                using (Graphics graphics = Graphics.FromImage(icon))
                using (Font font = new Font("Consolas", 9, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(i == 6 ? MAXForgePalette.Warning : MAXForgePalette.Information))
                { graphics.Clear(MAXForgePalette.EditorBackground); graphics.DrawString(labels[i], font, brush, 0, 0); engine.RegisterRgbaImage(i + 1, icon); }
        }
        private void SetStyle(MAXScriptStyle style, Color color, bool bold)
        { engine.Styles[(int)style].ForeColor = color; engine.Styles[(int)style].Bold = bold; }
        private void UpdateLineNumbers()
        {
            if (engine == null) return;
            if (!preferences.ShowLineNumbers) { engine.Margins[0].Width = 0; return; }
            int digits = Math.Max(3, engine.Lines.Count.ToString(CultureInfo.InvariantCulture).Length);
            if (digits == gutterDigits) return;
            gutterDigits = digits;
            engine.Margins[0].Width = engine.TextWidth(Style.LineNumber, new string('9', digits)) + 10;
        }
        private void ApplySnapshot(IList<SourceSpan> changed)
        {
            byte[] styles = snapshot.Styles;
            foreach (SourceSpan range in changed)
            {
                engine.StartStyling(range.Start); engine.SetStyling(range.Length, styles[range.Start]);
            }
            for (int line = 0; line < snapshot.FoldLevels.Length && line < engine.Lines.Count; line++)
            {
                int level = 1024 + Math.Min(1023, snapshot.FoldLevels[line]);
                FoldLevelFlags flags = snapshot.FoldHeaders[line] ? FoldLevelFlags.Header : (FoldLevelFlags)0;
                if (engine.Lines[line].FoldLevel != level) engine.Lines[line].FoldLevel = level;
                if (engine.Lines[line].FoldLevelFlags != flags) engine.Lines[line].FoldLevelFlags = flags;
            }
        }
        private void EngineUpdateUI(object sender, UpdateUIEventArgs e) { UpdateBrackets(); }
        private void UpdateBrackets()
        {
            if (!preferences.EnableBracketMatching || snapshot == null) { engine.BraceHighlight(-1, -1); return; }
            int position = engine.CurrentPosition;
            if (position > 0 && snapshot.Brackets.ContainsKey(position - 1)) position--;
            if (!snapshot.Brackets.ContainsKey(position)) { engine.BraceHighlight(-1, -1); return; }
            int match = snapshot.MatchingBracket(position);
            if (match >= 0) engine.BraceHighlight(position, match); else engine.BraceBadLight(position);
        }
        private void EngineMarginClick(object sender, MarginClickEventArgs e)
        { if (e.Margin == 1) engine.Lines[engine.LineFromPosition(e.Position)].ToggleFold(); }
        public void ToggleFoldAtLine(int line)
        { if (engine != null && line > 0 && line <= engine.Lines.Count) engine.Lines[line - 1].ToggleFold(); }
        public void ClearDiagnostics()
        {
            displayedDiagnostics.Clear();
            if (engine == null) return;
            for (int i = 8; i <= 10; i++) { engine.IndicatorCurrent = i; engine.IndicatorClearRange(0, engine.TextLength); }
        }
        public void DisplayDiagnostics(IEnumerable<LanguageDiagnostic> diagnostics)
        {
            ClearDiagnostics();
            if (diagnostics == null || engine == null) return;
            foreach (LanguageDiagnostic diagnostic in diagnostics)
            {
                if (displayedDiagnostics.Count >= 1000) break;
                if (diagnostic.Span.End > engine.TextLength) continue;
                displayedDiagnostics.Add(diagnostic);
                int start = Math.Min(diagnostic.Span.Start, Math.Max(0, engine.TextLength - 1));
                int length = Math.Min(Math.Max(1, diagnostic.Span.Length), engine.TextLength - start);
                engine.IndicatorCurrent = diagnostic.Severity == LanguageDiagnosticSeverity.Error ? 8 :
                    diagnostic.Severity == LanguageDiagnosticSeverity.Warning ? 9 : 10;
                if (length > 0) engine.IndicatorFillRange(start, length);
            }
        }
        public void NavigateToNextDiagnostic()
        {
            if (displayedDiagnostics.Count == 0 || engine == null) return;
            LanguageDiagnostic selected = displayedDiagnostics[0];
            foreach (LanguageDiagnostic diagnostic in displayedDiagnostics)
                if (diagnostic.Span.Start > engine.CurrentPosition) { selected = diagnostic; break; }
            GoToSource(selected.Position.Line, selected.Position.Column);
            engine.CallTipShow(engine.CurrentPosition, selected.Code + ": " + selected.Message);
        }
        private void EngineDwellStart(object sender, DwellEventArgs e)
        {
            if (e.Position < 0) return;
            StringBuilder message = new StringBuilder();
            foreach (LanguageDiagnostic diagnostic in displayedDiagnostics)
                if (diagnostic.Span.Contains(e.Position) || diagnostic.Span.Length == 0 && diagnostic.Span.Start == e.Position)
                    message.AppendLine(diagnostic.Severity + " " + diagnostic.Code + ": " + diagnostic.Message);
            if (message.Length > 0) engine.CallTipShow(e.Position, message.ToString());
        }
        private static int CompletionIcon(string category)
        {
            if (category.IndexOf("catalogue", StringComparison.Ordinal) >= 0) return 7;
            if (category.StartsWith("Function", StringComparison.Ordinal)) return 2;
            if (category.StartsWith("Property", StringComparison.Ordinal)) return 4;
            if (category == "Keyword") return 1;
            if (category == "Control") return 5;
            if (category == "Event") return 6;
            return 3;
        }
    }
}
