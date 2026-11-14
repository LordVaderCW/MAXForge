namespace MAXForge.Forms
{
    partial class MAXForgeDiscoveryForm
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.intro = new System.Windows.Forms.Label();
            this.installationLabel = new System.Windows.Forms.Label();
            this.installation = new MAXForge.Controls.MAXForgeComboBox();
            this.detect = new MAXForge.Controls.MAXForgeButton();
            this.browse = new MAXForge.Controls.MAXForgeButton();
            this.operationLabel = new System.Windows.Forms.Label();
            this.operation = new MAXForge.Controls.MAXForgeComboBox();
            this.timeoutLabel = new System.Windows.Forms.Label();
            this.timeout = new MAXForge.Controls.MAXForgeTextBox();
            this.targetsLabel = new System.Windows.Forms.Label();
            this.targets = new MAXForge.Controls.MAXForgeTextBox();
            this.output = new MAXForge.Controls.MAXForgeTextBox();
            this.run = new MAXForge.Controls.MAXForgeButton();
            this.cancel = new MAXForge.Controls.MAXForgeButton();
            this.import = new MAXForge.Controls.MAXForgeButton();
            this.close = new MAXForge.Controls.MAXForgeButton();
            this.SuspendLayout();
            // intro - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.intro.Location = new System.Drawing.Point(16, 12);
            this.intro.Name = "intro";
            this.intro.Size = new System.Drawing.Size(788, 42);
            this.intro.TabIndex = 0;
            this.intro.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.intro.Text = "Inspect APIs in a separate 3ds Max Batch process. No project source is executed. Select targets below, then choose Run discovery.";
            this.intro.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // installationLabel - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.installationLabel.Location = new System.Drawing.Point(16, 60);
            this.installationLabel.Name = "installationLabel";
            this.installationLabel.Size = new System.Drawing.Size(500, 20);
            this.installationLabel.TabIndex = 1;
            this.installationLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.installationLabel.Text = "3ds Max executable (or installation directory)";
            this.installationLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // installation - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.installation.Location = new System.Drawing.Point(16, 84);
            this.installation.Name = "installation";
            this.installation.Size = new System.Drawing.Size(558, 26);
            this.installation.TabIndex = 2;
            this.installation.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.installation.BackColor = System.Drawing.Color.FromArgb(53, 57, 62);
            this.installation.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.installation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.installation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.installation.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // detect - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.detect.Location = new System.Drawing.Point(580, 82);
            this.detect.Name = "detect";
            this.detect.Size = new System.Drawing.Size(108, 30);
            this.detect.TabIndex = 3;
            this.detect.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.detect.Text = "Detect";
            this.detect.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.detect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.detect.UseVisualStyleBackColor = false;
            this.detect.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.detect.Click += new System.EventHandler(this.DetectInstallations);
            // browse - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.browse.Location = new System.Drawing.Point(694, 82);
            this.browse.Name = "browse";
            this.browse.Size = new System.Drawing.Size(110, 30);
            this.browse.TabIndex = 4;
            this.browse.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.browse.Text = "Browse...";
            this.browse.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.browse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.browse.UseVisualStyleBackColor = false;
            this.browse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.browse.Click += new System.EventHandler(this.BrowseInstallation);
            // operationLabel - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.operationLabel.Location = new System.Drawing.Point(16, 118);
            this.operationLabel.Name = "operationLabel";
            this.operationLabel.Size = new System.Drawing.Size(500, 20);
            this.operationLabel.TabIndex = 5;
            this.operationLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.operationLabel.Text = "Inspection";
            this.operationLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // operation - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.operation.Location = new System.Drawing.Point(16, 142);
            this.operation.Name = "operation";
            this.operation.Size = new System.Drawing.Size(558, 26);
            this.operation.TabIndex = 6;
            this.operation.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.operation.BackColor = System.Drawing.Color.FromArgb(53, 57, 62);
            this.operation.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.operation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.operation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.operation.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.operation.SelectedIndexChanged += new System.EventHandler(this.OperationChanged);
            // timeoutLabel - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.timeoutLabel.Location = new System.Drawing.Point(590, 118);
            this.timeoutLabel.Name = "timeoutLabel";
            this.timeoutLabel.Size = new System.Drawing.Size(214, 20);
            this.timeoutLabel.TabIndex = 7;
            this.timeoutLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.timeoutLabel.Text = "Timeout (seconds)";
            this.timeoutLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // timeout - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.timeout.Location = new System.Drawing.Point(590, 142);
            this.timeout.Name = "timeout";
            this.timeout.Size = new System.Drawing.Size(100, 26);
            this.timeout.TabIndex = 8;
            this.timeout.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.timeout.Text = "120";
            this.timeout.BackColor = System.Drawing.Color.FromArgb(53, 57, 62);
            this.timeout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.timeout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // targetsLabel - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.targetsLabel.Location = new System.Drawing.Point(16, 180);
            this.targetsLabel.Name = "targetsLabel";
            this.targetsLabel.Size = new System.Drawing.Size(788, 20);
            this.targetsLabel.TabIndex = 9;
            this.targetsLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.targetsLabel.Text = "Targets: one class pattern or class name per line; ignored for global names";
            this.targetsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // targets - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.targets.Location = new System.Drawing.Point(16, 204);
            this.targets.Name = "targets";
            this.targets.Size = new System.Drawing.Size(788, 80);
            this.targets.TabIndex = 10;
            this.targets.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.targets.Text = "*";
            this.targets.BackColor = System.Drawing.Color.FromArgb(53, 57, 62);
            this.targets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.targets.Multiline = true;
            this.targets.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.targets.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // output - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.output.Location = new System.Drawing.Point(16, 298);
            this.output.Name = "output";
            this.output.Size = new System.Drawing.Size(788, 264);
            this.output.TabIndex = 11;
            this.output.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.output.Text = "Choose an installation and inspection. Discovery starts only when you click Run discovery.";
            this.output.BackColor = System.Drawing.Color.FromArgb(53, 57, 62);
            this.output.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.output.Multiline = true;
            this.output.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.output.ReadOnly = true;
            this.output.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            // run - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.run.Location = new System.Drawing.Point(16, 578);
            this.run.Name = "run";
            this.run.Size = new System.Drawing.Size(150, 30);
            this.run.TabIndex = 12;
            this.run.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.run.Text = "Run discovery";
            this.run.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.run.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.run.UseVisualStyleBackColor = false;
            this.run.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.run.Click += new System.EventHandler(this.RunDiscovery);
            // cancel - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.cancel.Location = new System.Drawing.Point(172, 578);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(120, 30);
            this.cancel.TabIndex = 13;
            this.cancel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.cancel.Text = "Cancel run";
            this.cancel.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancel.UseVisualStyleBackColor = false;
            this.cancel.Enabled = false;
            this.cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cancel.Click += new System.EventHandler(this.CancelDiscovery);
            // import - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.import.Location = new System.Drawing.Point(506, 578);
            this.import.Name = "import";
            this.import.Size = new System.Drawing.Size(174, 30);
            this.import.TabIndex = 14;
            this.import.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.import.Text = "Import results";
            this.import.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.import.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.import.UseVisualStyleBackColor = false;
            this.import.Enabled = false;
            this.import.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.import.Click += new System.EventHandler(this.ImportResult);
            // close - palette defaults: TextPrimary, InputBackground or ButtonBackground.
            this.close.Location = new System.Drawing.Point(686, 578);
            this.close.Name = "close";
            this.close.Size = new System.Drawing.Size(118, 30);
            this.close.TabIndex = 15;
            this.close.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.close.Text = "Close";
            this.close.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.close.UseVisualStyleBackColor = false;
            this.close.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.close.Click += new System.EventHandler(this.CloseWindow);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(41, 43, 46);
            this.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(820, 624);
            this.MinimumSize = new System.Drawing.Size(836, 662);
            this.Name = "MAXForgeDiscoveryForm";
            this.Text = "MAXForge - Runtime API Discovery";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.Controls.Add(this.intro);
            this.Controls.Add(this.installationLabel);
            this.Controls.Add(this.installation);
            this.Controls.Add(this.detect);
            this.Controls.Add(this.browse);
            this.Controls.Add(this.operationLabel);
            this.Controls.Add(this.operation);
            this.Controls.Add(this.timeoutLabel);
            this.Controls.Add(this.timeout);
            this.Controls.Add(this.targetsLabel);
            this.Controls.Add(this.targets);
            this.Controls.Add(this.output);
            this.Controls.Add(this.run);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.import);
            this.Controls.Add(this.close);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label intro;
        private System.Windows.Forms.Label installationLabel;
        private MAXForge.Controls.MAXForgeComboBox installation;
        private MAXForge.Controls.MAXForgeButton detect;
        private MAXForge.Controls.MAXForgeButton browse;
        private System.Windows.Forms.Label operationLabel;
        private MAXForge.Controls.MAXForgeComboBox operation;
        private System.Windows.Forms.Label timeoutLabel;
        private MAXForge.Controls.MAXForgeTextBox timeout;
        private System.Windows.Forms.Label targetsLabel;
        private MAXForge.Controls.MAXForgeTextBox targets;
        private MAXForge.Controls.MAXForgeTextBox output;
        private MAXForge.Controls.MAXForgeButton run;
        private MAXForge.Controls.MAXForgeButton cancel;
        private MAXForge.Controls.MAXForgeButton import;
        private MAXForge.Controls.MAXForgeButton close;
    }
}
