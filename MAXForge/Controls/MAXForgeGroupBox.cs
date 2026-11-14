
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed GroupBox with custom border and title.
    /// </summary>
    [DefaultProperty("Text")]
    public partial class MAXForgeGroupBox : GroupBox
    {
        #region Fields

        private Color borderColor =
            MAXForgePalette.PanelBorder;

        private Color titleColor =
            MAXForgePalette.TextPrimary;

        private int titlePadding = 8;

        #endregion

        #region Constructor

        public MAXForgeGroupBox()
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
        }

        #endregion

        #region Properties

        [Category("MAXForge Appearance")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        public Color TitleColor
        {
            get { return titleColor; }
            set
            {
                titleColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue(8)]
        public int TitlePadding
        {
            get { return titlePadding; }
            set
            {
                titlePadding = Math.Max(0, value);
                Invalidate();
            }
        }

        #endregion

        #region Painting

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            if (BackColor.A == 255) graphics.Clear(BackColor);

            Rectangle bounds = new Rectangle(
                0,
                Font.Height / 2,
                Math.Max(0, Width - 1),
                Math.Max(0, Height - Font.Height / 2 - 1));

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            Rectangle titleCutout = new Rectangle(titlePadding, 0,
                Math.Min(Math.Max(0, Width - titlePadding * 2), TextRenderer.MeasureText(Text, Font).Width + 4), Font.Height + 4);
            using (Pen pen = new Pen(borderColor))
            {
                System.Drawing.Drawing2D.GraphicsState saved = graphics.Save();
                if (!String.IsNullOrEmpty(Text)) graphics.ExcludeClip(titleCutout);
                graphics.DrawRectangle(pen, bounds);
                graphics.Restore(saved);
            }

            if (!String.IsNullOrEmpty(Text))
            {
                Size textSize = TextRenderer.MeasureText(
                    Text,
                    Font,
                    new Size(
                        Math.Max(1, Width - titlePadding * 2),
                        Font.Height + 4),
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.NoPadding);

                Rectangle titleBounds = new Rectangle(
                    titlePadding,
                    0,
                    Math.Min(
                        textSize.Width + 8,
                        Math.Max(0, Width - titlePadding * 2)),
                    Font.Height + 4);

                using (SolidBrush brush =
                    new SolidBrush(BackColor))
                {
                    graphics.FillRectangle(brush, titleBounds);
                }

                TextRenderer.DrawText(
                    graphics,
                    Text,
                    Font,
                    titleBounds,
                    Enabled
                        ? titleColor
                        : MAXForgePalette.TextDisabled,
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis);
            }
        }

        #endregion
    }
}
