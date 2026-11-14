
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed panel with optional border and header.
    /// </summary>
    [DefaultProperty("BackColor")]
    public partial class MAXForgePanel : Panel
    {
        #region Fields

        private bool showBorder;
        private bool showHeader;

        private string headerText = String.Empty;

        private int headerHeight = 28;

        private Color borderColor =
            MAXForgePalette.PanelBorder;

        private Color headerBackColor =
            MAXForgePalette.PanelHeader;

        #endregion

        #region Constructor

        public MAXForgePanel()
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
        [DefaultValue(false)]
        public bool ShowBorder
        {
            get { return showBorder; }
            set
            {
                showBorder = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue(false)]
        public bool ShowHeader
        {
            get { return showHeader; }
            set
            {
                showHeader = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue("")]
        public string HeaderText
        {
            get { return headerText; }
            set
            {
                headerText = value ?? String.Empty;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue(28)]
        public int HeaderHeight
        {
            get { return headerHeight; }
            set
            {
                headerHeight = Math.Max(18, value);
                Invalidate();
            }
        }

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
        public Color HeaderBackColor
        {
            get { return headerBackColor; }
            set
            {
                headerBackColor = value;
                Invalidate();
            }
        }

        #endregion

        #region Painting

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics graphics = e.Graphics;

            if (showHeader)
            {
                Rectangle headerBounds = new Rectangle(
                    0,
                    0,
                    Width,
                    Math.Min(headerHeight, Height));

                using (SolidBrush brush =
                    new SolidBrush(headerBackColor))
                {
                    graphics.FillRectangle(brush, headerBounds);
                }

                TextRenderer.DrawText(
                    graphics,
                    headerText,
                    Font,
                    new Rectangle(
                        10,
                        0,
                        Math.Max(0, Width - 20),
                        headerBounds.Height),
                    MAXForgePalette.TextPrimary,
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix);

                using (Pen pen =
                    new Pen(MAXForgePalette.PanelBorder))
                {
                    graphics.DrawLine(
                        pen,
                        0,
                        headerBounds.Bottom - 1,
                        Width,
                        headerBounds.Bottom - 1);
                }
            }

            if (showBorder)
            {
                MAXForgePalette.DrawBorder(
                    graphics,
                    ClientRectangle,
                    borderColor);
            }
        }

        #endregion
    }
}
