
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using MAXForge.Core;
using MAXForge.Designer;

namespace MAXForge
{
    /// <summary>
    /// Main application window for MAXForge.
    /// Visual Studio 2010 / C# 4.0 / .NET Framework 4.0.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string ProjectExtension = ".maxforge";

        private MAXForgeSettings settings;
        private MAXForgeProject currentProject;
        private MAXForgeRollout currentRollout;
        private MAXForgeRolloutCanvas rolloutCanvas;
        private string currentProjectPath;
        private bool projectModified;
        private bool updatingInterface;
        private bool closingApproved;
        private MAXForge.Editor.ScriptAnalysisController scriptAnalysis;

        private readonly Dictionary<string, string> toolboxTypes =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

        public MainForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            MAXForge.Controls.MAXForgeThemeManager.Register(this);
            settings = MAXForgeSettings.Load();

            MAXForge.Controls.MAXForgeThemeManager.Apply(editorLayoutContextMenu);
            MAXForge.Controls.MAXForgeThemeManager.Apply(toolsLayoutContextMenu);
            ConfigureLayout();
            ConfigureMenus();
            ConfigureToolbox();
            ConfigureEditor();
            richTextBoxScript.DocumentRequested += SourceDocumentRequested;
            if (components == null) components = new Container();
            scriptAnalysis = new MAXForge.Editor.ScriptAnalysisController(components, richTextBoxScript, WriteOutput);
            ConfigureCanvas();
            //MaxForgeTheme.Apply(this);

          

            RegisterEvents();
            ApplySettings();
            RefreshApplicationState();

            WriteOutput("MAXForge initialized.");
            WriteOutput("Ready to create MAXScript utilities.");


        }

        #region Initialization

        private void ConfigureLayout()
        {
            // Correct the initial splitter proportions.
            // The supplied Designer gives most of the
            // available width to the toolbox.

            this.ClientSize = new Size(1200, 750);
            this.MinimumSize = new Size(950, 600);

            splitContainerMain.Panel1MinSize = 150;
            splitContainerMain.Panel2MinSize = 400;

            splitContainerWorkspace.Panel1MinSize = 250;
            splitContainerWorkspace.Panel2MinSize = 180;

            splitContainerEditor.Panel1MinSize = 180;
            splitContainerEditor.Panel2MinSize = 90;

            splitContainerMain.SplitterDistance = 210;

            // Delay nested splitter sizing until layout
            // has established their final dimensions.
            this.Shown += MainForm_Shown;
        }

        private void MainForm_Shown(
            object sender,
            EventArgs e)
        {
            SetSplitterDistance(
                splitContainerWorkspace,
                Math.Max(
                    250,
                    splitContainerWorkspace.Width - 270));

            SetSplitterDistance(
                splitContainerEditor,
                Math.Max(
                    180,
                    splitContainerEditor.Height - 150));
            InitializeWorkspaces();
        }

        private static void SetSplitterDistance(
            SplitContainer container,
            int distance)
        {
            int available =
                container.Orientation ==
                Orientation.Vertical
                    ? container.ClientSize.Width
                    : container.ClientSize.Height;

            int maximum = available -
                container.SplitterWidth -
                container.Panel2MinSize;

            int minimum = container.Panel1MinSize;

            if (maximum < minimum)
            {
                return;
            }

            container.SplitterDistance =
                Math.Max(minimum,
                    Math.Min(maximum, distance));
        }

        private void ConfigureMenus()
        {
            AddMenuItem(
                editToolStripMenuItem,
                "Delete Selected Control",
                Keys.Delete,
                DeleteSelectedControl);

            AddMenuItem(
                viewToolStripMenuItem,
                "Visual Designer",
                Keys.None,
                ShowDesigner);

            AddMenuItem(
                viewToolStripMenuItem,
                "MAXScript",
                Keys.None,
                ShowScript);

            AddMenuItem(
                projectToolStripMenuItem,
                "Add Rollout",
                Keys.None,
                AddRollout);

            AddMenuItem(
                buildToolStripMenuItem,
                "Generate MAXScript",
                Keys.F6,
                BuildScript);

            AddMenuItem(
                buildToolStripMenuItem,
                "Export MAXScript...",
                Keys.None,
                ExportScript);

            AddMenuItem(
                toolsToolStripMenuItem,
                "API Catalogue...",
                Keys.None,
                OpenApiCatalogue);

            AddMenuItem(
                toolsToolStripMenuItem,
                "Options...",
                Keys.None,
                OpenOptions);

            AddMenuItem(
                helpToolStripMenuItem,
                "About MAXForge",
                Keys.None,
                ShowAbout);
        }

        private void AddMenuItem(
            ToolStripMenuItem parent,
            string caption,
            Keys shortcut,
            EventHandler handler)
        {
            ToolStripMenuItem item =
                new ToolStripMenuItem(caption);

            if (shortcut != Keys.None)
            {
                item.ShortcutKeys = shortcut;
            }

            item.Click += handler;
            parent.DropDownItems.Add(item);
        }

        private void ConfigureToolbox()
        {
            toolboxTypes.Clear();

            toolboxTypes.Add("Button", "button");
            toolboxTypes.Add("Label", "label");
            toolboxTypes.Add("EditText", "edittext");
            toolboxTypes.Add("Spinner", "spinner");
            toolboxTypes.Add("Checkbox", "checkbox");
            toolboxTypes.Add("RadioButtons", "radiobuttons");
            toolboxTypes.Add("DropdownList", "dropdownlist");
            toolboxTypes.Add("ComboBox", "combobox");
            toolboxTypes.Add("ListBox", "listbox");
            toolboxTypes.Add("GroupBox", "groupbox");
            toolboxTypes.Add("ColorPicker", "colorpicker");
            toolboxTypes.Add("Slider", "slider");
            toolboxTypes.Add("PickButton", "pickbutton");
            toolboxTypes.Add("MaterialButton", "materialbutton");
            toolboxTypes.Add("MapButton", "mapbutton");
            toolboxTypes.Add("CheckButton", "checkbutton");
            toolboxTypes.Add("Hyperlink", "hyperlink");
            toolboxTypes.Add("Bitmap", "bitmap");
            toolboxTypes.Add("MultiListBox", "multilistbox");
            toolboxTypes.Add("ProgressBar", "progressbar");
            toolboxTypes.Add("Timer", "timer");

            listBoxToolbox.Items.Clear();
            listBoxToolbox.Items.Add("Pointer");

            foreach (KeyValuePair<string, string> item
                in toolboxTypes)
            {
                listBoxToolbox.Items.Add(item.Key);
            }

            listBoxToolbox.SelectedIndex = 0;
        }

        private void ConfigureEditor()
        {
            richTextBoxScript.ReadOnly = true;
            richTextBoxScript.WordWrap = false;

            richTextBoxOutput.ReadOnly = true;
            richTextBoxOutput.WordWrap = false;
        }

        private void AnalyzeScriptPreview(object sender, EventArgs e)
        {
            if (scriptAnalysis == null) return;
            scriptAnalysis.AnalyzePreview(currentProject == null ? "MAXScript preview" : currentProject.Name + " (preview)");
            tabControlOutput.SelectedTab = tabPageOutput;
        }

        private void CancelScriptAnalysis(object sender, EventArgs e)
        {
            if (scriptAnalysis != null) scriptAnalysis.Cancel();
        }

        private void AnalyzeScriptFile(object sender, EventArgs e)
        {
            if (scriptAnalysis == null) return;
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Analyze MAXScript source (UTF-8 or Unicode BOM)";
                dialog.Filter = "MAXScript source (*.ms;*.mcr)|*.ms;*.mcr|Text files (*.txt)|*.txt";
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                scriptAnalysis.AnalyzeFile(dialog.FileName);
                tabControlOutput.SelectedTab = tabPageOutput;
            }
        }

        private void ConfigureCanvas()
        {
            rolloutCanvas = new MAXForgeRolloutCanvas();

            rolloutCanvas.Dock = DockStyle.Fill;

            panelDesigner.Controls.Clear();
            panelDesigner.Controls.Add(rolloutCanvas);

            rolloutCanvas.SelectedControlChanged +=
                RolloutCanvas_SelectedControlChanged;

            rolloutCanvas.RolloutModified +=
                RolloutCanvas_RolloutModified;

            rolloutCanvas.ControlInteractionCompleted +=
                RolloutCanvas_InteractionCompleted;
        }

        private void RegisterEvents()
        {
            newProjectToolStripMenuItem.Click +=
                NewProject_Click;

            openProjectToolStripMenuItem.Click +=
                OpenProject_Click;

            saveProjectToolStripMenuItem.Click +=
                SaveProject_Click;

            exitToolStripMenuItem.Click +=
                Exit_Click;

            toolStripButtonNew.Click += NewProject_Click;
            toolStripButtonOpen.Click += OpenProject_Click;
            toolStripButtonSave.Click += SaveProject_Click;
            toolStripButtonBuild.Click += BuildScript;
            toolStripButtonCopy.Click += CopyScript_Click;

            listBoxToolbox.DoubleClick +=
                Toolbox_DoubleClick;

            treeViewProject.AfterSelect +=
                TreeViewProject_AfterSelect;

            propertyGrid1.PropertyValueChanged +=
                PropertyGrid_PropertyValueChanged;

            tabControlEditor.SelectedIndexChanged +=
                TabControlEditor_SelectedIndexChanged;

            this.FormClosing += MainForm_FormClosing;
        }

        #endregion

        #region Project Creation

        private void NewProject_Click(
            object sender,
            EventArgs e)
        {
            if (!ConfirmDiscardChanges())
            {
                return;
            }

            using (ProjectForm dialog = new ProjectForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                MAXForgeProject project = dialog.CreatedProject;

                if (project == null)
                {
                    ShowError(
                        "The project dialog returned no project.");
                    return;
                }

                // Apply the current generation preferences.
                project.GenerateHeader =
                    settings.GenerateHeader;

                project.GenerateComments =
                    settings.GenerateComments;

                project.GenerateCreateDialog =
                    settings.GenerateCreateDialog;

                LoadProjectIntoWorkspace(project, null);

                MarkModified();

                WriteOutput(
                    "Created project: " + project.Name);
            }
        }

        //private void LoadProjectIntoWorkspace(
        //    MAXForgeProject project,
        //    string path)
        //{
        //    updatingInterface = true;

        //    try
        //    {
        //        currentProject = project;
        //        currentProjectPath = path;
        //        currentRollout = project.PrimaryRollout;

        //        projectModified = false;

        //        rolloutCanvas.Rollout = currentRollout;

        //        RefreshProjectTree();
        //        RefreshScript();
        //        RefreshApplicationState();

        //        tabControlEditor.SelectedTab =
        //            tabPageDesigner;
        //    }
        //    finally
        //    {
        //        updatingInterface = false;
        //    }
        //}



        private void LoadProjectIntoWorkspace(
            MAXForgeProject project,
            string path)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            updatingInterface = true;

            try
            {
                currentProject = project;
                richTextBoxScript.ResetDocuments();
                InitializeProjectSource();
                currentProjectPath = path;
                currentRollout = project.PrimaryRollout;

                projectModified = false;

                // Assign the rollout to the visual designer.
                rolloutCanvas.Rollout = currentRollout;

                // Initialise the Properties panel with the
                // active rollout, or the project when no
                // rollout is available.
                propertyGrid1.SelectedObject =
                    currentRollout != null
                        ? (object)currentRollout
                        : (object)currentProject;

                propertyGrid1.Refresh();

                RefreshProjectTree();
                RefreshScript();
                if (project.Sources.ActiveFile != null)
                {
                    richTextBoxScript.ShowDocument(project.Sources.ActiveFile.Path, project.SourceDocument);
                    richTextBoxScript.ShowSourceFiles(project.Sources);
                }
                richTextBoxScript.RefreshSyntaxStyles();
                RefreshApplicationState();

                SelectEditorPage(tabPageDesigner);
            }
            finally
            {
                updatingInterface = false;
            }
        }


        #endregion

        #region Project Persistence

        private void SaveProject_Click(
            object sender,
            EventArgs e)
        {
            SaveCurrentProject();
        }

        private bool SaveCurrentProject()
        {
            FlushDesignerChanges();
            if (currentProject == null)
            {
                return false;
            }

            string path = currentProjectPath;

            if (String.IsNullOrEmpty(path))
            {
                using (SaveFileDialog dialog =
                    new SaveFileDialog())
                {
                    dialog.Title = "Save MAXForge Project";
                    dialog.Filter =
                        "MAXForge Project (*.maxforge)|*.maxforge";

                    dialog.DefaultExt = "maxforge";
                    dialog.AddExtension = true;

                    dialog.FileName =
                        currentProject.Name + ProjectExtension;

                    if (!String.IsNullOrEmpty(
                        currentProject.ProjectDirectory))
                    {
                        dialog.InitialDirectory =
                            currentProject.ProjectDirectory;
                    }

                    if (dialog.ShowDialog(this) !=
                        DialogResult.OK)
                    {
                        return false;
                    }

                    path = dialog.FileName;
                }
            }

            try
            {
                WriteProjectFile(currentProject, path);

                currentProjectPath = path;
                projectModified = false;

                RefreshApplicationState();

                WriteOutput("Project saved: " + path);

                return true;
            }
            catch (Exception exception)
            {
                ShowError(
                    "Unable to save project." +
                    Environment.NewLine +
                    exception.Message);

                return false;
            }
        }

        private static void WriteProjectFile(
            MAXForgeProject project,
            string path)
        {
            XmlWriterSettings options =
                new XmlWriterSettings();

            options.Indent = true;
            options.Encoding = new UTF8Encoding(false);

            string fullPath = Path.GetFullPath(path);
            string directory = Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string temporaryPath = fullPath + ".tmp";

            try
            {
                using (XmlWriter writer =
                    XmlWriter.Create(temporaryPath, options))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("MaxForgeProject");
                    writer.WriteAttributeString("formatVersion", (project.Sources.IsMaxDirectoryLayout || project.Sources.Assets.Count > 0) ? "4" : project.Sources.Files.Count > 0 ? "3" : project.SourceDocument == null ? "1" : "2");
                    if (project.Sources.Files.Count > 0) project.Sources.Write(writer);
                    else if (project.SourceDocument != null)
                    {
                        writer.WriteStartElement("SourceDocument");
                        writer.WriteAttributeString("encoding", "base64-utf8");
                        writer.WriteString(Convert.ToBase64String(new UTF8Encoding(false, true).GetBytes(project.SourceDocument)));
                        writer.WriteEndElement();
                    }

                    WriteElement(writer, "Name", project.Name);
                    WriteElement(writer, "Description",
                        project.Description);
                    WriteElement(writer, "Author",
                        project.Author);
                    WriteElement(writer, "Version",
                        project.Version);

                    WriteElement(writer, "GenerateHeader",
                        project.GenerateHeader.ToString());

                    WriteElement(writer, "GenerateComments",
                        project.GenerateComments.ToString());

                    WriteElement(writer, "GenerateCreateDialog",
                        project.GenerateCreateDialog.ToString());

                    WriteElement(writer, "GenerateMacroScript",
                        project.GenerateMacroScript.ToString());

                    writer.WriteStartElement("Rollouts");

                    foreach (MAXForgeRollout rollout in project.Rollouts)
                    {
                        writer.WriteStartElement("Rollout");

                        WriteElement(writer, "Name", rollout.Name);
                        if (!String.IsNullOrEmpty(rollout.SourceOwner)) WriteElement(writer, "SourceOwner", rollout.SourceOwner);
                        WriteElement(writer, "Title", rollout.Title);
                        WriteElement(writer, "Width",
                            rollout.Width.ToString());
                        WriteElement(writer, "Height",
                            rollout.Height.ToString());

                        WriteElement(writer, "Declarations",
                            rollout.Declarations);

                        WriteElement(writer, "OpenHandler",
                            rollout.OpenHandler);

                        WriteElement(writer, "CloseHandler",
                            rollout.CloseHandler);

                        writer.WriteStartElement("Controls");

                        foreach (MAXForgeControlDefinition control
                            in rollout.Controls)
                        {
                            writer.WriteStartElement("Control");

                            WriteElement(writer, "Name",
                                control.Name);

                            WriteElement(writer, "Type",
                                control.ControlType);

                            WriteElement(writer, "Text",
                                control.Text);

                            WriteElement(writer, "X",
                                control.X.ToString());

                            WriteElement(writer, "Y",
                                control.Y.ToString());

                            WriteElement(writer, "Width",
                                control.Width.ToString());

                            WriteElement(writer, "Height",
                                control.Height.ToString());

                            WriteElement(writer, "Enabled",
                                control.Enabled.ToString());

                            WriteElement(writer, "Visible",
                                control.Visible.ToString());

                            WriteElement(writer, "TabOrder",
                                control.TabOrder.ToString());

                            writer.WriteStartElement("Properties");

                            foreach (KeyValuePair<string, string>
                                property in control.Properties)
                            {
                                writer.WriteStartElement("Property");
                                writer.WriteAttributeString(
                                    "name", property.Key);

                                writer.WriteString(
                                    property.Value ?? String.Empty);

                                writer.WriteEndElement();
                            }

                            writer.WriteEndElement();

                            writer.WriteStartElement("Events");

                            foreach (KeyValuePair<string, string>
                                handler in control.EventHandlers)
                            {
                                writer.WriteStartElement("Event");
                                writer.WriteAttributeString(
                                    "name", handler.Key);

                                writer.WriteString(
                                    handler.Value ?? String.Empty);

                                writer.WriteEndElement();
                            }

                            writer.WriteEndElement();
                            writer.WriteEndElement();
                        }

                        writer.WriteEndElement();
                        writer.WriteEndElement();
                    }

                    writer.WriteEndElement();
                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                }

                if (File.Exists(fullPath))
                {
                    File.Replace(temporaryPath, fullPath, null);
                }
                else
                {
                    File.Move(temporaryPath, fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        private static void WriteElement(
            XmlWriter writer,
            string name,
            string value)
        {
            writer.WriteElementString(
                name,
                value ?? String.Empty);
        }

        private void OpenProject_Click(
            object sender,
            EventArgs e)
        {
            if (!ConfirmDiscardChanges())
            {
                return;
            }

            using (OpenFileDialog dialog =
                new OpenFileDialog())
            {
                dialog.Title = "Open Project or MAXScript";
                dialog.Filter =
                    "Projects and scripts (*.maxforge;*.ms;*.mcr)|*.maxforge;*.ms;*.mcr|MAXForge Project (*.maxforge)|*.maxforge|MAXScript (*.ms)|*.ms|MacroScript (*.mcr)|*.mcr";

                dialog.CheckFileExists = true;

                if (dialog.ShowDialog(this) !=
                    DialogResult.OK)
                {
                    return;
                }

                try
                {
                    if (!String.Equals(Path.GetExtension(dialog.FileName), ProjectExtension, StringComparison.OrdinalIgnoreCase))
                    {
                        OpenScriptSource(dialog.FileName);
                        return;
                    }
                    MAXForgeProject project =
                        ReadProjectFile(dialog.FileName);

                    LoadProjectIntoWorkspace(
                        project,
                        dialog.FileName);

                    WriteOutput(
                        "Opened project: " + dialog.FileName);
                }
                catch (Exception exception)
                {
                    ShowError(
                        "Unable to open project." +
                        Environment.NewLine +
                        exception.Message);
                }
            }
        }

        private static MAXForgeProject ReadProjectFile(string path)
        {
            XmlDocument document = new XmlDocument();
            document.XmlResolver = null;
            document.Load(path);

            XmlElement root = document.DocumentElement;

            if (root == null ||
                root.Name != "MaxForgeProject" ||
                (root.GetAttribute("formatVersion") != "1" && root.GetAttribute("formatVersion") != "2" && root.GetAttribute("formatVersion") != "3" && root.GetAttribute("formatVersion") != "4"))
            {
                throw new InvalidDataException(
                    "Unsupported MAXForge project format.");
            }

            MAXForgeProject project = new MAXForgeProject();

            project.Name = ReadElement(root, "Name", "Project");
            XmlElement sourceElement = root.SelectSingleNode("SourceDocument") as XmlElement;
            if (root.GetAttribute("formatVersion") == "3" || root.GetAttribute("formatVersion") == "4")
            {
                if (sourceElement != null) throw new InvalidDataException("Multiple source storage formats were supplied.");
                project.RestoreSources(ProjectSources.Read(root.SelectSingleNode("Sources") as XmlElement, root.GetAttribute("formatVersion") == "4"));
            }
            else if (root.GetAttribute("formatVersion") == "2")
            {
                if (sourceElement == null || sourceElement.GetAttribute("encoding") != "base64-utf8")
                    throw new InvalidDataException("Missing or unsupported project source document.");
                project.SourceDocument = new UTF8Encoding(false, true).GetString(Convert.FromBase64String(sourceElement.InnerText));
            }
            else if (sourceElement != null) throw new InvalidDataException("Source documents require project format version 2.");
            if (root.GetAttribute("formatVersion") != "3" && root.GetAttribute("formatVersion") != "4" && root.SelectSingleNode("Sources") != null)
                throw new InvalidDataException("Multiple source files require format version 3.");
            project.Description =
                ReadElement(root, "Description", "");
            project.Author =
                ReadElement(root, "Author", "");
            project.Version =
                ReadElement(root, "Version", "1.0.0");

            project.GenerateHeader =
                ReadBoolean(root, "GenerateHeader", true);

            project.GenerateComments =
                ReadBoolean(root, "GenerateComments", true);

            project.GenerateCreateDialog =
                ReadBoolean(root, "GenerateCreateDialog", true);

            project.GenerateMacroScript =
                ReadBoolean(root, "GenerateMacroScript", false);

            project.ProjectDirectory =
                Path.GetDirectoryName(path);

            project.ProjectFileName =
                Path.GetFileName(path);

            XmlNodeList rolloutNodes =
                root.SelectNodes("Rollouts/Rollout");

            foreach (XmlNode rolloutNode in rolloutNodes)
            {
                MAXForgeRollout rollout = new MAXForgeRollout();

                rollout.Name =
                    ReadElement(rolloutNode, "Name", "Rollout");
                rollout.SourceOwner = ReadElement(rolloutNode, "SourceOwner", String.Empty);

                rollout.Title =
                    ReadElement(rolloutNode, "Title", "Rollout");

                rollout.Width =
                    ReadInteger(rolloutNode, "Width", 300);

                rollout.Height =
                    ReadInteger(rolloutNode, "Height", 200);

                rollout.Declarations =
                    ReadElement(rolloutNode, "Declarations", "");

                rollout.OpenHandler =
                    ReadElement(rolloutNode, "OpenHandler", "");

                rollout.CloseHandler =
                    ReadElement(rolloutNode, "CloseHandler", "");

                XmlNodeList controlNodes =
                    rolloutNode.SelectNodes("Controls/Control");

                foreach (XmlNode controlNode in controlNodes)
                {
                    MAXForgeControlDefinition control =
                        new MAXForgeControlDefinition();

                    control.Name =
                        ReadElement(controlNode, "Name", "control");

                    control.ControlType =
                        ReadElement(controlNode, "Type", "button");

                    control.Text =
                        ReadElement(controlNode, "Text", "");

                    control.X =
                        ReadInteger(controlNode, "X", 8);

                    control.Y =
                        ReadInteger(controlNode, "Y", 8);

                    control.Width =
                        ReadInteger(controlNode, "Width", 100);

                    control.Height =
                        ReadInteger(controlNode, "Height", 24);

                    control.Enabled =
                        ReadBoolean(controlNode, "Enabled", true);

                    control.Visible =
                        ReadBoolean(controlNode, "Visible", true);

                    control.TabOrder =
                        ReadInteger(controlNode, "TabOrder", 0);

                    XmlNodeList properties =
                        controlNode.SelectNodes(
                            "Properties/Property");

                    foreach (XmlNode property in properties)
                    {
                        XmlAttribute name =
                            property.Attributes["name"];

                        if (name != null &&
                            !String.IsNullOrEmpty(name.Value))
                        {
                            control.Properties[name.Value] =
                                property.InnerText;
                        }
                    }

                    XmlNodeList handlers =
                        controlNode.SelectNodes("Events/Event");

                    foreach (XmlNode handler in handlers)
                    {
                        XmlAttribute name =
                            handler.Attributes["name"];

                        if (name != null &&
                            !String.IsNullOrEmpty(name.Value))
                        {
                            control.EventHandlers[name.Value] =
                                handler.InnerText;
                        }
                    }

                    rollout.AddControl(control);
                }

                project.AddRollout(rollout);
            }

            return project;
        }

        private static string ReadElement(
            XmlNode node,
            string name,
            string fallback)
        {
            XmlNode child = node.SelectSingleNode(name);

            return child == null
                ? fallback
                : child.InnerText;
        }

        private static int ReadInteger(
            XmlNode node,
            string name,
            int fallback)
        {
            int value;

            return Int32.TryParse(
                ReadElement(node, name, ""),
                out value)
                ? value
                : fallback;
        }

        private static bool ReadBoolean(
            XmlNode node,
            string name,
            bool fallback)
        {
            bool value;

            return Boolean.TryParse(
                ReadElement(node, name, ""),
                out value)
                ? value
                : fallback;
        }

        #endregion

        #region Project Explorer

        private void RefreshProjectTree()
        {
            treeViewProject.BeginUpdate();

            try
            {
                treeViewProject.Nodes.Clear();

                if (currentProject == null)
                {
                    treeViewProject.Nodes.Add(
                        "No Project Loaded");
                    return;
                }

                TreeNode projectNode =
                    new TreeNode(currentProject.Name);

                projectNode.Tag = currentProject;
                foreach (ProjectSourceFile sourceFile in currentProject.Sources.Files)
                {
                    TreeNode fileNode = new TreeNode(sourceFile.Path);
                    fileNode.Tag = sourceFile;
                    projectNode.Nodes.Add(fileNode);
                }

                foreach (MAXForgeRollout rollout
                    in currentProject.Rollouts)
                {
                    TreeNode rolloutNode =
                        new TreeNode(rollout.QualifiedName);

                    rolloutNode.Tag = rollout;

                    Dictionary<Guid, TreeNode> controlNodes = new Dictionary<Guid, TreeNode>();

                    foreach (MAXForgeControlDefinition control
                        in rollout.Controls)
                    {
                        TreeNode controlNode =
                            new TreeNode(
                                control.Name + " : " +
                                control.ControlType);

                        controlNode.Tag = control;
                        controlNodes.Add(control.Id, controlNode);
                    }
                    foreach (MAXForgeControlDefinition control in rollout.Controls)
                    {
                        MAXForgeControlDefinition group = MAXForgeRolloutCanvas.FindContainingGroup(rollout, control);
                        TreeNode parent = group == null ? rolloutNode : controlNodes[group.Id];
                        parent.Nodes.Add(controlNodes[control.Id]);
                    }

                    projectNode.Nodes.Add(rolloutNode);
                }

                treeViewProject.Nodes.Add(projectNode);
                AddFloaterNodes(projectNode);
                projectNode.ExpandAll();
            }
            finally
            {
                treeViewProject.EndUpdate();
            }
        }

        private void TreeViewProject_AfterSelect(
            object sender,
            TreeViewEventArgs e)
        {
            if (updatingInterface ||
                e.Node == null)
            {
                return;
            }

            MAXForgeRollout rollout = e.Node.Tag as MAXForgeRollout;
            MaxForge.Language.ISourcePropertyEdit floater = e.Node.Tag as MaxForge.Language.ISourcePropertyEdit;
            if (floater != null)
            {
                propertyGrid1.SelectedObject = floater;
                SelectEditorPage(tabPageScript);
                richTextBoxScript.SelectSource(floater.Offset, 0);
                return;
            }
            ProjectSourceFile sourceFile = e.Node.Tag as ProjectSourceFile;
            if (sourceFile != null) { ActivateSourceFile(sourceFile.Path); return; }

            if (rollout != null)
            {
                SelectRollout(rollout);
                return;
            }

            MAXForgeControlDefinition control =
                e.Node.Tag as MAXForgeControlDefinition;

            if (control != null)
            {
                MAXForgeRollout owner =
                    FindControlRollout(control);

                if (owner != null)
                {
                    SelectRollout(owner);
                    rolloutCanvas.SelectControl(control.Id);
                }

                propertyGrid1.SelectedObject = control;
                return;
            }

            if (e.Node.Tag is MAXForgeProject)
            {
                propertyGrid1.SelectedObject =
                    currentProject;
            }
        }

        private MAXForgeRollout FindControlRollout(
            MAXForgeControlDefinition control)
        {
            if (currentProject == null)
            {
                return null;
            }

            foreach (MAXForgeRollout rollout
                in currentProject.Rollouts)
            {
                foreach (MAXForgeControlDefinition candidate
                    in rollout.Controls)
                {
                    if (Object.ReferenceEquals(
                        candidate, control))
                    {
                        return rollout;
                    }
                }
            }

            return null;
        }

        private void SelectRollout(MAXForgeRollout rollout)
        {
            currentRollout = rollout;
            rolloutCanvas.Rollout = rollout;
            propertyGrid1.SelectedObject = rollout;
            RefreshEditableAssets();

            RefreshApplicationState();
        }

        private void AddRollout(
            object sender,
            EventArgs e)
        {
            
            if (currentProject == null)
            {
                return;
            }

            MAXForgeRollout rollout = new MAXForgeRollout();

            rollout.Name =
                currentProject.GenerateUniqueRolloutName(
                    "Rollout1");

            rollout.Title = rollout.Name;
            rollout.Width = settings.DefaultRolloutWidth;
            rollout.Height = settings.DefaultRolloutHeight;

            currentProject.AddRollout(rollout);

            SelectRollout(rollout);
            RefreshProjectTree();
            MarkModified();
        }

        #endregion

        #region Toolbox

        private void Toolbox_DoubleClick(
            object sender,
            EventArgs e)
        {
            
            if (currentRollout == null)
            {
                return;
            }

            string selected =
                listBoxToolbox.SelectedItem as string;

            if (String.IsNullOrEmpty(selected) ||
                selected == "Pointer")
            {
                return;
            }

            string type;

            if (!toolboxTypes.TryGetValue(
                selected, out type))
            {
                return;
            }

            MAXForgeControlDefinition control =
                new MAXForgeControlDefinition();

            control.ControlType = type;

            control.Name =
                currentRollout.GenerateUniqueControlName(type);

            control.Text = selected;

            control.Width = 100;
            control.Height = 24;
            if (type == "radiobuttons")
            {
                control.Labels = MAXForgeControlDefinition.DefaultRadioLabels;
                control.Width = 180; control.Height = 48;
            }
            else if (type == "spinner" || type == "edittext" || type == "colorpicker") control.Width = 160;
            else if (type == "slider") { control.Width = 160; control.Height = 48; }
            else if (type == "listbox" || type == "combobox" || type == "dropdownlist" || type == "multilistbox")
            { control.Width = 160; control.Height = 5; }
            else if (type == "groupbox") { control.Width = 180; control.Height = 100; }
            if (type == "timer") { control.SetProperty("interval", "1000"); control.SetProperty("active", "false"); }
            if (type == "hyperlink") control.SetProperty("address", "\"\"");

            int count = currentRollout.Controls.Count;

            control.X = 8 + (count % 5) * 12;
            control.Y = 8 + (count % 5) * 12;

            control.TabOrder = count;

            currentRollout.AddControl(control);

            rolloutCanvas.RefreshFromModel();
            rolloutCanvas.SelectControl(control.Id);

            propertyGrid1.SelectedObject = control;

            RefreshProjectTree();
            MarkModified();

            WriteOutput(
                "Added control: " + control.Name);
        }

        private void DeleteSelectedControl(
            object sender,
            EventArgs e)
        {
            
            if (richTextBoxScript.ContainsFocus) return;
            if (currentRollout == null)
            {
                return;
            }

            MAXForgeControlDefinition control =
                propertyGrid1.SelectedObject
                as MAXForgeControlDefinition;

            if (control == null)
            {
                return;
            }

            currentRollout.RemoveControl(control.Id);

            rolloutCanvas.RefreshFromModel();
            propertyGrid1.SelectedObject = currentRollout;

            RefreshProjectTree();
            MarkModified();
        }

        #endregion

        #region Canvas and Properties

        //private void RolloutCanvas_SelectedControlChanged(
        //    object sender,
        //    EventArgs e)
        //{
        //    // The canvas owns the selection. The project
        //    // tree provides a secondary selection route.
        //    // Selection synchronization can be extended
        //    // once the canvas exposes its selected model.

        //    if (currentRollout != null)
        //    {
        //        statusLabel.Text =
        //            "Designer selection changed.";
        //    }
        //}

        private void RolloutCanvas_SelectedControlChanged(
            object sender,
            EventArgs e)
        {
            if (updatingInterface || rolloutCanvas == null)
            {
                return;
            }

            MAXForgeControlDefinition selectedControl =
                rolloutCanvas.SelectedDefinition;

            if (selectedControl != null)
            {
                propertyGrid1.SelectedObject = selectedControl;

                statusLabel.Text =
                    "Selected: " + selectedControl.Name;
            }
            else if (currentRollout != null)
            {
                propertyGrid1.SelectedObject = currentRollout;

                statusLabel.Text =
                    "Selected rollout: " + currentRollout.Name;
            }
            else
            {
                propertyGrid1.SelectedObject = null;

                statusLabel.Text = "Ready";
            }

            propertyGrid1.Refresh();
        }



        private void RolloutCanvas_RolloutModified(
            object sender,
            EventArgs e)
        {
            if (!updatingInterface)
            {
                QueueDesignerChange();
            }
        }

        private void RolloutCanvas_InteractionCompleted(
            object sender,
            EventArgs e)
        {
            FlushDesignerChanges();
            RefreshProjectTree();
            propertyGrid1.Refresh();
        }

        private void PropertyGrid_PropertyValueChanged(
            object sender,
            PropertyValueChangedEventArgs e)
        {
            if (currentProject == null)
            {
                return;
            }

            if (ApplyFloaterPropertyEdit()) return;

            rolloutCanvas.RefreshFromModel();
            RefreshProjectTree();
            MarkModified();
        }

        #endregion

        #region MAXScript Generation

        private void BuildScript(
            object sender,
            EventArgs e)
        {
            if (currentProject == null)
            {
                return;
            }

            try
            {
                string script = GenerateScript();

                DisplaySource(script);

                SelectEditorPage(tabPageScript);

                WriteOutput(
                    HasSourceDocument ? "Project source displayed. Static analysis is not runtime validation." : "MAXScript generated successfully.");

                statusLabel.Text = "Build completed.";
            }
            catch (Exception exception)
            {
                ShowError(
                    "MAXScript generation failed." +
                    Environment.NewLine +
                    exception.Message);
            }
        }

        private string GenerateScript()
        {
            FlushDesignerChanges();
            if (HasSourceDocument) return currentProject.SourceDocument;
            if (currentProject == null)
            {
                return String.Empty;
            }

            StringBuilder builder = new StringBuilder();

            string indent = settings.UseTabs
                ? "\t"
                : new string(' ', settings.IndentSize);

            if (currentProject.GenerateHeader)
            {
                builder.AppendLine(
                    "-- Generated by MAXForge");

                builder.AppendLine(
                    "-- Project: " + currentProject.Name);

                builder.AppendLine();
            }

            foreach (MAXForgeRollout rollout
                in currentProject.Rollouts)
            {
                builder.Append("rollout ");
                builder.Append(rollout.Name);
                builder.Append(" \"");
                builder.Append(EscapeMaxScript(rollout.Title));
                builder.AppendLine("\"");
                builder.AppendLine("(");

                foreach (MAXForgeControlDefinition control
                    in rollout.Controls)
                {
                    if (!IsSupportedControlType(
                        control.ControlType))
                    {
                        builder.Append(indent);
                        builder.Append("-- Unsupported control: ");
                        builder.AppendLine(control.ControlType);
                        continue;
                    }

                    builder.Append(indent);
                    builder.Append(control.ControlType);
                    builder.Append(" ");
                    builder.Append(control.Name);

                    builder.Append(" \"");
                    builder.Append(EscapeMaxScript(control.Text));
                    builder.Append("\"");

                    builder.Append(" pos:[");
                    builder.Append(control.X);
                    builder.Append(",");
                    builder.Append(control.Y);
                    builder.Append("]");

                    builder.Append(" width:");
                    builder.Append(control.Width);

                    builder.Append(" height:");
                    builder.Append(control.Height);

                    builder.AppendLine();
                }

                builder.AppendLine(")");
                builder.AppendLine();

                if (currentProject.GenerateCreateDialog)
                {
                    builder.Append("createDialog ");
                    builder.Append(rollout.Name);
                    builder.Append(" ");
                    builder.Append(rollout.Width);
                    builder.Append(" ");
                    builder.Append(rollout.Height);
                    builder.AppendLine();
                }

                builder.AppendLine();
            }

            string result = builder.ToString();

            return settings.NewLine == "\r\n"
                ? result
                : result.Replace("\r\n", "\n");
        }

        private static bool IsSupportedControlType(
            string type)
        {
            switch (type)
            {
                case "button":
                case "label":
                case "edittext":
                case "checkbox":
                case "spinner":
                case "slider":
                case "dropdownlist":
                case "listbox":
                case "groupbox":
                case "pickbutton":
                case "colorpicker":
                case "radiobuttons":
                    return true;

                default:
                    return false;
            }
        }

        private static string EscapeMaxScript(string value)
        {
            if (value == null)
            {
                return String.Empty;
            }

            return value.Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "")
                .Replace("\n", "\\n");
        }

        private void ExportScript(
            object sender,
            EventArgs e)
        {
            if (currentProject == null)
            {
                return;
            }

            try
            {
                string script = GenerateScript();

                using (SaveFileDialog dialog =
                    new SaveFileDialog())
                {
                    dialog.Title = "Export MAXScript";
                    dialog.Filter =
                        "MAXScript (*.ms)|*.ms|MacroScript (*.mcr)|*.mcr";

                    dialog.FileName =
                        currentProject.Sources.ActiveFile == null ? currentProject.Name + (currentProject.GenerateMacroScript ? ".mcr" : ".ms") : Path.GetFileName(currentProject.Sources.ActiveFile.Path);
                    dialog.FilterIndex = String.Equals(Path.GetExtension(dialog.FileName), ".mcr", StringComparison.OrdinalIgnoreCase) ? 2 : 1;

                    if (dialog.ShowDialog(this) !=
                        DialogResult.OK)
                    {
                        return;
                    }

                    File.WriteAllText(
                        dialog.FileName,
                        script,
                        new UTF8Encoding(false));

                    DisplaySource(script);

                    WriteOutput(
                        "Exported script: " +
                        dialog.FileName);
                }
            }
            catch (Exception exception)
            {
                ShowError(
                    "Unable to export MAXScript." +
                    Environment.NewLine +
                    exception.Message);
            }
        }

        private void CopyScript_Click(
            object sender,
            EventArgs e)
        {
            if (currentProject == null)
            {
                return;
            }

            string script = GenerateScript();

            if (!String.IsNullOrEmpty(script))
            {
                Clipboard.SetText(script);
                statusLabel.Text =
                    "MAXScript copied to clipboard.";
            }
        }

        private void ShowDesigner(
            object sender,
            EventArgs e)
        {
            SelectEditorPage(tabPageDesigner);
        }

        private void ShowScript(
            object sender,
            EventArgs e)
        {
            if (currentProject != null)
            {
                DisplaySource(GenerateScript());
            }

            SelectEditorPage(tabPageScript);
        }

        //private void TabControlEditor_SelectedIndexChanged(
        //    object sender,
        //    EventArgs e)
        //{
        //    if (tabControlEditor.SelectedTab ==
        //        tabPageScript &&
        //        currentProject != null)
        //    {
        //        richTextBoxScript.Text =
        //            GenerateScript();
        //    }
        //}


        private void TabControlEditor_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (updatingInterface || changingEditorLayout)
            {
                return;
            }

            if (tabControlEditor.SelectedTab != tabPageScript)
            {
                return;
            }

            if (currentProject == null)
            {
                richTextBoxScript.Clear();

                statusLabel.Text =
                    "Create or open a project to generate MAXScript.";

                return;
            }

            try
            {
                string script = GenerateScript();

                DisplaySource(script);

                statusLabel.Text =
                    HasSourceDocument ? "Editable MAXScript and visual designer share this source." : "MAXScript preview updated.";
            }
            catch (Exception exception)
            {
                WriteOutput(
                    "MAXScript generation error: " +
                    exception.Message);

                MessageBox.Show(
                    this,
                    "Unable to generate the MAXScript preview." +
                    Environment.NewLine +
                    Environment.NewLine +
                    exception.Message,
                    "MAXForge - Script Generation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //private void RefreshScript()
        //{
        //    richTextBoxScript.Text =
        //        currentProject == null
        //            ? String.Empty
        //            : GenerateScript();
        //}


        private void RefreshScript()
        {
            if (currentProject == null)
            {
                richTextBoxScript.Clear();
                return;
            }

            string script = GenerateScript();

            DisplaySource(script);
        }


        #endregion

        #region Application Options

        private void OpenApiCatalogue(object sender, EventArgs e)
        {
            using (MAXForge.Forms.MAXForgeApiBrowserForm dialog =
                new MAXForge.Forms.MAXForgeApiBrowserForm())
            {
                dialog.ShowDialog(this);
            }
        }

        private void OpenOptions(
            object sender,
            EventArgs e)
        {
            using (OptionsForm dialog =
                new OptionsForm(settings))
            {
                dialog.SettingsApplied +=
                    Options_SettingsApplied;

                dialog.ShowDialog(this);

                dialog.SettingsApplied -=
                    Options_SettingsApplied;
            }
        }

        private void Options_SettingsApplied(
            object sender,
            EventArgs e)
        {
            ApplySettings();
            RefreshScript();

            WriteOutput(
                "Application settings updated.");
        }

        //private void ApplySettings()
        //{
        //    rolloutCanvas.ShowGrid =
        //        settings.ShowGrid;

        //    rolloutCanvas.SnapToGrid =
        //        settings.SnapToGrid;

        //    rolloutCanvas.GridSize =
        //        settings.GridSize;

        //    panelDesigner.BackColor =
        //        settings.DesignerBackgroundColor;

        //    richTextBoxScript.WordWrap =
        //        settings.WordWrap;

        //    try
        //    {
        //        Font font = new Font(
        //            settings.EditorFontName,
        //            settings.EditorFontSize,
        //            FontStyle.Regular);

        //        Font previous = richTextBoxScript.Font;
        //        richTextBoxScript.Font = font;

        //        if (previous != null)
        //        {
        //            previous.Dispose();
        //        }
        //    }
        //    catch (ArgumentException)
        //    {
        //        // Retain the existing editor font.
        //    }
        //}

        private void ApplySettings()
        {
            if (settings == null)
            {
                return;
            }

            if (rolloutCanvas != null)
            {
                rolloutCanvas.ShowGrid = settings.ShowGrid;
                rolloutCanvas.SnapToGrid = settings.SnapToGrid;
                rolloutCanvas.GridSize = settings.GridSize;
            }

            panelDesigner.BackColor =
                settings.DesignerBackgroundColor;

            richTextBoxScript.ApplySettings(settings);
        }



        #endregion

        #region Application State

        private void MarkModified()
        {
            if (currentProject == null)
            {
                return;
            }

            SynchronizeDesignerSource();
            projectModified = true;

            RefreshApplicationState();
        }

        private void RefreshApplicationState()
        {
            bool hasProject = currentProject != null;

            saveProjectToolStripMenuItem.Enabled = hasProject;

            toolStripButtonSave.Enabled = hasProject;
            toolStripButtonBuild.Enabled = hasProject;
            toolStripButtonCopy.Enabled = hasProject;

            buildToolStripMenuItem.Enabled = hasProject;
            projectToolStripMenuItem.Enabled = hasProject;

            listBoxToolbox.Enabled =
                hasProject && currentRollout != null;

            propertyGrid1.Enabled = hasProject;
            if (rolloutCanvas != null) rolloutCanvas.Enabled = hasProject;


            tabPageDesigner.Text = "Design";

            string name = hasProject
                ? currentProject.Name
                : "No Project Loaded";

            projectStatusLabel.Text = name;

            this.Text =
                "MAXForge - " + name +
                (projectModified ? " *" : "");

            if (!hasProject)
            {
                propertyGrid1.SelectedObject = null;
            }
        }

        private void WriteOutput(string message)
        {
            richTextBoxOutput.AppendText(
                DateTime.Now.ToString("HH:mm:ss") +
                "  " + message +
                Environment.NewLine);

            richTextBoxOutput.SelectionStart =
                richTextBoxOutput.TextLength;

            richTextBoxOutput.ScrollToCaret();
        }

        private void ShowError(string message)
        {
            WriteOutput("ERROR: " + message);

            MessageBox.Show(
                this,
                message,
                "MAXForge",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private bool ConfirmDiscardChanges()
        {
            if (!projectModified)
            {
                return true;
            }

            DialogResult result = MessageBox.Show(
                this,
                "The current project contains unsaved changes." +
                Environment.NewLine +
                "Would you like to save them?",
                "MAXForge",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel)
            {
                return false;
            }

            if (result == DialogResult.Yes)
            {
                return SaveCurrentProject();
            }

            return true;
        }

        #endregion

        #region Application Lifecycle

        private void Exit_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (closingApproved)
            {
                return;
            }

            if (!ConfirmDiscardChanges())
            {
                e.Cancel = true;
                return;
            }

            closingApproved = true;
        }

        private void ShowAbout(
            object sender,
            EventArgs e)
        {
            MessageBox.Show(
                this,
                "MAXForge" + Environment.NewLine +
                "Visual MAXScript Utility Designer" +
                Environment.NewLine +
                Environment.NewLine +
                "Windows Forms / .NET Framework 4.0",
                "About MAXForge",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion
    }
}
