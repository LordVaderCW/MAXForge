namespace MAXForge.Forms
{
    partial class MAXForgeFloatingEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabHost = new MAXForge.Controls.MAXForgeTabControl();
            this.hintLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.tabHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabHost.Name = "tabHost";
            this.tabHost.SynchronizePageColours = false;
            this.hintLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.hintLabel.Height = 26;
            this.hintLabel.AutoEllipsis = true;
            this.hintLabel.Text = "Drag the tab to dock. Close this window to return to tabs.";
            this.hintLabel.BackColor = System.Drawing.Color.FromArgb(58, 62, 67);
            this.hintLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.hintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Controls.Add(this.tabHost);
            this.Controls.Add(this.hintLabel);
            this.BackColor = System.Drawing.Color.FromArgb(48, 51, 56);
            this.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 440);
            this.MinimumSize = new System.Drawing.Size(280, 220);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Name = "MAXForgeFloatingEditorForm";
            this.Text = "MAXForge Editor";
            this.ResumeLayout(false);
        }
        #endregion
        private MAXForge.Controls.MAXForgeTabControl tabHost;
        private System.Windows.Forms.Label hintLabel;
    }
}
