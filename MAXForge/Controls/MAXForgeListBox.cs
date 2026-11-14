
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Owner-drawn graphite ListBox.
    /// Supports native scrolling, selection and data binding.
    /// </summary>
    [DefaultEvent("SelectedIndexChanged")]
    [DefaultProperty("Items")]
    public partial class MAXForgeListBox : ListBox
    {
        #region Fields

        private int hoveredIndex = -1;
        private int itemPadding = 8;
        private bool showHoverHighlight = true;

        #endregion

        #region Constructor

        public MAXForgeListBox()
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
        [DefaultValue(8)]
        public int ItemPadding
        {
            get { return itemPadding; }
            set
            {
                itemPadding = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue(true)]
        public bool ShowHoverHighlight
        {
            get { return showHoverHighlight; }
            set
            {
                showHoverHighlight = value;
                Invalidate();
            }
        }

        #endregion

        #region Interaction

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            int index = IndexFromPoint(e.Location);

            if (index != hoveredIndex)
            {
                hoveredIndex = index;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            hoveredIndex = -1;
            Invalidate();
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        #endregion

        #region Item Painting

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                return;
            }

            bool selected =
                (e.State & DrawItemState.Selected) != 0;

            bool focused =
                (e.State & DrawItemState.Focus) != 0;

            bool hovered =
                showHoverHighlight &&
                hoveredIndex == e.Index;

            Color background = MAXForgePalette.PanelBackground;

            if (selected)
            {
                background = MAXForgePalette.SelectionBackground;
            }
            else if (hovered && Enabled)
            {
                background = MAXForgePalette.PanelAlternate;
            }

            using (SolidBrush brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            Color foreground = !Enabled
                ? MAXForgePalette.TextDisabled
                : selected
                    ? MAXForgePalette.SelectionForeground
                    : ForeColor;

            string itemText = GetItemText(Items[e.Index]);

            Rectangle textBounds = new Rectangle(
                e.Bounds.Left + itemPadding,
                e.Bounds.Top,
                Math.Max(0, e.Bounds.Width - itemPadding * 2),
                e.Bounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                itemText,
                Font,
                textBounds,
                foreground,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);

            if (focused && Focused && ShowFocusCues)
            {
                Rectangle focusBounds = e.Bounds;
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
