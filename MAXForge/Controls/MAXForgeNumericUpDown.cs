
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed numeric input for MAXForge.
    ///
    /// Preserves native NumericUpDown behaviour,
    /// including decimal precision, keyboard input,
    /// minimum and maximum limits, and validation.
    /// </summary>
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    public partial class MAXForgeNumericUpDown : NumericUpDown
    {
        #region Fields

        private SpinButtonRenderer spinRenderer;
        private Color borderColor;
        private Color focusedBorderColor;

        #endregion

        #region Constructor

        public MAXForgeNumericUpDown()
        {
            InitializeComponent();

            borderColor = MAXForgePalette.InputBorder;
            focusedBorderColor =
                MAXForgePalette.InputFocusedBorder;

            InstallSpinRenderer();
        }

        #endregion

        #region Appearance Properties

        [Category("MAXForge Appearance")]
        [Description("Normal border colour.")]
        public Color BorderColor
        {
            get
            {
                return borderColor;
            }
            set
            {
                borderColor = value;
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

        #endregion



        #region Child Control Initialization

        private void InstallSpinRenderer()
        {
            if (spinRenderer != null)
            {
                spinRenderer.Dispose();
                spinRenderer = null;
            }

            foreach (Control control in Controls)
            {
                if (control.GetType().Name ==
                    "UpDownButtons")
                {
                    spinRenderer =
                        new SpinButtonRenderer(control);

                    break;
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            InstallSpinRenderer();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (spinRenderer != null)
            {
                spinRenderer.Dispose();
                spinRenderer = null;
            }

            base.OnHandleDestroyed(e);
        }

        #endregion

        #region Focus Events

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

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (spinRenderer != null)
            {
                spinRenderer.Invalidate();
            }

            Invalidate();
        }

        #endregion

        #region Painting

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Color currentBorder = Focused
                ? focusedBorderColor
                : borderColor;

            if (!Enabled)
            {
                currentBorder =
                    MAXForgePalette.PanelBorder;
            }

            MAXForgePalette.DrawBorder(
                e.Graphics,
                ClientRectangle,
                currentBorder);
        }

        #endregion

        #region Spin Button Renderer

        private sealed class SpinButtonRenderer :
            NativeWindow, IDisposable
        {
            private Control target;
            private bool disposed;

            public SpinButtonRenderer(Control control)
            {
                if (control == null)
                {
                    throw new ArgumentNullException("control");
                }

                target = control;
                target.HandleCreated += TargetHandleCreated;
                target.HandleDestroyed += TargetHandleDestroyed;

                if (target.IsHandleCreated)
                {
                    AssignHandle(target.Handle);
                }
            }

            public void Invalidate()
            {
                if (target != null &&
                    !target.IsDisposed)
                {
                    target.Invalidate();
                }
            }

            private void TargetHandleCreated(
                object sender,
                EventArgs e)
            {
                if (target != null &&
                    target.IsHandleCreated)
                {
                    AssignHandle(target.Handle);
                }
            }

            private void TargetHandleDestroyed(
                object sender,
                EventArgs e)
            {
                ReleaseHandle();
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                if (m.Msg == 0x000F)
                {
                    PaintButtons();
                }
            }

            private void PaintButtons()
            {
                if (target == null ||
                    !target.IsHandleCreated)
                {
                    return;
                }

                using (Graphics graphics =
                    Graphics.FromHwnd(target.Handle))
                {
                    Rectangle bounds =
                        target.ClientRectangle;

                    if (bounds.Width <= 0 ||
                        bounds.Height <= 0)
                    {
                        return;
                    }

                    using (SolidBrush brush =
                        new SolidBrush(
                            MAXForgePalette.PanelAlternate))
                    {
                        graphics.FillRectangle(
                            brush,
                            bounds);
                    }

                    int middle = bounds.Height / 2;

                    using (Pen pen =
                        new Pen(
                            MAXForgePalette.PanelBorder))
                    {
                        graphics.DrawLine(
                            pen,
                            0,
                            middle,
                            bounds.Width,
                            middle);
                    }

                    DrawArrow(
                        graphics,
                        new Rectangle(
                            0,
                            0,
                            bounds.Width,
                            middle),
                        true);

                    DrawArrow(
                        graphics,
                        new Rectangle(
                            0,
                            middle,
                            bounds.Width,
                            bounds.Height - middle),
                        false);
                }
            }

            private void DrawArrow(
                Graphics graphics,
                Rectangle bounds,
                bool up)
            {
                int centerX =
                    bounds.Left + bounds.Width / 2;

                int centerY =
                    bounds.Top + bounds.Height / 2;

                Point[] points;

                if (up)
                {
                    points = new Point[]
                    {
                        new Point(centerX, centerY - 3),
                        new Point(centerX - 4, centerY + 2),
                        new Point(centerX + 4, centerY + 2)
                    };
                }
                else
                {
                    points = new Point[]
                    {
                        new Point(centerX - 4, centerY - 2),
                        new Point(centerX + 4, centerY - 2),
                        new Point(centerX, centerY + 3)
                    };
                }

                using (SolidBrush brush =
                    new SolidBrush(
                        target.Enabled
                            ? MAXForgePalette.TextPrimary
                            : MAXForgePalette.TextDisabled))
                {
                    graphics.FillPolygon(brush, points);
                }
            }

            public void Dispose()
            {
                if (disposed)
                {
                    return;
                }

                disposed = true;

                if (target != null)
                {
                    target.HandleCreated -= TargetHandleCreated;
                    target.HandleDestroyed -= TargetHandleDestroyed;
                }

                ReleaseHandle();
                target = null;
            }
        }

        #endregion
    }
}
