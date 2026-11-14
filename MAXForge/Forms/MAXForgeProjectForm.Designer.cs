
namespace MAXForge
{
    partial class ProjectForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxProject = new MAXForge.Controls.MAXForgeGroupBox();
            this.labelProjectName = new System.Windows.Forms.Label();
            this.textBoxProjectName = new MAXForge.Controls.MAXForgeTextBox();
            this.labelProjectLocation = new System.Windows.Forms.Label();
            this.textBoxProjectLocation = new MAXForge.Controls.MAXForgeTextBox();
            this.buttonBrowse = new MAXForge.Controls.MAXForgeButton();
            this.groupBoxRollout = new MAXForge.Controls.MAXForgeGroupBox();
            this.labelRolloutName = new System.Windows.Forms.Label();
            this.textBoxRolloutName = new MAXForge.Controls.MAXForgeTextBox();
            this.labelRolloutTitle = new System.Windows.Forms.Label();
            this.textBoxRolloutTitle = new MAXForge.Controls.MAXForgeTextBox();
            this.labelRolloutWidth = new System.Windows.Forms.Label();
            this.numericRolloutWidth = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.labelRolloutHeight = new System.Windows.Forms.Label();
            this.numericRolloutHeight = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.checkBoxCreateRollout = new MAXForge.Controls.MAXForgeCheckBox();
            this.buttonCreate = new MAXForge.Controls.MAXForgeButton();
            this.buttonCancel = new MAXForge.Controls.MAXForgeButton();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.groupBoxProject.SuspendLayout();
            this.groupBoxRollout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericRolloutWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRolloutHeight)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxProject
            // 
            this.groupBoxProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.groupBoxProject.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.groupBoxProject.Controls.Add(this.labelProjectName);
            this.groupBoxProject.Controls.Add(this.textBoxProjectName);
            this.groupBoxProject.Controls.Add(this.labelProjectLocation);
            this.groupBoxProject.Controls.Add(this.textBoxProjectLocation);
            this.groupBoxProject.Controls.Add(this.buttonBrowse);
            this.groupBoxProject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBoxProject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.groupBoxProject.Location = new System.Drawing.Point(12, 12);
            this.groupBoxProject.Name = "groupBoxProject";
            this.groupBoxProject.Padding = new System.Windows.Forms.Padding(10, 24, 10, 10);
            this.groupBoxProject.Size = new System.Drawing.Size(680, 115);
            this.groupBoxProject.TabIndex = 0;
            this.groupBoxProject.TabStop = false;
            this.groupBoxProject.Text = "Project Information";
            this.groupBoxProject.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // labelProjectName
            // 
            this.labelProjectName.AutoSize = true;
            this.labelProjectName.BackColor = System.Drawing.Color.Transparent;
            this.labelProjectName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelProjectName.Location = new System.Drawing.Point(16, 31);
            this.labelProjectName.Name = "labelProjectName";
            this.labelProjectName.Size = new System.Drawing.Size(82, 15);
            this.labelProjectName.TabIndex = 0;
            this.labelProjectName.Text = "Project Name:";
            // 
            // textBoxProjectName
            // 
            this.textBoxProjectName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.textBoxProjectName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxProjectName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxProjectName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.textBoxProjectName.Location = new System.Drawing.Point(130, 27);
            this.textBoxProjectName.Name = "textBoxProjectName";
            this.textBoxProjectName.Size = new System.Drawing.Size(537, 23);
            this.textBoxProjectName.TabIndex = 1;
            this.textBoxProjectName.Text = "MyUtility";
            // 
            // labelProjectLocation
            // 
            this.labelProjectLocation.AutoSize = true;
            this.labelProjectLocation.BackColor = System.Drawing.Color.Transparent;
            this.labelProjectLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelProjectLocation.Location = new System.Drawing.Point(16, 72);
            this.labelProjectLocation.Name = "labelProjectLocation";
            this.labelProjectLocation.Size = new System.Drawing.Size(96, 15);
            this.labelProjectLocation.TabIndex = 2;
            this.labelProjectLocation.Text = "Project Location:";
            // 
            // textBoxProjectLocation
            // 
            this.textBoxProjectLocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.textBoxProjectLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxProjectLocation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxProjectLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.textBoxProjectLocation.Location = new System.Drawing.Point(130, 67);
            this.textBoxProjectLocation.Name = "textBoxProjectLocation";
            this.textBoxProjectLocation.Size = new System.Drawing.Size(456, 23);
            this.textBoxProjectLocation.TabIndex = 3;
            // 
            // buttonBrowse
            // 
            this.buttonBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBrowse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonBrowse.Location = new System.Drawing.Point(592, 67);
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.Size = new System.Drawing.Size(75, 24);
            this.buttonBrowse.TabIndex = 4;
            this.buttonBrowse.Text = "Browse...";
            this.buttonBrowse.UseVisualStyleBackColor = false;
            // 
            // groupBoxRollout
            // 
            this.groupBoxRollout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.groupBoxRollout.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.groupBoxRollout.Controls.Add(this.labelRolloutName);
            this.groupBoxRollout.Controls.Add(this.textBoxRolloutName);
            this.groupBoxRollout.Controls.Add(this.labelRolloutTitle);
            this.groupBoxRollout.Controls.Add(this.textBoxRolloutTitle);
            this.groupBoxRollout.Controls.Add(this.labelRolloutWidth);
            this.groupBoxRollout.Controls.Add(this.numericRolloutWidth);
            this.groupBoxRollout.Controls.Add(this.labelRolloutHeight);
            this.groupBoxRollout.Controls.Add(this.numericRolloutHeight);
            this.groupBoxRollout.Controls.Add(this.checkBoxCreateRollout);
            this.groupBoxRollout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBoxRollout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.groupBoxRollout.Location = new System.Drawing.Point(12, 133);
            this.groupBoxRollout.Name = "groupBoxRollout";
            this.groupBoxRollout.Padding = new System.Windows.Forms.Padding(10, 24, 10, 10);
            this.groupBoxRollout.Size = new System.Drawing.Size(680, 125);
            this.groupBoxRollout.TabIndex = 1;
            this.groupBoxRollout.TabStop = false;
            this.groupBoxRollout.Text = "Initial Rollout Configuration";
            this.groupBoxRollout.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // labelRolloutName
            // 
            this.labelRolloutName.AutoSize = true;
            this.labelRolloutName.BackColor = System.Drawing.Color.Transparent;
            this.labelRolloutName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelRolloutName.Location = new System.Drawing.Point(16, 31);
            this.labelRolloutName.Name = "labelRolloutName";
            this.labelRolloutName.Size = new System.Drawing.Size(83, 15);
            this.labelRolloutName.TabIndex = 0;
            this.labelRolloutName.Text = "Rollout Name:";
            // 
            // textBoxRolloutName
            // 
            this.textBoxRolloutName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.textBoxRolloutName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxRolloutName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxRolloutName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.textBoxRolloutName.Location = new System.Drawing.Point(130, 27);
            this.textBoxRolloutName.Name = "textBoxRolloutName";
            this.textBoxRolloutName.Size = new System.Drawing.Size(166, 23);
            this.textBoxRolloutName.TabIndex = 1;
            this.textBoxRolloutName.Text = "MainRollout";
            // 
            // labelRolloutTitle
            // 
            this.labelRolloutTitle.AutoSize = true;
            this.labelRolloutTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelRolloutTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelRolloutTitle.Location = new System.Drawing.Point(387, 32);
            this.labelRolloutTitle.Name = "labelRolloutTitle";
            this.labelRolloutTitle.Size = new System.Drawing.Size(73, 15);
            this.labelRolloutTitle.TabIndex = 2;
            this.labelRolloutTitle.Text = "Rollout Title:";
            // 
            // textBoxRolloutTitle
            // 
            this.textBoxRolloutTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.textBoxRolloutTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxRolloutTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxRolloutTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.textBoxRolloutTitle.Location = new System.Drawing.Point(501, 27);
            this.textBoxRolloutTitle.Name = "textBoxRolloutTitle";
            this.textBoxRolloutTitle.Size = new System.Drawing.Size(166, 23);
            this.textBoxRolloutTitle.TabIndex = 3;
            this.textBoxRolloutTitle.Text = "My Utility";
            // 
            // labelRolloutWidth
            // 
            this.labelRolloutWidth.AutoSize = true;
            this.labelRolloutWidth.BackColor = System.Drawing.Color.Transparent;
            this.labelRolloutWidth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelRolloutWidth.Location = new System.Drawing.Point(16, 64);
            this.labelRolloutWidth.Name = "labelRolloutWidth";
            this.labelRolloutWidth.Size = new System.Drawing.Size(42, 15);
            this.labelRolloutWidth.TabIndex = 4;
            this.labelRolloutWidth.Text = "Width:";
            // 
            // numericRolloutWidth
            // 
            this.numericRolloutWidth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericRolloutWidth.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericRolloutWidth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericRolloutWidth.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericRolloutWidth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericRolloutWidth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericRolloutWidth.Location = new System.Drawing.Point(130, 59);
            this.numericRolloutWidth.Maximum = new decimal(new int[] {
            4096,
            0,
            0,
            0});
            this.numericRolloutWidth.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericRolloutWidth.Name = "numericRolloutWidth";
            this.numericRolloutWidth.Size = new System.Drawing.Size(166, 23);
            this.numericRolloutWidth.TabIndex = 5;
            this.numericRolloutWidth.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // labelRolloutHeight
            // 
            this.labelRolloutHeight.AutoSize = true;
            this.labelRolloutHeight.BackColor = System.Drawing.Color.Transparent;
            this.labelRolloutHeight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.labelRolloutHeight.Location = new System.Drawing.Point(387, 64);
            this.labelRolloutHeight.Name = "labelRolloutHeight";
            this.labelRolloutHeight.Size = new System.Drawing.Size(46, 15);
            this.labelRolloutHeight.TabIndex = 6;
            this.labelRolloutHeight.Text = "Height:";
            // 
            // numericRolloutHeight
            // 
            this.numericRolloutHeight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericRolloutHeight.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericRolloutHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericRolloutHeight.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericRolloutHeight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericRolloutHeight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericRolloutHeight.Location = new System.Drawing.Point(501, 59);
            this.numericRolloutHeight.Maximum = new decimal(new int[] {
            4096,
            0,
            0,
            0});
            this.numericRolloutHeight.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericRolloutHeight.Name = "numericRolloutHeight";
            this.numericRolloutHeight.Size = new System.Drawing.Size(166, 23);
            this.numericRolloutHeight.TabIndex = 7;
            this.numericRolloutHeight.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // checkBoxCreateRollout
            // 
            this.checkBoxCreateRollout.AutoSize = true;
            this.checkBoxCreateRollout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxCreateRollout.Checked = true;
            this.checkBoxCreateRollout.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCreateRollout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxCreateRollout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxCreateRollout.Location = new System.Drawing.Point(19, 88);
            this.checkBoxCreateRollout.Name = "checkBoxCreateRollout";
            this.checkBoxCreateRollout.Size = new System.Drawing.Size(138, 21);
            this.checkBoxCreateRollout.TabIndex = 8;
            this.checkBoxCreateRollout.Text = "Create initial rollout";
            this.checkBoxCreateRollout.UseVisualStyleBackColor = false;
            // 
            // buttonCreate
            // 
            this.buttonCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCreate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonCreate.IsAccent = true;
            this.buttonCreate.Location = new System.Drawing.Point(259, 264);
            this.buttonCreate.Name = "buttonCreate";
            this.buttonCreate.Size = new System.Drawing.Size(90, 28);
            this.buttonCreate.TabIndex = 2;
            this.buttonCreate.Text = "Create";
            this.buttonCreate.UseVisualStyleBackColor = false;
            // 
            // buttonCancel
            // 
            this.buttonCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonCancel.Location = new System.Drawing.Point(355, 264);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(90, 28);
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = false;
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.Description = "Select the location for your MAXForge project.";
            // 
            // ProjectForm
            // 
            this.AcceptButton = this.buttonCreate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(704, 305);
            this.Controls.Add(this.groupBoxProject);
            this.Controls.Add(this.groupBoxRollout);
            this.Controls.Add(this.buttonCreate);
            this.Controls.Add(this.buttonCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProjectForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New MAXScript Project - MAXForge";
            this.groupBoxProject.ResumeLayout(false);
            this.groupBoxProject.PerformLayout();
            this.groupBoxRollout.ResumeLayout(false);
            this.groupBoxRollout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericRolloutWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRolloutHeight)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MAXForge.Controls.MAXForgeGroupBox groupBoxProject;
        private System.Windows.Forms.Label labelProjectName;
        private MAXForge.Controls.MAXForgeTextBox textBoxProjectName;
        private System.Windows.Forms.Label labelProjectLocation;
        private MAXForge.Controls.MAXForgeTextBox textBoxProjectLocation;
        private MAXForge.Controls.MAXForgeButton buttonBrowse;

        private MAXForge.Controls.MAXForgeGroupBox groupBoxRollout;
        private System.Windows.Forms.Label labelRolloutName;
        private MAXForge.Controls.MAXForgeTextBox textBoxRolloutName;
        private System.Windows.Forms.Label labelRolloutTitle;
        private MAXForge.Controls.MAXForgeTextBox textBoxRolloutTitle;
        private System.Windows.Forms.Label labelRolloutWidth;
        private MAXForge.Controls.MAXForgeNumericUpDown numericRolloutWidth;
        private System.Windows.Forms.Label labelRolloutHeight;
        private MAXForge.Controls.MAXForgeNumericUpDown numericRolloutHeight;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxCreateRollout;

        private MAXForge.Controls.MAXForgeButton buttonCreate;
        private MAXForge.Controls.MAXForgeButton buttonCancel;

        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}
