
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed native Windows Forms textbox.
    ///
    /// Retains native text editing, clipboard operations,
    /// keyboard shortcuts, selection, password masking,
    /// multiline support and data binding.
    ///
    /// Compatible with:
    /// Visual Studio 2010
    /// C# 4.0
    /// .NET Framework 4.0
    /// Windows Forms
    /// </summary>
    [DefaultEvent("TextChanged")]
    [DefaultProperty("Text")]
    public partial class MAXForgeTextBox : TextBox
    {
        #region Windows Messages

        private const int WM_NCPAINT = 0x0085;
        private const int WM_NCCALCSIZE = 0x0083;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_MOUSELEAVE = 0x02A3;

        private const int GWL_STYLE = -16;
        private const int WS_BORDER = 0x00800000;

        private const int DCX_WINDOW = 0x00000001;
        private const int DCX_CACHE = 0x00000002;
        private const int DCX_LOCKWINDOWUPDATE = 0x00000400;

        #endregion

        #region Native Methods

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowDC(
            IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(
            IntPtr hWnd,
            IntPtr hDC);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(
            IntPtr hWnd,
            out RECT rectangle);

        [DllImport("user32.dll")]
        private static extern bool TrackMouseEvent(
            ref TRACKMOUSEEVENT eventTrack);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TRACKMOUSEEVENT
        {
            public int cbSize;
            public int dwFlags;
            public IntPtr hwndTrack;
            public int dwHoverTime;
        }

        private const int TME_LEAVE = 0x00000002;

        #endregion

        #region Fields

        private bool isHovered;
        private bool isFocused;

        private bool showCustomBorder;
        private Color customBorderColor;
        private Color focusedBorderColor;
        private Color hoveredBorderColor;

        #endregion

        #region Constructor

        public MAXForgeTextBox()
        {
            InitializeComponent();

            isHovered = false;
            isFocused = false;

            showCustomBorder = true;

            customBorderColor =
                MAXForgePalette.InputBorder;

            focusedBorderColor =
                MAXForgePalette.InputFocusedBorder;

            hoveredBorderColor =
                MAXForgePalette.SelectionBorder;
        }

        #endregion

        #region MAXForge Properties

        [Category("MAXForge Appearance")]
        [Description(
            "Enables the MAXForge custom graphite border.")]
        [DefaultValue(true)]
        public bool ShowCustomBorder
        {
            get
            {
                return showCustomBorder;
            }
            set
            {
                if (showCustomBorder == value)
                {
                    return;
                }

                showCustomBorder = value;
                RedrawBorder();
            }
        }

        [Category("MAXForge Appearance")]
        [Description(
            "The normal border colour.")]
        public Color CustomBorderColor
        {
            get
            {
                return customBorderColor;
            }
            set
            {
                customBorderColor = value;
                RedrawBorder();
            }
        }

        [Category("MAXForge Appearance")]
        [Description(
            "The border colour when the textbox has focus.")]
        public Color FocusedBorderColor
        {
            get
            {
                return focusedBorderColor;
            }
            set
            {
                focusedBorderColor = value;
                RedrawBorder();
            }
        }

        [Category("MAXForge Appearance")]
        [Description(
            "The border colour when the pointer is over the textbox.")]
        public Color HoveredBorderColor
        {
            get
            {
                return hoveredBorderColor;
            }
            set
            {
                hoveredBorderColor = value;
                RedrawBorder();
            }
        }

        #endregion

        #region Property Serialization

        private bool ShouldSerializeCustomBorderColor()
        {
            return customBorderColor !=
                MAXForgePalette.InputBorder;
        }

        private void ResetCustomBorderColor()
        {
            CustomBorderColor =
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

        #endregion

        #region Focus Events

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);

            isFocused = true;
            RedrawBorder();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);

            isFocused = false;
            RedrawBorder();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled)
            {
                isHovered = false;
            }

            RedrawBorder();
        }

        #endregion

        #region Mouse Events

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            isHovered = true;
            RedrawBorder();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            isHovered = false;
            RedrawBorder();
        }

        #endregion

        #region Window Messages

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_NCPAINT:
                    {
                        base.WndProc(ref m);

                        if (showCustomBorder)
                        {
                            PaintCustomBorder();
                        }

                        return;
                    }

                case WM_MOUSELEAVE:
                    {
                        if (isHovered)
                        {
                            isHovered = false;
                            RedrawBorder();
                        }

                        break;
                    }
            }

            base.WndProc(ref m);
        }

        #endregion

        #region Border Painting

        private void PaintCustomBorder()
        {
            if (!IsHandleCreated ||
                !showCustomBorder)
            {
                return;
            }

            IntPtr hdc = GetWindowDC(Handle);

            if (hdc == IntPtr.Zero)
            {
                return;
            }

            try
            {
                using (Graphics graphics =
                    Graphics.FromHdc(hdc))
                {
                    Rectangle bounds = new Rectangle(
                        0,
                        0,
                        Width,
                        Height);

                    if (bounds.Width <= 0 ||
                        bounds.Height <= 0)
                    {
                        return;
                    }

                    Color borderColor =
                        GetCurrentBorderColor();

                    using (Pen pen =
                        new Pen(borderColor, 1.0F))
                    {
                        graphics.DrawRectangle(
                            pen,
                            0,
                            0,
                            Math.Max(0, Width - 1),
                            Math.Max(0, Height - 1));
                    }
                }
            }
            finally
            {
                ReleaseDC(Handle, hdc);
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

            return customBorderColor;
        }

        private void RedrawBorder()
        {
            if (!IsHandleCreated ||
                !showCustomBorder)
            {
                return;
            }

            PaintCustomBorder();
        }

        #endregion
    }
}
