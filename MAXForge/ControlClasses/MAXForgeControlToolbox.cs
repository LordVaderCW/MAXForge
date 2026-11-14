
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MAXForge.Designer
{
    /// <summary>
    /// Provides the catalogue of supported MAXScript rollout controls.
    /// </summary>
    public sealed class MAXForgeControlToolbox
    {
        private readonly List<ToolboxItemDefinition> items;

        /// <summary>
        /// Initializes the standard MAXScript control catalogue.
        /// </summary>
        public MAXForgeControlToolbox()
        {
            this.items = new List<ToolboxItemDefinition>();

            RegisterStandardControls();
        }

        /// <summary>
        /// Returns a read-only collection of registered controls.
        /// </summary>
        public ReadOnlyCollection<ToolboxItemDefinition> Items
        {
            get
            {
                return this.items.AsReadOnly();
            }
        }

        /// <summary>
        /// Registers a control in the toolbox.
        /// </summary>
        public void Register(ToolboxItemDefinition item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            if (string.IsNullOrEmpty(item.TypeName))
            {
                throw new ArgumentException(
                    "The control type name cannot be empty.",
                    "item");
            }

            if (FindByType(item.TypeName) != null)
            {
                throw new InvalidOperationException(
                    "The control type is already registered: " +
                    item.TypeName);
            }

            this.items.Add(item);
        }

        /// <summary>
        /// Finds a control by its MAXScript type name.
        /// </summary>
        public ToolboxItemDefinition FindByType(string typeName)
        {
            if (string.IsNullOrEmpty(typeName))
            {
                return null;
            }

            foreach (ToolboxItemDefinition item in this.items)
            {
                if (string.Equals(
                    item.TypeName,
                    typeName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            return null;
        }

        /// <summary>
        /// Returns all controls belonging to a category.
        /// </summary>
        public List<ToolboxItemDefinition> GetByCategory(
            string category)
        {
            List<ToolboxItemDefinition> result =
                new List<ToolboxItemDefinition>();

            foreach (ToolboxItemDefinition item in this.items)
            {
                if (string.Equals(
                    item.Category,
                    category,
                    StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns the registered toolbox categories.
        /// </summary>
        public List<string> GetCategories()
        {
            List<string> categories = new List<string>();

            foreach (ToolboxItemDefinition item in this.items)
            {
                if (!categories.Contains(item.Category))
                {
                    categories.Add(item.Category);
                }
            }

            return categories;
        }

        /// <summary>
        /// Creates a default MAXScript declaration for a control.
        /// </summary>
        public string CreateDefaultDeclaration(
            string typeName,
            string controlName)
        {
            ToolboxItemDefinition item = FindByType(typeName);

            if (item == null)
            {
                throw new ArgumentException(
                    "Unknown MAXScript control type.",
                    "typeName");
            }

            if (string.IsNullOrEmpty(controlName))
            {
                throw new ArgumentException(
                    "A control name must be supplied.",
                    "controlName");
            }

            return string.Format(
                "{0} {1} \"{2}\" width:{3} height:{4}",
                item.TypeName,
                controlName,
                EscapeMaxScriptString(item.DefaultText),
                item.DefaultWidth,
                item.DefaultHeight) + (String.Equals(typeName, "radiobuttons", StringComparison.OrdinalIgnoreCase)
                    ? " labels:" + MAXForge.Core.MAXForgeControlDefinition.DefaultRadioLabels : String.Empty);
        }

        /// <summary>
        /// Escapes text for use inside MAXScript string literals.
        /// </summary>
        private static string EscapeMaxScriptString(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return value.Replace("\\", "\\\\")
                        .Replace("\"", "\\\"");
        }

        /// <summary>
        /// Registers the built-in MAXScript rollout controls.
        /// </summary>
        private void RegisterStandardControls()
        {
            Register(new ToolboxItemDefinition(
                "button",
                "Button",
                "Basic Controls",
                120,
                26,
                "Button"));

            Register(new ToolboxItemDefinition(
                "label",
                "Label",
                "Basic Controls",
                120,
                18,
                "Label"));

            Register(new ToolboxItemDefinition(
                "checkbox",
                "CheckBox",
                "Basic Controls",
                120,
                20,
                "CheckBox"));

            Register(new ToolboxItemDefinition(
                "radiobuttons",
                "Radio Buttons",
                "Basic Controls",
                150,
                60,
                "Options"));

            Register(new ToolboxItemDefinition(
                "edittext",
                "Edit Text",
                "Input Controls",
                160,
                22,
                ""));

            Register(new ToolboxItemDefinition(
                "spinner",
                "Spinner",
                "Input Controls",
                140,
                22,
                "Value"));

            Register(new ToolboxItemDefinition(
                "slider",
                "Slider",
                "Input Controls",
                160,
                24,
                "Value"));

            Register(new ToolboxItemDefinition(
                "dropdownlist",
                "Dropdown List",
                "Input Controls",
                160,
                5,
                ""));

            Register(new ToolboxItemDefinition(
                "combobox",
                "ComboBox",
                "Input Controls",
                160,
                5,
                ""));

            Register(new ToolboxItemDefinition(
                "listbox",
                "ListBox",
                "Input Controls",
                160,
                5,
                ""));

            Register(new ToolboxItemDefinition(
                "multilistbox",
                "Multi ListBox",
                "Input Controls",
                160,
                5,
                ""));

            Register(new ToolboxItemDefinition(
                "groupbox",
                "GroupBox",
                "Layout Controls",
                220,
                120,
                "Group"));

            Register(new ToolboxItemDefinition(
                "pickbutton",
                "Pick Button",
                "Scene Controls",
                120,
                26,
                "Pick Object"));

            Register(new ToolboxItemDefinition(
                "materialbutton",
                "Material Button",
                "Scene Controls",
                120,
                26,
                "Material"));

            Register(new ToolboxItemDefinition(
                "colorpicker",
                "Color Picker",
                "Scene Controls",
                160,
                24,
                "Colour"));

            Register(new ToolboxItemDefinition(
                "mapbutton",
                "Map Button",
                "Scene Controls",
                120,
                26,
                "Map"));

            Register(new ToolboxItemDefinition(
                "progressbar",
                "Progress Bar",
                "Display Controls",
                180,
                18,
                ""));

            Register(new ToolboxItemDefinition(
                "timer",
                "Timer",
                "Non-Visual Controls",
                0,
                0,
                ""));

            Register(new ToolboxItemDefinition(
                "dotNetControl",
                ".NET Control",
                "Advanced Controls",
                160,
                24,
                ""));
        }
    }

    /// <summary>
    /// Describes a control available in the MAXScript toolbox.
    /// </summary>
    public sealed class ToolboxItemDefinition
    {
        private readonly string typeName;
        private readonly string displayName;
        private readonly string category;
        private readonly int defaultWidth;
        private readonly int defaultHeight;
        private readonly string defaultText;

        public ToolboxItemDefinition(
            string typeName,
            string displayName,
            string category,
            int defaultWidth,
            int defaultHeight,
            string defaultText)
        {
            if (string.IsNullOrEmpty(typeName))
            {
                throw new ArgumentException(
                    "Type name cannot be empty.",
                    "typeName");
            }

            if (string.IsNullOrEmpty(displayName))
            {
                throw new ArgumentException(
                    "Display name cannot be empty.",
                    "displayName");
            }

            if (string.IsNullOrEmpty(category))
            {
                throw new ArgumentException(
                    "Category cannot be empty.",
                    "category");
            }

            if (defaultWidth < 0 || defaultHeight < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "Default control dimensions cannot be negative.");
            }

            this.typeName = typeName;
            this.displayName = displayName;
            this.category = category;
            this.defaultWidth = defaultWidth;
            this.defaultHeight = defaultHeight;
            this.defaultText = defaultText ?? string.Empty;
        }

        public string TypeName
        {
            get { return this.typeName; }
        }

        public string DisplayName
        {
            get { return this.displayName; }
        }

        public string Category
        {
            get { return this.category; }
        }

        public int DefaultWidth
        {
            get { return this.defaultWidth; }
        }

        public int DefaultHeight
        {
            get { return this.defaultHeight; }
        }

        public string DefaultText
        {
            get { return this.defaultText; }
        }

        public override string ToString()
        {
            return this.displayName;
        }
    }
}
