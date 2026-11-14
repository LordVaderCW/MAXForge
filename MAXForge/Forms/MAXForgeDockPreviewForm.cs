using System.Drawing;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using MAXForge.Controls;

namespace MAXForge.Forms
{
    // A hollow window keeps the border persistent without drawing/erasing on the desktop.
    public partial class MAXForgeDockPreviewForm : Form
    {
        public MAXForgeDockPreviewForm()
        {
            InitializeComponent();
            BackColor = MAXForgePalette.Accent;
        }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams parameters = base.CreateParams;
                parameters.ExStyle |= 0x08000000 | 0x00000080; // no activate, tool window
                return parameters;
            }
        }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter,
            int x, int y, int width, int height, uint flags);

        internal void ShowPreview(Form owner, Rectangle bounds)
        {
            Bounds = bounds;
            if (!Visible) Show(owner);
            // Raise without activating: Form.TopMost can activate during handle
            // creation and cancel the mouse capture used by the docking gesture.
            if (!SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 0x0013))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg == 0x0084) // WM_NCHITTEST: border never intercepts mouse input
            { message.Result = new IntPtr(-1); return; }
            base.WndProc(ref message);
        }
        protected override void OnSizeChanged(System.EventArgs e)
        {
            base.OnSizeChanged(e);
            Region outline = new Region(ClientRectangle);
            if (ClientSize.Width > 6 && ClientSize.Height > 6)
                outline.Exclude(new Rectangle(3, 3, ClientSize.Width - 6, ClientSize.Height - 6));
            Region previous = Region;
            Region = outline;
            if (previous != null) previous.Dispose();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
