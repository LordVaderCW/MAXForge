using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using MAXForge.Core;
using ScintillaNET;

namespace MAXForge.Controls
{
    public sealed class SourceDocumentEventArgs : EventArgs
    {
        public SourceDocumentEventArgs(string path) { Path = path; }
        public string Path { get; private set; }
    }

    public partial class MAXForgeCodeEditor
    {
        private sealed class DocumentView
        {
            internal Document Document;
            internal int Caret, Anchor, FirstLine, HorizontalOffset;
        }
        private readonly Dictionary<string, DocumentView> documents = new Dictionary<string, DocumentView>(StringComparer.OrdinalIgnoreCase);
        private string documentKey;
        public event EventHandler<SourceDocumentEventArgs> DocumentRequested;

        public void ResetDocuments()
        {
            if (engine != null)
                foreach (DocumentView view in documents.Values) engine.ReleaseDocument(view.Document);
            documents.Clear(); documentKey = null;
            ClearItems(documentTabs); ClearItems(relatedFiles);
            documentTabs.Visible = relatedFiles.Visible = false;
        }

        public void ShowDocument(string path, string text)
        {
            if (engine == null) { Text = text; documentKey = path; return; }
            DocumentView previous;
            if (documentKey != null && documents.TryGetValue(documentKey, out previous))
            {
                previous.Caret = engine.CurrentPosition; previous.Anchor = engine.AnchorPosition;
                previous.FirstLine = engine.FirstVisibleLine;
                previous.HorizontalOffset = engine.XOffset;
            }
            DocumentView next;
            bool exists = documents.TryGetValue(path, out next);
            if (!exists)
            {
                bool adopt = documents.Count == 0 && engine.Text == text;
                if (adopt) engine.AddRefDocument(engine.Document);
                next = new DocumentView { Document = adopt ? engine.Document : engine.CreateDocument(),
                    Caret = adopt ? engine.CurrentPosition : 0, Anchor = adopt ? engine.AnchorPosition : 0,
                    FirstLine = adopt ? engine.FirstVisibleLine : 0, HorizontalOffset = adopt ? engine.XOffset : 0 };
                documents.Add(path, next);
            }
            engine.AutoCCancel(); engine.CallTipCancel();
            engine.Document = next.Document;
            documentKey = path;
            snapshot = null; appliedSnapshot = null; LatestRolloutProjection = null;
            if (!exists || engine.Text != text) Text = text;
            engine.SetSelection(Math.Min(next.Caret, engine.TextLength), Math.Min(next.Anchor, engine.TextLength));
            engine.FirstVisibleLine = Math.Min(next.FirstLine, engine.Lines.Count - 1);
            engine.XOffset = next.HorizontalOffset;
            gutterDigits = 0; UpdateLineNumbers(); RefreshSyntaxStyles();
        }

        public void ShowSourceFiles(ProjectSources sources)
        {
            ClearItems(documentTabs);
            foreach (ProjectSourceFile file in sources.Files)
            {
                ToolStripButton button = new ToolStripButton(file.Path.Replace("&", "&&"));
                button.DisplayStyle = ToolStripItemDisplayStyle.Text;
                button.Checked = file == sources.ActiveFile;
                button.Tag = file.Path; button.ToolTipText = file.Path;
                button.Click += RequestDocument;
                documentTabs.Items.Add(button);
            }
            documentTabs.Visible = sources.Files.Count > 0;
            RefreshRelatedFiles(sources);
        }

        public void RefreshRelatedFiles(ProjectSources sources)
        {
            ClearItems(relatedFiles);
            if (sources.ActiveFile == null || LatestAnalysis == null || LatestAnalysis.Tree.Source.Text != sources.ActiveFile.Text)
            { relatedFiles.Visible = false; return; }
            ToolStripLabel label = new ToolStripLabel("Linked files:"); relatedFiles.Items.Add(label);
            HashSet<string> shown = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (SourceFileLink link in SourceFileLinks.Find(LatestAnalysis.Tree, sources.ActiveFile.Path, sources))
            {
                if (!shown.Add(link.TargetPath ?? link.Expression)) continue;
                ProjectSourceFile target = sources.Find(link.TargetPath);
                string caption = target != null ? Path.GetFileName(target.Path) : link.TargetPath ?? "Computed path";
                ToolStripButton button = new ToolStripButton(caption.Replace("&", "&&"));
                button.Enabled = target != null;
                button.Tag = target == null ? null : target.Path;
                button.ToolTipText = link.Expression + " — " + (target != null ? target.Path + "\n" : "") + link.Resolution;
                button.Click += RequestDocument;
                relatedFiles.Items.Add(button);
            }
            relatedFiles.Visible = relatedFiles.Items.Count > 1;
        }

        private void RequestDocument(object sender, EventArgs e)
        {
            EventHandler<SourceDocumentEventArgs> handler = DocumentRequested;
            if (handler != null) handler(this, new SourceDocumentEventArgs((string)((ToolStripItem)sender).Tag));
        }
        private static void ClearItems(ToolStrip strip)
        {
            while (strip.Items.Count > 0) { ToolStripItem item = strip.Items[0]; strip.Items.RemoveAt(0); item.Dispose(); }
        }
    }
}
