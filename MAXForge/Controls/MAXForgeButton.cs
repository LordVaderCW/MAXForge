
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed MAXForge button.
    ///
    /// Inherits from Button to preserve standard
    /// Windows Forms behaviour and accessibility.
    ///
    /// Compatible with Visual Studio 2010,
    /// C# 4.0 and .NET Framework 4.0.
    /// </summary>
    [DefaultEvent("Click")]
    [DefaultProperty("Text")]
    public partial class MAXForgeButton : Button
    {
        #region Fields

        private bool isHovered;
        private bool isPressed;
        private bool isAccent;
        private int cornerRadius;

        #endregion

        #region Constructor

        public MAXForgeButton()
        {
            InitializeComponent();

            cornerRadius = MAXForgePalette.CornerRadius;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            UpdateStyles();
        }

        #endregion

        #region Appearance Properties

        [Category("MAXForge Appearance")]
        [Description(
            "Uses the blue accent colour for this button.")]
        [DefaultValue(false)]
        public bool IsAccent
        {
            get
            {
                return isAccent;
            }
            set
            {
                if (isAccent == value)
                {
                    return;
                }

                isAccent = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [Description(
            "The radius of the button corners.")]
        [DefaultValue(4)]
        public int CornerRadius
        {
            get
            {
                return cornerRadius;
            }
            set
            {
                int radius = Math.Max(0, value);

                if (cornerRadius == radius)
                {
                    return;
                }

                cornerRadius = radius;
                Invalidate();
            }
        }

        #endregion

        #region Mouse State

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

        protected override void OnMouseDown(
            MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (Enabled &&
                e.Button == MouseButtons.Left)
            {
                isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(
            MouseEventArgs e)
        {
            base.OnMouseUp(e);

            isPressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(
            EventArgs e)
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

        #region Painting

        protected override void OnPaint(
            PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            graphics.Clear(
                Parent != null
                    ? Parent.BackColor
                    : MAXForgePalette.PanelBackground);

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

            Color background = GetBackgroundColor();
            Color border = GetBorderColor();

            MAXForgePalette.FillRoundedRectangle(
                graphics,
                bounds,
                cornerRadius,
                background);

            MAXForgePalette.DrawRoundedRectangle(
                graphics,
                bounds,
                cornerRadius,
                border);

            DrawButtonContent(graphics);

            if (Focused && ShowFocusCues)
            {
                Rectangle focusBounds =
                    Rectangle.Inflate(bounds, -4, -4);

                if (focusBounds.Width > 0 &&
                    focusBounds.Height > 0)
                {
                    ControlPaint.DrawFocusRectangle(
                        graphics,
                        focusBounds,
                        MAXForgePalette.TextPrimary,
                        background);
                }
            }
        }

        private Color GetBackgroundColor()
        {
            if (!Enabled)
            {
                return MAXForgePalette.ButtonDisabled;
            }

            if (isAccent)
            {
                if (isPressed)
                {
                    return MAXForgePalette.AccentPressed;
                }

                if (isHovered)
                {
                    return MAXForgePalette.AccentHover;
                }

                return MAXForgePalette.Accent;
            }

            return MAXForgePalette.GetButtonColor(
                Enabled,
                isHovered,
                isPressed);
        }

        private Color GetBorderColor()
        {
            if (!Enabled)
            {
                return MAXForgePalette.PanelBorder;
            }

            if (isAccent)
            {
                return MAXForgePalette.SelectionBorder;
            }

            if (Focused)
            {
                return MAXForgePalette.InputFocusedBorder;
            }

            return MAXForgePalette.ButtonBorder;
        }

        private void DrawButtonContent(Graphics graphics)
        {
            Color foreground = Enabled
                ? MAXForgePalette.TextPrimary
                : MAXForgePalette.TextDisabled;

            Rectangle contentBounds = new Rectangle(
                6,
                2,
                Math.Max(0, Width - 12),
                Math.Max(0, Height - 4));

            if (contentBounds.Width <= 0 ||
                contentBounds.Height <= 0)
            {
                return;
            }

            TextFormatFlags flags =
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.SingleLine;

            if (!ShowKeyboardCues)
            {
                flags |= TextFormatFlags.HidePrefix;
            }

            if (Image != null)
            {
                DrawImageAndText(
                    graphics,
                    contentBounds,
                    foreground,
                    flags);
            }
            else
            {
                TextRenderer.DrawText(
                    graphics,
                    Text,
                    Font,
                    contentBounds,
                    foreground,
                    flags);
            }
        }

        private void DrawImageAndText(
            Graphics graphics,
            Rectangle bounds,
            Color foreground,
            TextFormatFlags flags)
        {
            int imageX = bounds.Left +
                Math.Max(0,
                    (bounds.Width - Image.Width) / 2);

            int imageY = bounds.Top +
                Math.Max(0,
                    (bounds.Height - Image.Height) / 2);

            if (String.IsNullOrEmpty(Text))
            {
                graphics.DrawImage(
                    Image,
                    imageX,
                    imageY,
                    Image.Width,
                    Image.Height);

                return;
            }

            int spacing = 5;

            Size textSize = TextRenderer.MeasureText(
                Text,
                Font,
                new Size(
                    Math.Max(1, bounds.Width),
                    Math.Max(1, bounds.Height)),
                TextFormatFlags.SingleLine);

            int totalWidth =
                Image.Width + spacing + textSize.Width;

            int startX = bounds.Left +
                Math.Max(0,
                    (bounds.Width - totalWidth) / 2);

            int centeredImageY = bounds.Top +
                Math.Max(0,
                    (bounds.Height - Image.Height) / 2);

            graphics.DrawImage(
                Image,
                startX,
                centeredImageY,
                Image.Width,
                Image.Height);

            Rectangle textBounds = new Rectangle(
                startX + Image.Width + spacing,
                bounds.Top,
                Math.Max(
                    0,
                    bounds.Right -
                    (startX + Image.Width + spacing)),
                bounds.Height);

            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                textBounds,
                foreground,
                flags & ~TextFormatFlags.HorizontalCenter);
        }

        #endregion
    }
}
