
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MAXForge.Core
{
    /// <summary>
    /// Represents a complete MaxForge project containing
    /// one or more MAXScript rollout definitions.
    ///
    /// This class is independent of Windows Forms,
    /// project file storage and MAXScript generation.
    /// </summary>
    [Serializable]
    public class MAXForgeProject
    {
        private Guid id;

        private string name;
        private string description;
        private string author;
        private string version;

        private string projectDirectory;
        private string projectFileName;

        private DateTime createdDate;
        private DateTime modifiedDate;

        private string globalDeclarations;

        private bool generateHeader;
        private bool generateComments;
        private bool generateCreateDialog;
        private bool generateMacroScript;

        private string macroScriptCategory;
        private string macroScriptTooltip;
        private string macroScriptButtonText;

        private List<MAXForgeRollout> rollouts;

        /// <summary>
        /// Initializes a new MaxForge project.
        /// </summary>
        public MAXForgeProject()
        {
            this.id = Guid.NewGuid();

            this.name = "MyUtility";
            this.description = string.Empty;
            this.author = string.Empty;
            this.version = "1.0.0";

            this.projectDirectory = string.Empty;
            this.projectFileName = string.Empty;

            this.createdDate = DateTime.UtcNow;
            this.modifiedDate = this.createdDate;

            this.globalDeclarations = string.Empty;

            this.generateHeader = true;
            this.generateComments = true;
            this.generateCreateDialog = true;
            this.generateMacroScript = false;

            this.macroScriptCategory = "MaxForge";
            this.macroScriptTooltip = string.Empty;
            this.macroScriptButtonText = string.Empty;

            this.rollouts = new List<MAXForgeRollout>();
        }

        /// <summary>
        /// Unique internal project identifier.
        /// </summary>
        [Browsable(false)]
        public Guid Id
        {
            get { return this.id; }
            set { this.id = value; }
        }

        /// <summary>
        /// Project display name.
        /// </summary>
        [Category("Identity")]
        [DisplayName("(Name)")]
        public string Name
        {
            get { return this.name; }
            set
            {
                if (!MAXForgeControlDefinition.IsValidIdentifier(value))
                {
                    throw new ArgumentException(
                        "The project name must be a valid identifier.",
                        "value");
                }

                this.name = value;
            }
        }

        /// <summary>
        /// Description of the project.
        /// </summary>
        [Category("Information")]
        public string Description
        {
            get { return this.description; }
            set { this.description = value ?? string.Empty; }
        }

        /// <summary>
        /// Project author.
        /// </summary>
        [Category("Information")]
        public string Author
        {
            get { return this.author; }
            set { this.author = value ?? string.Empty; }
        }

        /// <summary>
        /// Project version string.
        /// </summary>
        [Category("Information")]
        public string Version
        {
            get { return this.version; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException(
                        "A project version must be specified.",
                        "value");
                }

                this.version = value;
            }
        }

        /// <summary>
        /// Directory containing the MaxForge project.
        /// </summary>
        [Category("Project")]
        [DisplayName("Project Directory")]
        public string ProjectDirectory
        {
            get { return this.projectDirectory; }
            set { this.projectDirectory = value ?? string.Empty; }
        }

        /// <summary>
        /// Project file name, including its extension.
        /// </summary>
        [Category("Project")]
        [DisplayName("Project File")]
        public string ProjectFileName
        {
            get { return this.projectFileName; }
            set { this.projectFileName = value ?? string.Empty; }
        }

        /// <summary>
        /// Date the project was originally created (UTC).
        /// </summary>
        [Category("Information")]
        [DisplayName("Created (UTC)")]
        [ReadOnly(true)]
        public DateTime CreatedDate
        {
            get { return this.createdDate; }
            set { this.createdDate = value; }
        }

        /// <summary>
        /// Date the project was last modified (UTC).
        /// </summary>
        [Category("Information")]
        [DisplayName("Modified (UTC)")]
        [ReadOnly(true)]
        public DateTime ModifiedDate
        {
            get { return this.modifiedDate; }
            set { this.modifiedDate = value; }
        }

        /// <summary>
        /// Additional MAXScript declarations written outside
        /// the individual rollout declarations.
        /// </summary>
        [Browsable(false)]
        public string GlobalDeclarations
        {
            get { return this.globalDeclarations; }
            set { this.globalDeclarations = value ?? string.Empty; }
        }

        /// <summary>Null for visual projects; otherwise the authoritative, unmodified editor document.</summary>
        [Browsable(false)]
        public string SourceDocument
        {
            get { return Sources.ActiveFile == null ? sourceDocument : Sources.ActiveFile.Text; }
            set { if (Sources.ActiveFile == null) sourceDocument = value; else Sources.ActiveFile.Text = value ?? String.Empty; }
        }
        private string sourceDocument;
        private ProjectSources sources = new ProjectSources();
        [Browsable(false)]
        public ProjectSources Sources { get { return sources; } }
        public void RestoreSources(ProjectSources value)
        {
            if (value == null) throw new ArgumentNullException("value");
            sources = value;
        }

        /// <summary>
        /// Include project information in the generated script.
        /// </summary>
        [Category("Generation")]
        [DisplayName("Generate Header")]
        public bool GenerateHeader
        {
            get { return this.generateHeader; }
            set { this.generateHeader = value; }
        }

        /// <summary>
        /// Include explanatory comments in generated MAXScript.
        /// </summary>
        [Category("Generation")]
        [DisplayName("Generate Comments")]
        public bool GenerateComments
        {
            get { return this.generateComments; }
            set { this.generateComments = value; }
        }

        /// <summary>
        /// Generate a createDialog statement for the
        /// project's primary rollout.
        /// </summary>
        [Category("Generation")]
        [DisplayName("Generate createDialog")]
        public bool GenerateCreateDialog
        {
            get { return this.generateCreateDialog; }
            set { this.generateCreateDialog = value; }
        }

        /// <summary>
        /// Generate a MAXScript macroscript wrapper.
        /// </summary>
        [Category("Generation")]
        [DisplayName("Generate MacroScript")]
        public bool GenerateMacroScript
        {
            get { return this.generateMacroScript; }
            set { this.generateMacroScript = value; }
        }

        /// <summary>
        /// Category used by the generated macroscript.
        /// </summary>
        [Category("MacroScript")]
        [DisplayName("Category")]
        public string MacroScriptCategory
        {
            get { return this.macroScriptCategory; }
            set { this.macroScriptCategory = value ?? string.Empty; }
        }

        /// <summary>
        /// Tooltip used by the generated macroscript.
        /// </summary>
        [Category("MacroScript")]
        [DisplayName("Tooltip")]
        public string MacroScriptTooltip
        {
            get { return this.macroScriptTooltip; }
            set { this.macroScriptTooltip = value ?? string.Empty; }
        }

        /// <summary>
        /// Button text used by the generated macroscript.
        /// </summary>
        [Category("MacroScript")]
        [DisplayName("Button Text")]
        public string MacroScriptButtonText
        {
            get { return this.macroScriptButtonText; }
            set { this.macroScriptButtonText = value ?? string.Empty; }
        }

        /// <summary>
        /// Gets the rollouts belonging to the project.
        /// </summary>
        [Browsable(false)]
        public ReadOnlyCollection<MAXForgeRollout> Rollouts
        {
            get
            {
                return this.rollouts.AsReadOnly();
            }
        }

        /// <summary>
        /// Adds a rollout to the project.
        /// </summary>
        public void AddRollout(MAXForgeRollout rollout)
        {
            if (rollout == null)
            {
                throw new ArgumentNullException("rollout");
            }

            if (FindRollout(rollout.Name, rollout.SourceOwner) != null)
            {
                throw new InvalidOperationException(
                    "A rollout named '" +
                    rollout.Name +
                    "' already exists in this project.");
            }

            if (FindRollout(rollout.Id) != null)
            {
                throw new InvalidOperationException(
                    "A rollout with the same internal identifier already exists.");
            }

            this.rollouts.Add(rollout);

            Touch();
        }

        /// <summary>
        /// Removes a rollout by its internal identifier.
        /// </summary>
        public bool RemoveRollout(Guid rolloutId)
        {
            MAXForgeRollout rollout = FindRollout(rolloutId);

            if (rollout == null)
            {
                return false;
            }

            bool removed = this.rollouts.Remove(rollout);

            if (removed)
            {
                Touch();
            }

            return removed;
        }

        /// <summary>
        /// Removes a rollout by its MAXScript name.
        /// </summary>
        public bool RemoveRollout(string rolloutName)
        {
            MAXForgeRollout rollout = FindRollout(rolloutName);

            if (rollout == null)
            {
                return false;
            }

            bool removed = this.rollouts.Remove(rollout);

            if (removed)
            {
                Touch();
            }

            return removed;
        }

        /// <summary>
        /// Finds a rollout by its MAXScript name.
        /// </summary>
        public MAXForgeRollout FindRollout(string rolloutName)
        {
            if (string.IsNullOrEmpty(rolloutName))
            {
                return null;
            }

            foreach (MAXForgeRollout rollout in this.rollouts)
            {
                if (string.Equals(
                    rollout.Name,
                    rolloutName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return rollout;
                }
            }

            return null;
        }

        /// <summary>
        /// Finds a rollout by its internal identifier.
        /// </summary>
        public MAXForgeRollout FindRollout(Guid rolloutId)
        {
            foreach (MAXForgeRollout rollout in this.rollouts)
            {
                if (rollout.Id == rolloutId)
                {
                    return rollout;
                }
            }

            return null;
        }

        public MAXForgeRollout FindRollout(string rolloutName, string owner)
        {
            foreach (MAXForgeRollout rollout in rollouts)
                if (String.Equals(rollout.Name, rolloutName, StringComparison.OrdinalIgnoreCase) &&
                    String.Equals(rollout.SourceOwner ?? String.Empty, owner ?? String.Empty, StringComparison.OrdinalIgnoreCase)) return rollout;
            return null;
        }

        /// <summary>
        /// Generates an available rollout name.
        /// </summary>
        public string GenerateUniqueRolloutName(string baseName)
        {
            if (!MAXForgeControlDefinition.IsValidIdentifier(baseName))
            {
                throw new ArgumentException(
                    "A valid rollout base name is required.",
                    "baseName");
            }

            int index = 1;
            string candidate = baseName;

            while (FindRollout(candidate) != null)
            {
                candidate = baseName + index.ToString();
                index++;
            }

            return candidate;
        }

        /// <summary>
        /// Renames a rollout while enforcing unique names.
        /// </summary>
        public void RenameRollout(
            Guid rolloutId,
            string newName)
        {
            if (!MAXForgeControlDefinition.IsValidIdentifier(newName))
            {
                throw new ArgumentException(
                    "The rollout name is invalid.",
                    "newName");
            }

            MAXForgeRollout rollout = FindRollout(rolloutId);

            if (rollout == null)
            {
                throw new InvalidOperationException(
                    "The specified rollout does not exist.");
            }

            MAXForgeRollout existing = FindRollout(newName, rollout.SourceOwner);

            if (existing != null && existing.Id != rolloutId)
            {
                throw new InvalidOperationException(
                    "A rollout with the specified name already exists.");
            }

            rollout.Name = newName;

            Touch();
        }

        /// <summary>
        /// Duplicates an existing rollout.
        /// </summary>
        public MAXForgeRollout DuplicateRollout(Guid rolloutId)
        {
            MAXForgeRollout source = FindRollout(rolloutId);

            if (source == null)
            {
                throw new InvalidOperationException(
                    "The specified rollout does not exist.");
            }

            MAXForgeRollout copy = source.Clone();

            copy.Name = GenerateUniqueRolloutName(
                source.Name + "Copy");

            AddRollout(copy);

            return copy;
        }

        /// <summary>
        /// Removes all rollouts from the project.
        /// </summary>
        public void ClearRollouts()
        {
            if (this.rollouts.Count == 0)
            {
                return;
            }

            this.rollouts.Clear();

            Touch();
        }

        /// <summary>
        /// Gets the primary rollout used by createDialog.
        /// For now, this is the first rollout in the project.
        /// </summary>
        [Browsable(false)]
        public MAXForgeRollout PrimaryRollout
        {
            get
            {
                if (this.rollouts.Count == 0)
                {
                    return null;
                }

                return this.rollouts[0];
            }
        }

        /// <summary>
        /// Updates the project's last modified timestamp.
        /// </summary>
        public void Touch()
        {
            this.modifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Creates a deep copy of the entire project.
        /// </summary>
        public MAXForgeProject Clone()
        {
            MAXForgeProject copy = new MAXForgeProject();

            copy.id = Guid.NewGuid();

            copy.name = this.name;
            copy.description = this.description;
            copy.author = this.author;
            copy.version = this.version;

            copy.projectDirectory = this.projectDirectory;
            copy.projectFileName = this.projectFileName;

            copy.createdDate = DateTime.UtcNow;
            copy.modifiedDate = copy.createdDate;

            copy.globalDeclarations = this.globalDeclarations;
            copy.SourceDocument = this.SourceDocument;
            copy.sources = this.sources.Clone();

            copy.generateHeader = this.generateHeader;
            copy.generateComments = this.generateComments;
            copy.generateCreateDialog = this.generateCreateDialog;
            copy.generateMacroScript = this.generateMacroScript;

            copy.macroScriptCategory = this.macroScriptCategory;
            copy.macroScriptTooltip = this.macroScriptTooltip;
            copy.macroScriptButtonText = this.macroScriptButtonText;

            foreach (MAXForgeRollout rollout in this.rollouts)
            {
                copy.rollouts.Add(rollout.Clone());
            }

            return copy;
        }

        /// <summary>
        /// Returns the project display name.
        /// </summary>
        public override string ToString()
        {
            return this.name;
        }
    }
}
