
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed TreeView for MAXForge project navigation.
    ///
    /// Uses OwnerDrawText to preserve native tree glyphs,
    /// expansion, indentation, keyboard navigation and images.
    /// </summary>
    [DefaultEvent("AfterSelect")]
    [DefaultProperty("Nodes")]
    public partial class MAXForgeTreeView : TreeView
    {
        #region Fields

        private TreeNode hoveredNode;
        private bool highlightFullRow = true;
        private int textPadding = 4;

        #endregion

        #region Constructor

        public MAXForgeTreeView()
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
        }

        #endregion

        #region Properties

        [Category("MAXForge Appearance")]
        [DefaultValue(true)]
        public bool HighlightFullRow
        {
            get { return highlightFullRow; }
            set
            {
                highlightFullRow = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue(4)]
        public int TextPadding
        {
            get { return textPadding; }
            set
            {
                textPadding = Math.Max(0, value);
                Invalidate();
            }
        }

        #endregion

        #region Interaction

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            TreeNode node = GetNodeAt(e.Location);

            if (node != hoveredNode)
            {
                hoveredNode = node;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            hoveredNode = null;
            Invalidate();
        }

        protected override void OnAfterSelect(TreeViewEventArgs e)
        {
            base.OnAfterSelect(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        #endregion

        #region Node Painting

        protected override void OnDrawNode(
            DrawTreeNodeEventArgs e)
        {
            if (e.Node == null)
            {
                return;
            }

            bool selected =
                e.Node == SelectedNode;

            bool hovered =
                e.Node == hoveredNode;

            Color background =
                MAXForgePalette.PanelBackground;

            if (selected)
            {
                background =
                    MAXForgePalette.SelectionBackground;
            }
            else if (hovered && Enabled)
            {
                background =
                    MAXForgePalette.PanelAlternate;
            }

            Rectangle rowBounds = new Rectangle(
                0,
                e.Bounds.Top,
                ClientSize.Width,
                ItemHeight);

            if (highlightFullRow)
            {
                using (SolidBrush brush =
                    new SolidBrush(background))
                {
                    e.Graphics.FillRectangle(
                        brush,
                        rowBounds);
                }
            }
            else
            {
                using (SolidBrush brush =
                    new SolidBrush(background))
                {
                    e.Graphics.FillRectangle(
                        brush,
                        e.Bounds);
                }
            }

            Color foreground = !Enabled
                ? MAXForgePalette.TextDisabled
                : selected
                    ? MAXForgePalette.SelectionForeground
                    : ForeColor;

            Rectangle textBounds = new Rectangle(
                e.Bounds.Left + textPadding,
                e.Bounds.Top,
                Math.Max(
                    0,
                    ClientSize.Width -
                    e.Bounds.Left -
                    textPadding -
                    4),
                e.Bounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                e.Node.Text,
                Font,
                textBounds,
                foreground,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);

            if (selected && Focused && ShowFocusCues)
            {
                Rectangle focusBounds =
                    highlightFullRow
                        ? rowBounds
                        : e.Bounds;

                focusBounds.Inflate(-1, -1);

                ControlPaint.DrawFocusRectangle(
                    e.Graphics,
                    focusBounds,
                    foreground,
                    background);
            }
        }

        #endregion
    }
}
