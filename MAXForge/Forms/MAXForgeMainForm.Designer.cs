
namespace MAXForge
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("No Project Loaded");
            this.menuStrip1 = new MAXForge.Controls.MAXForgeMenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newProjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openProjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveProjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.projectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newSourceFileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportProjectSourcesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buildToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.analyzeScriptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.analyzeScriptFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelAnalysisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new MAXForge.Controls.MAXForgeToolStrip();
            this.toolStripButtonNew = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonOpen = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonBuild = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonCopy = new System.Windows.Forms.ToolStripButton();
            this.workspaceDropDown = new System.Windows.Forms.ToolStripDropDownButton();
            this.workspaceDefault = new System.Windows.Forms.ToolStripMenuItem();
            this.workspacePresets = new System.Windows.Forms.ToolStripMenuItem();
            this.workspaceNew = new System.Windows.Forms.ToolStripMenuItem();
            this.workspaceName = new System.Windows.Forms.ToolStripTextBox();
            this.workspaceSave = new System.Windows.Forms.ToolStripMenuItem();
            this.workspaceUpdate = new System.Windows.Forms.ToolStripMenuItem();
            this.workspaceReset = new System.Windows.Forms.ToolStripMenuItem();
            this.workspaceStartup = new System.Windows.Forms.ToolStripMenuItem();
            this.workspaceDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new MAXForge.Controls.MAXForgeStatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.projectStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitContainerMain = new MAXForge.Controls.MAXForgeSplitContainer();
            this.tabControlLeft = new MAXForge.Controls.MAXForgeTabControl();
            this.tabPageToolbox = new System.Windows.Forms.TabPage();
            this.listBoxToolbox = new MAXForge.Controls.MAXForgeListBox();
            this.tabPageProject = new System.Windows.Forms.TabPage();
            this.treeViewProject = new MAXForge.Controls.MAXForgeTreeView();
            this.splitContainerWorkspace = new MAXForge.Controls.MAXForgeSplitContainer();
            this.splitContainerEditor = new MAXForge.Controls.MAXForgeSplitContainer();
            this.tabControlEditor = new MAXForge.Controls.MAXForgeTabControl();
            this.tabPageDesigner = new System.Windows.Forms.TabPage();
            this.panelDesigner = new MAXForge.Controls.MAXForgePanel();
            this.tabControlDesignDocuments = new MAXForge.Controls.MAXForgeTabControl();
            this.tabPageDesignOverview = new System.Windows.Forms.TabPage();
            this.tabPageScript = new System.Windows.Forms.TabPage();
            this.richTextBoxScript = new MAXForge.Controls.MAXForgeCodeEditor();
            this.tabControlOutput = new MAXForge.Controls.MAXForgeTabControl();
            this.tabPageOutput = new System.Windows.Forms.TabPage();
            this.richTextBoxOutput = new System.Windows.Forms.RichTextBox();
            this.splitContainerRight = new MAXForge.Controls.MAXForgeSplitContainer();
            this.propertyGrid1 = new MAXForge.Controls.MAXForgePropertyGrid();
            this.labelProperties = new System.Windows.Forms.Label();
            this.propertyGridEvents = new MAXForge.Controls.MAXForgePropertyGrid();
            this.labelEvents = new System.Windows.Forms.Label();
            this.buttonEditEvent = new MAXForge.Controls.MAXForgeButton();
            this.dockTargets = new System.Windows.Forms.Panel();
            this.dockLeftLabel = new System.Windows.Forms.Label();
            this.dockTabsLabel = new System.Windows.Forms.Label();
            this.dockRightLabel = new System.Windows.Forms.Label();
            this.dockTopLabel = new System.Windows.Forms.Label();
            this.dockBottomLabel = new System.Windows.Forms.Label();
            this.splitContainerViews = new MAXForge.Controls.MAXForgeSplitContainer();
            this.tabControlScriptDock = new MAXForge.Controls.MAXForgeTabControl();
            this.editorLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editorLayoutContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editorLayoutContextItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerViews)).BeginInit();
            this.splitContainerViews.Panel1.SuspendLayout();
            this.splitContainerViews.Panel2.SuspendLayout();
            this.splitContainerViews.SuspendLayout();
            this.splitContainerTools = new MAXForge.Controls.MAXForgeSplitContainer();
            this.tabControlProjectDock = new MAXForge.Controls.MAXForgeTabControl();
            this.toolsLayoutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsLayoutContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolsLayoutContextItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerTools)).BeginInit();
            this.splitContainerTools.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.tabControlLeft.SuspendLayout();
            this.tabPageToolbox.SuspendLayout();
            this.tabPageProject.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerWorkspace)).BeginInit();
            this.splitContainerWorkspace.Panel1.SuspendLayout();
            this.splitContainerWorkspace.Panel2.SuspendLayout();
            this.splitContainerWorkspace.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerEditor)).BeginInit();
            this.splitContainerEditor.Panel1.SuspendLayout();
            this.splitContainerEditor.Panel2.SuspendLayout();
            this.splitContainerEditor.SuspendLayout();
            this.tabControlEditor.SuspendLayout();
            this.tabPageDesigner.SuspendLayout();
            this.tabPageScript.SuspendLayout();
            this.tabControlOutput.SuspendLayout();
            this.tabPageOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerRight)).BeginInit();
            this.splitContainerRight.Panel1.SuspendLayout();
            this.splitContainerRight.Panel2.SuspendLayout();
            this.splitContainerRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(59)))), ((int)(((byte)(63)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuStrip1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.projectToolStripMenuItem,
            this.buildToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1280, 28);
            this.menuStrip1.TabIndex = 0;
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newProjectToolStripMenuItem,
            this.openProjectToolStripMenuItem,
            this.saveProjectToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 24);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // newProjectToolStripMenuItem
            // 
            this.newProjectToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.newProjectToolStripMenuItem.Name = "newProjectToolStripMenuItem";
            this.newProjectToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newProjectToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.newProjectToolStripMenuItem.Text = "&New Project...";
            // 
            // openProjectToolStripMenuItem
            // 
            this.openProjectToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.openProjectToolStripMenuItem.Name = "openProjectToolStripMenuItem";
            this.openProjectToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openProjectToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.openProjectToolStripMenuItem.Text = "&Open...";
            // 
            // saveProjectToolStripMenuItem
            // 
            this.saveProjectToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.saveProjectToolStripMenuItem.Name = "saveProjectToolStripMenuItem";
            this.saveProjectToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveProjectToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.saveProjectToolStripMenuItem.Text = "&Save Project";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 24);
            this.editToolStripMenuItem.Text = "&Edit";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 24);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // projectToolStripMenuItem
            // 
            this.projectToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.projectToolStripMenuItem.Name = "projectToolStripMenuItem";
            this.projectToolStripMenuItem.Size = new System.Drawing.Size(56, 24);
            this.projectToolStripMenuItem.Text = "&Project";
            this.projectToolStripMenuItem.DropDownItems.Add(this.newSourceFileMenuItem);
            this.newSourceFileMenuItem.Name = "newSourceFileMenuItem";
            this.newSourceFileMenuItem.Text = "New Source File...";
            this.newSourceFileMenuItem.Click += new System.EventHandler(this.NewSourceFile);
            this.buildToolStripMenuItem.DropDownItems.Add(this.exportProjectSourcesMenuItem);
            this.exportProjectSourcesMenuItem.Name = "exportProjectSourcesMenuItem";
            this.exportProjectSourcesMenuItem.Text = "Export Project Sources...";
            this.exportProjectSourcesMenuItem.Click += new System.EventHandler(this.ExportProjectSources);
            // 
            // buildToolStripMenuItem
            // 
            this.buildToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.buildToolStripMenuItem.Name = "buildToolStripMenuItem";
            this.buildToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.buildToolStripMenuItem.Text = "&Build";
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.toolsToolStripMenuItem.Text = "&Tools";
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.analyzeScriptToolStripMenuItem,
            this.analyzeScriptFileToolStripMenuItem,
            this.cancelAnalysisToolStripMenuItem});
            // Analysis commands use MAXForgePalette.TextPrimary at design time.
            this.analyzeScriptToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.analyzeScriptToolStripMenuItem.Name = "analyzeScriptToolStripMenuItem";
            this.analyzeScriptToolStripMenuItem.Text = "Analyze MAXScript preview";
            this.analyzeScriptToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F7;
            this.analyzeScriptToolStripMenuItem.Click += new System.EventHandler(this.AnalyzeScriptPreview);
            this.analyzeScriptFileToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.analyzeScriptFileToolStripMenuItem.Name = "analyzeScriptFileToolStripMenuItem";
            this.analyzeScriptFileToolStripMenuItem.Text = "Analyze MAXScript file...";
            this.analyzeScriptFileToolStripMenuItem.Click += new System.EventHandler(this.AnalyzeScriptFile);
            this.cancelAnalysisToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.cancelAnalysisToolStripMenuItem.Name = "cancelAnalysisToolStripMenuItem";
            this.cancelAnalysisToolStripMenuItem.Text = "Cancel MAXScript analysis";
            this.cancelAnalysisToolStripMenuItem.Click += new System.EventHandler(this.CancelScriptAnalysis);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 24);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(55)))), ((int)(((byte)(59)))));
            this.toolStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStrip1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonNew,
            this.toolStripButtonOpen,
            this.toolStripButtonSave,
            this.toolStripButtonBuild,
            this.toolStripButtonCopy,
            this.workspaceDropDown});
            this.workspaceDropDown.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.workspaceDropDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.workspaceDropDown.Name = "workspaceDropDown";
            this.workspaceDropDown.Text = "Workspace: Default";
            this.workspaceDropDown.DropDownOpening += new System.EventHandler(this.WorkspaceMenu_Opening);
            this.workspaceDropDown.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.workspaceDefault, this.workspacePresets, this.workspaceNew,
                this.workspaceUpdate, this.workspaceReset, this.workspaceStartup, this.workspaceDelete });
            this.workspaceDefault.Text = "Default";
            this.workspaceDefault.Click += new System.EventHandler(this.WorkspaceDefault_Click);
            this.workspacePresets.Text = "Saved workspaces";
            this.workspaceNew.Text = "New workspace";
            this.workspaceNew.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.workspaceName, this.workspaceSave });
            this.workspaceName.Name = "workspaceName";
            this.workspaceName.ToolTipText = "Enter a name for the current layout";
            this.workspaceName.MaxLength = 60;
            this.workspaceName.BackColor = System.Drawing.Color.FromArgb(46, 49, 53);
            this.workspaceName.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.workspaceSave.Text = "Save current layout";
            this.workspaceSave.Click += new System.EventHandler(this.WorkspaceSave_Click);
            this.workspaceUpdate.Text = "Update saved workspace";
            this.workspaceUpdate.Click += new System.EventHandler(this.WorkspaceUpdate_Click);
            this.workspaceReset.Text = "Reset current workspace";
            this.workspaceReset.Click += new System.EventHandler(this.WorkspaceReset_Click);
            this.workspaceStartup.Text = "Use at startup";
            this.workspaceStartup.Click += new System.EventHandler(this.WorkspaceStartup_Click);
            this.workspaceDelete.Text = "Delete current workspace";
            this.workspaceDelete.Click += new System.EventHandler(this.WorkspaceDelete_Click);
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1280, 30);
            this.toolStrip1.TabIndex = 1;
            // 
            // toolStripButtonNew
            // 
            this.toolStripButtonNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.toolStripButtonNew.Name = "toolStripButtonNew";
            this.toolStripButtonNew.Size = new System.Drawing.Size(35, 23);
            this.toolStripButtonNew.Text = "New";
            this.toolStripButtonNew.ToolTipText = "Create a new MAXForge project";
            // 
            // toolStripButtonOpen
            // 
            this.toolStripButtonOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.toolStripButtonOpen.Name = "toolStripButtonOpen";
            this.toolStripButtonOpen.Size = new System.Drawing.Size(40, 23);
            this.toolStripButtonOpen.Text = "Open";
            this.toolStripButtonOpen.ToolTipText = "Open a MAXForge project or .ms/.mcr script";
            // 
            // toolStripButtonSave
            // 
            this.toolStripButtonSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.toolStripButtonSave.Name = "toolStripButtonSave";
            this.toolStripButtonSave.Size = new System.Drawing.Size(35, 23);
            this.toolStripButtonSave.Text = "Save";
            this.toolStripButtonSave.ToolTipText = "Save the current project";
            // 
            // toolStripButtonBuild
            // 
            this.toolStripButtonBuild.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonBuild.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.toolStripButtonBuild.Name = "toolStripButtonBuild";
            this.toolStripButtonBuild.Size = new System.Drawing.Size(71, 23);
            this.toolStripButtonBuild.Text = "Build Script";
            this.toolStripButtonBuild.ToolTipText = "Generate MAXScript from the current project";
            // 
            // toolStripButtonCopy
            // 
            this.toolStripButtonCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonCopy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.toolStripButtonCopy.Name = "toolStripButtonCopy";
            this.toolStripButtonCopy.Size = new System.Drawing.Size(72, 23);
            this.toolStripButtonCopy.Text = "Copy Script";
            this.toolStripButtonCopy.ToolTipText = "Copy generated MAXScript to the clipboard";
            // 
            // statusStrip1
            // 
            this.statusStrip1.AutoSize = false;
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(55)))), ((int)(((byte)(59)))));
            this.statusStrip1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.statusStrip1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.projectStatusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 778);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.statusStrip1.Size = new System.Drawing.Size(1280, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 2;
            // 
            // statusLabel
            // 
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(1165, 15);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Ready";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // projectStatusLabel
            // 
            this.projectStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.projectStatusLabel.Name = "projectStatusLabel";
            this.projectStatusLabel.Size = new System.Drawing.Size(105, 15);
            this.projectStatusLabel.Text = "No Project Loaded";
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 58);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.splitContainerTools);
            this.splitContainerMain.Panel1MinSize = 160;
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.splitContainerWorkspace);
            this.splitContainerMain.Panel2MinSize = 420;
            this.splitContainerMain.Size = new System.Drawing.Size(1280, 720);
            this.splitContainerMain.SplitterColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerMain.SplitterDistance = 220;
            this.splitContainerMain.SplitterHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.splitContainerMain.SplitterWidth = 5;
            this.splitContainerMain.TabIndex = 0;
            // 
            // tabControlLeft
            // 
            this.splitContainerTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerTools.Name = "splitContainerTools";
            this.splitContainerTools.Size = new System.Drawing.Size(220, 720);
            this.splitContainerTools.SplitterDistance = 107;
            this.splitContainerTools.Panel1MinSize = 50;
            this.splitContainerTools.Panel2MinSize = 50;
            this.splitContainerTools.Panel2Collapsed = true;
            this.splitContainerTools.Panel1.Controls.Add(this.tabControlLeft);
            this.splitContainerTools.Panel2.Controls.Add(this.tabControlProjectDock);
            this.tabControlProjectDock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlProjectDock.Name = "tabControlProjectDock";
            this.tabControlProjectDock.SynchronizePageColours = false;
            this.tabControlProjectDock.ContextMenuStrip = this.toolsLayoutContextMenu;
            this.tabControlLeft.ContextMenuStrip = this.toolsLayoutContextMenu;
            this.toolsLayoutContextMenu.Name = "toolsLayoutContextMenu";
            this.toolsLayoutContextMenu.BackColor = System.Drawing.Color.FromArgb(56, 59, 63);
            this.toolsLayoutContextMenu.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.toolsLayoutContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolsLayoutContextItem });
            this.toolsLayoutContextItem.Name = "toolsLayoutContextItem";
            this.toolsLayoutContextItem.Text = "Toolbox / Project Side by Side";
            this.toolsLayoutContextItem.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.toolsLayoutContextItem.Click += new System.EventHandler(this.ToggleToolsLayout);
            this.toolsLayoutMenuItem.Name = "toolsLayoutMenuItem";
            this.toolsLayoutMenuItem.Text = "Toolbox / Project Side by Side";
            this.toolsLayoutMenuItem.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.toolsLayoutMenuItem.Click += new System.EventHandler(this.ToggleToolsLayout);
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolsLayoutMenuItem });
            this.tabControlLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseDown);
            this.tabControlLeft.MouseMove += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseMove);
            this.tabControlLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseUp);
            this.tabControlLeft.MouseCaptureChanged += new System.EventHandler(this.EditorTab_CaptureChanged);
            this.tabControlProjectDock.MouseDown += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseDown);
            this.tabControlProjectDock.MouseMove += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseMove);
            this.tabControlProjectDock.MouseUp += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseUp);
            this.tabControlProjectDock.MouseCaptureChanged += new System.EventHandler(this.EditorTab_CaptureChanged);
            this.tabControlLeft.Controls.Add(this.tabPageToolbox);
            this.tabControlLeft.Controls.Add(this.tabPageProject);
            this.tabControlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlLeft.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControlLeft.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.tabControlLeft.ItemSize = new System.Drawing.Size(0, 28);
            this.tabControlLeft.Location = new System.Drawing.Point(0, 0);
            this.tabControlLeft.Name = "tabControlLeft";
            this.tabControlLeft.Padding = new System.Drawing.Point(14, 5);
            this.tabControlLeft.SelectedIndex = 0;
            this.tabControlLeft.Size = new System.Drawing.Size(220, 720);
            this.tabControlLeft.SynchronizePageColours = false;
            this.tabControlLeft.TabIndex = 0;
            // 
            // tabPageToolbox
            // 
            this.tabPageToolbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.tabPageToolbox.Controls.Add(this.listBoxToolbox);
            this.tabPageToolbox.Location = new System.Drawing.Point(4, 32);
            this.tabPageToolbox.Name = "tabPageToolbox";
            this.tabPageToolbox.Size = new System.Drawing.Size(212, 684);
            this.tabPageToolbox.TabIndex = 0;
            this.tabPageToolbox.Text = "Toolbox";
            // 
            // listBoxToolbox
            // 
            this.listBoxToolbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.listBoxToolbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBoxToolbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxToolbox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listBoxToolbox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.listBoxToolbox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.listBoxToolbox.IntegralHeight = false;
            this.listBoxToolbox.ItemHeight = 24;
            this.listBoxToolbox.Items.AddRange(new object[] {
            "Pointer",
            "Button",
            "Label",
            "EditText",
            "Spinner",
            "Checkbox",
            "RadioButtons",
            "DropdownList",
            "ComboBox",
            "ListBox",
            "GroupBox",
            "ColorPicker",
            "Slider",
            "PickButton",
            "MaterialButton",
            "MapButton"});
            this.listBoxToolbox.Location = new System.Drawing.Point(0, 0);
            this.listBoxToolbox.Name = "listBoxToolbox";
            this.listBoxToolbox.Size = new System.Drawing.Size(212, 684);
            this.listBoxToolbox.TabIndex = 0;
            // 
            // tabPageProject
            // 
            this.tabPageProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.tabPageProject.Controls.Add(this.treeViewProject);
            this.tabPageProject.Location = new System.Drawing.Point(4, 32);
            this.tabPageProject.Name = "tabPageProject";
            this.tabPageProject.Size = new System.Drawing.Size(212, 684);
            this.tabPageProject.TabIndex = 1;
            this.tabPageProject.Text = "Project";
            // 
            // treeViewProject
            // 
            this.treeViewProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.treeViewProject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeViewProject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewProject.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.treeViewProject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.treeViewProject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.treeViewProject.FullRowSelect = true;
            this.treeViewProject.HideSelection = false;
            this.treeViewProject.Indent = 18;
            this.treeViewProject.ItemHeight = 24;
            this.treeViewProject.Location = new System.Drawing.Point(0, 0);
            this.treeViewProject.Name = "treeViewProject";
            treeNode1.Name = "";
            treeNode1.Text = "No Project Loaded";
            this.treeViewProject.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.treeViewProject.ShowLines = false;
            this.treeViewProject.ShowRootLines = false;
            this.treeViewProject.Size = new System.Drawing.Size(212, 684);
            this.treeViewProject.TabIndex = 0;
            // 
            // splitContainerWorkspace
            // 
            this.splitContainerWorkspace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerWorkspace.Location = new System.Drawing.Point(0, 0);
            this.splitContainerWorkspace.Name = "splitContainerWorkspace";
            // 
            // splitContainerWorkspace.Panel1
            // 
            this.splitContainerWorkspace.Panel1.Controls.Add(this.splitContainerEditor);
            this.splitContainerWorkspace.Panel1MinSize = 320;
            // 
            // splitContainerWorkspace.Panel2
            // 
            this.splitContainerWorkspace.Panel2.Controls.Add(this.splitContainerRight);
            this.splitContainerWorkspace.Panel2MinSize = 180;
            this.splitContainerWorkspace.Size = new System.Drawing.Size(1055, 720);
            this.splitContainerWorkspace.SplitterColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerWorkspace.SplitterDistance = 760;
            this.splitContainerWorkspace.SplitterHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.splitContainerWorkspace.SplitterWidth = 5;
            this.splitContainerWorkspace.TabIndex = 0;
            // 
            // splitContainerEditor
            // 
            this.splitContainerEditor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerEditor.Location = new System.Drawing.Point(0, 0);
            this.splitContainerEditor.Name = "splitContainerEditor";
            this.splitContainerEditor.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerEditor.Panel1
            // 
            this.splitContainerEditor.Panel1.Controls.Add(this.splitContainerViews);
            this.splitContainerEditor.Panel1.Controls.Add(this.dockTargets);
            this.dockTargets.Size = new System.Drawing.Size(246, 110);
            this.dockTargets.Visible = false;
            this.dockTargets.BackColor = System.Drawing.Color.FromArgb(86, 92, 99);
            this.dockTargets.Controls.Add(this.dockTopLabel);
            this.dockTopLabel.Location = new System.Drawing.Point(84, 2);
            this.dockTopLabel.Size = new System.Drawing.Size(78, 34);
            this.dockTopLabel.Text = "Top";
            this.dockTopLabel.BackColor = System.Drawing.Color.FromArgb(58, 62, 67);
            this.dockTopLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.dockTopLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dockTargets.Controls.Add(this.dockBottomLabel);
            this.dockBottomLabel.Location = new System.Drawing.Point(84, 74);
            this.dockBottomLabel.Size = new System.Drawing.Size(78, 34);
            this.dockBottomLabel.Text = "Bottom";
            this.dockBottomLabel.BackColor = System.Drawing.Color.FromArgb(58, 62, 67);
            this.dockBottomLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.dockBottomLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dockTargets.Controls.Add(this.dockLeftLabel);
            this.dockTargets.Controls.Add(this.dockTabsLabel);
            this.dockTargets.Controls.Add(this.dockRightLabel);
            this.dockLeftLabel.Location = new System.Drawing.Point(2, 38);
            this.dockTabsLabel.Location = new System.Drawing.Point(84, 38);
            this.dockRightLabel.Location = new System.Drawing.Point(166, 38);
            this.dockLeftLabel.Size = new System.Drawing.Size(78, 34);
            this.dockLeftLabel.Text = "Left";
            this.dockLeftLabel.BackColor = System.Drawing.Color.FromArgb(58, 62, 67);
            this.dockLeftLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.dockLeftLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dockTabsLabel.Size = new System.Drawing.Size(78, 34);
            this.dockTabsLabel.Text = "Tabs";
            this.dockTabsLabel.BackColor = System.Drawing.Color.FromArgb(58, 62, 67);
            this.dockTabsLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.dockTabsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dockRightLabel.Size = new System.Drawing.Size(78, 34);
            this.dockRightLabel.Text = "Right";
            this.dockRightLabel.BackColor = System.Drawing.Color.FromArgb(58, 62, 67);
            this.dockRightLabel.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.dockRightLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.splitContainerEditor.Panel1MinSize = 200;
            // 
            // splitContainerEditor.Panel2
            // 
            this.splitContainerEditor.Panel2.Controls.Add(this.tabControlOutput);
            this.splitContainerEditor.Panel2MinSize = 80;
            this.splitContainerEditor.Size = new System.Drawing.Size(760, 720);
            this.splitContainerEditor.SplitterColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerEditor.SplitterDistance = 540;
            this.splitContainerEditor.SplitterHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.splitContainerEditor.SplitterWidth = 5;
            this.splitContainerEditor.TabIndex = 0;
            // 
            // tabControlEditor
            // 
            // splitContainerViews: both views remain standard Designer-owned controls.
            this.splitContainerViews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerViews.Name = "splitContainerViews";
            this.splitContainerViews.Size = new System.Drawing.Size(760, 540);
            this.splitContainerViews.Panel1MinSize = 50;
            this.splitContainerViews.Panel2MinSize = 50;
            this.splitContainerViews.SplitterDistance = 377;
            this.splitContainerViews.Panel2Collapsed = true;
            this.splitContainerViews.Panel1.Controls.Add(this.tabControlEditor);
            this.splitContainerViews.Panel2.Controls.Add(this.tabControlScriptDock);
            this.tabControlScriptDock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlScriptDock.Name = "tabControlScriptDock";
            this.tabControlScriptDock.SynchronizePageColours = false;
            this.tabControlScriptDock.ContextMenuStrip = this.editorLayoutContextMenu;
            this.tabControlEditor.ContextMenuStrip = this.editorLayoutContextMenu;
            this.tabControlEditor.MouseDown += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseDown);
            this.tabControlEditor.MouseMove += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseMove);
            this.tabControlEditor.MouseUp += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseUp);
            this.tabControlEditor.MouseCaptureChanged += new System.EventHandler(this.EditorTab_CaptureChanged);
            this.tabControlScriptDock.MouseDown += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseDown);
            this.tabControlScriptDock.MouseMove += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseMove);
            this.tabControlScriptDock.MouseUp += new System.Windows.Forms.MouseEventHandler(this.EditorTab_MouseUp);
            this.tabControlScriptDock.MouseCaptureChanged += new System.EventHandler(this.EditorTab_CaptureChanged);
            this.Deactivate += new System.EventHandler(this.EditorDockingCancelled);
            this.ResizeBegin += new System.EventHandler(this.EditorDockingCancelled);
            this.Disposed += new System.EventHandler(this.EditorDockingCancelled);
            this.tabPageScript.Enter += new System.EventHandler(this.ScriptView_Enter);
            this.tabPageDesigner.Enter += new System.EventHandler(this.DesignerView_Enter);
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editorLayoutToolStripMenuItem});
            this.editorLayoutToolStripMenuItem.Name = "editorLayoutToolStripMenuItem";
            this.editorLayoutToolStripMenuItem.Text = "Design / MAXScript Side by Side";
            this.editorLayoutToolStripMenuItem.Click += new System.EventHandler(this.ToggleEditorLayout);
            this.editorLayoutContextMenu.BackColor = System.Drawing.Color.FromArgb(56, 59, 63);
            this.editorLayoutContextMenu.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.editorLayoutToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.editorLayoutContextItem.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.editorLayoutContextMenu.Name = "editorLayoutContextMenu";
            this.editorLayoutContextMenu.Opening += new System.ComponentModel.CancelEventHandler(this.LayoutContextOpening);
            this.toolsLayoutContextMenu.Opening += new System.ComponentModel.CancelEventHandler(this.LayoutContextOpening);
            this.editorLayoutContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editorLayoutContextItem});
            this.editorLayoutContextItem.Name = "editorLayoutContextItem";
            this.editorLayoutContextItem.Text = "Design / MAXScript Side by Side";
            this.editorLayoutContextItem.Click += new System.EventHandler(this.ToggleEditorLayout);
            this.tabControlEditor.Controls.Add(this.tabPageDesigner);
            this.tabControlEditor.Controls.Add(this.tabPageScript);
            this.tabControlEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlEditor.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControlEditor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlEditor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.tabControlEditor.ItemSize = new System.Drawing.Size(0, 28);
            this.tabControlEditor.Location = new System.Drawing.Point(0, 0);
            this.tabControlEditor.Name = "tabControlEditor";
            this.tabControlEditor.Padding = new System.Drawing.Point(14, 5);
            this.tabControlEditor.SelectedIndex = 0;
            this.tabControlEditor.Size = new System.Drawing.Size(760, 540);
            this.tabControlEditor.SynchronizePageColours = false;
            this.tabControlEditor.TabIndex = 0;
            // 
            // tabPageDesigner
            // 
            this.tabPageDesigner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.tabPageDesigner.Controls.Add(this.tabControlDesignDocuments);
            // MAXForgePalette.WorkspaceBackground and TextPrimary, serialized for VS2010.
            this.tabControlDesignDocuments.BackColor = System.Drawing.Color.FromArgb(48, 51, 56);
            this.tabControlDesignDocuments.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.tabControlDesignDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlDesignDocuments.Name = "tabControlDesignDocuments";
            this.tabControlDesignDocuments.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControlDesignDocuments.ItemSize = new System.Drawing.Size(0, 24);
            this.tabControlDesignDocuments.SynchronizePageColours = false;
            this.tabControlDesignDocuments.ShowToolTips = true;
            this.tabControlDesignDocuments.Controls.Add(this.tabPageDesignOverview);
            this.tabControlDesignDocuments.SelectedIndexChanged += new System.EventHandler(this.DesignDocumentChanged);
            this.tabPageDesignOverview.BackColor = System.Drawing.Color.FromArgb(48, 51, 56);
            this.tabPageDesignOverview.Name = "tabPageDesignOverview";
            this.tabPageDesignOverview.Text = "Project UI";
            this.tabPageDesignOverview.Controls.Add(this.panelDesigner);
            this.tabPageDesigner.Location = new System.Drawing.Point(4, 32);
            this.tabPageDesigner.Name = "tabPageDesigner";
            this.tabPageDesigner.Size = new System.Drawing.Size(752, 504);
            this.tabPageDesigner.TabIndex = 0;
            this.tabPageDesigner.Text = "Design";
            // 
            // panelDesigner
            // 
            this.panelDesigner.AutoScroll = true;
            this.panelDesigner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(74)))), ((int)(((byte)(80)))));
            this.panelDesigner.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.panelDesigner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesigner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.panelDesigner.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.panelDesigner.Location = new System.Drawing.Point(0, 0);
            this.panelDesigner.Name = "panelDesigner";
            this.panelDesigner.Size = new System.Drawing.Size(752, 504);
            this.panelDesigner.TabIndex = 0;
            // 
            // tabPageScript
            // 
            this.tabPageScript.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.tabPageScript.Controls.Add(this.richTextBoxScript);
            this.tabPageScript.Location = new System.Drawing.Point(4, 32);
            this.tabPageScript.Name = "tabPageScript";
            this.tabPageScript.Size = new System.Drawing.Size(752, 504);
            this.tabPageScript.TabIndex = 1;
            this.tabPageScript.Text = "MAXScript";
            // 
            // richTextBoxScript
            // 
            this.richTextBoxScript.ReadOnly = true;
            this.richTextBoxScript.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.richTextBoxScript.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxScript.Font = new System.Drawing.Font("Consolas", 10F);
            this.richTextBoxScript.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(229)))));
            this.richTextBoxScript.Location = new System.Drawing.Point(0, 0);
            this.richTextBoxScript.Name = "richTextBoxScript";
            this.richTextBoxScript.TextChanged += new System.EventHandler(this.ProjectSourceChanged);
            this.richTextBoxScript.AnalysisUpdated += new System.EventHandler(this.ProjectSourceAnalyzed);
            this.richTextBoxScript.Size = new System.Drawing.Size(752, 504);
            this.richTextBoxScript.TabIndex = 0;
            this.richTextBoxScript.Text = "";
            this.richTextBoxScript.WordWrap = false;
            // 
            // tabControlOutput
            // 
            this.tabControlOutput.Controls.Add(this.tabPageOutput);
            this.tabControlOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlOutput.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControlOutput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlOutput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.tabControlOutput.ItemSize = new System.Drawing.Size(0, 28);
            this.tabControlOutput.Location = new System.Drawing.Point(0, 0);
            this.tabControlOutput.Name = "tabControlOutput";
            this.tabControlOutput.Padding = new System.Drawing.Point(14, 5);
            this.tabControlOutput.SelectedIndex = 0;
            this.tabControlOutput.Size = new System.Drawing.Size(760, 175);
            this.tabControlOutput.SynchronizePageColours = false;
            this.tabControlOutput.TabIndex = 0;
            // 
            // tabPageOutput
            // 
            this.tabPageOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.tabPageOutput.Controls.Add(this.richTextBoxOutput);
            this.tabPageOutput.Location = new System.Drawing.Point(4, 32);
            this.tabPageOutput.Name = "tabPageOutput";
            this.tabPageOutput.Size = new System.Drawing.Size(752, 139);
            this.tabPageOutput.TabIndex = 0;
            this.tabPageOutput.Text = "Output";
            // 
            // richTextBoxOutput
            // 
            this.richTextBoxOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(34)))), ((int)(((byte)(38)))));
            this.richTextBoxOutput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.richTextBoxOutput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(229)))));
            this.richTextBoxOutput.Location = new System.Drawing.Point(0, 0);
            this.richTextBoxOutput.Name = "richTextBoxOutput";
            this.richTextBoxOutput.ReadOnly = true;
            this.richTextBoxOutput.Size = new System.Drawing.Size(752, 139);
            this.richTextBoxOutput.TabIndex = 0;
            this.richTextBoxOutput.Text = "";
            this.richTextBoxOutput.WordWrap = false;
            // 
            // splitContainerRight
            // 
            this.splitContainerRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerRight.Location = new System.Drawing.Point(0, 0);
            this.splitContainerRight.Name = "splitContainerRight";
            this.splitContainerRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerRight.Panel1
            // 
            this.splitContainerRight.Panel1.Controls.Add(this.propertyGrid1);
            this.splitContainerRight.Panel1.Controls.Add(this.labelProperties);
            this.splitContainerRight.Panel1MinSize = 50;
            this.splitContainerRight.Panel2.Controls.Add(this.propertyGridEvents);
            this.splitContainerRight.Panel2.Controls.Add(this.buttonEditEvent);
            this.splitContainerRight.Panel2.Controls.Add(this.labelEvents);
            this.splitContainerRight.Panel2MinSize = 50;
            this.splitContainerRight.Size = new System.Drawing.Size(290, 720);
            this.splitContainerRight.SplitterColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(38)))), ((int)(((byte)(42)))));
            this.splitContainerRight.SplitterDistance = 380;
            this.splitContainerRight.SplitterHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.splitContainerRight.SplitterWidth = 5;
            this.splitContainerRight.TabIndex = 0;
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.propertyGrid1.CategoryForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.propertyGrid1.CommandsBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.propertyGrid1.CommandsForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.propertyGrid1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.propertyGrid1.HelpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(50)))));
            this.propertyGrid1.HelpForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.propertyGrid1.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(80)))), ((int)(((byte)(86)))));
            this.propertyGrid1.Location = new System.Drawing.Point(0, 26);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid1.Size = new System.Drawing.Size(290, 694);
            this.propertyGrid1.TabIndex = 0;
            this.propertyGrid1.ToolbarVisible = false;
            this.propertyGrid1.ViewBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.propertyGrid1.ViewForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // labelProperties
            // 
            this.labelProperties.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.labelProperties.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelProperties.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.labelProperties.Location = new System.Drawing.Point(0, 0);
            this.labelProperties.Name = "labelProperties";
            this.labelProperties.Size = new System.Drawing.Size(290, 26);
            this.labelProperties.TabIndex = 1;
            this.labelProperties.Text = "  Properties";
            this.labelProperties.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.propertyGridEvents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.propertyGridEvents.CategoryForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.propertyGridEvents.CommandsBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.propertyGridEvents.CommandsForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.propertyGridEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGridEvents.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.propertyGridEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.propertyGridEvents.HelpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(50)))));
            this.propertyGridEvents.HelpForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(183)))), ((int)(((byte)(191)))));
            this.propertyGridEvents.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(80)))), ((int)(((byte)(86)))));
            this.propertyGridEvents.Location = new System.Drawing.Point(0, 26);
            this.propertyGridEvents.Name = "propertyGridEvents";
            this.propertyGridEvents.PropertySort = System.Windows.Forms.PropertySort.Alphabetical;
            this.propertyGridEvents.Size = new System.Drawing.Size(290, 694);
            this.propertyGridEvents.TabIndex = 0;
            this.propertyGridEvents.ToolbarVisible = false;
            this.propertyGridEvents.ViewBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.propertyGridEvents.ViewForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            // 
            // labelEvents
            // 
            this.labelEvents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            this.labelEvents.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.labelEvents.Location = new System.Drawing.Point(0, 0);
            this.labelEvents.Name = "labelEvents";
            this.labelEvents.Size = new System.Drawing.Size(290, 26);
            this.labelEvents.TabIndex = 1;
            this.labelEvents.Text = "  Events";
            this.labelEvents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.propertyGridEvents.SelectedGridItemChanged += new System.Windows.Forms.SelectedGridItemChangedEventHandler(this.EventRowChanged);
            this.buttonEditEvent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonEditEvent.Name = "buttonEditEvent";
            this.buttonEditEvent.Size = new System.Drawing.Size(290, 30);
            this.buttonEditEvent.Text = "Create Handler";
            this.buttonEditEvent.Enabled = false;
            this.buttonEditEvent.TabIndex = 2;
            // MAXForgePalette.ButtonBackground / TextPrimary, also visible at design time.
            this.buttonEditEvent.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.buttonEditEvent.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.buttonEditEvent.Click += new System.EventHandler(this.EditSelectedEvent);
            this.propertyGrid1.SelectedObjectsChanged += new System.EventHandler(this.EventTargetChanged);
            this.Shown += new System.EventHandler(this.LoadEventCatalog);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MAXForge - MAXScript Utility Designer";
            this.splitContainerViews.Panel1.ResumeLayout(false);
            this.splitContainerViews.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerViews)).EndInit();
            this.splitContainerViews.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerTools)).EndInit();
            this.splitContainerTools.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.tabControlLeft.ResumeLayout(false);
            this.tabPageToolbox.ResumeLayout(false);
            this.tabPageProject.ResumeLayout(false);
            this.splitContainerWorkspace.Panel1.ResumeLayout(false);
            this.splitContainerWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerWorkspace)).EndInit();
            this.splitContainerWorkspace.ResumeLayout(false);
            this.splitContainerEditor.Panel1.ResumeLayout(false);
            this.splitContainerEditor.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerEditor)).EndInit();
            this.splitContainerEditor.ResumeLayout(false);
            this.tabControlEditor.ResumeLayout(false);
            this.tabPageDesigner.ResumeLayout(false);
            this.tabPageScript.ResumeLayout(false);
            this.tabControlOutput.ResumeLayout(false);
            this.tabPageOutput.ResumeLayout(false);
            this.splitContainerRight.Panel1.ResumeLayout(false);
            this.splitContainerRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerRight)).EndInit();
            this.splitContainerRight.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolStripMenuItem newSourceFileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportProjectSourcesMenuItem;

        private System.Windows.Forms.Panel dockTargets;
        private System.Windows.Forms.Label dockLeftLabel;
        private System.Windows.Forms.Label dockTabsLabel;
        private System.Windows.Forms.Label dockRightLabel;
        private System.Windows.Forms.Label dockTopLabel;
        private System.Windows.Forms.Label dockBottomLabel;
        private MAXForge.Controls.MAXForgeSplitContainer splitContainerViews;
        private MAXForge.Controls.MAXForgeTabControl tabControlScriptDock;
        private System.Windows.Forms.ToolStripMenuItem editorLayoutToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip editorLayoutContextMenu;
        private System.Windows.Forms.ToolStripMenuItem editorLayoutContextItem;
        private MAXForge.Controls.MAXForgeMenuStrip menuStrip1;
        private MAXForge.Controls.MAXForgeToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton workspaceDropDown;
        private System.Windows.Forms.ToolStripMenuItem workspaceDefault;
        private System.Windows.Forms.ToolStripMenuItem workspacePresets;
        private System.Windows.Forms.ToolStripMenuItem workspaceNew;
        private System.Windows.Forms.ToolStripTextBox workspaceName;
        private System.Windows.Forms.ToolStripMenuItem workspaceSave;
        private System.Windows.Forms.ToolStripMenuItem workspaceUpdate;
        private System.Windows.Forms.ToolStripMenuItem workspaceReset;
        private System.Windows.Forms.ToolStripMenuItem workspaceStartup;
        private System.Windows.Forms.ToolStripMenuItem workspaceDelete;
        private MAXForge.Controls.MAXForgeStatusStrip statusStrip1;

        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem projectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buildToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem analyzeScriptToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem analyzeScriptFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelAnalysisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem newProjectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openProjectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveProjectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;

        private System.Windows.Forms.ToolStripButton toolStripButtonNew;
        private System.Windows.Forms.ToolStripButton toolStripButtonOpen;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave;
        private System.Windows.Forms.ToolStripButton toolStripButtonBuild;
        private System.Windows.Forms.ToolStripButton toolStripButtonCopy;

        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel projectStatusLabel;

        private MAXForge.Controls.MAXForgeSplitContainer splitContainerMain;
        private MAXForge.Controls.MAXForgeSplitContainer splitContainerWorkspace;
        private MAXForge.Controls.MAXForgeSplitContainer splitContainerEditor;
        private MAXForge.Controls.MAXForgeSplitContainer splitContainerRight;

        private MAXForge.Controls.MAXForgeSplitContainer splitContainerTools;
        private MAXForge.Controls.MAXForgeTabControl tabControlProjectDock;
        private System.Windows.Forms.ToolStripMenuItem toolsLayoutMenuItem;
        private System.Windows.Forms.ContextMenuStrip toolsLayoutContextMenu;
        private System.Windows.Forms.ToolStripMenuItem toolsLayoutContextItem;
        private MAXForge.Controls.MAXForgeTabControl tabControlLeft;
        private System.Windows.Forms.TabPage tabPageToolbox;
        private System.Windows.Forms.TabPage tabPageProject;
        private MAXForge.Controls.MAXForgeListBox listBoxToolbox;
        private MAXForge.Controls.MAXForgeTreeView treeViewProject;

        private MAXForge.Controls.MAXForgeTabControl tabControlEditor;
        private System.Windows.Forms.TabPage tabPageDesigner;
        private System.Windows.Forms.TabPage tabPageScript;
        private MAXForge.Controls.MAXForgePanel panelDesigner;
        private MAXForge.Controls.MAXForgeTabControl tabControlDesignDocuments;
        private System.Windows.Forms.TabPage tabPageDesignOverview;
        private MAXForge.Controls.MAXForgeCodeEditor richTextBoxScript;

        private MAXForge.Controls.MAXForgeTabControl tabControlOutput;
        private System.Windows.Forms.TabPage tabPageOutput;
        private System.Windows.Forms.RichTextBox richTextBoxOutput;

        private MAXForge.Controls.MAXForgePropertyGrid propertyGrid1;
        private System.Windows.Forms.Label labelProperties;
        private MAXForge.Controls.MAXForgePropertyGrid propertyGridEvents;
        private System.Windows.Forms.Label labelEvents;
        private MAXForge.Controls.MAXForgeButton buttonEditEvent;
    }
}
