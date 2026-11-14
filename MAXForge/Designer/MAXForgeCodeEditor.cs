using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using MAXForge.Editor;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;
using ScintillaNET;

namespace MAXForge.Controls
{
    /// <summary>Application-facing editor. MainForm never needs the native engine API.</summary>
    [DefaultEvent("TextChanged")]
    public partial class MAXForgeCodeEditor : UserControl, IMAXForgeSourceEditor
    {
        private Scintilla engine;
        private string pendingText = String.Empty;
        private MAXForgeSettings preferences = new MAXForgeSettings();
        private bool readOnly = true;
        private long revision;
        private bool shuttingDown;
        private readonly System.Windows.Forms.Timer debounce = new System.Windows.Forms.Timer();
        private readonly BackgroundWorker worker = new BackgroundWorker();
        private AnalysisRequest active;
        private bool wantCompletion;
        private bool wantSignature;
        private int gutterDigits;
        private MAXScriptStyleSnapshot snapshot;
        private MAXScriptStyleSnapshot appliedSnapshot;
        [Browsable(false)] public RolloutSourceProjection LatestRolloutProjection { get; private set; }
        public event EventHandler AnalysisUpdated;
        private readonly List<LanguageDiagnostic> displayedDiagnostics = new List<LanguageDiagnostic>();
        private MAXForge.Forms.MAXForgeEditorCommandForm commandForm;

        private sealed class AnalysisRequest
        {
            internal string Text;
            internal long Revision;
            internal int Caret;
            internal string Prefix;
            internal bool Complete;
            internal bool Signature;
            internal IMAXScriptCompletionProvider Provider;
            internal MAXScriptStyleSnapshot Previous;
            internal readonly CancellationTokenSource Cancellation = new CancellationTokenSource();
        }
        private sealed class AnalysisResult
        {
            internal MAXScriptStyleSnapshot Snapshot;
            internal IList<MAXScriptCompletionItem> Completion;
            internal string Signature;
            internal IList<SourceSpan> ChangedStyles;
            internal RolloutSourceProjection Projection;
        }

        public MAXForgeCodeEditor()
        {
            InitializeComponent();
            CompletionProvider = new MAXScriptCompletionProvider();
            debounce.Interval = 350;
            debounce.Tick += AnalyzePending;
            worker.DoWork += AnalyzeSnapshot;
            worker.RunWorkerCompleted += AnalysisCompleted;
        }

        private bool IsDesignSurface
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
                for (Control control = this; control != null; control = control.Parent)
                    if (control.Site != null && control.Site.DesignMode) return true;
                return false;
            }
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            if (engine != null || IsDesignSurface) return;
            // Only the runtime engine is created here. The designer renders a graphite
            // preview without loading native DLLs or starting language services.
            engine = new Scintilla();
            engine.Dock = DockStyle.Fill;
            engine.BorderStyle = BorderStyle.None;
            engine.Lexer = Lexer.Container;
            engine.ReadOnly = readOnly;
            engine.AutoCIgnoreCase = true;
            engine.AutoCSeparator = '\n';
            engine.AutoCTypeSeparator = '?';
            engine.AutoCMaxHeight = 12;
            engine.AutoCChooseSingle = false;
            engine.MouseDwellTime = 650;
            engine.TextChanged += EngineTextChanged;
            engine.UpdateUI += EngineUpdateUI;
            engine.CharAdded += EngineCharAdded;
            engine.MarginClick += EngineMarginClick;
            engine.DwellStart += EngineDwellStart;
            engine.DwellEnd += delegate { engine.CallTipCancel(); };
            engine.KeyDown += EngineKeyDown;
            editorHost.Controls.Add(engine);
            ConfigureTheme();
            ApplySettings(preferences);
            string initial = pendingText;
            engine.ReadOnly = false;
            engine.Text = initial;
            engine.ReadOnly = readOnly;
            engine.EmptyUndoBuffer();
            if (documentKey != null) ShowDocument(documentKey, engine.Text);
            ScheduleAnalysis();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (engine == null)
                TextRenderer.DrawText(e.Graphics, "MAXScript — generated preview", Font, ClientRectangle,
                    MAXForgePalette.EditorForeground, TextFormatFlags.Top | TextFormatFlags.Left);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IMAXScriptCompletionProvider CompletionProvider { get; set; }
        [Browsable(false)] public int CaretPosition { get { return engine == null ? 0 : engine.CurrentPosition; } }
        [Browsable(false)] public LanguageAnalysis LatestAnalysis { get { return snapshot == null ? null : snapshot.Analysis; } }
        [DefaultValue(true)]
        public bool ReadOnly { get { return readOnly; } set { readOnly = value; if (engine != null) engine.ReadOnly = value; } }
        [DefaultValue(false)]
        public bool WordWrap
        {
            get { return preferences.WordWrap; }
            set { preferences.WordWrap = value; if (engine != null) engine.WrapMode = value ? WrapMode.Word : WrapMode.None; }
        }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get { return engine == null ? pendingText : engine.Text; }
            set
            {
                value = value ?? String.Empty;
                if (String.Equals(Text, value, StringComparison.Ordinal)) return;
                if (engine == null) { pendingText = value; base.OnTextChanged(EventArgs.Empty); return; }
                int caret = engine.CurrentPosition, anchor = engine.AnchorPosition, visible = engine.FirstVisibleLine;
                bool locked = engine.ReadOnly;
                appliedSnapshot = null;
                engine.ReadOnly = false;
                try { engine.Text = value; engine.EmptyUndoBuffer(); }
                finally { engine.ReadOnly = locked; }
                engine.SetSelection(Math.Min(caret, engine.TextLength), Math.Min(anchor, engine.TextLength));
                engine.FirstVisibleLine = Math.Min(visible, engine.Lines.Count - 1);
            }
        }
        public void SetGeneratedSource(string source)
        { if (!ReadOnly) throw new InvalidOperationException("Generated source cannot replace an editable buffer."); Text = source; }
        /// <summary>One undoable designer transaction; rejects stale source snapshots.</summary>
        public void ApplySourceChange(string expected, string updated)
        {
            if (Text != expected) throw new InvalidOperationException("Source changed before the designer transaction was applied.");
            if (expected == updated) return;
            if (engine == null) { Text = updated; return; }
            int first = 0, suffix = 0;
            while (first < expected.Length && first < updated.Length && expected[first] == updated[first]) first++;
            while (suffix < expected.Length - first && suffix < updated.Length - first && expected[expected.Length - suffix - 1] == updated[updated.Length - suffix - 1]) suffix++;
            if (first > 0 && first < expected.Length && Char.IsHighSurrogate(expected[first - 1])) first--;
            if (suffix > 0 && Char.IsLowSurrogate(expected[expected.Length - suffix])) suffix--;
            engine.BeginUndoAction();
            try
            {
                engine.TargetStart = first; engine.TargetEnd = expected.Length - suffix;
                engine.ReplaceTarget(updated.Substring(first, updated.Length - first - suffix));
            }
            finally { engine.EndUndoAction(); }
        }
        public void Clear() { Text = String.Empty; }
        public void LoadSourceFile(string path)
        {
            // Loading is explicit; default encoding is strict UTF-8, with BOM detection.
            using (StreamReader reader = new StreamReader(path, new UTF8Encoding(false, true), true)) Text = reader.ReadToEnd();
        }
        public void SaveSourceFile(string path)
        {
            string fullPath = Path.GetFullPath(path);
            string temporary = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, Text, new UTF8Encoding(false, true));
                if (File.Exists(fullPath)) File.Replace(temporary, fullPath, null); else File.Move(temporary, fullPath);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        public void SelectSource(int start, int length)
        {
            if (start < 0 || length < 0 || start > Text.Length - length) throw new ArgumentOutOfRangeException("start");
            if (engine == null) return;
            engine.Lines[engine.LineFromPosition(start)].EnsureVisible();
            engine.SetSelection(start, start + length);
            engine.ScrollCaret();
        }
        public void GoToSource(int line, int column)
        {
            if (engine == null) return;
            int index = Math.Max(0, Math.Min(line - 1, engine.Lines.Count - 1));
            engine.Lines[index].EnsureVisible();
            engine.GotoPosition(Math.Min(engine.Lines[index].EndPosition, engine.Lines[index].Position + Math.Max(0, column - 1)));
            engine.ScrollCaret(); engine.Focus();
        }
        public void ApplySettings(MAXForgeSettings settings)
        {
            if (settings == null) throw new ArgumentNullException("settings");
            preferences = settings.Clone(); preferences.Normalize();
            if (engine == null) return;
            ConfigureTheme();
            engine.WrapMode = preferences.WordWrap ? WrapMode.Word : WrapMode.None;
            engine.TabWidth = preferences.IndentSize; engine.UseTabs = preferences.UseTabs;
            engine.CaretLineVisible = preferences.HighlightCurrentLine;
            engine.ViewWhitespace = preferences.ShowEditorWhitespace ? WhitespaceMode.VisibleAlways : WhitespaceMode.Invisible;
            engine.Margins[1].Width = preferences.ShowFoldingMargin ? 16 : 0;
            gutterDigits = 0; UpdateLineNumbers();
        }
        public void RefreshSyntaxStyles()
        {
            // Registry changes can alter bindings without changing the source text.
            revision++;
            if (active != null) active.Cancellation.Cancel();
            snapshot = null; appliedSnapshot = null; ScheduleAnalysis();
        }
        public void TriggerCompletion()
        { if (!ReadOnly && preferences.EnableAutocomplete) { wantCompletion = true; ScheduleAnalysis(); } }
        public void TriggerSignatureHelp() { wantSignature = true; ScheduleAnalysis(); }

        private void EngineTextChanged(object sender, EventArgs e)
        {
            revision++; snapshot = null;
            ClearDiagnostics();
            engine.BraceHighlight(-1, -1); engine.CallTipCancel();
            if (active != null) active.Cancellation.Cancel();
            UpdateLineNumbers(); ScheduleAnalysis(); base.OnTextChanged(e);
        }
        private void ScheduleAnalysis()
        { if (shuttingDown || engine == null || IsDesignSurface) return; debounce.Stop(); debounce.Start(); }
        private void AnalyzePending(object sender, EventArgs e)
        {
            if (worker.IsBusy) return;
            debounce.Stop();
            int caret = engine.CurrentPosition;
            int start = engine.WordStartPosition(caret, true);
            active = new AnalysisRequest { Text = engine.Text, Revision = revision, Caret = caret,
                Prefix = engine.GetTextRange(start, caret - start), Complete = wantCompletion,
                Signature = wantSignature, Provider = CompletionProvider, Previous = appliedSnapshot };
            wantCompletion = false; wantSignature = false;
            worker.RunWorkerAsync(active);
        }
        private static void AnalyzeSnapshot(object sender, DoWorkEventArgs e)
        {
            AnalysisRequest request = (AnalysisRequest)e.Argument;
            try
            {
                ApiRegistry registry = MAXForge.Services.ApiCatalogueSession.Snapshot();
                AnalysisResult result = new AnalysisResult();
                result.Snapshot = request.Previous != null && request.Previous.Analysis.Tree.Source.Text == request.Text ?
                    request.Previous : MAXScriptSyntaxHighlighter.Analyze(request.Text, registry, request.Cancellation.Token);
                result.ChangedStyles = MAXScriptSyntaxHighlighter.ChangedStyles(request.Previous, result.Snapshot, request.Cancellation.Token);
                result.Projection = RolloutSourceProjection.Create(result.Snapshot.Analysis.Tree);
                if (request.Provider != null && request.Complete)
                    result.Completion = request.Provider.GetCompletions(result.Snapshot.Analysis, registry,
                        request.Caret, request.Prefix, request.Cancellation.Token);
                if (request.Provider != null && request.Signature)
                    result.Signature = request.Provider.GetSignature(result.Snapshot.Analysis, registry, request.Caret, request.Cancellation.Token);
                e.Result = result;
            }
            catch (OperationCanceledException) { e.Cancel = true; }
        }
        private void AnalysisCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            AnalysisRequest request = active; active = null;
            bool cancelled = request.Cancellation.IsCancellationRequested;
            request.Cancellation.Dispose();
            if (shuttingDown) { worker.Dispose(); return; }
            if (cancelled || e.Cancelled || request.Revision != revision) return;
            if (e.Error != null)
            {
                System.Diagnostics.Trace.TraceError("Editor analysis: " + e.Error);
                return;
            }
            AnalysisResult result = (AnalysisResult)e.Result;
            snapshot = result.Snapshot;
            ApplySnapshot(result.ChangedStyles);
            appliedSnapshot = snapshot;
            DisplayDiagnostics(snapshot.Analysis.Diagnostics);
            LatestRolloutProjection = result.Projection;
            EventHandler updated = AnalysisUpdated;
            if (updated != null) updated(this, EventArgs.Empty);
            if (engine.CurrentPosition == request.Caret)
            {
                if (result.Completion != null && result.Completion.Count > 0 && !ReadOnly && engine.Focused)
                {
                    StringBuilder list = new StringBuilder();
                    foreach (MAXScriptCompletionItem item in result.Completion)
                    { if (list.Length > 0) list.Append('\n'); list.Append(item.Text).Append('?').Append(CompletionIcon(item.Category)); }
                    engine.AutoCShow(request.Prefix.Length, list.ToString());
                }
                if (!String.IsNullOrEmpty(result.Signature)) engine.CallTipShow(request.Caret, result.Signature);
            }
            UpdateBrackets();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && !shuttingDown)
            {
                shuttingDown = true; debounce.Stop(); debounce.Dispose();
                ResetDocuments();
                if (active != null) active.Cancellation.Cancel(); else worker.Dispose();
                if (commandForm != null) commandForm.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
