
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed, owner-drawn RadioButton.
    /// Preserves native grouping, AutoCheck and keyboard behaviour.
    /// </summary>
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("Checked")]
    public partial class MAXForgeRadioButton : RadioButton
    {
        #region Fields

        private bool isHovered;
        private bool isPressed;
        private int indicatorSize = 14;
        private int indicatorSpacing = 7;
        private bool initialized;

        #endregion

        #region Constructor

        public MAXForgeRadioButton()
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            // Our owner-drawn face relies on normal parent-background painting.
            // ButtonBase's opaque style would skip it for transparent previews.
            SetStyle(ControlStyles.Opaque, false);

            initialized = true;
            UpdatePreferredSize();
        }

        #endregion

        #region Appearance

        [Category("MAXForge Appearance")]
        [DefaultValue(14)]
        public int IndicatorSize
        {
            get { return indicatorSize; }
            set
            {
                int newValue = Math.Max(10, value);

                if (indicatorSize != newValue)
                {
                    indicatorSize = newValue;
                    UpdatePreferredSize();
                }
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue(7)]
        public int IndicatorSpacing
        {
            get { return indicatorSpacing; }
            set
            {
                int newValue = Math.Max(0, value);

                if (indicatorSpacing != newValue)
                {
                    indicatorSpacing = newValue;
                    UpdatePreferredSize();
                }
            }
        }

        #endregion

        #region Automatic Sizing

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (Font == null)
            {
                return new Size(110, 24);
            }

            TextFormatFlags flags =
                TextFormatFlags.SingleLine |
                TextFormatFlags.NoPadding;

            if (!UseMnemonic)
            {
                flags |= TextFormatFlags.NoPrefix;
            }

            Size textSize = String.IsNullOrEmpty(Text)
                ? new Size(0, Font.Height)
                : TextRenderer.MeasureText(
                    Text,
                    Font,
                    new Size(32767, 32767),
                    flags);

            int width =
                Padding.Horizontal +
                4 +
                indicatorSize +
                indicatorSpacing +
                textSize.Width +
                4;

            int height =
                Padding.Vertical +
                Math.Max(indicatorSize, textSize.Height) +
                6;

            return new Size(
                Math.Max(24, width),
                Math.Max(20, height));
        }

        private void UpdatePreferredSize()
        {
            if (!initialized)
            {
                return;
            }

            if (AutoSize)
            {
                Size preferred = GetPreferredSize(Size.Empty);

                if (Size != preferred)
                {
                    Size = preferred;
                }
            }

            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            UpdatePreferredSize();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            UpdatePreferredSize();
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            UpdatePreferredSize();
        }

        protected override void OnAutoSizeChanged(EventArgs e)
        {
            base.OnAutoSizeChanged(e);
            UpdatePreferredSize();
        }

        #endregion

        #region Interaction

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
            isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (Enabled && e.Button == MouseButtons.Left)
            {
                isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            isPressed = false;
            Invalidate();
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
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
            isPressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        #endregion

        #region Layout

        private bool IndicatorOnRight
        {
            get
            {
                return CheckAlign == ContentAlignment.TopRight ||
                       CheckAlign == ContentAlignment.MiddleRight ||
                       CheckAlign == ContentAlignment.BottomRight;
            }
        }

        private Rectangle GetIndicatorBounds()
        {
            int x = IndicatorOnRight
                ? Width - Padding.Right - indicatorSize - 2
                : Padding.Left + 2;

            int y = Padding.Top +
                Math.Max(0,
                    (Height - Padding.Vertical - indicatorSize) / 2);

            return new Rectangle(
                Math.Max(0, x),
                Math.Max(0, y),
                indicatorSize,
                indicatorSize);
        }

        private Rectangle GetTextBounds()
        {
            Rectangle indicator = GetIndicatorBounds();

            int x = IndicatorOnRight
                ? Padding.Left + 2
                : indicator.Right + indicatorSpacing;

            int right = IndicatorOnRight
                ? indicator.Left - indicatorSpacing
                : Width - Padding.Right - 2;

            return new Rectangle(
                x,
                Padding.Top,
                Math.Max(0, right - x),
                Math.Max(0, Height - Padding.Vertical));
        }

        #endregion

        #region Painting

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            SmoothingMode oldMode = graphics.SmoothingMode;

            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                if (BackColor.A == 255) graphics.Clear(BackColor);

                Rectangle indicator = GetIndicatorBounds();

                Color background = !Enabled
                    ? MAXForgePalette.InputDisabled
                    : isPressed
                        ? MAXForgePalette.ButtonPressed
                        : isHovered
                            ? MAXForgePalette.InputHover
                            : MAXForgePalette.InputBackground;

                Color border = !Enabled
                    ? MAXForgePalette.PanelBorder
                    : Checked
                        ? MAXForgePalette.Accent
                        : isHovered
                            ? MAXForgePalette.AccentHover
                            : MAXForgePalette.InputBorder;

                using (SolidBrush brush = new SolidBrush(background))
                using (Pen pen = new Pen(border, 1.2F))
                {
                    graphics.FillEllipse(brush, indicator);
                    graphics.DrawEllipse(pen, indicator);
                }

                if (Checked)
                {
                    int inset = Math.Max(3, indicatorSize / 4);

                    Rectangle dot = Rectangle.Inflate(
                        indicator,
                        -inset,
                        -inset);

                    using (SolidBrush brush = new SolidBrush(
                        Enabled
                            ? MAXForgePalette.Accent
                            : MAXForgePalette.TextDisabled))
                    {
                        graphics.FillEllipse(brush, dot);
                    }
                }

                DrawLabel(graphics);

                if (Focused && ShowFocusCues)
                {
                    Rectangle focus = GetTextBounds();
                    focus.Inflate(1, -1);

                    if (focus.Width > 0 && focus.Height > 0)
                    {
                        ControlPaint.DrawFocusRectangle(graphics, focus);
                    }
                }
            }
            finally
            {
                graphics.SmoothingMode = oldMode;
            }
        }

        private void DrawLabel(Graphics graphics)
        {
            Rectangle bounds = GetTextBounds();

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            TextFormatFlags flags =
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding;

            switch (TextAlign)
            {
                case ContentAlignment.TopCenter:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.BottomCenter:
                    flags |= TextFormatFlags.HorizontalCenter;
                    break;

                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    flags |= TextFormatFlags.Right;
                    break;

                default:
                    flags |= TextFormatFlags.Left;
                    break;
            }

            switch (TextAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopCenter:
                case ContentAlignment.TopRight:
                    flags |= TextFormatFlags.Top;
                    break;

                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    flags |= TextFormatFlags.Bottom;
                    break;

                default:
                    flags |= TextFormatFlags.VerticalCenter;
                    break;
            }

            if (!UseMnemonic)
            {
                flags |= TextFormatFlags.NoPrefix;
            }
            else if (!ShowKeyboardCues)
            {
                flags |= TextFormatFlags.HidePrefix;
            }

            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                bounds,
                Enabled ? ForeColor : MAXForgePalette.TextDisabled,
                flags);
        }

        #endregion
    }
}
