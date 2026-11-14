
namespace MAXForge
{
    partial class OptionsForm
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

        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("General");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Designer");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("MAXScript Generation");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Code Editor");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Project Defaults");
            this.splitContainerMain = new MAXForge.Controls.MAXForgeSplitContainer();
            this.treeViewCategories = new MAXForge.Controls.MAXForgeTreeView();
            this.panelSettings = new MAXForge.Controls.MAXForgePanel();
            this.panelProjects = new MAXForge.Controls.MAXForgePanel();
            this.groupBoxProjects = new MAXForge.Controls.MAXForgeGroupBox();
            this.labelDefaultProjectPath = new System.Windows.Forms.Label();
            this.textBoxDefaultProjectPath = new MAXForge.Controls.MAXForgeTextBox();
            this.buttonBrowseProjectPath = new MAXForge.Controls.MAXForgeButton();
            this.labelDefaultWidth = new System.Windows.Forms.Label();
            this.numericDefaultWidth = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.labelDefaultHeight = new System.Windows.Forms.Label();
            this.numericDefaultHeight = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.checkBoxCreateInitialRollout = new MAXForge.Controls.MAXForgeCheckBox();
            this.panelEditor = new MAXForge.Controls.MAXForgePanel();
            this.groupBoxEditor = new MAXForge.Controls.MAXForgeGroupBox();
            this.checkBoxWordWrap = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxShowLineNumbers = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxHighlightCurrentLine = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxFolding = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxCompletion = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxBrackets = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxWhitespace = new MAXForge.Controls.MAXForgeCheckBox();
            this.labelEditorIndent = new System.Windows.Forms.Label();
            this.labelFontName = new System.Windows.Forms.Label();
            this.comboBoxFontName = new MAXForge.Controls.MAXForgeComboBox();
            this.labelFontSize = new System.Windows.Forms.Label();
            this.numericFontSize = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.panelGenerator = new MAXForge.Controls.MAXForgePanel();
            this.groupBoxGenerator = new MAXForge.Controls.MAXForgeGroupBox();
            this.checkBoxGenerateComments = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxGenerateHeader = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxGenerateCreateDialog = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxUseTabs = new MAXForge.Controls.MAXForgeCheckBox();
            this.labelIndentSize = new System.Windows.Forms.Label();
            this.numericIndentSize = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.labelLineEndings = new System.Windows.Forms.Label();
            this.comboBoxLineEndings = new MAXForge.Controls.MAXForgeComboBox();
            this.panelDesigner = new MAXForge.Controls.MAXForgePanel();
            this.groupBoxDesigner = new MAXForge.Controls.MAXForgeGroupBox();
            this.checkBoxShowGrid = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxSnapToGrid = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxShowControlNames = new MAXForge.Controls.MAXForgeCheckBox();
            this.labelGridSize = new System.Windows.Forms.Label();
            this.numericGridSize = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.labelDesignerBackground = new System.Windows.Forms.Label();
            this.buttonDesignerBackground = new MAXForge.Controls.MAXForgeButton();
            this.panelGeneral = new MAXForge.Controls.MAXForgePanel();
            this.groupBoxGeneral = new MAXForge.Controls.MAXForgeGroupBox();
            this.checkBoxRememberWindowLayout = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxLoadLastProject = new MAXForge.Controls.MAXForgeCheckBox();
            this.checkBoxConfirmExit = new MAXForge.Controls.MAXForgeCheckBox();
            this.labelRecentProjects = new System.Windows.Forms.Label();
            this.numericRecentProjects = new MAXForge.Controls.MAXForgeNumericUpDown();
            this.panelButtons = new MAXForge.Controls.MAXForgePanel();
            this.buttonOK = new MAXForge.Controls.MAXForgeButton();
            this.buttonCancel = new MAXForge.Controls.MAXForgeButton();
            this.buttonApply = new MAXForge.Controls.MAXForgeButton();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.panelSettings.SuspendLayout();
            this.panelProjects.SuspendLayout();
            this.groupBoxProjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericDefaultWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDefaultHeight)).BeginInit();
            this.panelEditor.SuspendLayout();
            this.groupBoxEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericFontSize)).BeginInit();
            this.panelGenerator.SuspendLayout();
            this.groupBoxGenerator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericIndentSize)).BeginInit();
            this.panelDesigner.SuspendLayout();
            this.groupBoxDesigner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericGridSize)).BeginInit();
            this.panelGeneral.SuspendLayout();
            this.groupBoxGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericRecentProjects)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.splitContainerMain.Panel1.Controls.Add(this.treeViewCategories);
            this.splitContainerMain.Panel1MinSize = 50;
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.splitContainerMain.Panel2.Controls.Add(this.panelSettings);
            this.splitContainerMain.Panel2MinSize = 50;
            this.splitContainerMain.Size = new System.Drawing.Size(760, 415);
            this.splitContainerMain.SplitterColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerMain.SplitterDistance = 190;
            this.splitContainerMain.SplitterHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.splitContainerMain.SplitterWidth = 5;
            this.splitContainerMain.TabIndex = 0;
            // 
            // treeViewCategories
            // 
            this.treeViewCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.treeViewCategories.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeViewCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewCategories.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.treeViewCategories.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.treeViewCategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.treeViewCategories.FullRowSelect = true;
            this.treeViewCategories.HideSelection = false;
            this.treeViewCategories.Indent = 18;
            this.treeViewCategories.ItemHeight = 24;
            this.treeViewCategories.Location = new System.Drawing.Point(0, 0);
            this.treeViewCategories.Name = "treeViewCategories";
            treeNode1.Name = "";
            treeNode1.Text = "General";
            treeNode2.Name = "";
            treeNode2.Text = "Designer";
            treeNode3.Name = "";
            treeNode3.Text = "MAXScript Generation";
            treeNode4.Name = "";
            treeNode4.Text = "Code Editor";
            treeNode5.Name = "";
            treeNode5.Text = "Project Defaults";
            this.treeViewCategories.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5});
            this.treeViewCategories.ShowLines = false;
            this.treeViewCategories.ShowRootLines = false;
            this.treeViewCategories.Size = new System.Drawing.Size(190, 415);
            this.treeViewCategories.TabIndex = 0;
            // 
            // panelSettings
            // 
            this.panelSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.panelSettings.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelSettings.Controls.Add(this.panelProjects);
            this.panelSettings.Controls.Add(this.panelEditor);
            this.panelSettings.Controls.Add(this.panelGenerator);
            this.panelSettings.Controls.Add(this.panelDesigner);
            this.panelSettings.Controls.Add(this.panelGeneral);
            this.panelSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelSettings.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelSettings.Location = new System.Drawing.Point(0, 0);
            this.panelSettings.Name = "panelSettings";
            this.panelSettings.Size = new System.Drawing.Size(565, 415);
            this.panelSettings.TabIndex = 0;
            // 
            // panelProjects
            // 
            this.panelProjects.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.panelProjects.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelProjects.Controls.Add(this.groupBoxProjects);
            this.panelProjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelProjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelProjects.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelProjects.Location = new System.Drawing.Point(0, 0);
            this.panelProjects.Name = "panelProjects";
            this.panelProjects.Size = new System.Drawing.Size(565, 415);
            this.panelProjects.TabIndex = 0;
            // 
            // groupBoxProjects
            // 
            this.groupBoxProjects.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.groupBoxProjects.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.groupBoxProjects.Controls.Add(this.labelDefaultProjectPath);
            this.groupBoxProjects.Controls.Add(this.textBoxDefaultProjectPath);
            this.groupBoxProjects.Controls.Add(this.buttonBrowseProjectPath);
            this.groupBoxProjects.Controls.Add(this.labelDefaultWidth);
            this.groupBoxProjects.Controls.Add(this.numericDefaultWidth);
            this.groupBoxProjects.Controls.Add(this.labelDefaultHeight);
            this.groupBoxProjects.Controls.Add(this.numericDefaultHeight);
            this.groupBoxProjects.Controls.Add(this.checkBoxCreateInitialRollout);
            this.groupBoxProjects.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBoxProjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.groupBoxProjects.Location = new System.Drawing.Point(12, 12);
            this.groupBoxProjects.Name = "groupBoxProjects";
            this.groupBoxProjects.Padding = new System.Windows.Forms.Padding(10, 24, 10, 10);
            this.groupBoxProjects.Size = new System.Drawing.Size(530, 290);
            this.groupBoxProjects.TabIndex = 0;
            this.groupBoxProjects.TabStop = false;
            this.groupBoxProjects.Text = "Default Project Configuration";
            this.groupBoxProjects.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // labelDefaultProjectPath
            // 
            this.labelDefaultProjectPath.AutoSize = true;
            this.labelDefaultProjectPath.Location = new System.Drawing.Point(18, 35);
            this.labelDefaultProjectPath.Name = "labelDefaultProjectPath";
            this.labelDefaultProjectPath.Size = new System.Drawing.Size(134, 15);
            this.labelDefaultProjectPath.TabIndex = 0;
            this.labelDefaultProjectPath.Text = "Default project location:";
            // 
            // textBoxDefaultProjectPath
            // 
            this.textBoxDefaultProjectPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.textBoxDefaultProjectPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxDefaultProjectPath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxDefaultProjectPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.textBoxDefaultProjectPath.Location = new System.Drawing.Point(18, 60);
            this.textBoxDefaultProjectPath.Name = "textBoxDefaultProjectPath";
            this.textBoxDefaultProjectPath.Size = new System.Drawing.Size(390, 23);
            this.textBoxDefaultProjectPath.TabIndex = 1;
            // 
            // buttonBrowseProjectPath
            // 
            this.buttonBrowseProjectPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonBrowseProjectPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBrowseProjectPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonBrowseProjectPath.Location = new System.Drawing.Point(414, 60);
            this.buttonBrowseProjectPath.Name = "buttonBrowseProjectPath";
            this.buttonBrowseProjectPath.Size = new System.Drawing.Size(95, 24);
            this.buttonBrowseProjectPath.TabIndex = 2;
            this.buttonBrowseProjectPath.Text = "Browse...";
            this.buttonBrowseProjectPath.UseVisualStyleBackColor = false;
            // 
            // labelDefaultWidth
            // 
            this.labelDefaultWidth.AutoSize = true;
            this.labelDefaultWidth.Location = new System.Drawing.Point(18, 120);
            this.labelDefaultWidth.Name = "labelDefaultWidth";
            this.labelDefaultWidth.Size = new System.Drawing.Size(119, 15);
            this.labelDefaultWidth.TabIndex = 3;
            this.labelDefaultWidth.Text = "Default rollout width:";
            // 
            // numericDefaultWidth
            // 
            this.numericDefaultWidth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericDefaultWidth.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericDefaultWidth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericDefaultWidth.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericDefaultWidth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericDefaultWidth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericDefaultWidth.Location = new System.Drawing.Point(210, 117);
            this.numericDefaultWidth.Maximum = new decimal(new int[] {
            4096,
            0,
            0,
            0});
            this.numericDefaultWidth.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericDefaultWidth.Name = "numericDefaultWidth";
            this.numericDefaultWidth.Size = new System.Drawing.Size(100, 23);
            this.numericDefaultWidth.TabIndex = 4;
            this.numericDefaultWidth.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // labelDefaultHeight
            // 
            this.labelDefaultHeight.AutoSize = true;
            this.labelDefaultHeight.Location = new System.Drawing.Point(18, 160);
            this.labelDefaultHeight.Name = "labelDefaultHeight";
            this.labelDefaultHeight.Size = new System.Drawing.Size(123, 15);
            this.labelDefaultHeight.TabIndex = 5;
            this.labelDefaultHeight.Text = "Default rollout height:";
            // 
            // numericDefaultHeight
            // 
            this.numericDefaultHeight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericDefaultHeight.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericDefaultHeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericDefaultHeight.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericDefaultHeight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericDefaultHeight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericDefaultHeight.Location = new System.Drawing.Point(210, 157);
            this.numericDefaultHeight.Maximum = new decimal(new int[] {
            4096,
            0,
            0,
            0});
            this.numericDefaultHeight.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericDefaultHeight.Name = "numericDefaultHeight";
            this.numericDefaultHeight.Size = new System.Drawing.Size(100, 23);
            this.numericDefaultHeight.TabIndex = 6;
            this.numericDefaultHeight.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // checkBoxCreateInitialRollout
            // 
            this.checkBoxCreateInitialRollout.AutoSize = true;
            this.checkBoxCreateInitialRollout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxCreateInitialRollout.Checked = true;
            this.checkBoxCreateInitialRollout.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCreateInitialRollout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxCreateInitialRollout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxCreateInitialRollout.Location = new System.Drawing.Point(18, 210);
            this.checkBoxCreateInitialRollout.Name = "checkBoxCreateInitialRollout";
            this.checkBoxCreateInitialRollout.Size = new System.Drawing.Size(242, 21);
            this.checkBoxCreateInitialRollout.TabIndex = 7;
            this.checkBoxCreateInitialRollout.Text = "Create an initial rollout for new projects";
            this.checkBoxCreateInitialRollout.UseVisualStyleBackColor = false;
            // 
            // panelEditor
            // 
            this.panelEditor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.panelEditor.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelEditor.Controls.Add(this.groupBoxEditor);
            this.panelEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEditor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelEditor.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelEditor.Location = new System.Drawing.Point(0, 0);
            this.panelEditor.Name = "panelEditor";
            this.panelEditor.Size = new System.Drawing.Size(565, 415);
            this.panelEditor.TabIndex = 1;
            // 
            // groupBoxEditor
            // 
            this.groupBoxEditor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.groupBoxEditor.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.groupBoxEditor.Controls.Add(this.checkBoxWordWrap);
            this.groupBoxEditor.Controls.Add(this.checkBoxShowLineNumbers);
            this.groupBoxEditor.Controls.Add(this.checkBoxHighlightCurrentLine);
            this.groupBoxEditor.Controls.Add(this.checkBoxFolding);
            this.groupBoxEditor.Controls.Add(this.checkBoxCompletion);
            this.groupBoxEditor.Controls.Add(this.checkBoxBrackets);
            this.groupBoxEditor.Controls.Add(this.checkBoxWhitespace);
            this.groupBoxEditor.Controls.Add(this.labelEditorIndent);
            this.groupBoxEditor.Controls.Add(this.labelFontName);
            this.groupBoxEditor.Controls.Add(this.comboBoxFontName);
            this.groupBoxEditor.Controls.Add(this.labelFontSize);
            this.groupBoxEditor.Controls.Add(this.numericFontSize);
            this.groupBoxEditor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBoxEditor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.groupBoxEditor.Location = new System.Drawing.Point(12, 12);
            this.groupBoxEditor.Name = "groupBoxEditor";
            this.groupBoxEditor.Padding = new System.Windows.Forms.Padding(10, 24, 10, 10);
            this.groupBoxEditor.Size = new System.Drawing.Size(530, 260);
            this.groupBoxEditor.TabIndex = 0;
            this.groupBoxEditor.TabStop = false;
            this.groupBoxEditor.Text = "MAXScript Code Editor";
            this.groupBoxEditor.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // checkBoxWordWrap
            // 
            this.checkBoxWordWrap.AutoSize = true;
            this.checkBoxWordWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxWordWrap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxWordWrap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxWordWrap.Location = new System.Drawing.Point(18, 32);
            this.checkBoxWordWrap.Name = "checkBoxWordWrap";
            this.checkBoxWordWrap.Size = new System.Drawing.Size(152, 21);
            this.checkBoxWordWrap.TabIndex = 0;
            this.checkBoxWordWrap.Text = "Enable word wrapping";
            this.checkBoxWordWrap.UseVisualStyleBackColor = false;
            // 
            // checkBoxShowLineNumbers
            // 
            this.checkBoxShowLineNumbers.AutoSize = true;
            this.checkBoxShowLineNumbers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxShowLineNumbers.Checked = true;
            this.checkBoxShowLineNumbers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxShowLineNumbers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxShowLineNumbers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxShowLineNumbers.Location = new System.Drawing.Point(18, 65);
            this.checkBoxShowLineNumbers.Name = "checkBoxShowLineNumbers";
            this.checkBoxShowLineNumbers.Size = new System.Drawing.Size(135, 21);
            this.checkBoxShowLineNumbers.TabIndex = 1;
            this.checkBoxShowLineNumbers.Text = "Show line numbers";
            this.checkBoxShowLineNumbers.UseVisualStyleBackColor = false;
            // 
            // checkBoxHighlightCurrentLine
            // 
            this.checkBoxHighlightCurrentLine.AutoSize = true;
            this.checkBoxHighlightCurrentLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxHighlightCurrentLine.Checked = true;
            this.checkBoxHighlightCurrentLine.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxHighlightCurrentLine.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxHighlightCurrentLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxHighlightCurrentLine.Location = new System.Drawing.Point(18, 98);
            this.checkBoxHighlightCurrentLine.Name = "checkBoxHighlightCurrentLine";
            this.checkBoxHighlightCurrentLine.Size = new System.Drawing.Size(147, 21);
            this.checkBoxHighlightCurrentLine.TabIndex = 2;
            this.checkBoxHighlightCurrentLine.Text = "Highlight current line";
            this.checkBoxHighlightCurrentLine.UseVisualStyleBackColor = false;
            // Editor options use the existing graphite palette defaults.
            this.checkBoxFolding.BackColor = System.Drawing.Color.FromArgb(46, 49, 53);
            this.checkBoxFolding.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.checkBoxFolding.Location = new System.Drawing.Point(285, 32);
            this.checkBoxFolding.Size = new System.Drawing.Size(225, 24);
            this.checkBoxFolding.Name = "checkBoxFolding";
            this.checkBoxFolding.Text = "Show folding margin";
            this.checkBoxFolding.TabIndex = 7;
            this.checkBoxFolding.CheckedChanged += new System.EventHandler(this.SettingChanged);
            this.checkBoxCompletion.BackColor = System.Drawing.Color.FromArgb(46, 49, 53);
            this.checkBoxCompletion.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.checkBoxCompletion.Location = new System.Drawing.Point(285, 65);
            this.checkBoxCompletion.Size = new System.Drawing.Size(225, 24);
            this.checkBoxCompletion.Name = "checkBoxCompletion";
            this.checkBoxCompletion.Text = "Enable autocomplete";
            this.checkBoxCompletion.TabIndex = 8;
            this.checkBoxCompletion.CheckedChanged += new System.EventHandler(this.SettingChanged);
            this.checkBoxBrackets.BackColor = System.Drawing.Color.FromArgb(46, 49, 53);
            this.checkBoxBrackets.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.checkBoxBrackets.Location = new System.Drawing.Point(285, 98);
            this.checkBoxBrackets.Size = new System.Drawing.Size(225, 24);
            this.checkBoxBrackets.Name = "checkBoxBrackets";
            this.checkBoxBrackets.Text = "Match brackets";
            this.checkBoxBrackets.TabIndex = 9;
            this.checkBoxBrackets.CheckedChanged += new System.EventHandler(this.SettingChanged);
            this.checkBoxWhitespace.BackColor = System.Drawing.Color.FromArgb(46, 49, 53);
            this.checkBoxWhitespace.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.checkBoxWhitespace.Location = new System.Drawing.Point(285, 122);
            this.checkBoxWhitespace.Size = new System.Drawing.Size(225, 24);
            this.checkBoxWhitespace.Name = "checkBoxWhitespace";
            this.checkBoxWhitespace.Text = "Show whitespace";
            this.checkBoxWhitespace.TabIndex = 10;
            this.checkBoxWhitespace.CheckedChanged += new System.EventHandler(this.SettingChanged);
            this.labelEditorIndent.ForeColor = System.Drawing.Color.FromArgb(176, 183, 191);
            this.labelEditorIndent.Location = new System.Drawing.Point(18, 224);
            this.labelEditorIndent.Size = new System.Drawing.Size(495, 28);
            this.labelEditorIndent.Text = "Tab width and tabs/spaces follow MAXScript Generation settings.";
            // 
            // labelFontName
            // 
            this.labelFontName.AutoSize = true;
            this.labelFontName.Location = new System.Drawing.Point(18, 150);
            this.labelFontName.Name = "labelFontName";
            this.labelFontName.Size = new System.Drawing.Size(66, 15);
            this.labelFontName.TabIndex = 3;
            this.labelFontName.Text = "Editor font:";
            // 
            // comboBoxFontName
            // 
            this.comboBoxFontName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.comboBoxFontName.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxFontName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFontName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxFontName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxFontName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.comboBoxFontName.ItemHeight = 20;
            this.comboBoxFontName.Items.AddRange(new object[] {
            "Consolas",
            "Courier New",
            "Lucida Console"});
            this.comboBoxFontName.Location = new System.Drawing.Point(210, 147);
            this.comboBoxFontName.Name = "comboBoxFontName";
            this.comboBoxFontName.Size = new System.Drawing.Size(180, 26);
            this.comboBoxFontName.TabIndex = 4;
            // 
            // labelFontSize
            // 
            this.labelFontSize.AutoSize = true;
            this.labelFontSize.Location = new System.Drawing.Point(18, 190);
            this.labelFontSize.Name = "labelFontSize";
            this.labelFontSize.Size = new System.Drawing.Size(56, 15);
            this.labelFontSize.TabIndex = 5;
            this.labelFontSize.Text = "Font size:";
            // 
            // numericFontSize
            // 
            this.numericFontSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericFontSize.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericFontSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericFontSize.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericFontSize.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericFontSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericFontSize.Location = new System.Drawing.Point(210, 187);
            this.numericFontSize.Maximum = new decimal(new int[] {
            32,
            0,
            0,
            0});
            this.numericFontSize.Minimum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numericFontSize.Name = "numericFontSize";
            this.numericFontSize.Size = new System.Drawing.Size(70, 23);
            this.numericFontSize.TabIndex = 6;
            this.numericFontSize.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // panelGenerator
            // 
            this.panelGenerator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.panelGenerator.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelGenerator.Controls.Add(this.groupBoxGenerator);
            this.panelGenerator.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGenerator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelGenerator.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelGenerator.Location = new System.Drawing.Point(0, 0);
            this.panelGenerator.Name = "panelGenerator";
            this.panelGenerator.Size = new System.Drawing.Size(565, 415);
            this.panelGenerator.TabIndex = 2;
            // 
            // groupBoxGenerator
            // 
            this.groupBoxGenerator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.groupBoxGenerator.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.groupBoxGenerator.Controls.Add(this.checkBoxGenerateComments);
            this.groupBoxGenerator.Controls.Add(this.checkBoxGenerateHeader);
            this.groupBoxGenerator.Controls.Add(this.checkBoxGenerateCreateDialog);
            this.groupBoxGenerator.Controls.Add(this.checkBoxUseTabs);
            this.groupBoxGenerator.Controls.Add(this.labelIndentSize);
            this.groupBoxGenerator.Controls.Add(this.numericIndentSize);
            this.groupBoxGenerator.Controls.Add(this.labelLineEndings);
            this.groupBoxGenerator.Controls.Add(this.comboBoxLineEndings);
            this.groupBoxGenerator.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBoxGenerator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.groupBoxGenerator.Location = new System.Drawing.Point(12, 12);
            this.groupBoxGenerator.Name = "groupBoxGenerator";
            this.groupBoxGenerator.Padding = new System.Windows.Forms.Padding(10, 24, 10, 10);
            this.groupBoxGenerator.Size = new System.Drawing.Size(530, 300);
            this.groupBoxGenerator.TabIndex = 0;
            this.groupBoxGenerator.TabStop = false;
            this.groupBoxGenerator.Text = "MAXScript Code Generation";
            this.groupBoxGenerator.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // checkBoxGenerateComments
            // 
            this.checkBoxGenerateComments.AutoSize = true;
            this.checkBoxGenerateComments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxGenerateComments.Checked = true;
            this.checkBoxGenerateComments.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxGenerateComments.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxGenerateComments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxGenerateComments.Location = new System.Drawing.Point(18, 32);
            this.checkBoxGenerateComments.Name = "checkBoxGenerateComments";
            this.checkBoxGenerateComments.Size = new System.Drawing.Size(182, 21);
            this.checkBoxGenerateComments.TabIndex = 0;
            this.checkBoxGenerateComments.Text = "Generate control comments";
            this.checkBoxGenerateComments.UseVisualStyleBackColor = false;
            // 
            // checkBoxGenerateHeader
            // 
            this.checkBoxGenerateHeader.AutoSize = true;
            this.checkBoxGenerateHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxGenerateHeader.Checked = true;
            this.checkBoxGenerateHeader.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxGenerateHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxGenerateHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxGenerateHeader.Location = new System.Drawing.Point(18, 65);
            this.checkBoxGenerateHeader.Name = "checkBoxGenerateHeader";
            this.checkBoxGenerateHeader.Size = new System.Drawing.Size(218, 21);
            this.checkBoxGenerateHeader.TabIndex = 1;
            this.checkBoxGenerateHeader.Text = "Generate script information header";
            this.checkBoxGenerateHeader.UseVisualStyleBackColor = false;
            // 
            // checkBoxGenerateCreateDialog
            // 
            this.checkBoxGenerateCreateDialog.AutoSize = true;
            this.checkBoxGenerateCreateDialog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxGenerateCreateDialog.Checked = true;
            this.checkBoxGenerateCreateDialog.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxGenerateCreateDialog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxGenerateCreateDialog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxGenerateCreateDialog.Location = new System.Drawing.Point(18, 98);
            this.checkBoxGenerateCreateDialog.Name = "checkBoxGenerateCreateDialog";
            this.checkBoxGenerateCreateDialog.Size = new System.Drawing.Size(206, 21);
            this.checkBoxGenerateCreateDialog.TabIndex = 2;
            this.checkBoxGenerateCreateDialog.Text = "Generate createDialog statement";
            this.checkBoxGenerateCreateDialog.UseVisualStyleBackColor = false;
            // 
            // checkBoxUseTabs
            // 
            this.checkBoxUseTabs.AutoSize = true;
            this.checkBoxUseTabs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxUseTabs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxUseTabs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxUseTabs.Location = new System.Drawing.Point(18, 131);
            this.checkBoxUseTabs.Name = "checkBoxUseTabs";
            this.checkBoxUseTabs.Size = new System.Drawing.Size(171, 21);
            this.checkBoxUseTabs.TabIndex = 3;
            this.checkBoxUseTabs.Text = "Use tabs instead of spaces";
            this.checkBoxUseTabs.UseVisualStyleBackColor = false;
            // 
            // labelIndentSize
            // 
            this.labelIndentSize.AutoSize = true;
            this.labelIndentSize.Location = new System.Drawing.Point(18, 180);
            this.labelIndentSize.Name = "labelIndentSize";
            this.labelIndentSize.Size = new System.Drawing.Size(93, 15);
            this.labelIndentSize.TabIndex = 4;
            this.labelIndentSize.Text = "Indentation size:";
            // 
            // numericIndentSize
            // 
            this.numericIndentSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericIndentSize.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericIndentSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericIndentSize.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericIndentSize.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericIndentSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericIndentSize.Location = new System.Drawing.Point(210, 177);
            this.numericIndentSize.Maximum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.numericIndentSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericIndentSize.Name = "numericIndentSize";
            this.numericIndentSize.Size = new System.Drawing.Size(70, 23);
            this.numericIndentSize.TabIndex = 5;
            this.numericIndentSize.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // labelLineEndings
            // 
            this.labelLineEndings.AutoSize = true;
            this.labelLineEndings.Location = new System.Drawing.Point(18, 220);
            this.labelLineEndings.Name = "labelLineEndings";
            this.labelLineEndings.Size = new System.Drawing.Size(77, 15);
            this.labelLineEndings.TabIndex = 6;
            this.labelLineEndings.Text = "Line endings:";
            // 
            // comboBoxLineEndings
            // 
            this.comboBoxLineEndings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.comboBoxLineEndings.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxLineEndings.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxLineEndings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxLineEndings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxLineEndings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.comboBoxLineEndings.ItemHeight = 20;
            this.comboBoxLineEndings.Items.AddRange(new object[] {
            "Windows (CRLF)",
            "Unix (LF)"});
            this.comboBoxLineEndings.Location = new System.Drawing.Point(210, 217);
            this.comboBoxLineEndings.Name = "comboBoxLineEndings";
            this.comboBoxLineEndings.Size = new System.Drawing.Size(180, 26);
            this.comboBoxLineEndings.TabIndex = 7;
            // 
            // panelDesigner
            // 
            this.panelDesigner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.panelDesigner.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelDesigner.Controls.Add(this.groupBoxDesigner);
            this.panelDesigner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesigner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelDesigner.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelDesigner.Location = new System.Drawing.Point(0, 0);
            this.panelDesigner.Name = "panelDesigner";
            this.panelDesigner.Size = new System.Drawing.Size(565, 415);
            this.panelDesigner.TabIndex = 3;
            // 
            // groupBoxDesigner
            // 
            this.groupBoxDesigner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.groupBoxDesigner.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.groupBoxDesigner.Controls.Add(this.checkBoxShowGrid);
            this.groupBoxDesigner.Controls.Add(this.checkBoxSnapToGrid);
            this.groupBoxDesigner.Controls.Add(this.checkBoxShowControlNames);
            this.groupBoxDesigner.Controls.Add(this.labelGridSize);
            this.groupBoxDesigner.Controls.Add(this.numericGridSize);
            this.groupBoxDesigner.Controls.Add(this.labelDesignerBackground);
            this.groupBoxDesigner.Controls.Add(this.buttonDesignerBackground);
            this.groupBoxDesigner.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBoxDesigner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.groupBoxDesigner.Location = new System.Drawing.Point(12, 12);
            this.groupBoxDesigner.Name = "groupBoxDesigner";
            this.groupBoxDesigner.Padding = new System.Windows.Forms.Padding(10, 24, 10, 10);
            this.groupBoxDesigner.Size = new System.Drawing.Size(530, 250);
            this.groupBoxDesigner.TabIndex = 0;
            this.groupBoxDesigner.TabStop = false;
            this.groupBoxDesigner.Text = "Visual Rollout Designer";
            this.groupBoxDesigner.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // checkBoxShowGrid
            // 
            this.checkBoxShowGrid.AutoSize = true;
            this.checkBoxShowGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxShowGrid.Checked = true;
            this.checkBoxShowGrid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxShowGrid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxShowGrid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxShowGrid.Location = new System.Drawing.Point(18, 32);
            this.checkBoxShowGrid.Name = "checkBoxShowGrid";
            this.checkBoxShowGrid.Size = new System.Drawing.Size(144, 21);
            this.checkBoxShowGrid.TabIndex = 0;
            this.checkBoxShowGrid.Text = "Show alignment grid";
            this.checkBoxShowGrid.UseVisualStyleBackColor = false;
            // 
            // checkBoxSnapToGrid
            // 
            this.checkBoxSnapToGrid.AutoSize = true;
            this.checkBoxSnapToGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxSnapToGrid.Checked = true;
            this.checkBoxSnapToGrid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxSnapToGrid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxSnapToGrid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxSnapToGrid.Location = new System.Drawing.Point(18, 65);
            this.checkBoxSnapToGrid.Name = "checkBoxSnapToGrid";
            this.checkBoxSnapToGrid.Size = new System.Drawing.Size(144, 21);
            this.checkBoxSnapToGrid.TabIndex = 1;
            this.checkBoxSnapToGrid.Text = "Snap controls to grid";
            this.checkBoxSnapToGrid.UseVisualStyleBackColor = false;
            // 
            // checkBoxShowControlNames
            // 
            this.checkBoxShowControlNames.AutoSize = true;
            this.checkBoxShowControlNames.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxShowControlNames.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxShowControlNames.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxShowControlNames.Location = new System.Drawing.Point(18, 98);
            this.checkBoxShowControlNames.Name = "checkBoxShowControlNames";
            this.checkBoxShowControlNames.Size = new System.Drawing.Size(212, 21);
            this.checkBoxShowControlNames.TabIndex = 2;
            this.checkBoxShowControlNames.Text = "Display control names in designer";
            this.checkBoxShowControlNames.UseVisualStyleBackColor = false;
            // 
            // labelGridSize
            // 
            this.labelGridSize.AutoSize = true;
            this.labelGridSize.Location = new System.Drawing.Point(18, 145);
            this.labelGridSize.Name = "labelGridSize";
            this.labelGridSize.Size = new System.Drawing.Size(117, 15);
            this.labelGridSize.TabIndex = 3;
            this.labelGridSize.Text = "Grid spacing (pixels):";
            // 
            // numericGridSize
            // 
            this.numericGridSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericGridSize.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericGridSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericGridSize.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericGridSize.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericGridSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericGridSize.Location = new System.Drawing.Point(210, 142);
            this.numericGridSize.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this.numericGridSize.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericGridSize.Name = "numericGridSize";
            this.numericGridSize.Size = new System.Drawing.Size(70, 23);
            this.numericGridSize.TabIndex = 4;
            this.numericGridSize.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // labelDesignerBackground
            // 
            this.labelDesignerBackground.AutoSize = true;
            this.labelDesignerBackground.Location = new System.Drawing.Point(18, 190);
            this.labelDesignerBackground.Name = "labelDesignerBackground";
            this.labelDesignerBackground.Size = new System.Drawing.Size(123, 15);
            this.labelDesignerBackground.TabIndex = 5;
            this.labelDesignerBackground.Text = "Designer background:";
            // 
            // buttonDesignerBackground
            // 
            this.buttonDesignerBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonDesignerBackground.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDesignerBackground.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonDesignerBackground.Location = new System.Drawing.Point(210, 184);
            this.buttonDesignerBackground.Name = "buttonDesignerBackground";
            this.buttonDesignerBackground.Size = new System.Drawing.Size(120, 26);
            this.buttonDesignerBackground.TabIndex = 6;
            this.buttonDesignerBackground.Text = "Choose Colour...";
            this.buttonDesignerBackground.UseVisualStyleBackColor = false;
            // 
            // panelGeneral
            // 
            this.panelGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.panelGeneral.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelGeneral.Controls.Add(this.groupBoxGeneral);
            this.panelGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGeneral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelGeneral.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelGeneral.Location = new System.Drawing.Point(0, 0);
            this.panelGeneral.Name = "panelGeneral";
            this.panelGeneral.Size = new System.Drawing.Size(565, 415);
            this.panelGeneral.TabIndex = 4;
            // 
            // groupBoxGeneral
            // 
            this.groupBoxGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.groupBoxGeneral.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.groupBoxGeneral.Controls.Add(this.checkBoxRememberWindowLayout);
            this.groupBoxGeneral.Controls.Add(this.checkBoxLoadLastProject);
            this.groupBoxGeneral.Controls.Add(this.checkBoxConfirmExit);
            this.groupBoxGeneral.Controls.Add(this.labelRecentProjects);
            this.groupBoxGeneral.Controls.Add(this.numericRecentProjects);
            this.groupBoxGeneral.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBoxGeneral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.groupBoxGeneral.Location = new System.Drawing.Point(12, 12);
            this.groupBoxGeneral.Name = "groupBoxGeneral";
            this.groupBoxGeneral.Padding = new System.Windows.Forms.Padding(10, 24, 10, 10);
            this.groupBoxGeneral.Size = new System.Drawing.Size(530, 220);
            this.groupBoxGeneral.TabIndex = 0;
            this.groupBoxGeneral.TabStop = false;
            this.groupBoxGeneral.Text = "General Application Settings";
            this.groupBoxGeneral.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // checkBoxRememberWindowLayout
            // 
            this.checkBoxRememberWindowLayout.AutoSize = true;
            this.checkBoxRememberWindowLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxRememberWindowLayout.Checked = true;
            this.checkBoxRememberWindowLayout.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxRememberWindowLayout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxRememberWindowLayout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxRememberWindowLayout.Location = new System.Drawing.Point(18, 32);
            this.checkBoxRememberWindowLayout.Name = "checkBoxRememberWindowLayout";
            this.checkBoxRememberWindowLayout.Size = new System.Drawing.Size(173, 21);
            this.checkBoxRememberWindowLayout.TabIndex = 0;
            this.checkBoxRememberWindowLayout.Text = "Remember window layout";
            this.checkBoxRememberWindowLayout.UseVisualStyleBackColor = false;
            // 
            // checkBoxLoadLastProject
            // 
            this.checkBoxLoadLastProject.AutoSize = true;
            this.checkBoxLoadLastProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxLoadLastProject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxLoadLastProject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxLoadLastProject.Location = new System.Drawing.Point(18, 65);
            this.checkBoxLoadLastProject.Name = "checkBoxLoadLastProject";
            this.checkBoxLoadLastProject.Size = new System.Drawing.Size(221, 21);
            this.checkBoxLoadLastProject.TabIndex = 1;
            this.checkBoxLoadLastProject.Text = "Load last opened project on startup";
            this.checkBoxLoadLastProject.UseVisualStyleBackColor = false;
            // 
            // checkBoxConfirmExit
            // 
            this.checkBoxConfirmExit.AutoSize = true;
            this.checkBoxConfirmExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.checkBoxConfirmExit.Checked = true;
            this.checkBoxConfirmExit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxConfirmExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxConfirmExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.checkBoxConfirmExit.Location = new System.Drawing.Point(18, 98);
            this.checkBoxConfirmExit.Name = "checkBoxConfirmExit";
            this.checkBoxConfirmExit.Size = new System.Drawing.Size(213, 21);
            this.checkBoxConfirmExit.TabIndex = 2;
            this.checkBoxConfirmExit.Text = "Confirm before exiting MAXForge";
            this.checkBoxConfirmExit.UseVisualStyleBackColor = false;
            // 
            // labelRecentProjects
            // 
            this.labelRecentProjects.AutoSize = true;
            this.labelRecentProjects.Location = new System.Drawing.Point(18, 145);
            this.labelRecentProjects.Name = "labelRecentProjects";
            this.labelRecentProjects.Size = new System.Drawing.Size(163, 15);
            this.labelRecentProjects.TabIndex = 3;
            this.labelRecentProjects.Text = "Recent projects to remember:";
            // 
            // numericRecentProjects
            // 
            this.numericRecentProjects.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.numericRecentProjects.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(125)))), ((int)(((byte)(133)))));
            this.numericRecentProjects.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericRecentProjects.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(145)))), ((int)(((byte)(190)))));
            this.numericRecentProjects.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericRecentProjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.numericRecentProjects.Location = new System.Drawing.Point(210, 142);
            this.numericRecentProjects.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericRecentProjects.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericRecentProjects.Name = "numericRecentProjects";
            this.numericRecentProjects.Size = new System.Drawing.Size(70, 23);
            this.numericRecentProjects.TabIndex = 4;
            this.numericRecentProjects.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.panelButtons.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelButtons.Controls.Add(this.buttonOK);
            this.panelButtons.Controls.Add(this.buttonCancel);
            this.panelButtons.Controls.Add(this.buttonApply);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelButtons.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelButtons.Location = new System.Drawing.Point(0, 415);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(760, 50);
            this.panelButtons.TabIndex = 1;
            // 
            // buttonOK
            // 
            this.buttonOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonOK.IsAccent = true;
            this.buttonOK.Location = new System.Drawing.Point(490, 12);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(80, 26);
            this.buttonOK.TabIndex = 0;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = false;
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonCancel.Location = new System.Drawing.Point(576, 12);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(80, 26);
            this.buttonCancel.TabIndex = 1;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = false;
            // 
            // buttonApply
            // 
            this.buttonApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.buttonApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonApply.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buttonApply.Location = new System.Drawing.Point(662, 12);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(80, 26);
            this.buttonApply.TabIndex = 2;
            this.buttonApply.Text = "Apply";
            this.buttonApply.UseVisualStyleBackColor = false;
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.Description = "Select the default MAXForge project directory.";
            // 
            // colorDialog1
            // 
            this.colorDialog1.FullOpen = true;
            // 
            // OptionsForm
            // 
            this.AcceptButton = this.buttonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(760, 465);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.panelButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OptionsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Options - MAXForge";
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.panelSettings.ResumeLayout(false);
            this.panelProjects.ResumeLayout(false);
            this.groupBoxProjects.ResumeLayout(false);
            this.groupBoxProjects.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericDefaultWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDefaultHeight)).EndInit();
            this.panelEditor.ResumeLayout(false);
            this.groupBoxEditor.ResumeLayout(false);
            this.groupBoxEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericFontSize)).EndInit();
            this.panelGenerator.ResumeLayout(false);
            this.groupBoxGenerator.ResumeLayout(false);
            this.groupBoxGenerator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericIndentSize)).EndInit();
            this.panelDesigner.ResumeLayout(false);
            this.groupBoxDesigner.ResumeLayout(false);
            this.groupBoxDesigner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericGridSize)).EndInit();
            this.panelGeneral.ResumeLayout(false);
            this.groupBoxGeneral.ResumeLayout(false);
            this.groupBoxGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericRecentProjects)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MAXForge.Controls.MAXForgeSplitContainer splitContainerMain;
        private MAXForge.Controls.MAXForgeTreeView treeViewCategories;
        private MAXForge.Controls.MAXForgePanel panelSettings;

        private MAXForge.Controls.MAXForgePanel panelGeneral;
        private MAXForge.Controls.MAXForgeGroupBox groupBoxGeneral;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxRememberWindowLayout;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxLoadLastProject;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxConfirmExit;
        private System.Windows.Forms.Label labelRecentProjects;
        private MAXForge.Controls.MAXForgeNumericUpDown numericRecentProjects;

        private MAXForge.Controls.MAXForgePanel panelDesigner;
        private MAXForge.Controls.MAXForgeGroupBox groupBoxDesigner;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxShowGrid;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxSnapToGrid;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxShowControlNames;
        private System.Windows.Forms.Label labelGridSize;
        private MAXForge.Controls.MAXForgeNumericUpDown numericGridSize;
        private System.Windows.Forms.Label labelDesignerBackground;
        private MAXForge.Controls.MAXForgeButton buttonDesignerBackground;

        private MAXForge.Controls.MAXForgePanel panelGenerator;
        private MAXForge.Controls.MAXForgeGroupBox groupBoxGenerator;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxGenerateComments;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxGenerateHeader;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxGenerateCreateDialog;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxUseTabs;
        private System.Windows.Forms.Label labelIndentSize;
        private MAXForge.Controls.MAXForgeNumericUpDown numericIndentSize;
        private System.Windows.Forms.Label labelLineEndings;
        private MAXForge.Controls.MAXForgeComboBox comboBoxLineEndings;

        private MAXForge.Controls.MAXForgePanel panelEditor;
        private MAXForge.Controls.MAXForgeGroupBox groupBoxEditor;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxWordWrap;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxShowLineNumbers;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxHighlightCurrentLine;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxFolding;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxCompletion;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxBrackets;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxWhitespace;
        private System.Windows.Forms.Label labelEditorIndent;
        private System.Windows.Forms.Label labelFontName;
        private MAXForge.Controls.MAXForgeComboBox comboBoxFontName;
        private System.Windows.Forms.Label labelFontSize;
        private MAXForge.Controls.MAXForgeNumericUpDown numericFontSize;

        private MAXForge.Controls.MAXForgePanel panelProjects;
        private MAXForge.Controls.MAXForgeGroupBox groupBoxProjects;
        private System.Windows.Forms.Label labelDefaultProjectPath;
        private MAXForge.Controls.MAXForgeTextBox textBoxDefaultProjectPath;
        private MAXForge.Controls.MAXForgeButton buttonBrowseProjectPath;
        private System.Windows.Forms.Label labelDefaultWidth;
        private MAXForge.Controls.MAXForgeNumericUpDown numericDefaultWidth;
        private System.Windows.Forms.Label labelDefaultHeight;
        private MAXForge.Controls.MAXForgeNumericUpDown numericDefaultHeight;
        private MAXForge.Controls.MAXForgeCheckBox checkBoxCreateInitialRollout;

        private MAXForge.Controls.MAXForgePanel panelButtons;
        private MAXForge.Controls.MAXForgeButton buttonOK;
        private MAXForge.Controls.MAXForgeButton buttonCancel;
        private MAXForge.Controls.MAXForgeButton buttonApply;

        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}
