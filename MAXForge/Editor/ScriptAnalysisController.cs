using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;

namespace MAXForge.Editor
{
    /// <summary>UI-thread coordinator for analysis of immutable editor snapshots.</summary>
    internal sealed class ScriptAnalysisController : Component
    {
        private readonly IMAXForgeSourceEditor editor;
        private readonly Action<string> writeOutput;
        private readonly BackgroundWorker worker = new BackgroundWorker();
        private Request active;
        private long revision;
        private bool disposed;

        private sealed class Request
        {
            internal string Text;
            internal string Name;
            internal string FilePath;
            internal long Revision;
            internal volatile bool Cancelled;
            private readonly object gate = new object();
            private readonly CancellationTokenSource cancellation = new CancellationTokenSource();
            private bool finished;
            internal CancellationToken Token { get; private set; }
            internal Request() { Token = cancellation.Token; }
            internal void Cancel() { lock (gate) { Cancelled = true; if (!finished) cancellation.Cancel(); } }
            internal void Finish() { lock (gate) { if (!finished) { finished = true; cancellation.Dispose(); } } }
        }

        internal ScriptAnalysisController(IContainer container, IMAXForgeSourceEditor editor, Action<string> writeOutput)
        {
            if (container == null) throw new ArgumentNullException("container");
            if (editor == null) throw new ArgumentNullException("editor");
            if (writeOutput == null) throw new ArgumentNullException("writeOutput");
            this.editor = editor;
            this.writeOutput = writeOutput;
            container.Add(this);
            editor.TextChanged += SourceChanged;
            worker.DoWork += Analyze;
            worker.RunWorkerCompleted += Completed;
        }

        internal LanguageAnalysis Latest { get; private set; }

        internal void AnalyzePreview(string name)
        {
            if (disposed) return;
            if (worker.IsBusy) { writeOutput("Analysis is still running. Cancel it or wait for completion before starting another."); return; }
            active = new Request { Text = editor.Text, Name = name, Revision = revision };
            writeOutput("Analyzing MAXScript preview...");
            worker.RunWorkerAsync(active);
        }

        internal void Cancel()
        {
            if (disposed || active == null) return;
            revision++;
            active.Cancel();
            writeOutput("MAXScript analysis cancelled.");
        }

        internal void AnalyzeFile(string path)
        {
            if (disposed) return;
            if (worker.IsBusy) { writeOutput("Analysis is still running. Cancel it or wait for completion before starting another."); return; }
            active = new Request { FilePath = path, Name = path, Revision = revision };
            writeOutput("Analyzing source file: " + path);
            worker.RunWorkerAsync(active);
        }

        private void SourceChanged(object sender, EventArgs e)
        {
            revision++;
            Latest = null;
            if (active != null && active.FilePath == null) active.Cancel();
        }

        private static void Analyze(object sender, DoWorkEventArgs e)
        {
            Request request = (Request)e.Argument;
            try
            {
                request.Token.ThrowIfCancellationRequested();
                string text = request.FilePath == null ? request.Text : ReadSource(request.FilePath, request.Token);
                SourceText source = new SourceText(text, request.Name);
                e.Result = LanguageAnalysis.Analyze(source, MAXForge.Services.ApiCatalogueSession.Snapshot(), request.Token);
            }
            catch (OperationCanceledException) { e.Cancel = true; }
            finally { request.Finish(); }
        }

        private static string ReadSource(string path, CancellationToken cancellation)
        {
            // UTF-8 is the default; a Unicode BOM selects the corresponding encoding.
            // Invalid UTF-8 is reported, never silently replaced or saved back to the file.
            using (FileStream stream = File.OpenRead(path))
            using (StreamReader reader = new StreamReader(stream, new UTF8Encoding(false, true), true))
            {
                StringBuilder text = new StringBuilder();
                char[] buffer = new char[4096];
                int count;
                while ((count = reader.Read(buffer, 0, buffer.Length)) != 0)
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (text.Length > 16 * 1024 * 1024 - count)
                        throw new InvalidDataException("Source exceeds the 16-million-character analysis limit. The file was not changed.");
                    text.Append(buffer, 0, count);
                }
                return text.ToString();
            }
        }

        private void Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            if (disposed) return;
            Request request = active;
            active = null;
            if (request == null || request.Cancelled || (request.FilePath == null && request.Revision != revision) || e.Cancelled) return;
            if (e.Error != null)
            {
                writeOutput("MAXScript analysis failed: " + e.Error.Message +
                    (e.Error is DecoderFallbackException ? " Use a UTF-8 or Unicode-BOM source file; this file was not changed." : String.Empty));
                return;
            }
            Latest = (LanguageAnalysis)e.Result;
            if (request.FilePath == null) editor.DisplayDiagnostics(Latest.Diagnostics);
            StringBuilder report = new StringBuilder();
            report.AppendLine("Static analysis: " + request.Name);
            foreach (LanguageDiagnostic diagnostic in Latest.Diagnostics)
                report.AppendFormat(CultureInfo.InvariantCulture, "{0}({1},{2}): {3} {4}: {5}{6}",
                    diagnostic.FileName, diagnostic.Position.Line, diagnostic.Position.Column,
                    diagnostic.Severity, diagnostic.Code, diagnostic.Message, Environment.NewLine);
            report.AppendFormat(CultureInfo.InvariantCulture, "{0} diagnostics. Source has not been executed; this does not establish complete grammar or runtime compatibility.", Latest.Diagnostics.Count);
            writeOutput(report.ToString());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !disposed)
            {
                disposed = true;
                if (active != null) active.Cancel();
                editor.TextChanged -= SourceChanged;
                worker.DoWork -= Analyze;
                worker.RunWorkerCompleted -= Completed;
                worker.Dispose();
                Latest = null;
            }
            base.Dispose(disposing);
        }
    }
}
