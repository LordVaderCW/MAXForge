
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed MAXForge status bar.
    /// </summary>
    public partial class MAXForgeStatusStrip : StatusStrip
    {
        #region Fields

        private MAXForgeToolStripRenderer graphiteRenderer;

        #endregion

        #region Constructor

        public MAXForgeStatusStrip()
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

            if (e.Item != null)
            {
                e.Item.ForeColor =
                    MAXForgePalette.TextSecondary;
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
