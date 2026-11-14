
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace MAXForge.Core
{
    /// <summary>
    /// Represents a single MAXScript control within a rollout.
    /// This class contains data only and has no dependency
    /// on Windows Forms or the MAXScript compiler.
    /// </summary>
    [Serializable]
    public class MAXForgeControlDefinition
    {
        private Guid id;
        private string name;
        private string controlType;
        private string text;
        private int x;
        private int y;
        private int width;
        private int height;
        private bool enabled;
        private bool visible;
        private int tabOrder;

        private Dictionary<string, string> properties;
        private Dictionary<string, string> eventHandlers;

        /// <summary>
        /// Initializes a new control definition.
        /// </summary>
        public MAXForgeControlDefinition()
        {
            this.id = Guid.NewGuid();
            this.name = "control1";
            this.controlType = "button";
            this.text = "Button";

            this.x = 10;
            this.y = 10;
            this.width = 120;
            this.height = 26;

            this.enabled = true;
            this.visible = true;
            this.tabOrder = 0;

            this.properties =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase);

            this.eventHandlers =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Unique internal identifier for this control.
        /// </summary>
        [Browsable(false)]
        public Guid Id
        {
            get { return this.id; }
            set { this.id = value; }
        }

        /// <summary>
        /// MAXScript identifier used to reference the control.
        /// </summary>
        [Category("Identity")]
        [DisplayName("(Name)")]
        [Description("The MAXScript identifier for this control.")]
        public string Name
        {
            get { return this.name; }
            set
            {
                if (!IsValidIdentifier(value))
                {
                    throw new ArgumentException(
                        "The control name must be a valid MAXScript identifier.",
                        "value");
                }

                this.name = value;
            }
        }

        /// <summary>
        /// Native MAXScript control type.
        /// </summary>
        [Category("Identity")]
        [DisplayName("Control Type")]
        [ReadOnly(true)]
        public string ControlType
        {
            get { return this.controlType; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException(
                        "A control type must be specified.",
                        "value");
                }

                this.controlType = value;
            }
        }

        /// <summary>
        /// Displayed caption or label for the control.
        /// </summary>
        [Category("Appearance")]
        [DisplayName("Text")]
        public string Text
        {
            get { return this.text; }
            set { this.text = value ?? string.Empty; }
        }

        public const string DefaultRadioLabels = "#(\"Option 1\", \"Option 2\")";

        [Category("Appearance"), DisplayName("Preview text"), ReadOnly(true)]
        [Description("Statically resolved text assigned by the rollout open handler. Preview only; the authored Text and handler remain unchanged.")]
        public string PreviewText { get; set; }

        [Category("Images"), DisplayName("Images expression")]
        [Description("MAXScript images: array, including image, mask, image count and state indices. Expressions are preserved; edit variables in source.")]
        public string Images
        {
            get { return GetProperty("images") ?? String.Empty; }
            set
            {
                string type = ControlType.ToLowerInvariant();
                if (type != "button" && type != "checkbutton" && type != "mapbutton" && type != "materialbutton")
                    throw new ArgumentException("The images parameter is supported by button, checkbutton, mapbutton and materialbutton controls.");
                SetProperty("images", value);
            }
        }

        [Category("Images"), DisplayName("File name expression")]
        [Description("MAXScript fileName: expression for a bitmap control. Use a quoted filename or an existing source variable.")]
        public string ImageFileName
        {
            get { return GetProperty("fileName") ?? String.Empty; }
            set
            {
                if (!String.Equals(ControlType, "bitmap", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("The fileName image parameter belongs to bitmap controls.");
                SetProperty("fileName", value);
            }
        }

        [Category("Images"), DisplayName("Resolved image"), ReadOnly(true)]
        [Description("Packaged image path used by the static preview. Not written into MAXScript.")]
        public string PreviewImagePath { get; set; }

        [Category("Images"), DisplayName("Resolved mask"), ReadOnly(true)]
        public string PreviewMaskPath { get; set; }

        [Category("Images"), DisplayName("Preview status"), ReadOnly(true)]
        public string ImagePreviewStatus { get; set; }

        [Category("Control Parameters")]
        [Description("RadioButtons labels as a MAXScript string array, for example #(\"Small\", \"Large\"). Computed expressions are preserved.")]
        public string Labels
        {
            get { return GetProperty("labels") ?? String.Empty; }
            set { SetProperty("labels", value); }
        }

        [Category("Control Parameters")]
        [Description("List control items as a MAXScript string array. Empty means the runtime default.")]
        public string Items
        {
            get { return GetProperty("items") ?? String.Empty; }
            set { SetProperty("items", value); }
        }

        [Category("Layout")]
        [DisplayName("Left")]
        public int X
        {
            get { return this.x; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "The X coordinate cannot be negative.");
                }

                this.x = value;
            }
        }

        [Category("Layout")]
        [DisplayName("Top")]
        public int Y
        {
            get { return this.y; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "The Y coordinate cannot be negative.");
                }

                this.y = value;
            }
        }

        [Category("Layout")]
        [DisplayName("Width")]
        public int Width
        {
            get { return this.width; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Width cannot be negative.");
                }

                this.width = value;
            }
        }

        [Category("Layout")]
        [DisplayName("Height")]
        [Description("MAXScript creation height: rows for listbox/combobox/multilistbox/dropdownlist, pixels for other controls. Dropdown height controls its opened list.")]
        public int Height
        {
            get { return this.height; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Height cannot be negative.");
                }

                this.height = value;
            }
        }

        /// <summary>
        /// Determines whether the control is enabled.
        /// </summary>
        [Category("Behaviour")]
        public bool Enabled
        {
            get { return this.enabled; }
            set { this.enabled = value; }
        }

        /// <summary>
        /// Determines whether the control is initially visible.
        /// </summary>
        [Category("Behaviour")]
        public bool Visible
        {
            get { return this.visible; }
            set { this.visible = value; }
        }

        /// <summary>
        /// Ordering index used by the designer.
        /// </summary>
        [Category("Layout")]
        [DisplayName("Tab Order")]
        public int TabOrder
        {
            get { return this.tabOrder; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Tab order cannot be negative.");
                }

                this.tabOrder = value;
            }
        }

        /// <summary>
        /// Additional MAXScript properties, stored as
        /// property-name and expression pairs.
        ///
        /// Example:
        /// "range" -> "[0,100,50]"
        /// "type"  -> "#integer"
        /// </summary>
        [Browsable(false)]
        public Dictionary<string, string> Properties
        {
            get { return this.properties; }
            set
            {
                this.properties = value ??
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// MAXScript event handlers associated with this control.
        ///
        /// Example:
        /// "pressed" -> "messageBox \"Hello\""
        /// </summary>
        [Browsable(false)]
        public Dictionary<string, string> EventHandlers
        {
            get { return this.eventHandlers; }
            set
            {
                this.eventHandlers = value ??
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Assigns or updates a MAXScript property.
        /// The expression is stored without modification.
        /// </summary>
        public void SetProperty(
            string propertyName,
            string expression)
        {
            ValidateMemberName(propertyName);

            this.properties[propertyName] =
                expression ?? string.Empty;
        }

        /// <summary>
        /// Retrieves a MAXScript property expression.
        /// </summary>
        public string GetProperty(string propertyName)
        {
            ValidateMemberName(propertyName);

            string expression;

            if (this.properties.TryGetValue(
                propertyName,
                out expression))
            {
                return expression;
            }

            return null;
        }

        /// <summary>
        /// Removes a MAXScript property.
        /// </summary>
        public bool RemoveProperty(string propertyName)
        {
            ValidateMemberName(propertyName);

            return this.properties.Remove(propertyName);
        }

        /// <summary>
        /// Assigns or updates a MAXScript event handler.
        /// </summary>
        public void SetEventHandler(
            string eventName,
            string script)
        {
            ValidateMemberName(eventName);

            this.eventHandlers[eventName] =
                script ?? string.Empty;
        }

        /// <summary>
        /// Retrieves an event handler script.
        /// </summary>
        public string GetEventHandler(string eventName)
        {
            ValidateMemberName(eventName);

            string script;

            if (this.eventHandlers.TryGetValue(
                eventName,
                out script))
            {
                return script;
            }

            return null;
        }

        /// <summary>
        /// Removes an event handler.
        /// </summary>
        public bool RemoveEventHandler(string eventName)
        {
            ValidateMemberName(eventName);

            return this.eventHandlers.Remove(eventName);
        }

        /// <summary>
        /// Creates an independent copy of the control.
        /// The copy receives a new unique identifier.
        /// </summary>
        public MAXForgeControlDefinition Clone()
        {
            MAXForgeControlDefinition copy =
                new MAXForgeControlDefinition();

            copy.id = Guid.NewGuid();
            copy.name = this.name;
            copy.controlType = this.controlType;
            copy.text = this.text;

            copy.x = this.x;
            copy.y = this.y;
            copy.width = this.width;
            copy.height = this.height;

            copy.enabled = this.enabled;
            copy.visible = this.visible;
            copy.tabOrder = this.tabOrder;

            copy.properties =
                new Dictionary<string, string>(
                    this.properties,
                    StringComparer.OrdinalIgnoreCase);

            copy.eventHandlers =
                new Dictionary<string, string>(
                    this.eventHandlers,
                    StringComparer.OrdinalIgnoreCase);

            return copy;
        }

        /// <summary>
        /// Determines whether a name is suitable as a
        /// MAXScript identifier.
        /// </summary>
        public static bool IsValidIdentifier(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            return Regex.IsMatch(
                value,
                @"^[A-Za-z_][A-Za-z0-9_]*$");
        }

        private static void ValidateMemberName(string name)
        {
            if (!IsValidIdentifier(name))
            {
                throw new ArgumentException(
                    "A valid MAXScript member name is required.",
                    "name");
            }
        }

        public override string ToString()
        {
            return string.Format(
                "{0} ({1})",
                this.name,
                this.controlType);
        }





    }
}
