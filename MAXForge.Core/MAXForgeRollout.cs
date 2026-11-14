
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MAXForge.Core
{
    /// <summary>
    /// Represents a MAXScript rollout containing a collection
    /// of controls and associated script declarations.
    /// </summary>
    [Serializable]
    public class MAXForgeRollout
    {
        private Guid id;
        private string name;
        private string title;

        private int width;
        private int height;

        private bool enabled;
        private bool visible;

        private string declarations;
        private string openHandler;
        private string closeHandler;

        private List<MAXForgeControlDefinition> controls;

        [Browsable(false)]
        public string SourceOwner { get; set; }
        [Category("Identity"), ReadOnly(true)]
        public string QualifiedName { get { return String.IsNullOrEmpty(SourceOwner) ? Name : SourceOwner + "/" + Name; } }

        /// <summary>
        /// Initializes a new rollout with default settings.
        /// </summary>
        public MAXForgeRollout()
        {
            this.id = Guid.NewGuid();

            this.name = "MainRollout";
            this.title = "My Utility";

            this.width = 300;
            this.height = 200;

            this.enabled = true;
            this.visible = true;

            this.declarations = string.Empty;
            this.openHandler = string.Empty;
            this.closeHandler = string.Empty;

            this.controls = new List<MAXForgeControlDefinition>();
        }

        /// <summary>
        /// Unique internal identifier for the rollout.
        /// </summary>
        [Browsable(false)]
        public Guid Id
        {
            get { return this.id; }
            set { this.id = value; }
        }

        /// <summary>
        /// MAXScript identifier used when declaring the rollout.
        /// </summary>
        [Category("Identity")]
        [DisplayName("(Name)")]
        [Description("The MAXScript identifier of this rollout.")]
        public string Name
        {
            get { return this.name; }
            set
            {
                if (!MAXForgeControlDefinition.IsValidIdentifier(value))
                {
                    throw new ArgumentException(
                        "The rollout name must be a valid MAXScript identifier.",
                        "value");
                }

                this.name = value;
            }
        }

        /// <summary>
        /// Caption displayed in the rollout title bar.
        /// </summary>
        [Category("Appearance")]
        [DisplayName("Title")]
        public string Title
        {
            get { return this.title; }
            set { this.title = value ?? string.Empty; }
        }

        /// <summary>
        /// Width of the rollout in pixels.
        /// </summary>
        [Category("Layout")]
        [DisplayName("Width")]
        public int Width
        {
            get { return this.width; }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Rollout width must be greater than zero.");
                }

                this.width = value;
            }
        }

        /// <summary>
        /// Height of the rollout in pixels.
        /// </summary>
        [Category("Layout")]
        [DisplayName("Height")]
        public int Height
        {
            get { return this.height; }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Rollout height must be greater than zero.");
                }

                this.height = value;
            }
        }

        /// <summary>
        /// Indicates whether the rollout is enabled.
        /// </summary>
        [Category("Behaviour")]
        public bool Enabled
        {
            get { return this.enabled; }
            set { this.enabled = value; }
        }

        /// <summary>
        /// Indicates whether the rollout should initially be shown.
        /// </summary>
        [Category("Behaviour")]
        public bool Visible
        {
            get { return this.visible; }
            set { this.visible = value; }
        }

        /// <summary>
        /// Additional MAXScript declarations placed inside
        /// the rollout before its control declarations.
        /// </summary>
        [Browsable(false)]
        public string Declarations
        {
            get { return this.declarations; }
            set { this.declarations = value ?? string.Empty; }
        }

        /// <summary>
        /// MAXScript code executed when the rollout opens.
        /// </summary>
        [Browsable(false)]
        public string OpenHandler
        {
            get { return this.openHandler; }
            set { this.openHandler = value ?? string.Empty; }
        }

        /// <summary>
        /// MAXScript code executed when the rollout closes.
        /// </summary>
        [Browsable(false)]
        public string CloseHandler
        {
            get { return this.closeHandler; }
            set { this.closeHandler = value ?? string.Empty; }
        }

        /// <summary>
        /// Gets the controls belonging to this rollout.
        /// </summary>
        [Browsable(false)]
        public ReadOnlyCollection<MAXForgeControlDefinition> Controls
        {
            get
            {
                return this.controls.AsReadOnly();
            }
        }

        /// <summary>
        /// Adds a control to the rollout.
        /// Control names and identifiers must be unique.
        /// </summary>
        public void AddControl(MAXForgeControlDefinition control)
        {
            if (control == null)
            {
                throw new ArgumentNullException("control");
            }

            if (FindControl(control.Name) != null)
            {
                throw new InvalidOperationException(
                    "A control with the name '" +
                    control.Name +
                    "' already exists in this rollout.");
            }

            if (FindControl(control.Id) != null)
            {
                throw new InvalidOperationException(
                    "A control with the same internal identifier already exists.");
            }

            this.controls.Add(control);
        }

        /// <summary>
        /// Removes a control by its internal identifier.
        /// </summary>
        public bool RemoveControl(Guid controlId)
        {
            MAXForgeControlDefinition control = FindControl(controlId);

            if (control == null)
            {
                return false;
            }

            return this.controls.Remove(control);
        }

        /// <summary>
        /// Removes a control by its MAXScript name.
        /// </summary>
        public bool RemoveControl(string controlName)
        {
            MAXForgeControlDefinition control = FindControl(controlName);

            if (control == null)
            {
                return false;
            }

            return this.controls.Remove(control);
        }

        /// <summary>
        /// Finds a control by its MAXScript name.
        /// </summary>
        public MAXForgeControlDefinition FindControl(string controlName)
        {
            if (string.IsNullOrEmpty(controlName))
            {
                return null;
            }

            foreach (MAXForgeControlDefinition control in this.controls)
            {
                if (string.Equals(
                    control.Name,
                    controlName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return control;
                }
            }

            return null;
        }

        /// <summary>
        /// Finds a control by its internal identifier.
        /// </summary>
        public MAXForgeControlDefinition FindControl(Guid controlId)
        {
            foreach (MAXForgeControlDefinition control in this.controls)
            {
                if (control.Id == controlId)
                {
                    return control;
                }
            }

            return null;
        }

        /// <summary>
        /// Generates an available name for a new control.
        /// </summary>
        public string GenerateUniqueControlName(string baseName)
        {
            if (!MAXForgeControlDefinition.IsValidIdentifier(baseName))
            {
                throw new ArgumentException(
                    "A valid base name is required.",
                    "baseName");
            }

            int index = 1;
            string candidate = baseName;

            while (FindControl(candidate) != null)
            {
                candidate = baseName + index.ToString();
                index++;
            }

            return candidate;
        }

        /// <summary>
        /// Changes the name of an existing control while
        /// preserving unique names within the rollout.
        /// </summary>
        public void RenameControl(
            Guid controlId,
            string newName)
        {
            if (!MAXForgeControlDefinition.IsValidIdentifier(newName))
            {
                throw new ArgumentException(
                    "The new control name is invalid.",
                    "newName");
            }

            MAXForgeControlDefinition control = FindControl(controlId);

            if (control == null)
            {
                throw new InvalidOperationException(
                    "The specified control does not exist.");
            }

            MAXForgeControlDefinition existing = FindControl(newName);

            if (existing != null && existing.Id != controlId)
            {
                throw new InvalidOperationException(
                    "A control with the specified name already exists.");
            }

            control.Name = newName;
        }

        /// <summary>
        /// Removes all controls from the rollout.
        /// </summary>
        public void ClearControls()
        {
            this.controls.Clear();
        }

        /// <summary>
        /// Creates a deep copy of this rollout.
        /// All controls receive new internal identifiers.
        /// </summary>
        public MAXForgeRollout Clone()
        {
            MAXForgeRollout copy = new MAXForgeRollout();

            copy.id = Guid.NewGuid();
            copy.name = this.name;
            copy.SourceOwner = this.SourceOwner;
            copy.title = this.title;

            copy.width = this.width;
            copy.height = this.height;

            copy.enabled = this.enabled;
            copy.visible = this.visible;

            copy.declarations = this.declarations;
            copy.openHandler = this.openHandler;
            copy.closeHandler = this.closeHandler;

            foreach (MAXForgeControlDefinition control in this.controls)
            {
                copy.controls.Add(control.Clone());
            }

            return copy;
        }

        /// <summary>
        /// Returns the rollout name and title.
        /// </summary>
        public override string ToString()
        {
            return string.Format(
                "{0} - {1}",
                this.name,
                this.title);
        }
    }
}
