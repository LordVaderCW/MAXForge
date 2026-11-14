
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed PropertyGrid for MAXForge.
    /// Retains native property editing and type conversion.
    /// </summary>
    [DefaultEvent("PropertyValueChanged")]
    public partial class MAXForgePropertyGrid : PropertyGrid
    {
        #region Fields

        private bool useGraphiteTheme = true;

        #endregion

        #region Constructor

        public MAXForgePropertyGrid()
        {
            InitializeComponent();
            ApplyGraphiteTheme();
        }

        #endregion

        #region Properties

        [Category("MAXForge Appearance")]
        [DefaultValue(true)]
        public bool UseGraphiteTheme
        {
            get { return useGraphiteTheme; }
            set
            {
                if (useGraphiteTheme == value)
                {
                    return;
                }

                useGraphiteTheme = value;

                if (useGraphiteTheme)
                {
                    ApplyGraphiteTheme();
                }
            }
        }

        #endregion

        #region Theme Application

        public void ApplyGraphiteTheme()
        {
            BackColor = MAXForgePalette.PropertyBackground;
            ForeColor = MAXForgePalette.TextPrimary;

            ViewBackColor = MAXForgePalette.PropertyBackground;
            ViewForeColor = MAXForgePalette.TextPrimary;

            CategoryForeColor = MAXForgePalette.TextPrimary;
            //CategorySplitterColor = MAXForgePalette.PropertyGridLines;

            LineColor = MAXForgePalette.PropertyGridLines;

            HelpBackColor = MAXForgePalette.PropertyHelpBackground;
            HelpForeColor = MAXForgePalette.TextSecondary;

            CommandsBackColor = MAXForgePalette.PropertyBackground;
            CommandsForeColor = MAXForgePalette.TextPrimary;

            //SelectedItemWithFocusBackColor = MAXForgePalette.SelectionBackground;

            //SelectedItemWithFocusForeColor = MAXForgePalette.SelectionForeground;

            Refresh();
        }

        #endregion
    }
}
