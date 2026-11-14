
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed owner-drawn checkbox.
    ///
    /// Features:
    /// - Automatic sizing to fit text.
    /// - Dynamic font and padding support.
    /// - Checked, unchecked and indeterminate states.
    /// - Mouse hover and pressed states.
    /// - Keyboard focus indication.
    /// - Standard WinForms CheckBox behaviour.
    ///
    /// Compatible with Visual Studio 2010,
    /// C# 4.0 and .NET Framework 4.0.
    /// </summary>
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("Checked")]
    public partial class MAXForgeCheckBox : CheckBox
    {
        #region Fields

        private bool isHovered;
        private bool isPressed;

        private int boxSize = 14;
        private int boxSpacing = 7;

        private bool initializationComplete;

        #endregion

        #region Constructor

        public MAXForgeCheckBox()
        {
            initializationComplete = false;

            InitializeComponent();

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            // ButtonBase marks itself opaque because its normal renderer paints
            // the background. Our owner-drawn face must allow WinForms to repaint
            // the parent background when BackColor is transparent.
            SetStyle(ControlStyles.Opaque, false);

            UpdateStyles();

            initializationComplete = true;

            UpdatePreferredSize();
        }

        #endregion

        #region Appearance Properties

        [Category("MAXForge Appearance")]
        [Description("Size of the checkbox indicator.")]
        [DefaultValue(14)]
        public int BoxSize
        {
            get
            {
                return boxSize;
            }
            set
            {
                int newSize = Math.Max(10, value);

                if (boxSize == newSize)
                {
                    return;
                }

                boxSize = newSize;
                UpdatePreferredSize();
            }
        }

        [Category("MAXForge Appearance")]
        [Description(
            "Spacing between the indicator and label.")]
        [DefaultValue(7)]
        public int BoxSpacing
        {
            get
            {
                return boxSpacing;
            }
            set
            {
                int newSpacing = Math.Max(0, value);

                if (boxSpacing == newSpacing)
                {
                    return;
                }

                boxSpacing = newSpacing;
                UpdatePreferredSize();
            }
        }

        #endregion

        #region Automatic Sizing

        public override Size GetPreferredSize(Size proposedSize)
        {
            int currentBoxSize =
                boxSize > 0 ? boxSize : 14;

            int currentSpacing =
                boxSpacing >= 0 ? boxSpacing : 7;

            Font currentFont = Font;

            if (currentFont == null)
            {
                return new Size(100, 24);
            }

            TextFormatFlags flags =
                TextFormatFlags.SingleLine |
                TextFormatFlags.NoPadding;

            if (!UseMnemonic)
            {
                flags |= TextFormatFlags.NoPrefix;
            }

            Size textSize;

            if (String.IsNullOrEmpty(Text))
            {
                textSize = new Size(
                    0,
                    currentFont.Height);
            }
            else
            {
                textSize = TextRenderer.MeasureText(
                    Text,
                    currentFont,
                    new Size(32767, 32767),
                    flags);
            }

            int preferredWidth =
                Padding.Left +
                2 +
                currentBoxSize +
                currentSpacing +
                textSize.Width +
                4 +
                Padding.Right;

            int preferredHeight =
                Padding.Top +
                Math.Max(
                    currentBoxSize,
                    textSize.Height) +
                6 +
                Padding.Bottom;

            return new Size(
                Math.Max(24, preferredWidth),
                Math.Max(20, preferredHeight));
        }

        private void UpdatePreferredSize()
        {
            if (!initializationComplete)
            {
                return;
            }

            if (AutoSize)
            {
                Size preferredSize =
                    GetPreferredSize(Size.Empty);

                if (Size != preferredSize)
                {
                    Size = preferredSize;
                }

                PerformLayout();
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

        #region Mouse Events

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

            if (Enabled &&
                e.Button == MouseButtons.Left)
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

        #endregion

        #region State Events

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            Invalidate();
        }

        protected override void OnCheckStateChanged(EventArgs e)
        {
            base.OnCheckStateChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled)
            {
                isHovered = false;
                isPressed = false;
            }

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

        #endregion

        #region Indicator Layout

        private bool IsIndicatorRightAligned()
        {
            return
                CheckAlign ==
                    ContentAlignment.TopRight ||
                CheckAlign ==
                    ContentAlignment.MiddleRight ||
                CheckAlign ==
                    ContentAlignment.BottomRight;
        }

        private Rectangle GetIndicatorBounds()
        {
            int x;

            if (IsIndicatorRightAligned())
            {
                x = Width -
                    Padding.Right -
                    boxSize -
                    2;
            }
            else
            {
                x = Padding.Left + 2;
            }

            int availableHeight =
                Height -
                Padding.Vertical;

            int y = Padding.Top +
                Math.Max(
                    0,
                    (availableHeight - boxSize) / 2);

            return new Rectangle(
                Math.Max(0, x),
                Math.Max(0, y),
                boxSize,
                boxSize);
        }

        private Rectangle GetTextBounds()
        {
            Rectangle indicator =
                GetIndicatorBounds();

            int textX;
            int textWidth;

            if (IsIndicatorRightAligned())
            {
                textX = Padding.Left + 2;

                textWidth =
                    indicator.Left -
                    boxSpacing -
                    textX;
            }
            else
            {
                textX =
                    indicator.Right +
                    boxSpacing;

                textWidth =
                    Width -
                    Padding.Right -
                    textX -
                    2;
            }

            return new Rectangle(
                Math.Max(0, textX),
                Padding.Top,
                Math.Max(0, textWidth),
                Math.Max(
                    0,
                    Height - Padding.Vertical));
        }

        #endregion

        #region Painting

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            SmoothingMode previousMode =
                graphics.SmoothingMode;

            try
            {
                graphics.SmoothingMode =
                    SmoothingMode.AntiAlias;

                if (BackColor.A == 255) graphics.Clear(BackColor);

                Rectangle indicatorBounds =
                    GetIndicatorBounds();

                DrawIndicator(
                    graphics,
                    indicatorBounds);

                DrawLabel(graphics);

                if (Focused && ShowFocusCues)
                {
                    DrawFocusIndicator(graphics);
                }
            }
            finally
            {
                graphics.SmoothingMode =
                    previousMode;
            }
        }

        private void DrawIndicator(
            Graphics graphics,
            Rectangle bounds)
        {
            Color background =
                MAXForgePalette.InputBackground;

            Color border =
                MAXForgePalette.InputBorder;

            if (!Enabled)
            {
                background =
                    MAXForgePalette.InputDisabled;

                border =
                    MAXForgePalette.PanelBorder;
            }
            else if (isPressed)
            {
                background =
                    MAXForgePalette.AccentPressed;
            }
            else if (isHovered)
            {
                background =
                    MAXForgePalette.InputHover;

                border =
                    MAXForgePalette.AccentHover;
            }

            if (CheckState == CheckState.Checked &&
                Enabled)
            {
                background =
                    isPressed
                        ? MAXForgePalette.AccentPressed
                        : isHovered
                            ? MAXForgePalette.AccentHover
                            : MAXForgePalette.Accent;

                border =
                    MAXForgePalette.AccentHover;
            }

            MAXForgePalette.FillRoundedRectangle(
                graphics,
                bounds,
                2,
                background);

            MAXForgePalette.DrawRoundedRectangle(
                graphics,
                bounds,
                2,
                border);

            if (CheckState == CheckState.Checked)
            {
                DrawCheckMark(
                    graphics,
                    bounds);
            }
            else if (CheckState ==
                CheckState.Indeterminate)
            {
                DrawIndeterminateMark(
                    graphics,
                    bounds);
            }
        }

        private void DrawCheckMark(
            Graphics graphics,
            Rectangle bounds)
        {
            float scale =
                bounds.Width / 14.0F;

            PointF first = new PointF(
                bounds.Left + 3.0F * scale,
                bounds.Top + 7.0F * scale);

            PointF second = new PointF(
                bounds.Left + 6.0F * scale,
                bounds.Top + 10.0F * scale);

            PointF third = new PointF(
                bounds.Left + 11.0F * scale,
                bounds.Top + 4.0F * scale);

            Color checkColour = Enabled
                ? Color.White
                : MAXForgePalette.TextDisabled;

            using (Pen pen = new Pen(
                checkColour,
                Math.Max(
                    1.5F,
                    2.0F * scale)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                graphics.DrawLines(
                    pen,
                    new PointF[]
                    {
                        first,
                        second,
                        third
                    });
            }
        }

        private void DrawIndeterminateMark(
            Graphics graphics,
            Rectangle bounds)
        {
            int markWidth =
                Math.Max(
                    2,
                    bounds.Width - 6);

            int markHeight =
                Math.Max(
                    2,
                    bounds.Height / 5);

            Rectangle mark = new Rectangle(
                bounds.Left +
                    (bounds.Width - markWidth) / 2,
                bounds.Top +
                    (bounds.Height - markHeight) / 2,
                markWidth,
                markHeight);

            Color markColour = Enabled
                ? MAXForgePalette.Accent
                : MAXForgePalette.TextDisabled;

            using (SolidBrush brush =
                new SolidBrush(markColour))
            {
                graphics.FillRectangle(
                    brush,
                    mark);
            }
        }

        private void DrawLabel(Graphics graphics)
        {
            Rectangle textBounds =
                GetTextBounds();

            if (textBounds.Width <= 0 ||
                textBounds.Height <= 0)
            {
                return;
            }

            Color foreground = Enabled
                ? ForeColor
                : MAXForgePalette.TextDisabled;

            TextFormatFlags flags =
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding;

            switch (TextAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                    flags |= TextFormatFlags.Left;
                    break;

                case ContentAlignment.TopCenter:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.BottomCenter:
                    flags |=
                        TextFormatFlags.HorizontalCenter;
                    break;

                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    flags |= TextFormatFlags.Right;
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
                    flags |=
                        TextFormatFlags.VerticalCenter;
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
                textBounds,
                foreground,
                flags);
        }

        private void DrawFocusIndicator(Graphics graphics)
        {
            Rectangle textBounds =
                GetTextBounds();

            if (textBounds.Width <= 0 ||
                textBounds.Height <= 0)
            {
                return;
            }

            Rectangle focusBounds =
                Rectangle.Inflate(
                    textBounds,
                    1,
                    -1);

            if (focusBounds.Width <= 0 ||
                focusBounds.Height <= 0)
            {
                return;
            }

            ControlPaint.DrawFocusRectangle(
                graphics,
                focusBounds,
                MAXForgePalette.TextPrimary,
                BackColor);
        }

        #endregion
    }
}
