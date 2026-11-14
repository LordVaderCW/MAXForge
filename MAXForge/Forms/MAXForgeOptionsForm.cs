
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using MAXForge.Controls;

namespace MAXForge
{
    /// <summary>
    /// MAXForge application options dialog.
    ///
    /// Provides category-based settings editing using the
    /// MAXForge graphite control library.
    ///
    /// OK:
    ///     Validate, save, apply and close.
    ///
    /// Apply:
    ///     Validate, save and apply without closing.
    ///
    /// Cancel:
    ///     Discard unapplied changes and close.
    /// </summary>
    public partial class OptionsForm : Form
    {
        #region Fields

        private readonly MAXForgeSettings originalSettings;
        private readonly MAXForgeSettings workingSettings;

        private bool loadingControls;
        private bool isDirty;

        private Color selectedDesignerBackground;

        private Panel colourPreview;
        private ToolTip optionsToolTip;

        #endregion

        #region Events

        /// <summary>
        /// Raised after settings have been successfully saved.
        /// </summary>
        public event EventHandler SettingsApplied;

        #endregion

        #region Constructors

        public OptionsForm()
            : this(MAXForgeSettings.Load())
        {
        }

        public OptionsForm(MAXForgeSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            InitializeComponent();

            originalSettings = settings;
            workingSettings = settings.Clone();

            selectedDesignerBackground =
                workingSettings.DesignerBackgroundColor;

            loadingControls = true;

            try
            {
                ConfigureDialog();
                ConfigureCategories();
                ConfigureControls();
                ConfigureColourPreview();

                LoadSettingsIntoControls();

                RegisterEvents();
            }
            finally
            {
                loadingControls = false;
            }

            isDirty = false;

            SelectCategory(0);
            UpdateApplyButton();
        }

        #endregion

        #region Public Properties

        [Browsable(false)]
        public MAXForgeSettings Settings
        {
            get
            {
                return originalSettings;
            }
        }

        [Browsable(false)]
        public bool HasUnappliedChanges
        {
            get
            {
                return isDirty;
            }
        }

        #endregion

        #region Initialization

        private void ConfigureDialog()
        {
            this.AcceptButton = buttonOK;
            this.CancelButton = buttonCancel;

            buttonOK.DialogResult = DialogResult.None;
            buttonApply.DialogResult = DialogResult.None;
            buttonCancel.DialogResult = DialogResult.Cancel;

            buttonOK.IsAccent = true;
            buttonApply.IsAccent = false;
            buttonCancel.IsAccent = false;

            buttonApply.Enabled = false;

            panelSettings.AutoScroll = false;

            panelGeneral.Dock = DockStyle.Fill;
            panelDesigner.Dock = DockStyle.Fill;
            panelGenerator.Dock = DockStyle.Fill;
            panelEditor.Dock = DockStyle.Fill;
            panelProjects.Dock = DockStyle.Fill;

            panelSettings.BackColor =
                MAXForgePalette.WindowBackground;

            panelButtons.BackColor =
                MAXForgePalette.PanelBackground;

            treeViewCategories.BackColor =
                MAXForgePalette.PanelBackground;

            treeViewCategories.ForeColor =
                MAXForgePalette.TextPrimary;

            treeViewCategories.HideSelection = false;
            treeViewCategories.FullRowSelect = true;

            this.BackColor =
                MAXForgePalette.WindowBackground;

            this.ForeColor =
                MAXForgePalette.TextPrimary;

            optionsToolTip = new ToolTip();
        }

        private void ConfigureCategories()
        {
            treeViewCategories.BeginUpdate();

            try
            {
                treeViewCategories.Nodes.Clear();

                treeViewCategories.Nodes.Add(
                    "General",
                    "General");

                treeViewCategories.Nodes.Add(
                    "Designer",
                    "Designer");

                treeViewCategories.Nodes.Add(
                    "Generator",
                    "MAXScript Generation");

                treeViewCategories.Nodes.Add(
                    "Editor",
                    "Code Editor");

                treeViewCategories.Nodes.Add(
                    "Projects",
                    "Project Defaults");
            }
            finally
            {
                treeViewCategories.EndUpdate();
            }
        }

        private void ConfigureControls()
        {
            comboBoxLineEndings.DropDownStyle =
                ComboBoxStyle.DropDownList;

            if (comboBoxLineEndings.Items.Count == 0)
            {
                comboBoxLineEndings.Items.Add(
                    "Windows (CRLF)");

                comboBoxLineEndings.Items.Add(
                    "Unix (LF)");
            }

            comboBoxFontName.DropDownStyle =
                ComboBoxStyle.DropDownList;

            if (comboBoxFontName.Items.Count == 0)
            {
                comboBoxFontName.Items.Add("Consolas");
                comboBoxFontName.Items.Add("Courier New");
                comboBoxFontName.Items.Add("Lucida Console");
            }

            numericRecentProjects.Minimum = 1;
            numericRecentProjects.Maximum = 50;

            numericGridSize.Minimum = 2;
            numericGridSize.Maximum = 64;

            numericIndentSize.Minimum = 1;
            numericIndentSize.Maximum = 16;

            numericFontSize.Minimum = 6;
            numericFontSize.Maximum = 32;

            numericDefaultWidth.Minimum = 100;
            numericDefaultWidth.Maximum = 4096;

            numericDefaultHeight.Minimum = 100;
            numericDefaultHeight.Maximum = 4096;

            buttonDesignerBackground.IsAccent = false;

            optionsToolTip.SetToolTip(
                buttonDesignerBackground,
                "Choose the background colour used by the visual rollout designer.");

            optionsToolTip.SetToolTip(
                numericGridSize,
                "Sets the spacing of the alignment grid in pixels.");

            optionsToolTip.SetToolTip(
                checkBoxSnapToGrid,
                "Aligns controls to the configured grid spacing.");

            optionsToolTip.SetToolTip(
                buttonApply,
                "Save and apply the modified settings without closing this dialog.");
        }

        private void ConfigureColourPreview()
        {
            colourPreview = new Panel();

            colourPreview.Name = "colourPreview";

            colourPreview.Size =
                new Size(28, 24);

            colourPreview.Location =
                new Point(
                    buttonDesignerBackground.Right + 10,
                    buttonDesignerBackground.Top + 1);

            colourPreview.BorderStyle =
                BorderStyle.FixedSingle;

            colourPreview.BackColor =
                selectedDesignerBackground;

            colourPreview.Cursor = Cursors.Hand;

            colourPreview.Click +=
                ButtonDesignerBackground_Click;

            groupBoxDesigner.Controls.Add(colourPreview);

            optionsToolTip.SetToolTip(
                colourPreview,
                "Current designer background colour. Click to change.");

            UpdateBackgroundButton();
        }

        private void RegisterEvents()
        {
            treeViewCategories.AfterSelect +=
                TreeViewCategories_AfterSelect;

            buttonOK.Click += ButtonOK_Click;
            buttonCancel.Click += ButtonCancel_Click;
            buttonApply.Click += ButtonApply_Click;

            buttonBrowseProjectPath.Click +=
                ButtonBrowseProjectPath_Click;

            buttonDesignerBackground.Click +=
                ButtonDesignerBackground_Click;

            checkBoxRememberWindowLayout.CheckedChanged +=
                SettingChanged;

            checkBoxLoadLastProject.CheckedChanged +=
                SettingChanged;

            checkBoxConfirmExit.CheckedChanged +=
                SettingChanged;

            numericRecentProjects.ValueChanged +=
                SettingChanged;

            checkBoxShowGrid.CheckedChanged +=
                SettingChanged;

            checkBoxSnapToGrid.CheckedChanged +=
                SettingChanged;

            checkBoxShowControlNames.CheckedChanged +=
                SettingChanged;

            numericGridSize.ValueChanged +=
                SettingChanged;

            checkBoxGenerateComments.CheckedChanged +=
                SettingChanged;

            checkBoxGenerateHeader.CheckedChanged +=
                SettingChanged;

            checkBoxGenerateCreateDialog.CheckedChanged +=
                SettingChanged;

            checkBoxUseTabs.CheckedChanged +=
                SettingChanged;

            numericIndentSize.ValueChanged +=
                SettingChanged;

            comboBoxLineEndings.SelectedIndexChanged +=
                SettingChanged;

            checkBoxWordWrap.CheckedChanged +=
                SettingChanged;

            checkBoxShowLineNumbers.CheckedChanged +=
                SettingChanged;

            checkBoxHighlightCurrentLine.CheckedChanged +=
                SettingChanged;

            comboBoxFontName.SelectedIndexChanged +=
                SettingChanged;

            numericFontSize.ValueChanged +=
                SettingChanged;

            textBoxDefaultProjectPath.TextChanged +=
                SettingChanged;

            numericDefaultWidth.ValueChanged +=
                SettingChanged;

            numericDefaultHeight.ValueChanged +=
                SettingChanged;

            checkBoxCreateInitialRollout.CheckedChanged +=
                SettingChanged;
        }

        #endregion

        #region Loading Settings

        private void LoadSettingsIntoControls()
        {
            loadingControls = true;

            try
            {
                checkBoxRememberWindowLayout.Checked =
                    workingSettings.RememberWindowLayout;

                checkBoxLoadLastProject.Checked =
                    workingSettings.LoadLastProject;

                checkBoxConfirmExit.Checked =
                    workingSettings.ConfirmBeforeExit;

                SetNumericValue(
                    numericRecentProjects,
                    workingSettings.RecentProjectsCount);

                checkBoxShowGrid.Checked =
                    workingSettings.ShowGrid;

                checkBoxSnapToGrid.Checked =
                    workingSettings.SnapToGrid;

                checkBoxShowControlNames.Checked =
                    workingSettings.ShowControlNames;

                SetNumericValue(
                    numericGridSize,
                    workingSettings.GridSize);

                selectedDesignerBackground =
                    workingSettings.DesignerBackgroundColor;

                UpdateBackgroundButton();

                checkBoxGenerateComments.Checked =
                    workingSettings.GenerateComments;

                checkBoxGenerateHeader.Checked =
                    workingSettings.GenerateHeader;

                checkBoxGenerateCreateDialog.Checked =
                    workingSettings.GenerateCreateDialog;

                checkBoxUseTabs.Checked =
                    workingSettings.UseTabs;

                SetNumericValue(
                    numericIndentSize,
                    workingSettings.IndentSize);

                SelectComboValue(
                    comboBoxLineEndings,
                    workingSettings.LineEndings,
                    "Windows (CRLF)");

                checkBoxWordWrap.Checked =
                    workingSettings.WordWrap;

                checkBoxShowLineNumbers.Checked =
                    workingSettings.ShowLineNumbers;

                checkBoxHighlightCurrentLine.Checked =
                    workingSettings.HighlightCurrentLine;
                checkBoxFolding.Checked = workingSettings.ShowFoldingMargin;
                checkBoxCompletion.Checked = workingSettings.EnableAutocomplete;
                checkBoxBrackets.Checked = workingSettings.EnableBracketMatching;
                checkBoxWhitespace.Checked = workingSettings.ShowEditorWhitespace;

                SelectComboValue(
                    comboBoxFontName,
                    workingSettings.EditorFontName,
                    "Consolas");

                SetNumericValue(
                    numericFontSize,
                    workingSettings.EditorFontSize);

                textBoxDefaultProjectPath.Text =
                    workingSettings.DefaultProjectDirectory;

                SetNumericValue(
                    numericDefaultWidth,
                    workingSettings.DefaultRolloutWidth);

                SetNumericValue(
                    numericDefaultHeight,
                    workingSettings.DefaultRolloutHeight);

                checkBoxCreateInitialRollout.Checked =
                    workingSettings.CreateInitialRollout;
            }
            finally
            {
                loadingControls = false;
            }
        }

        private static void SetNumericValue(
            NumericUpDown control,
            int value)
        {
            decimal number = value;

            if (number < control.Minimum)
            {
                number = control.Minimum;
            }

            if (number > control.Maximum)
            {
                number = control.Maximum;
            }

            control.Value = number;
        }

        private static void SelectComboValue(
            ComboBox control,
            string value,
            string fallback)
        {
            if (!String.IsNullOrEmpty(value) &&
                control.Items.Contains(value))
            {
                control.SelectedItem = value;
                return;
            }

            if (control.Items.Contains(fallback))
            {
                control.SelectedItem = fallback;
            }
            else if (control.Items.Count > 0)
            {
                control.SelectedIndex = 0;
            }
        }

        #endregion

        #region Category Navigation

        private void SelectCategory(int index)
        {
            if (index < 0 ||
                index >= treeViewCategories.Nodes.Count)
            {
                return;
            }

            treeViewCategories.SelectedNode =
                treeViewCategories.Nodes[index];

            ShowCategory(
                treeViewCategories.Nodes[index].Name);
        }

        private void TreeViewCategories_AfterSelect(
            object sender,
            TreeViewEventArgs e)
        {
            if (e.Node == null)
            {
                return;
            }

            ShowCategory(e.Node.Name);
        }

        private void ShowCategory(string category)
        {
            panelGeneral.Visible =
                category == "General";

            panelDesigner.Visible =
                category == "Designer";

            panelGenerator.Visible =
                category == "Generator";

            panelEditor.Visible =
                category == "Editor";

            panelProjects.Visible =
                category == "Projects";

            Panel activePanel = null;

            switch (category)
            {
                case "General":
                    activePanel = panelGeneral;
                    break;

                case "Designer":
                    activePanel = panelDesigner;
                    break;

                case "Generator":
                    activePanel = panelGenerator;
                    break;

                case "Editor":
                    activePanel = panelEditor;
                    break;

                case "Projects":
                    activePanel = panelProjects;
                    break;
            }

            if (activePanel != null)
            {
                activePanel.BringToFront();
            }
        }

        #endregion

        #region Designer Background

        private void ButtonDesignerBackground_Click(
            object sender,
            EventArgs e)
        {
            colorDialog1.Color =
                selectedDesignerBackground;

            if (colorDialog1.ShowDialog(this) !=
                DialogResult.OK)
            {
                return;
            }

            if (selectedDesignerBackground ==
                colorDialog1.Color)
            {
                return;
            }

            selectedDesignerBackground =
                colorDialog1.Color;

            UpdateBackgroundButton();
            MarkDirty();
        }

        private void UpdateBackgroundButton()
        {
            if (colourPreview != null)
            {
                colourPreview.BackColor =
                    selectedDesignerBackground;

                colourPreview.Invalidate();
            }

            // MAXForgeButton is owner-drawn.
            // Keep its graphite appearance instead of
            // attempting to recolour it using BackColor.

            buttonDesignerBackground.BackColor =
                MAXForgePalette.ButtonBackground;

            buttonDesignerBackground.ForeColor =
                MAXForgePalette.TextPrimary;

            buttonDesignerBackground.Invalidate();
        }

        #endregion

        #region Project Directory

        private void ButtonBrowseProjectPath_Click(
            object sender,
            EventArgs e)
        {
            string currentPath =
                textBoxDefaultProjectPath.Text.Trim();

            if (Directory.Exists(currentPath))
            {
                folderBrowserDialog1.SelectedPath =
                    currentPath;
            }

            if (folderBrowserDialog1.ShowDialog(this) ==
                DialogResult.OK)
            {
                textBoxDefaultProjectPath.Text =
                    folderBrowserDialog1.SelectedPath;
            }
        }

        #endregion

        #region Change Tracking

        private void SettingChanged(
            object sender,
            EventArgs e)
        {
            MarkDirty();
        }

        private void MarkDirty()
        {
            if (loadingControls)
            {
                return;
            }

            isDirty = true;
            UpdateApplyButton();
        }

        private void UpdateApplyButton()
        {
            buttonApply.Enabled = isDirty;
        }

        #endregion

        #region Validation

        private bool ValidateSettings()
        {
            string projectPath =
                textBoxDefaultProjectPath.Text.Trim();

            if (String.IsNullOrEmpty(projectPath))
            {
                return ShowValidationError(
                    "Please specify a default project directory.",
                    textBoxDefaultProjectPath);
            }

            try
            {
                Path.GetFullPath(projectPath);
            }
            catch (ArgumentException)
            {
                return ShowValidationError(
                    "The default project directory is invalid.",
                    textBoxDefaultProjectPath);
            }
            catch (NotSupportedException)
            {
                return ShowValidationError(
                    "The project directory contains an unsupported path format.",
                    textBoxDefaultProjectPath);
            }
            catch (PathTooLongException)
            {
                return ShowValidationError(
                    "The project directory path is too long.",
                    textBoxDefaultProjectPath);
            }

            return true;
        }

        private bool ShowValidationError(
            string message,
            Control target)
        {
            SelectCategory(4);

            MessageBox.Show(
                this,
                message,
                "MAXForge - Invalid Settings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            target.Focus();

            return false;
        }

        #endregion

        #region Reading Settings

        private void ReadControlsIntoSettings()
        {
            workingSettings.RememberWindowLayout =
                checkBoxRememberWindowLayout.Checked;

            workingSettings.LoadLastProject =
                checkBoxLoadLastProject.Checked;

            workingSettings.ConfirmBeforeExit =
                checkBoxConfirmExit.Checked;

            workingSettings.RecentProjectsCount =
                Decimal.ToInt32(numericRecentProjects.Value);

            workingSettings.ShowGrid =
                checkBoxShowGrid.Checked;

            workingSettings.SnapToGrid =
                checkBoxSnapToGrid.Checked;

            workingSettings.ShowControlNames =
                checkBoxShowControlNames.Checked;

            workingSettings.GridSize =
                Decimal.ToInt32(numericGridSize.Value);

            workingSettings.DesignerBackgroundColor =
                selectedDesignerBackground;

            workingSettings.GenerateComments =
                checkBoxGenerateComments.Checked;

            workingSettings.GenerateHeader =
                checkBoxGenerateHeader.Checked;

            workingSettings.GenerateCreateDialog =
                checkBoxGenerateCreateDialog.Checked;

            workingSettings.UseTabs =
                checkBoxUseTabs.Checked;

            workingSettings.IndentSize =
                Decimal.ToInt32(numericIndentSize.Value);

            workingSettings.LineEndings =
                Convert.ToString(
                    comboBoxLineEndings.SelectedItem);

            workingSettings.WordWrap =
                checkBoxWordWrap.Checked;

            workingSettings.ShowLineNumbers =
                checkBoxShowLineNumbers.Checked;

            workingSettings.HighlightCurrentLine =
                checkBoxHighlightCurrentLine.Checked;
            workingSettings.ShowFoldingMargin = checkBoxFolding.Checked;
            workingSettings.EnableAutocomplete = checkBoxCompletion.Checked;
            workingSettings.EnableBracketMatching = checkBoxBrackets.Checked;
            workingSettings.ShowEditorWhitespace = checkBoxWhitespace.Checked;

            workingSettings.EditorFontName =
                Convert.ToString(
                    comboBoxFontName.SelectedItem);

            workingSettings.EditorFontSize =
                Decimal.ToInt32(numericFontSize.Value);

            workingSettings.DefaultProjectDirectory =
                textBoxDefaultProjectPath.Text.Trim();

            workingSettings.DefaultRolloutWidth =
                Decimal.ToInt32(numericDefaultWidth.Value);

            workingSettings.DefaultRolloutHeight =
                Decimal.ToInt32(numericDefaultHeight.Value);

            workingSettings.CreateInitialRollout =
                checkBoxCreateInitialRollout.Checked;
        }

        #endregion

        #region Applying Settings

        private bool ApplySettings()
        {
            if (!ValidateSettings())
            {
                return false;
            }

            ReadControlsIntoSettings();

            try
            {
                MAXForgeSettings savedSettings =
                    workingSettings.Clone();

                savedSettings.Save();

                originalSettings.CopyFrom(savedSettings);
                workingSettings.CopyFrom(savedSettings);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    "MAXForge could not save the settings." +
                    Environment.NewLine +
                    Environment.NewLine +
                    exception.Message,
                    "MAXForge - Settings Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }

            isDirty = false;
            UpdateApplyButton();

            EventHandler handler = SettingsApplied;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }

            return true;
        }

        private void ButtonApply_Click(
            object sender,
            EventArgs e)
        {
            ApplySettings();
        }

        private void ButtonOK_Click(
            object sender,
            EventArgs e)
        {
            if (ApplySettings())
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void ButtonCancel_Click(
            object sender,
            EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region Cleanup

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            if (optionsToolTip != null)
            {
                optionsToolTip.Dispose();
                optionsToolTip = null;
            }

            base.OnFormClosed(e);
        }

        #endregion
    }
}
