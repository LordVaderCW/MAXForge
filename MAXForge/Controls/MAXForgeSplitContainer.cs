
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed SplitContainer with optional grip.
    ///
    /// Retains standard SplitContainer docking,
    /// dragging, collapsing and sizing behaviour.
    /// </summary>
    [DefaultEvent("SplitterMoved")]
    public partial class MAXForgeSplitContainer :
        SplitContainer
    {
        #region Fields

        private bool showSplitterGrip = true;

        private Color splitterColor =
            MAXForgePalette.Splitter;

        private Color splitterHoverColor =
            MAXForgePalette.PanelBorder;

        private bool splitterHovered;

        #endregion

        #region Constructor

        public MAXForgeSplitContainer()
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer,
                true);
        }

        #endregion

        #region Appearance Properties

        [Category("MAXForge Appearance")]
        [DefaultValue(true)]
        public bool ShowSplitterGrip
        {
            get { return showSplitterGrip; }
            set
            {
                showSplitterGrip = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        public Color SplitterColor
        {
            get { return splitterColor; }
            set
            {
                splitterColor = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        public Color SplitterHoverColor
        {
            get { return splitterHoverColor; }
            set
            {
                splitterHoverColor = value;
                Invalidate();
            }
        }

        #endregion

        #region Mouse Interaction

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            bool hovered =
                SplitterRectangle.Contains(e.Location);

            if (splitterHovered != hovered)
            {
                splitterHovered = hovered;
                Invalidate(SplitterRectangle);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            splitterHovered = false;
            Invalidate(SplitterRectangle);
        }

        #endregion

        #region Painting

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle bounds = SplitterRectangle;

            if (bounds.Width <= 0 ||
                bounds.Height <= 0)
            {
                return;
            }

            Color background = splitterHovered
                ? splitterHoverColor
                : splitterColor;

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                e.Graphics.FillRectangle(
                    brush,
                    bounds);
            }

            if (showSplitterGrip)
            {
                DrawGrip(e.Graphics, bounds);
            }
        }

        private void DrawGrip(
            Graphics graphics,
            Rectangle bounds)
        {
            Color gripColor =
                MAXForgePalette.TextMuted;

            using (SolidBrush brush =
                new SolidBrush(gripColor))
            {
                const int dotSize = 2;
                const int dotSpacing = 5;
                const int dotCount = 3;

                if (Orientation ==
                    Orientation.Vertical)
                {
                    int centerX =
                        bounds.Left + bounds.Width / 2;

                    int startY =
                        bounds.Top +
                        (bounds.Height -
                         ((dotCount - 1) *
                          dotSpacing + dotSize)) / 2;

                    for (int i = 0; i < dotCount; i++)
                    {
                        graphics.FillRectangle(
                            brush,
                            centerX - 1,
                            startY + i * dotSpacing,
                            dotSize,
                            dotSize);
                    }
                }
                else
                {
                    int centerY =
                        bounds.Top + bounds.Height / 2;

                    int startX =
                        bounds.Left +
                        (bounds.Width -
                         ((dotCount - 1) *
                          dotSpacing + dotSize)) / 2;

                    for (int i = 0; i < dotCount; i++)
                    {
                        graphics.FillRectangle(
                            brush,
                            startX + i * dotSpacing,
                            centerY - 1,
                            dotSize,
                            dotSize);
                    }
                }
            }
        }

        #endregion
    }
}
