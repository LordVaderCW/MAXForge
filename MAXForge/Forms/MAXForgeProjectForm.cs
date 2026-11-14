
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using MAXForge.Core;
using MAXForge.Controls;

namespace MAXForge
{
    /// <summary>
    /// MAXForge New Project dialog.
    ///
    /// Validates project details and constructs a
    /// MAXForgeProject model for the calling form.
    ///
    /// No project files or directories are created
    /// until the calling application saves the project.
    /// </summary>
    public partial class ProjectForm : Form
    {
        #region Constants

        private const int MinimumRolloutWidth = 100;
        private const int MinimumRolloutHeight = 100;
        private const int MaximumRolloutDimension = 4096;

        #endregion

        #region Fields

        private MAXForgeProject createdProject;
        private ErrorProvider validationProvider;

        private MAXForgeSettings applicationSettings;

        #endregion

        #region Constructors

        public ProjectForm()
        {
            InitializeComponent();

            InitializeValidation();
            InitializeDefaults();
            ConfigureEvents();
        }

        #endregion

        #region Public Properties

        [Browsable(false)]
        public MAXForgeProject CreatedProject
        {
            get
            {
                return createdProject;
            }
        }

        #endregion

        #region Initialization

        private void InitializeValidation()
        {
            validationProvider = new ErrorProvider();

            validationProvider.ContainerControl = this;

            validationProvider.BlinkStyle =
                ErrorBlinkStyle.NeverBlink;
        }

        private void InitializeDefaults()
        {
            createdProject = null;

            try
            {
                applicationSettings = MAXForgeSettings.Load();
            }
            catch (Exception)
            {
                applicationSettings = null;
            }

            textBoxProjectName.Text = "MyUtility";
            textBoxRolloutName.Text = "MainRollout";
            textBoxRolloutTitle.Text = "My Utility";

            numericRolloutWidth.Minimum =
                MinimumRolloutWidth;

            numericRolloutWidth.Maximum =
                MaximumRolloutDimension;

            numericRolloutHeight.Minimum =
                MinimumRolloutHeight;

            numericRolloutHeight.Maximum =
                MaximumRolloutDimension;

            numericRolloutWidth.Value = 300;
            numericRolloutHeight.Value = 200;

            checkBoxCreateRollout.Checked = true;

            string documentsDirectory =
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments);

            string defaultDirectory =
                Path.Combine(
                    documentsDirectory,
                    "MAXForge Projects");

            if (applicationSettings != null)
            {
                if (!String.IsNullOrEmpty(
                    applicationSettings.DefaultProjectDirectory))
                {
                    defaultDirectory =
                        applicationSettings.DefaultProjectDirectory;
                }

                SetNumericValue(
                    numericRolloutWidth,
                    applicationSettings.DefaultRolloutWidth);

                SetNumericValue(
                    numericRolloutHeight,
                    applicationSettings.DefaultRolloutHeight);

                checkBoxCreateRollout.Checked =
                    applicationSettings.CreateInitialRollout;
            }

            textBoxProjectLocation.Text =
                defaultDirectory;

            buttonCreate.DialogResult =
                DialogResult.None;

            buttonCancel.DialogResult =
                DialogResult.Cancel;

            buttonCreate.IsAccent = true;
            buttonBrowse.IsAccent = false;
            buttonCancel.IsAccent = false;

            AcceptButton = buttonCreate;
            CancelButton = buttonCancel;

            UpdateRolloutControls();
        }

        private static void SetNumericValue(
            NumericUpDown control,
            int value)
        {
            decimal numericValue = value;

            if (numericValue < control.Minimum)
            {
                numericValue = control.Minimum;
            }

            if (numericValue > control.Maximum)
            {
                numericValue = control.Maximum;
            }

            control.Value = numericValue;
        }

        private void ConfigureEvents()
        {
            buttonBrowse.Click +=
                ButtonBrowse_Click;

            buttonCreate.Click +=
                ButtonCreate_Click;

            buttonCancel.Click +=
                ButtonCancel_Click;

            textBoxProjectName.TextChanged +=
                Input_TextChanged;

            textBoxProjectLocation.TextChanged +=
                Input_TextChanged;

            textBoxRolloutName.TextChanged +=
                Input_TextChanged;

            textBoxRolloutTitle.TextChanged +=
                Input_TextChanged;

            numericRolloutWidth.ValueChanged +=
                Input_ValueChanged;

            numericRolloutHeight.ValueChanged +=
                Input_ValueChanged;

            checkBoxCreateRollout.CheckedChanged +=
                CheckBoxCreateRollout_CheckedChanged;
        }

        #endregion

        #region Rollout Configuration

        private void CheckBoxCreateRollout_CheckedChanged(
            object sender,
            EventArgs e)
        {
            UpdateRolloutControls();
        }

        private void UpdateRolloutControls()
        {
            bool enabled = checkBoxCreateRollout.Checked;

            textBoxRolloutName.Enabled = enabled;
            textBoxRolloutTitle.Enabled = enabled;

            numericRolloutWidth.Enabled = enabled;
            numericRolloutHeight.Enabled = enabled;

            labelRolloutName.Enabled = enabled;
            labelRolloutTitle.Enabled = enabled;

            labelRolloutWidth.Enabled = enabled;
            labelRolloutHeight.Enabled = enabled;

            if (!enabled && validationProvider != null)
            {
                validationProvider.SetError(
                    textBoxRolloutName,
                    String.Empty);

                validationProvider.SetError(
                    textBoxRolloutTitle,
                    String.Empty);

                validationProvider.SetError(
                    numericRolloutWidth,
                    String.Empty);

                validationProvider.SetError(
                    numericRolloutHeight,
                    String.Empty);
            }
        }

        #endregion

        #region Event Handlers

        private void ButtonBrowse_Click(
            object sender,
            EventArgs e)
        {
            using (FolderBrowserDialog dialog =
                new FolderBrowserDialog())
            {
                dialog.Description =
                    "Select the directory for MAXForge projects.";

                dialog.ShowNewFolderButton = true;

                string currentLocation =
                    textBoxProjectLocation.Text.Trim();

                if (Directory.Exists(currentLocation))
                {
                    dialog.SelectedPath =
                        currentLocation;
                }

                if (dialog.ShowDialog(this) ==
                    DialogResult.OK)
                {
                    textBoxProjectLocation.Text =
                        dialog.SelectedPath;
                }
            }
        }

        private void ButtonCreate_Click(
            object sender,
            EventArgs e)
        {
            createdProject = null;

            if (!ValidateProjectInputs())
            {
                return;
            }

            try
            {
                MAXForgeProject project =
                    BuildProject();

                createdProject = project;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    "MAXForge could not create the project." +
                    Environment.NewLine +
                    Environment.NewLine +
                    exception.Message,
                    "MAXForge - Project Creation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(
            object sender,
            EventArgs e)
        {
            createdProject = null;

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Input_TextChanged(
            object sender,
            EventArgs e)
        {
            ClearValidationError(sender);
        }

        private void Input_ValueChanged(
            object sender,
            EventArgs e)
        {
            ClearValidationError(sender);
        }

        private void ClearValidationError(
            object sender)
        {
            Control control = sender as Control;

            if (control != null &&
                validationProvider != null)
            {
                validationProvider.SetError(
                    control,
                    String.Empty);
            }
        }

        #endregion

        #region Validation

        private bool ValidateProjectInputs()
        {
            validationProvider.Clear();

            bool isValid = true;
            Control firstInvalidControl = null;

            string projectName =
                textBoxProjectName.Text.Trim();

            string projectLocation =
                textBoxProjectLocation.Text.Trim();

            if (!MAXForgeControlDefinition.IsValidIdentifier(
                projectName))
            {
                SetValidationError(
                    textBoxProjectName,
                    "Enter a valid MAXScript identifier. " +
                    "Use letters, numbers and underscores. " +
                    "The first character must be a letter " +
                    "or underscore.",
                    ref firstInvalidControl);

                isValid = false;
            }

            if (String.IsNullOrEmpty(projectLocation))
            {
                SetValidationError(
                    textBoxProjectLocation,
                    "Select a project directory.",
                    ref firstInvalidControl);

                isValid = false;
            }
            else
            {
                try
                {
                    string fullPath =
                        Path.GetFullPath(projectLocation);

                    if (String.IsNullOrEmpty(fullPath))
                    {
                        throw new ArgumentException(
                            "The directory is invalid.");
                    }
                }
                catch (Exception exception)
                {
                    SetValidationError(
                        textBoxProjectLocation,
                        "Invalid directory: " +
                        exception.Message,
                        ref firstInvalidControl);

                    isValid = false;
                }
            }

            // Initial rollout details are only required
            // when the user elects to create a rollout.

            if (checkBoxCreateRollout.Checked)
            {
                string rolloutName =
                    textBoxRolloutName.Text.Trim();

                string rolloutTitle =
                    textBoxRolloutTitle.Text.Trim();

                if (!MAXForgeControlDefinition.IsValidIdentifier(
                    rolloutName))
                {
                    SetValidationError(
                        textBoxRolloutName,
                        "Enter a valid rollout identifier.",
                        ref firstInvalidControl);

                    isValid = false;
                }

                if (String.IsNullOrEmpty(rolloutTitle))
                {
                    SetValidationError(
                        textBoxRolloutTitle,
                        "Enter a rollout window title.",
                        ref firstInvalidControl);

                    isValid = false;
                }

                if (numericRolloutWidth.Value <
                        MinimumRolloutWidth ||
                    numericRolloutWidth.Value >
                        MaximumRolloutDimension)
                {
                    SetValidationError(
                        numericRolloutWidth,
                        "Rollout width is outside the supported range.",
                        ref firstInvalidControl);

                    isValid = false;
                }

                if (numericRolloutHeight.Value <
                        MinimumRolloutHeight ||
                    numericRolloutHeight.Value >
                        MaximumRolloutDimension)
                {
                    SetValidationError(
                        numericRolloutHeight,
                        "Rollout height is outside the supported range.",
                        ref firstInvalidControl);

                    isValid = false;
                }
            }

            if (!isValid &&
                firstInvalidControl != null)
            {
                firstInvalidControl.Focus();
            }

            return isValid;
        }

        private void SetValidationError(
            Control control,
            string message,
            ref Control firstInvalidControl)
        {
            validationProvider.SetError(
                control,
                message);

            if (firstInvalidControl == null)
            {
                firstInvalidControl = control;
            }
        }

        #endregion

        #region Project Construction

        private MAXForgeProject BuildProject()
        {
            string projectName =
                textBoxProjectName.Text.Trim();

            string baseDirectory =
                Path.GetFullPath(
                    textBoxProjectLocation.Text.Trim());

            string projectDirectory =
                Path.Combine(
                    baseDirectory,
                    projectName);

            MAXForgeProject project =
                new MAXForgeProject();

            project.Name = projectName;

            project.Description = String.Empty;
            project.Author = String.Empty;
            project.Version = "1.0.0";

            project.ProjectDirectory =
                projectDirectory;

            project.ProjectFileName =
                projectName + ".maxforge";

            project.GenerateHeader = true;
            project.GenerateComments = true;
            project.GenerateCreateDialog = true;
            project.GenerateMacroScript = false;

            project.MacroScriptCategory = "MAXForge";

            project.MacroScriptTooltip =
                textBoxRolloutTitle.Text.Trim();

            project.MacroScriptButtonText =
                textBoxRolloutTitle.Text.Trim();

            if (checkBoxCreateRollout.Checked)
            {
                MAXForgeRollout initialRollout =
                    new MAXForgeRollout();

                initialRollout.Name =
                    textBoxRolloutName.Text.Trim();

                initialRollout.Title =
                    textBoxRolloutTitle.Text.Trim();

                initialRollout.Width =
                    Decimal.ToInt32(
                        numericRolloutWidth.Value);

                initialRollout.Height =
                    Decimal.ToInt32(
                        numericRolloutHeight.Value);

                project.AddRollout(initialRollout);
            }

            project.Touch();

            return project;
        }

        #endregion

        #region Form Lifecycle

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            if (validationProvider != null)
            {
                validationProvider.Dispose();
                validationProvider = null;
            }

            base.OnFormClosed(e);
        }

        #endregion
    }
}
