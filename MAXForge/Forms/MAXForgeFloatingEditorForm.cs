using System;
using System.ComponentModel;
using System.Windows.Forms;
using MAXForge.Controls;

namespace MAXForge.Forms
{
    public partial class MAXForgeFloatingEditorForm : Form
    {
        public MAXForgeFloatingEditorForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) MAXForgeThemeManager.Register(this);
        }
        [Browsable(false)] public TabControl TabHost { get { return tabHost; } }
        protected override bool ShowWithoutActivation { get { return true; } }
        public event EventHandler CancelDocking;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && CancelDocking != null) { CancelDocking(this, EventArgs.Empty); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) { MAXForgeThemeManager.Unregister(this); if (components != null) components.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
