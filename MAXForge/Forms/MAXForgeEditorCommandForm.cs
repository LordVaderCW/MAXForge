using System;
using System.Windows.Forms;
using MAXForge.Controls;

namespace MAXForge.Forms
{
    public partial class MAXForgeEditorCommandForm : Form
    {
        private readonly MAXForgeCodeEditor editor;
        public MAXForgeEditorCommandForm() { InitializeComponent(); }
        public MAXForgeEditorCommandForm(MAXForgeCodeEditor editor) : this()
        { this.editor = editor; MAXForgeThemeManager.Register(this); }
        public void Configure(bool replace, bool goTo)
        {
            replaceButton.Enabled = replaceAllButton.Enabled = editor != null && !editor.ReadOnly;
            ActiveControl = goTo ? (Control)lineNumber : findText;
            resultLabel.Text = editor != null && editor.ReadOnly ? "Generated preview is read-only." : String.Empty;
            Text = goTo ? "Go To Line" : replace ? "Find and Replace" : "Find";
            AcceptButton = goTo ? goButton : findButton;
        }
        private void FindClicked(object sender, EventArgs e)
        { if (editor != null) resultLabel.Text = editor.FindNext(findText.Text, matchCase.Checked) ? "Match selected." : "No match found."; }
        private void ReplaceClicked(object sender, EventArgs e)
        { if (editor != null) resultLabel.Text = editor.ReplaceSelection(findText.Text, replaceText.Text, matchCase.Checked) ? "Selection updated." : "No replacement."; }
        private void ReplaceAllClicked(object sender, EventArgs e)
        { if (editor != null) resultLabel.Text = editor.ReplaceAll(findText.Text, replaceText.Text, matchCase.Checked) + " replacements."; }
        private void GoClicked(object sender, EventArgs e)
        { if (editor != null) editor.GoToSource((int)lineNumber.Value, 1); }
        private void CloseClicked(object sender, EventArgs e) { Close(); }
        protected override void Dispose(bool disposing)
        { if (disposing) { MAXForgeThemeManager.Unregister(this); if (components != null) components.Dispose(); } base.Dispose(disposing); }
    }
}
