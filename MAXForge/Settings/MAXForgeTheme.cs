
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge
{
    /// <summary>
    /// Centralized MAXForge interface colour scheme.
    /// Inspired by the classic 3ds Max graphite interface.
    ///
    /// Compatible with Visual Studio 2010,
    /// C# 4.0 and .NET Framework 4.0.
    /// </summary>
    public static class MaxForgeTheme
    {
        #region Colours

        public static readonly Color Background =
            Color.FromArgb(37, 40, 44);

        public static readonly Color Panel =
            Color.FromArgb(48, 52, 58);

        public static readonly Color Toolbar =
            Color.FromArgb(57, 62, 69);

        public static readonly Color Editor =
            Color.FromArgb(32, 35, 40);

        public static readonly Color Border =
            Color.FromArgb(69, 75, 83);

        public static readonly Color Text =
            Color.FromArgb(220, 224, 228);

        public static readonly Color SecondaryText =
            Color.FromArgb(166, 173, 181);

        public static readonly Color Selection =
            Color.FromArgb(71, 127, 169);

        public static readonly Color Hover =
            Color.FromArgb(85, 92, 101);

        public static readonly Color Input =
            Color.FromArgb(43, 47, 53);

        public static readonly Color Canvas =
            Color.FromArgb(65, 69, 75);

        public static readonly Color Rollout =
            Color.FromArgb(67, 71, 77);

        public static readonly Color DisabledText =
            Color.FromArgb(125, 130, 137);

        #endregion

        #region Public Methods

        public static void Apply(Form form)
        {
            if (form == null)
            {
                throw new ArgumentNullException("form");
            }

            form.BackColor = Background;
            form.ForeColor = Text;

            ApplyChildren(form);
        }

        public static void ApplyChildren(Control parent)
        {
            if (parent == null)
            {
                return;
            }

            foreach (Control control in parent.Controls)
            {
                ApplyControl(control);
                ApplyChildren(control);
            }
        }

        public static void ApplyControl(Control control)
        {
            if (control == null)
            {
                return;
            }

            if (control is RichTextBox)
            {
                control.BackColor = Editor;
                control.ForeColor = Text;
            }
            else if (control is TextBox)
            {
                control.BackColor = Input;
                control.ForeColor = Text;
            }
            else if (control is ListBox ||
                     control is TreeView)
            {
                control.BackColor = Panel;
                control.ForeColor = Text;
            }
            else if (control is PropertyGrid)
            {
                PropertyGrid grid = (PropertyGrid)control;

                grid.BackColor = Panel;
                grid.ViewBackColor = Panel;
                grid.ViewForeColor = Text;
                grid.LineColor = Border;
                grid.CategoryForeColor = Text;
                grid.HelpBackColor = Panel;
                grid.HelpForeColor = SecondaryText;
                grid.CommandsBackColor = Panel;
                grid.CommandsForeColor = Text;
            }
            else if (control is Button)
            {
                Button button = (Button)control;

                button.UseVisualStyleBackColor = false;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = Border;

                button.BackColor = Toolbar;
                button.ForeColor = Text;
            }
            else if (control is ComboBox ||
                     control is NumericUpDown)
            {
                control.BackColor = Input;
                control.ForeColor = Text;
            }
            else if (control is TabControl)
            {
                control.BackColor = Panel;
                control.ForeColor = Text;
            }
            else if (control is Panel ||
                     control is GroupBox ||
                     control is SplitContainer)
            {
                control.BackColor = Panel;
                control.ForeColor = Text;
            }
            else if (control is Label ||
                     control is CheckBox ||
                     control is RadioButton)
            {
                control.ForeColor = Text;
            }
        }

        #endregion
    }
}
