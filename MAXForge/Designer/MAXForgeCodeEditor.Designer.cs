namespace MAXForge.Controls
{
    partial class MAXForgeCodeEditor
    {
        private System.ComponentModel.IContainer components = null;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.documentTabs = new MAXForge.Controls.MAXForgeToolStrip();
            this.relatedFiles = new MAXForge.Controls.MAXForgeToolStrip();
            this.editorHost = new MAXForge.Controls.MAXForgePanel();
            this.SuspendLayout();
            // MAXForgePalette.ToolbarBackground / TextPrimary defaults.
            this.documentTabs.Name = "documentTabs";
            this.documentTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.documentTabs.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.documentTabs.BackColor = System.Drawing.Color.FromArgb(52, 55, 59);
            this.documentTabs.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.documentTabs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.documentTabs.Visible = false;
            this.relatedFiles.Name = "relatedFiles";
            this.relatedFiles.Dock = System.Windows.Forms.DockStyle.Top;
            this.relatedFiles.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.relatedFiles.BackColor = System.Drawing.Color.FromArgb(52, 55, 59);
            this.relatedFiles.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.relatedFiles.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.relatedFiles.Visible = false;
            this.editorHost.Name = "editorHost";
            this.editorHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorHost.BackColor = System.Drawing.Color.FromArgb(31, 34, 38);
            this.Controls.Add(this.editorHost);
            this.Controls.Add(this.relatedFiles);
            this.Controls.Add(this.documentTabs);
            // Serialized defaults correspond to MAXForgePalette.EditorBackground/Foreground.
            this.BackColor = System.Drawing.Color.FromArgb(31, 34, 38);
            this.ForeColor = System.Drawing.Color.FromArgb(220, 224, 229);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.Name = "MAXForgeCodeEditor";
            this.Size = new System.Drawing.Size(500, 350);
            this.ResumeLayout(false);
        }

        #region Component Designer generated code
        #endregion
        private MAXForge.Controls.MAXForgeToolStrip documentTabs;
        private MAXForge.Controls.MAXForgeToolStrip relatedFiles;
        private MAXForge.Controls.MAXForgePanel editorHost;
    }
}
