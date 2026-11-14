
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed MAXForge main menu.
    /// </summary>
    public partial class MAXForgeMenuStrip : MenuStrip
    {
        #region Fields

        private MAXForgeToolStripRenderer graphiteRenderer;

        #endregion

        #region Constructor

        public MAXForgeMenuStrip()
        {
            InitializeComponent();

            graphiteRenderer =
                new MAXForgeToolStripRenderer();

            Renderer = graphiteRenderer;
        }

        #endregion

        #region Appearance

        [Browsable(false)]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public MAXForgeToolStripRenderer GraphiteRenderer
        {
            get { return graphiteRenderer; }
        }

        #endregion

        #region Item Management

        protected override void OnItemAdded(
            ToolStripItemEventArgs e)
        {
            base.OnItemAdded(e);

            ApplyItemTheme(e.Item);
        }

        private void ApplyItemTheme(ToolStripItem item)
        {
            if (item == null)
            {
                return;
            }

            item.ForeColor =
                MAXForgePalette.TextPrimary;

            ToolStripMenuItem menuItem =
                item as ToolStripMenuItem;

            if (menuItem != null)
            {
                menuItem.DropDown.BackColor =
                    MAXForgePalette.MenuBackground;

                menuItem.DropDown.ForeColor =
                    MAXForgePalette.TextPrimary;

                menuItem.DropDown.Renderer =
                    graphiteRenderer;

                //menuItem.DropDownItemAdded +=  DropDownItemAdded;

                foreach (ToolStripItem child in
                    menuItem.DropDownItems)
                {
                    ApplyItemTheme(child);
                }
            }
        }

        private void DropDownItemAdded(
            object sender,
            ToolStripItemEventArgs e)
        {
            ApplyItemTheme(e.Item);
        }

        #endregion
    }
}
