
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Central graphite theme manager for MAXForge.
    ///
    /// Applies MAXForgePalette colours to standard WinForms
    /// controls and integrates custom MAXForge controls.
    ///
    /// Compatible with Visual Studio 2010,
    /// C# 4.0 and .NET Framework 4.0.
    /// </summary>
    public static class MAXForgeThemeManager
    {
        #region Fields

        private static readonly MAXForgeToolStripRenderer
            sharedRenderer = new MAXForgeToolStripRenderer();

        private static readonly Dictionary<Control, ControlColors>
            originalColors =
                new Dictionary<Control, ControlColors>();

        private static readonly HashSet<Control>
            monitoredControls =
                new HashSet<Control>();

        private static bool themeEnabled = true;

        #endregion

        #region Properties

        public static bool ThemeEnabled
        {
            get
            {
                return themeEnabled;
            }
            set
            {
                themeEnabled = value;
            }
        }

        public static MAXForgeToolStripRenderer Renderer
        {
            get
            {
                return sharedRenderer;
            }
        }

        #endregion

        #region Public Methods

        public static void Apply(Form form)
        {
            if (form == null || !themeEnabled)
            {
                return;
            }

            ApplyControlRecursive(form);
        }

        public static void Apply(Control control)
        {
            if (control == null || !themeEnabled)
            {
                return;
            }

            ApplyControlRecursive(control);
        }

        public static void Register(Form form)
        {
            if (form == null)
            {
                return;
            }

            Apply(form);
        }

        public static void Restore(Control root)
        {
            if (root == null)
            {
                return;
            }

            RestoreControlRecursive(root);
        }

        public static void Unregister(Control root)
        {
            if (root == null)
            {
                return;
            }

            UnregisterRecursive(root);
        }

        #endregion

        #region Recursive Theme Application

        private static void ApplyControlRecursive(Control control)
        {
            if (control == null || control.IsDisposed)
            {
                return;
            }

            CaptureOriginalColors(control);

            ApplyControlTheme(control);

            MonitorControl(control);

            foreach (Control child in control.Controls)
            {
                ApplyControlRecursive(child);
            }
        }

        private static void ApplyControlTheme(Control control)
        {
            // MAXForge custom controls perform their own
            // painting and obtain their colours directly
            // from MAXForgePalette.
            //
            // ToolStrip and PropertyGrid subclasses are
            // deliberately NOT excluded here.

            if (control is MAXForgeTabControl ||
                control is MAXForgeButton ||
                control is MAXForgeTextBox ||
                control is MAXForgeComboBox ||
                control is MAXForgeNumericUpDown ||
                control is MAXForgeCheckBox ||
                control is MAXForgeRadioButton ||
                control is MAXForgeListBox ||
                control is MAXForgeTreeView ||
                control is MAXForgeGroupBox ||
                control is MAXForgePanel ||
                control is MAXForgeSplitContainer)
            {
                return;
            }

            Form form = control as Form;

            if (form != null)
            {
                form.BackColor =
                    MAXForgePalette.WindowBackground;

                form.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            MenuStrip menuStrip = control as MenuStrip;

            if (menuStrip != null)
            {
                ThemeToolStrip(menuStrip);
                return;
            }

            StatusStrip statusStrip = control as StatusStrip;

            if (statusStrip != null)
            {
                ThemeToolStrip(statusStrip);
                return;
            }

            ToolStrip toolStrip = control as ToolStrip;

            if (toolStrip != null)
            {
                ThemeToolStrip(toolStrip);
                return;
            }

            SplitContainer splitContainer =
                control as SplitContainer;

            if (splitContainer != null)
            {
                splitContainer.BackColor =
                    MAXForgePalette.Splitter;

                splitContainer.Panel1.BackColor =
                    MAXForgePalette.PanelBackground;

                splitContainer.Panel2.BackColor =
                    MAXForgePalette.PanelBackground;

                return;
            }

            TabControl tabControl = control as TabControl;

            if (tabControl != null)
            {
                tabControl.BackColor =
                    MAXForgePalette.WorkspaceBackground;

                tabControl.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            TabPage tabPage = control as TabPage;

            if (tabPage != null)
            {
                // Preserve the explicitly assigned background.
                // Designer, editor and output pages have
                // different palette colours.

                tabPage.UseVisualStyleBackColor = false;

                tabPage.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            PropertyGrid propertyGrid =
                control as PropertyGrid;

            if (propertyGrid != null)
            {
                ThemePropertyGrid(propertyGrid);
                return;
            }

            TextBoxBase textBox =
                control as TextBoxBase;

            if (textBox != null)
            {
                textBox.BackColor =
                    MAXForgePalette.InputBackground;

                textBox.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            ComboBox comboBox = control as ComboBox;

            if (comboBox != null)
            {
                comboBox.BackColor =
                    MAXForgePalette.InputBackground;

                comboBox.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            NumericUpDown numericUpDown =
                control as NumericUpDown;

            if (numericUpDown != null)
            {
                numericUpDown.BackColor =
                    MAXForgePalette.InputBackground;

                numericUpDown.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            Button button = control as Button;

            if (button != null)
            {
                button.BackColor =
                    MAXForgePalette.ButtonBackground;

                button.ForeColor =
                    MAXForgePalette.TextPrimary;

                button.FlatStyle = FlatStyle.Flat;

                button.FlatAppearance.BorderColor =
                    MAXForgePalette.ButtonBorder;

                return;
            }

            CheckBox checkBox = control as CheckBox;

            if (checkBox != null)
            {
                checkBox.BackColor =
                    MAXForgePalette.PanelBackground;

                checkBox.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            RadioButton radioButton =
                control as RadioButton;

            if (radioButton != null)
            {
                radioButton.BackColor =
                    MAXForgePalette.PanelBackground;

                radioButton.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            ListBox listBox = control as ListBox;

            if (listBox != null)
            {
                listBox.BackColor =
                    MAXForgePalette.PanelBackground;

                listBox.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            TreeView treeView = control as TreeView;

            if (treeView != null)
            {
                treeView.BackColor =
                    MAXForgePalette.PanelBackground;

                treeView.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            DataGridView dataGridView =
                control as DataGridView;

            if (dataGridView != null)
            {
                ThemeDataGridView(dataGridView);
                return;
            }

            GroupBox groupBox = control as GroupBox;

            if (groupBox != null)
            {
                groupBox.BackColor =
                    MAXForgePalette.PanelBackground;

                groupBox.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            Panel panel = control as Panel;

            if (panel != null)
            {
                panel.BackColor =
                    MAXForgePalette.PanelBackground;

                panel.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }

            Label label = control as Label;

            if (label != null)
            {
                label.ForeColor =
                    MAXForgePalette.TextPrimary;

                return;
            }
        }

        #endregion

        #region ToolStrip Theme

        private static void ThemeToolStrip(ToolStrip toolStrip)
        {
            toolStrip.Renderer = sharedRenderer;

            if (toolStrip is MenuStrip)
            {
                toolStrip.BackColor =
                    MAXForgePalette.MenuBackground;
            }
            else if (toolStrip is StatusStrip)
            {
                toolStrip.BackColor =
                    MAXForgePalette.StatusBackground;
            }
            else
            {
                toolStrip.BackColor =
                    MAXForgePalette.ToolbarBackground;
            }

            toolStrip.ForeColor =
                MAXForgePalette.TextPrimary;

            foreach (ToolStripItem item in toolStrip.Items)
            {
                ThemeToolStripItem(item);
            }

            toolStrip.ItemAdded -= ToolStripItemAdded;
            toolStrip.ItemAdded += ToolStripItemAdded;
        }

        private static void ThemeToolStripItem(
            ToolStripItem item)
        {
            if (item == null)
            {
                return;
            }

            item.ForeColor =
                MAXForgePalette.TextPrimary;

            ToolStripDropDownItem dropDownItem =
                item as ToolStripDropDownItem;

            if (dropDownItem != null)
            {
                ToolStripDropDown dropDown =
                    dropDownItem.DropDown;

                dropDown.Renderer = sharedRenderer;

                dropDown.BackColor =
                    MAXForgePalette.MenuBackground;

                foreach (ToolStripItem child in dropDown.Items)
                {
                    ThemeToolStripItem(child);
                }

                dropDown.ItemAdded -= ToolStripItemAdded;
                dropDown.ItemAdded += ToolStripItemAdded;
            }
        }

        private static void ToolStripItemAdded(
            object sender,
            ToolStripItemEventArgs e)
        {
            if (!themeEnabled)
            {
                return;
            }

            ThemeToolStripItem(e.Item);
        }

        #endregion

        #region PropertyGrid Theme

        private static void ThemePropertyGrid(
            PropertyGrid propertyGrid)
        {
            propertyGrid.BackColor =
                MAXForgePalette.PropertyBackground;

            propertyGrid.ForeColor =
                MAXForgePalette.TextPrimary;

            propertyGrid.ViewBackColor =
                MAXForgePalette.PropertyBackground;

            propertyGrid.ViewForeColor =
                MAXForgePalette.TextPrimary;

            propertyGrid.CategoryForeColor =
                MAXForgePalette.TextPrimary;

            propertyGrid.LineColor =
                MAXForgePalette.PropertyGridLines;

            propertyGrid.HelpBackColor =
                MAXForgePalette.PropertyHelpBackground;

            propertyGrid.HelpForeColor =
                MAXForgePalette.TextSecondary;

            propertyGrid.CommandsBackColor =
                MAXForgePalette.PropertyBackground;

            propertyGrid.CommandsForeColor =
                MAXForgePalette.TextPrimary;
        }

        #endregion

        #region DataGridView Theme

        private static void ThemeDataGridView(
            DataGridView grid)
        {
            grid.BackgroundColor =
                MAXForgePalette.PanelBackground;

            grid.GridColor =
                MAXForgePalette.PanelBorder;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                MAXForgePalette.PanelHeader;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                MAXForgePalette.TextPrimary;

            grid.RowHeadersDefaultCellStyle.BackColor =
                MAXForgePalette.PanelHeader;

            grid.RowHeadersDefaultCellStyle.ForeColor =
                MAXForgePalette.TextPrimary;

            grid.DefaultCellStyle.BackColor =
                MAXForgePalette.PanelBackground;

            grid.DefaultCellStyle.ForeColor =
                MAXForgePalette.TextPrimary;

            grid.DefaultCellStyle.SelectionBackColor =
                MAXForgePalette.SelectionBackground;

            grid.DefaultCellStyle.SelectionForeColor =
                MAXForgePalette.SelectionForeground;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                MAXForgePalette.PanelAlternate;
        }

        #endregion

        #region Dynamic Control Monitoring

        private static void MonitorControl(Control control)
        {
            if (monitoredControls.Contains(control))
            {
                return;
            }

            monitoredControls.Add(control);

            control.ControlAdded += ControlAdded;
            control.Disposed += ControlDisposed;
        }

        private static void ControlAdded(
            object sender,
            ControlEventArgs e)
        {
            if (!themeEnabled || e.Control == null)
            {
                return;
            }

            ApplyControlRecursive(e.Control);
        }

        private static void ControlDisposed(
            object sender,
            EventArgs e)
        {
            Control control = sender as Control;

            if (control == null)
            {
                return;
            }

            UnregisterRecursive(control);
        }

        private static void UnregisterRecursive(Control control)
        {
            if (control == null)
            {
                return;
            }

            foreach (Control child in control.Controls)
            {
                UnregisterRecursive(child);
            }

            if (monitoredControls.Remove(control))
            {
                control.ControlAdded -= ControlAdded;
                control.Disposed -= ControlDisposed;
            }

            originalColors.Remove(control);
        }

        #endregion

        #region Original Colour Management

        private static void CaptureOriginalColors(
            Control control)
        {
            if (originalColors.ContainsKey(control))
            {
                return;
            }

            originalColors.Add(
                control,
                new ControlColors(
                    control.BackColor,
                    control.ForeColor));
        }

        private static void RestoreControlRecursive(
            Control control)
        {
            if (control == null || control.IsDisposed)
            {
                return;
            }

            ControlColors colors;

            if (originalColors.TryGetValue(
                control,
                out colors))
            {
                control.BackColor = colors.BackColor;
                control.ForeColor = colors.ForeColor;
            }

            foreach (Control child in control.Controls)
            {
                RestoreControlRecursive(child);
            }
        }

        private sealed class ControlColors
        {
            public readonly Color BackColor;
            public readonly Color ForeColor;

            public ControlColors(
                Color backColor,
                Color foreColor)
            {
                BackColor = backColor;
                ForeColor = foreColor;
            }
        }

        #endregion
    }
}
