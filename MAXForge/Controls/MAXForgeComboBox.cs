
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed MAXForge ComboBox.
    ///
    /// Supports:
    /// - Native ComboBox selection and keyboard navigation.
    /// - Owner-drawn dropdown items.
    /// - Hover and focus borders.
    /// - Custom dropdown arrow.
    /// - Data-bound item display.
    ///
    /// Compatible with Visual Studio 2010,
    /// C# 4.0 and .NET Framework 4.0.
    /// </summary>
    [DefaultEvent("SelectedIndexChanged")]
    [DefaultProperty("Items")]
    public partial class MAXForgeComboBox : ComboBox
    {
        #region Fields

        private bool isHovered;
        private bool isFocused;

        private Color normalBorderColor;
        private Color focusedBorderColor;
        private Color hoveredBorderColor;

        private Color selectionBackColor;
        private Color selectionForeColor;

        private int arrowWidth;

        #endregion

        #region Constructor

        public MAXForgeComboBox()
        {
            InitializeComponent();

            isHovered = false;
            isFocused = false;

            normalBorderColor =
                MAXForgePalette.InputBorder;

            focusedBorderColor =
                MAXForgePalette.InputFocusedBorder;

            hoveredBorderColor =
                MAXForgePalette.SelectionBorder;

            selectionBackColor =
                MAXForgePalette.SelectionBackground;

            selectionForeColor =
                MAXForgePalette.SelectionForeground;

            arrowWidth = 22;

            SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
        }

        #endregion

        #region Appearance Properties

        [Category("MAXForge Appearance")]
        [Description("Normal border colour.")]
        public Color NormalBorderColor
        {
            get
            {
                return normalBorderColor;
            }
            set
            {
                normalBorderColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [Description("Focused border colour.")]
        public Color FocusedBorderColor
        {
            get
            {
                return focusedBorderColor;
            }
            set
            {
                focusedBorderColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [Description("Hovered border colour.")]
        public Color HoveredBorderColor
        {
            get
            {
                return hoveredBorderColor;
            }
            set
            {
                hoveredBorderColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [Description("Dropdown selection background.")]
        public Color SelectionBackColor
        {
            get
            {
                return selectionBackColor;
            }
            set
            {
                selectionBackColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [Description("Dropdown selection foreground.")]
        public Color SelectionForeColor
        {
            get
            {
                return selectionForeColor;
            }
            set
            {
                selectionForeColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [Description("Width of the dropdown arrow region.")]
        [DefaultValue(22)]
        public int ArrowWidth
        {
            get
            {
                return arrowWidth;
            }
            set
            {
                arrowWidth = Math.Max(16, value);
                Invalidate();
            }
        }

        #endregion

        #region Property Serialization

        private bool ShouldSerializeNormalBorderColor()
        {
            return normalBorderColor !=
                MAXForgePalette.InputBorder;
        }

        private void ResetNormalBorderColor()
        {
            NormalBorderColor =
                MAXForgePalette.InputBorder;
        }

        private bool ShouldSerializeFocusedBorderColor()
        {
            return focusedBorderColor !=
                MAXForgePalette.InputFocusedBorder;
        }

        private void ResetFocusedBorderColor()
        {
            FocusedBorderColor =
                MAXForgePalette.InputFocusedBorder;
        }

        private bool ShouldSerializeHoveredBorderColor()
        {
            return hoveredBorderColor !=
                MAXForgePalette.SelectionBorder;
        }

        private void ResetHoveredBorderColor()
        {
            HoveredBorderColor =
                MAXForgePalette.SelectionBorder;
        }

        private bool ShouldSerializeSelectionBackColor()
        {
            return selectionBackColor !=
                MAXForgePalette.SelectionBackground;
        }

        private void ResetSelectionBackColor()
        {
            SelectionBackColor =
                MAXForgePalette.SelectionBackground;
        }

        private bool ShouldSerializeSelectionForeColor()
        {
            return selectionForeColor !=
                MAXForgePalette.SelectionForeground;
        }

        private void ResetSelectionForeColor()
        {
            SelectionForeColor =
                MAXForgePalette.SelectionForeground;
        }

        #endregion

        #region Focus and Mouse Events

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);

            isFocused = true;
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);

            isFocused = false;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            isHovered = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled)
            {
                isHovered = false;
            }

            Invalidate();
        }

        #endregion

        #region Item Rendering

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                DrawEmptySelection(e);
                return;
            }

            Graphics graphics = e.Graphics;

            bool selected =
                (e.State & DrawItemState.Selected) ==
                DrawItemState.Selected;

            bool disabled = !Enabled;

            Color background = selected
                ? selectionBackColor
                : MAXForgePalette.InputBackground;

            Color foreground = disabled
                ? MAXForgePalette.TextDisabled
                : selected
                    ? selectionForeColor
                    : MAXForgePalette.TextPrimary;

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                graphics.FillRectangle(
                    brush,
                    e.Bounds);
            }

            string itemText = GetItemText(
                Items[e.Index]);

            Rectangle textBounds = new Rectangle(
                e.Bounds.Left + 7,
                e.Bounds.Top,
                Math.Max(0, e.Bounds.Width - 14),
                e.Bounds.Height);

            TextRenderer.DrawText(
                graphics,
                itemText,
                Font,
                textBounds,
                foreground,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);

            if ((e.State & DrawItemState.Focus) ==
                DrawItemState.Focus)
            {
                e.DrawFocusRectangle();
            }
        }

        private void DrawEmptySelection(DrawItemEventArgs e)
        {
            using (SolidBrush brush =
                new SolidBrush(
                    MAXForgePalette.InputBackground))
            {
                e.Graphics.FillRectangle(
                    brush,
                    e.Bounds);
            }
        }

        #endregion

        #region Control Rendering

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (DropDownStyle !=
                ComboBoxStyle.DropDownList)
            {
                return;
            }

            Graphics graphics = e.Graphics;

            graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(
                0,
                0,
                Math.Max(0, Width - 1),
                Math.Max(0, Height - 1));

            if (bounds.Width <= 0 ||
                bounds.Height <= 0)
            {
                return;
            }

            Color background = Enabled
                ? MAXForgePalette.InputBackground
                : MAXForgePalette.InputDisabled;

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                graphics.FillRectangle(
                    brush,
                    ClientRectangle);
            }

            DrawSelectedItem(graphics);

            DrawArrowRegion(graphics);

            Color border = GetCurrentBorderColor();

            MAXForgePalette.DrawBorder(
                graphics,
                ClientRectangle,
                border);
        }

        private void DrawSelectedItem(Graphics graphics)
        {
            if (SelectedIndex < 0)
            {
                return;
            }

            string text = GetItemText(
                SelectedItem);

            Rectangle textBounds = new Rectangle(
                7,
                1,
                Math.Max(0, Width - arrowWidth - 12),
                Math.Max(0, Height - 2));

            TextRenderer.DrawText(
                graphics,
                text,
                Font,
                textBounds,
                Enabled
                    ? MAXForgePalette.TextPrimary
                    : MAXForgePalette.TextDisabled,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        private void DrawArrowRegion(Graphics graphics)
        {
            int regionX = Math.Max(
                0,
                Width - arrowWidth);

            Rectangle arrowRegion = new Rectangle(
                regionX,
                1,
                Math.Min(arrowWidth, Width),
                Math.Max(0, Height - 2));

            Color arrowBackground = isHovered
                ? MAXForgePalette.InputHover
                : MAXForgePalette.PanelAlternate;

            if (!Enabled)
            {
                arrowBackground =
                    MAXForgePalette.InputDisabled;
            }

            using (SolidBrush brush =
                new SolidBrush(arrowBackground))
            {
                graphics.FillRectangle(
                    brush,
                    arrowRegion);
            }

            using (Pen separatorPen =
                new Pen(MAXForgePalette.PanelBorder))
            {
                graphics.DrawLine(
                    separatorPen,
                    regionX,
                    1,
                    regionX,
                    Math.Max(1, Height - 2));
            }

            int centerX =
                regionX + arrowRegion.Width / 2;

            int centerY = Height / 2;

            Point[] arrow = new Point[]
            {
                new Point(centerX - 4, centerY - 2),
                new Point(centerX + 4, centerY - 2),
                new Point(centerX, centerY + 3)
            };

            Color arrowColor = Enabled
                ? MAXForgePalette.TextSecondary
                : MAXForgePalette.TextDisabled;

            using (SolidBrush brush =
                new SolidBrush(arrowColor))
            {
                graphics.FillPolygon(brush, arrow);
            }
        }

        private Color GetCurrentBorderColor()
        {
            if (!Enabled)
            {
                return MAXForgePalette.PanelBorder;
            }

            if (isFocused || Focused)
            {
                return focusedBorderColor;
            }

            if (isHovered)
            {
                return hoveredBorderColor;
            }

            return normalBorderColor;
        }

        #endregion
    }
}
