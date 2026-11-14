using System;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Controls;
using MAXForge.Designer;

namespace MAXForge
{
    public partial class MainForm
    {
        private MAXForgeProject designDocumentProject;
        private bool changingDesignDocument;

        private void ShowDesignOverview()
        {
            changingDesignDocument = true;
            try
            {
                tabPageDesignOverview.Controls.Add(panelDesigner);
                tabControlDesignDocuments.SelectedTab = tabPageDesignOverview;
            }
            finally { changingDesignDocument = false; }
        }

        private void ResetDesignDocuments()
        {
            if (designDocumentProject == currentProject) return;
            designDocumentProject = currentProject;
            changingDesignDocument = true;
            try
            {
                tabPageDesignOverview.Controls.Add(panelDesigner);
                while (tabControlDesignDocuments.TabPages.Count > 1)
                {
                    TabPage page = tabControlDesignDocuments.TabPages[1];
                    tabControlDesignDocuments.TabPages.Remove(page); page.Dispose();
                }
                tabControlDesignDocuments.SelectedTab = tabPageDesignOverview;
            }
            finally { changingDesignDocument = false; }
        }
        private void OpenDesignDocument(FloaterSourceRequestedEventArgs request, string title)
        {
            changingDesignDocument = true;
            try
            {
                TabPage found = null;
                foreach (TabPage page in tabControlDesignDocuments.TabPages)
                {
                    FloaterSourceRequestedEventArgs item = page.Tag as FloaterSourceRequestedEventArgs;
                    if (item != null && item.Path == request.Path && item.RolloutName == request.RolloutName && (item.SourceOwner ?? String.Empty) == (request.SourceOwner ?? String.Empty)) { found = page; break; }
                }
                if (found == null)
                {
                    found = new TabPage(title) { BackColor = MAXForgePalette.WorkspaceBackground, ToolTipText = request.Path };
                    tabControlDesignDocuments.TabPages.Add(found);
                }
                found.Tag = new FloaterSourceRequestedEventArgs { Path = request.Path, RolloutName = request.RolloutName,
                    SourceOwner = request.SourceOwner, ControlName = request.ControlName };
                found.Controls.Add(panelDesigner);
                tabControlDesignDocuments.SelectedTab = found;
            }
            finally { changingDesignDocument = false; }
        }
        private void DesignDocumentChanged(object sender, EventArgs e)
        {
            if (changingDesignDocument || currentProject == null || tabControlDesignDocuments.SelectedTab == null) return;
            TabPage page = tabControlDesignDocuments.SelectedTab;
            FlushDesignerChanges();
            page.Controls.Add(panelDesigner);
            FloaterSourceRequestedEventArgs request = page.Tag as FloaterSourceRequestedEventArgs;
            if (request != null) OpenFloaterSource(this, request);
            else if (currentProject.Sources.EntryPath != null)
                ActivateSourceFile(currentProject.Sources.EntryPath);
        }
        private void LayoutContextOpening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            ContextMenuStrip menu = (ContextMenuStrip)sender;
            TabControl tabs = menu.SourceControl as TabControl;
            e.Cancel = true;
            if (tabs == null) return;
            System.Drawing.Point point = tabs.PointToClient(Cursor.Position);
            for (int i = 0; i < tabs.TabCount; i++)
                if (tabs.GetTabRect(i).Contains(point)) { e.Cancel = false; return; }
        }
    }
}
