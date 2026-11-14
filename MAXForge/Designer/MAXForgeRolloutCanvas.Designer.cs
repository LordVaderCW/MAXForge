
namespace MAXForge.Designer
{
    partial class MAXForgeRolloutCanvas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelWorkspace = new MAXForge.Controls.MAXForgePanel();
            this.panelRollout = new MAXForge.Controls.MAXForgePanel();
            this.labelRolloutTitle = new System.Windows.Forms.Label();
            this.panelFooter = new MAXForge.Controls.MAXForgePanel();
            this.labelDesignerStatus = new System.Windows.Forms.Label();
            this.labelGridStatus = new System.Windows.Forms.Label();
            this.panelHeader = new MAXForge.Controls.MAXForgePanel();
            this.labelRolloutName = new System.Windows.Forms.Label();
            this.labelDimensions = new System.Windows.Forms.Label();
            this.comboBoxZoom = new MAXForge.Controls.MAXForgeComboBox();
            this.panelWorkspace.SuspendLayout();
            this.panelRollout.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelWorkspace
            // 
            this.panelWorkspace.AutoScroll = true;
            this.panelWorkspace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.panelWorkspace.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelWorkspace.Controls.Add(this.panelRollout);
            this.panelWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelWorkspace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelWorkspace.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelWorkspace.Location = new System.Drawing.Point(0, 36);
            this.panelWorkspace.Name = "panelWorkspace";
            this.panelWorkspace.Size = new System.Drawing.Size(700, 438);
            this.panelWorkspace.TabIndex = 1;
            // 
            // panelRollout
            // 
            // MAXForgePalette.RolloutBackground (serialized for VS 2010).
            this.panelRollout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(68)))), ((int)(((byte)(74)))));
            this.panelRollout.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(118)))), ((int)(((byte)(126)))));
            this.panelRollout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRollout.Controls.Add(this.labelRolloutTitle);
            this.panelRollout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelRollout.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelRollout.Location = new System.Drawing.Point(40, 40);
            this.panelRollout.Name = "panelRollout";
            this.panelRollout.ShowBorder = true;
            this.panelRollout.Size = new System.Drawing.Size(300, 224);
            this.panelRollout.TabIndex = 0;
            // 
            // labelRolloutTitle
            // 
            this.labelRolloutTitle.AutoEllipsis = true;
            this.labelRolloutTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(84)))), ((int)(((byte)(91)))));
            this.labelRolloutTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelRolloutTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.labelRolloutTitle.Location = new System.Drawing.Point(0, 0);
            this.labelRolloutTitle.Name = "labelRolloutTitle";
            this.labelRolloutTitle.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.labelRolloutTitle.Size = new System.Drawing.Size(300, 24);
            this.labelRolloutTitle.TabIndex = 0;
            this.labelRolloutTitle.Text = "My Utility";
            this.labelRolloutTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(55)))), ((int)(((byte)(59)))));
            this.panelFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelFooter.Controls.Add(this.labelDesignerStatus);
            this.panelFooter.Controls.Add(this.labelGridStatus);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.panelFooter.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelFooter.Location = new System.Drawing.Point(0, 474);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(700, 26);
            this.panelFooter.TabIndex = 2;
            // 
            // labelDesignerStatus
            // 
            this.labelDesignerStatus.BackColor = System.Drawing.Color.Transparent;
            this.labelDesignerStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.labelDesignerStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelDesignerStatus.Location = new System.Drawing.Point(12, 4);
            this.labelDesignerStatus.Name = "labelDesignerStatus";
            this.labelDesignerStatus.Size = new System.Drawing.Size(350, 18);
            this.labelDesignerStatus.TabIndex = 0;
            this.labelDesignerStatus.Text = "Ready";
            this.labelDesignerStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelGridStatus
            // 
            this.labelGridStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelGridStatus.BackColor = System.Drawing.Color.Transparent;
            this.labelGridStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.labelGridStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(153)))), ((int)(((byte)(162)))));
            this.labelGridStatus.Location = new System.Drawing.Point(475, 4);
            this.labelGridStatus.Name = "labelGridStatus";
            this.labelGridStatus.Size = new System.Drawing.Size(213, 18);
            this.labelGridStatus.TabIndex = 1;
            this.labelGridStatus.Text = "Grid: 8px | Snap: On";
            this.labelGridStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelHeader.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelHeader.Controls.Add(this.labelRolloutName);
            this.panelHeader.Controls.Add(this.labelDimensions);
            this.panelHeader.Controls.Add(this.comboBoxZoom);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelHeader.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(700, 36);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Layout += new System.Windows.Forms.LayoutEventHandler(this.DesignerChrome_Layout);
            this.panelFooter.Layout += new System.Windows.Forms.LayoutEventHandler(this.DesignerChrome_Layout);
            // 
            // labelRolloutName
            // 
            this.labelRolloutName.AutoEllipsis = true;
            this.labelRolloutName.BackColor = System.Drawing.Color.Transparent;
            this.labelRolloutName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelRolloutName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.labelRolloutName.Location = new System.Drawing.Point(12, 8);
            this.labelRolloutName.Name = "labelRolloutName";
            this.labelRolloutName.Size = new System.Drawing.Size(145, 20);
            this.labelRolloutName.TabIndex = 0;
            this.labelRolloutName.Text = "MainRollout";
            this.labelRolloutName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelDimensions
            // 
            this.labelDimensions.AutoEllipsis = true;
            this.labelDesignerStatus.AutoEllipsis = true;
            this.labelGridStatus.AutoEllipsis = true;
            this.labelDimensions.BackColor = System.Drawing.Color.Transparent;
            this.labelDimensions.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.labelDimensions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelDimensions.Location = new System.Drawing.Point(166, 8);
            this.labelDimensions.Name = "labelDimensions";
            this.labelDimensions.Size = new System.Drawing.Size(120, 20);
            this.labelDimensions.TabIndex = 1;
            this.labelDimensions.Text = "300 x 200";
            this.labelDimensions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxZoom
            // 
            this.comboBoxZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxZoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.comboBoxZoom.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxZoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxZoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.comboBoxZoom.FormattingEnabled = true;
            this.comboBoxZoom.ItemHeight = 20;
            this.comboBoxZoom.Location = new System.Drawing.Point(596, 6);
            this.comboBoxZoom.Name = "comboBoxZoom";
            this.comboBoxZoom.Size = new System.Drawing.Size(92, 26);
            this.comboBoxZoom.TabIndex = 2;
            // 
            // MAXForgeRolloutCanvas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.Controls.Add(this.panelWorkspace);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.Name = "MAXForgeRolloutCanvas";
            this.Size = new System.Drawing.Size(700, 500);
            this.panelWorkspace.ResumeLayout(false);
            this.panelRollout.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MAXForge.Controls.MAXForgePanel panelHeader;
        private System.Windows.Forms.Label labelRolloutName;
        private System.Windows.Forms.Label labelDimensions;
        private MAXForge.Controls.MAXForgeComboBox comboBoxZoom;

        private MAXForge.Controls.MAXForgePanel panelWorkspace;
        private MAXForge.Controls.MAXForgePanel panelRollout;
        private System.Windows.Forms.Label labelRolloutTitle;

        private MAXForge.Controls.MAXForgePanel panelFooter;
        private System.Windows.Forms.Label labelDesignerStatus;
        private System.Windows.Forms.Label labelGridStatus;
    }
}
