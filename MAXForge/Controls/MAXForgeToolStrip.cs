
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed MAXForge toolbar.
    /// </summary>
    public partial class MAXForgeToolStrip : ToolStrip
    {
        #region Fields

        private MAXForgeToolStripRenderer graphiteRenderer;

        #endregion

        #region Constructor

        public MAXForgeToolStrip()
        {
            InitializeComponent();

            graphiteRenderer =
                new MAXForgeToolStripRenderer();

            Renderer = graphiteRenderer;
        }

        #endregion

        #region Item Management

        protected override void OnItemAdded(
            ToolStripItemEventArgs e)
        {
            base.OnItemAdded(e);

            if (e.Item == null)
            {
                return;
            }

            e.Item.ForeColor =
                MAXForgePalette.TextPrimary;

            ToolStripDropDownItem dropdown =
                e.Item as ToolStripDropDownItem;

            if (dropdown != null)
            {
                dropdown.DropDown.Renderer =
                    graphiteRenderer;

                dropdown.DropDown.BackColor =
                    MAXForgePalette.MenuBackground;
            }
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
    }
}
