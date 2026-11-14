using System;
using System.Windows.Forms;
using System.Drawing;

namespace MAXForge
{
    public partial class MainForm
    {
        private bool changingEditorLayout;
        private bool scriptViewActive;
        private int editorSplitDistance;

        private void ToggleEditorLayout(object sender, EventArgs e)
        {
            SetEditorSideBySide(!HasFloatingEditors && splitContainerViews.Panel2Collapsed);
        }

        private void SetEditorSideBySide(bool sideBySide)
        {
            if (!HasFloatingEditors && sideBySide == !splitContainerViews.Panel2Collapsed &&
                (!sideBySide || splitContainerViews.Orientation == Orientation.Vertical)) return;
            bool selectScript = splitContainerViews.Panel2Collapsed ?
                tabControlEditor.SelectedTab == tabPageScript : scriptViewActive;
            ArrangeEditorViews(sideBySide, tabPageDesigner, selectScript ? tabPageScript : tabPageDesigner);
        }

        private int toolsSplitDistance;
        private int editorStackDistance;
        private int toolsStackDistance;
        private void RememberDockDistance(SplitContainer workspace, bool tools)
        {
            if (workspace.Panel2Collapsed) return;
            if (workspace.Orientation == Orientation.Horizontal)
            { if (tools) toolsStackDistance = workspace.SplitterDistance; else editorStackDistance = workspace.SplitterDistance; }
            else
            { if (tools) toolsSplitDistance = workspace.SplitterDistance; else editorSplitDistance = workspace.SplitterDistance; }
        }
        private bool IsToolPage(TabPage page) { return page == tabPageToolbox || page == tabPageProject; }
        private SplitContainer DockWorkspace(TabPage page) { return IsToolPage(page) ? splitContainerTools : splitContainerViews; }
        private TabControl DockFirstHost(TabPage page) { return IsToolPage(page) ? tabControlLeft : tabControlEditor; }
        private TabControl DockSecondHost(TabPage page) { return IsToolPage(page) ? tabControlProjectDock : tabControlScriptDock; }
        private bool HasFloatingGroup(bool tools)
        {
            TabPage first = tools ? tabPageToolbox : tabPageDesigner;
            TabPage second = tools ? tabPageProject : tabPageScript;
            return first.FindForm() is MAXForge.Forms.MAXForgeFloatingEditorForm || second.FindForm() is MAXForge.Forms.MAXForgeFloatingEditorForm;
        }
        private void ToggleToolsLayout(object sender, EventArgs e)
        { SetToolsSideBySide(!HasFloatingGroup(true) && splitContainerTools.Panel2Collapsed); }
        private void SetToolsSideBySide(bool sideBySide)
        {
            TabPage active = tabControlLeft.SelectedTab ?? tabPageToolbox;
            ArrangeDockViews(sideBySide, tabPageToolbox, active);
        }
        private void ArrangeEditorViews(bool sideBySide, TabPage leftPage, TabPage activePage)
        { ArrangeDockViews(sideBySide, leftPage, activePage); }

        private void ArrangeDockViews(bool sideBySide, TabPage leftPage, TabPage activePage, Orientation orientation = Orientation.Vertical)
        {
            FlushDesignerChanges();
            bool tools = IsToolPage(leftPage);
            TabPage first = tools ? tabPageToolbox : tabPageDesigner;
            TabPage second = tools ? tabPageProject : tabPageScript;
            SplitContainer workspace = DockWorkspace(leftPage);
            TabControl leftHost = DockFirstHost(leftPage), rightHost = DockSecondHost(leftPage);
            RememberDockDistance(workspace, tools);
            int distance = orientation == Orientation.Horizontal ?
                (tools ? toolsStackDistance : editorStackDistance) : (tools ? toolsSplitDistance : editorSplitDistance);
            changingEditorLayout = true;
            workspace.SuspendLayout(); leftHost.SuspendLayout(); rightHost.SuspendLayout();
            try
            {
                workspace.Panel2Collapsed = true;
                ((TabControl)first.Parent).TabPages.Remove(first);
                ((TabControl)second.Parent).TabPages.Remove(second);
                if (sideBySide)
                {
                    leftHost.TabPages.Add(leftPage);
                    rightHost.TabPages.Add(leftPage == first ? second : first);
                    workspace.Orientation = orientation;
                    workspace.Panel2Collapsed = false;
                    int extent = orientation == Orientation.Horizontal ? workspace.ClientSize.Height : workspace.ClientSize.Width;
                    SetSplitterDistance(workspace, distance > 0 ? distance : (extent - workspace.SplitterWidth) / 2);
                }
                else
                {
                    leftHost.TabPages.Add(first); leftHost.TabPages.Add(second);
                    workspace.Panel2Collapsed = true;
                    leftHost.SelectedTab = activePage;
                }
                RememberDockDistance(workspace, tools);
                UpdateDockMenu(tools, sideBySide);
            }
            finally
            {
                rightHost.ResumeLayout(true); leftHost.ResumeLayout(true); workspace.ResumeLayout(true);
                changingEditorLayout = false;
            }
            CloseEmptyFloatingEditors(); SelectEditorPage(activePage);
        }

        private void UpdateDockMenu(bool tools, bool separated)
        {
            string name = tools ? "Toolbox / Project" : "Design / MAXScript";
            string caption = separated ? "Return " + name + " to Tabs" : name + " Side by Side";
            ToolStripMenuItem menu = tools ? toolsLayoutMenuItem : editorLayoutToolStripMenuItem;
            ToolStripMenuItem context = tools ? toolsLayoutContextItem : editorLayoutContextItem;
            menu.Text = context.Text = caption;
            menu.Checked = context.Checked = separated;
        }

        private enum EditorDockTarget { None, Left, Right, Top, Bottom, Tabs }
        private TabControl draggedTabHost;
        private TabPage draggedEditorPage;
        private Point editorDragOrigin;
        private bool editorTabDragging;
        private Rectangle editorDockPreview;
        private MAXForge.Forms.MAXForgeDockPreviewForm dockPreviewWindow;
        private string editorDragStatus;
        private MAXForge.Forms.MAXForgeFloatingEditorForm draggedFloatingWindow;
        private Rectangle floatingStartBounds;
        private bool createdDragWindow;
        private int originalTabIndex;
        private bool HasFloatingEditors
        {
            get { return HasFloatingGroup(false); }
        }

        private void EditorTab_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            TabControl host = (TabControl)sender;
            for (int i = 0; i < host.TabCount; i++)
            {
                if (!host.GetTabRect(i).Contains(e.Location)) continue;
                CancelEditorTabDrag();
                draggedTabHost = host;
                draggedEditorPage = host.TabPages[i];
                originalTabIndex = i;
                editorDragOrigin = host.PointToScreen(e.Location);
                editorDragStatus = statusLabel.Text;
                host.Capture = true;
                return;
            }
        }

        private void EditorTab_MouseMove(object sender, MouseEventArgs e)
        {
            if (draggedTabHost == null || !draggedTabHost.Capture) return;
            // MouseEventArgs coordinates belong to the sender, including queued events
            // from another tab host while the live page is being reparented.
            Point screenPoint = ((Control)sender).PointToScreen(e.Location);
            if (!editorTabDragging)
            {
                Size threshold = SystemInformation.DragSize;
                Rectangle start = new Rectangle(editorDragOrigin.X - threshold.Width / 2,
                    editorDragOrigin.Y - threshold.Height / 2, threshold.Width, threshold.Height);
                if (start.Contains(screenPoint)) return;
                editorTabDragging = true;
                BeginFloatingDrag(screenPoint);
                if (draggedTabHost == null || draggedFloatingWindow == null) return;
            }
            draggedFloatingWindow.Location = FloatingDragLocation(screenPoint);
            EditorDockTarget target = FindEditorDockTarget(screenPoint);
            draggedTabHost.Cursor = Cursors.SizeAll;
            statusLabel.Text = target == EditorDockTarget.Tabs ? "Release to combine the views as tabs. Esc cancels." :
                target == EditorDockTarget.Left ? "Release to dock this view on the left. Esc cancels." :
                target == EditorDockTarget.Right ? "Release to dock this view on the right. Esc cancels." :
                target == EditorDockTarget.Top ? "Release to dock this view above the other pane. Esc cancels." :
                target == EditorDockTarget.Bottom ? "Release to dock this view below the other pane. Esc cancels." :
                "Release to keep floating, or drag to an edge or tab strip to dock. Esc cancels.";
            Rectangle preview = Rectangle.Empty;
            if (target != EditorDockTarget.None)
            {
                SplitContainer region = DockWorkspace(draggedEditorPage);
                preview = region.RectangleToScreen(region.ClientRectangle);
                if (target == EditorDockTarget.Left) preview.Width /= 2;
                else if (target == EditorDockTarget.Right)
                { int half = preview.Width / 2; preview.X += half; preview.Width -= half; }
                else if (target == EditorDockTarget.Top) preview.Height /= 2;
                else if (target == EditorDockTarget.Bottom)
                { int half = preview.Height / 2; preview.Y += half; preview.Height -= half; }
                preview.Inflate(-2, -2);
            }
            SetEditorDockPreview(preview);
        }

        private EditorDockTarget FindEditorDockTarget(Point screenPoint)
        {
            SplitContainer region = DockWorkspace(draggedEditorPage);
            Rectangle workspace = region.RectangleToScreen(region.ClientRectangle);
            if (!workspace.Contains(screenPoint)) return EditorDockTarget.None;
            if (screenPoint.Y < workspace.Top + 8) return EditorDockTarget.Top;
            // Tab-strip drops combine panes; broad edge regions split or swap their order.
            if (HasFloatingGroup(IsToolPage(draggedEditorPage)) || !region.Panel2Collapsed)
            {
                TabControl first = DockFirstHost(draggedEditorPage), second = DockSecondHost(draggedEditorPage);
                TabControl other = draggedTabHost == first ? second : first;
                Point local = other.PointToClient(screenPoint);
                int stripHeight = other.TabCount == 0 ? 32 : other.GetTabRect(0).Bottom;
                if (local.X >= 0 && local.X < other.Width && local.Y >= 0 && local.Y < stripHeight)
                    return EditorDockTarget.Tabs;
            }
            int verticalEdge = Math.Min(90, Math.Max(24, workspace.Height / 4));
            if (screenPoint.Y >= workspace.Bottom - verticalEdge) return EditorDockTarget.Bottom;
            if (screenPoint.Y < workspace.Top + verticalEdge) return EditorDockTarget.Top;
            int edge = Math.Min(180, Math.Max(30, workspace.Width / 3));
            if (screenPoint.X < workspace.Left + edge) return EditorDockTarget.Left;
            if (screenPoint.X >= workspace.Right - edge) return EditorDockTarget.Right;
            return EditorDockTarget.None;
        }

        private void EditorTab_MouseUp(object sender, MouseEventArgs e)
        {
            if (draggedTabHost == null || e.Button != MouseButtons.Left) return;
            EditorDockTarget target = editorTabDragging ?
                FindEditorDockTarget(((Control)sender).PointToScreen(e.Location)) : EditorDockTarget.None;
            TabPage page = draggedEditorPage;
            EndEditorTabDrag(true);
            if (target == EditorDockTarget.None) return;
            TabPage other = IsToolPage(page) ? (page == tabPageToolbox ? tabPageProject : tabPageToolbox) :
                (page == tabPageDesigner ? tabPageScript : tabPageDesigner);
            ArrangeDockViews(target != EditorDockTarget.Tabs,
                (target == EditorDockTarget.Right || target == EditorDockTarget.Bottom) ? other : page, page,
                (target == EditorDockTarget.Top || target == EditorDockTarget.Bottom) ? Orientation.Horizontal : Orientation.Vertical);
        }

        private void SetEditorDockPreview(Rectangle bounds)
        {
            if (editorDockPreview == bounds) return;
            editorDockPreview = bounds;
            if (bounds.IsEmpty)
            {
                if (dockPreviewWindow != null && !dockPreviewWindow.IsDisposed)
                { dockPreviewWindow.Hide(); dockPreviewWindow.Owner = null; }
                return;
            }
            if (dockPreviewWindow == null || dockPreviewWindow.IsDisposed)
            {
                dockPreviewWindow = new MAXForge.Forms.MAXForgeDockPreviewForm();
                components.Add(dockPreviewWindow);
            }
            dockPreviewWindow.ShowPreview(this, bounds);
        }

        private Point FloatingDragLocation(Point pointer)
        {
            Rectangle area = Screen.FromPoint(pointer).WorkingArea;
            return new Point(Math.Max(area.Left, Math.Min(pointer.X + 18, area.Right - 160)),
                Math.Max(area.Top, Math.Min(pointer.Y + 18, area.Bottom - 60)));
        }

        private void BeginFloatingDrag(Point pointer)
        {
            draggedFloatingWindow = draggedEditorPage.FindForm() as MAXForge.Forms.MAXForgeFloatingEditorForm;
            createdDragWindow = draggedFloatingWindow == null;
            if (createdDragWindow)
            {
                draggedFloatingWindow = CreateFloatingWorkspaceWindow(draggedEditorPage);
                draggedFloatingWindow.Size = new Size(Math.Max(340, Math.Min(650, draggedTabHost.Width)), Math.Max(260, Math.Min(550, draggedTabHost.Height)));
                changingEditorLayout = true;
                try
                {
                    draggedTabHost.TabPages.Remove(draggedEditorPage);
                    draggedFloatingWindow.TabHost.TabPages.Add(draggedEditorPage);
                    draggedFloatingWindow.Location = FloatingDragLocation(pointer);
                    draggedFloatingWindow.Show(this);
                }
                finally { changingEditorLayout = false; }
            }
            if (draggedTabHost == null) return;
            floatingStartBounds = draggedFloatingWindow.Bounds;
            draggedTabHost.Capture = true;
        }

        private MAXForge.Forms.MAXForgeFloatingEditorForm FloatWorkspacePage(TabPage page, Rectangle bounds)
        {
            MAXForge.Forms.MAXForgeFloatingEditorForm floating = CreateFloatingWorkspaceWindow(page);
            bool previous = changingEditorLayout;
            changingEditorLayout = true;
            try
            {
                ((TabControl)page.Parent).TabPages.Remove(page);
                floating.TabHost.TabPages.Add(page);
                floating.Bounds = bounds;
                floating.Show(this);
            }
            finally { changingEditorLayout = previous; }
            return floating;
        }

        private MAXForge.Forms.MAXForgeFloatingEditorForm CreateFloatingWorkspaceWindow(TabPage page)
        {
            MAXForge.Forms.MAXForgeFloatingEditorForm floating = new MAXForge.Forms.MAXForgeFloatingEditorForm();
            floating.Text = page.Text + " — MAXForge";
            TabControl tabs = floating.TabHost;
            tabs.MouseDown += EditorTab_MouseDown;
            tabs.MouseMove += EditorTab_MouseMove;
            tabs.MouseUp += EditorTab_MouseUp;
            tabs.MouseCaptureChanged += EditorTab_CaptureChanged;
            tabs.ContextMenuStrip = IsToolPage(page) ? toolsLayoutContextMenu : editorLayoutContextMenu;
            floating.FormClosing += FloatingEditor_Closing;
            floating.CancelDocking += EditorDockingCancelled;
            return floating;
        }

        private void CancelEditorTabDrag() { EndEditorTabDrag(false); }

        private void EndEditorTabDrag(bool commit)
        {
            SetEditorDockPreview(Rectangle.Empty);
            dockTargets.Visible = false;
            TabControl host = draggedTabHost;
            TabPage page = draggedEditorPage;
            MAXForge.Forms.MAXForgeFloatingEditorForm floating = draggedFloatingWindow;
            bool wasDragging = editorTabDragging;
            draggedTabHost = null;
            draggedEditorPage = null;
            draggedFloatingWindow = null;
            editorTabDragging = false;
            if (host != null && !host.IsDisposed) { host.Cursor = Cursors.Default; host.Capture = false; }
            if (wasDragging && !commit && floating != null && !floating.IsDisposed)
            {
                if (createdDragWindow && host != null && !host.IsDisposed)
                {
                    changingEditorLayout = true;
                    try { floating.TabHost.TabPages.Remove(page); host.TabPages.Insert(Math.Min(originalTabIndex, host.TabCount), page); host.SelectedTab = page; }
                    finally { changingEditorLayout = false; }
                }
                else floating.Bounds = floatingStartBounds;
            }
            if (wasDragging && commit)
            {
                // Keep one remaining docked view full width after detaching its neighbour.
                changingEditorLayout = true;
                try
                {
                    TabControl first = DockFirstHost(page), second = DockSecondHost(page);
                    SplitContainer region = DockWorkspace(page);
                    RememberDockDistance(region, IsToolPage(page));
                    if (first.TabCount == 0 && second.TabCount > 0)
                    {
                        TabPage remaining = second.TabPages[0];
                        second.TabPages.Remove(remaining);
                        first.TabPages.Add(remaining);
                    }
                    if (second.TabCount == 0) region.Panel2Collapsed = true;
                }
                finally { changingEditorLayout = false; }
                UpdateDockMenu(IsToolPage(page), true);
            }
            CloseEmptyFloatingEditors();
            if (wasDragging && editorDragStatus != null) statusLabel.Text = editorDragStatus;
        }

        private void CloseEmptyFloatingEditors()
        {
            foreach (Form form in OwnedForms)
            {
                MAXForge.Forms.MAXForgeFloatingEditorForm floating = form as MAXForge.Forms.MAXForgeFloatingEditorForm;
                if (floating != null && floating.TabHost.TabCount == 0)
                { floating.FormClosing -= FloatingEditor_Closing; floating.Close(); }
            }
        }

        private void FloatingEditor_Closing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing || closingApproved || IsDisposed || Disposing) return;
            e.Cancel = true;
            CancelEditorTabDrag();
            // Defer until the current FormClosing notification has returned.
            MAXForge.Forms.MAXForgeFloatingEditorForm closing = (MAXForge.Forms.MAXForgeFloatingEditorForm)sender;
            bool tools = closing.TabHost.TabCount > 0 && IsToolPage(closing.TabHost.TabPages[0]);
            BeginInvoke(new MethodInvoker(delegate
            {
                if (IsDisposed) return;
                if (tools) SetToolsSideBySide(false); else SetEditorSideBySide(false);
            }));
        }

        private void EditorTab_CaptureChanged(object sender, EventArgs e)
        { if (draggedTabHost != null && !draggedTabHost.Capture) CancelEditorTabDrag(); }

        private void EditorDockingCancelled(object sender, EventArgs e) { CancelEditorTabDrag(); }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && draggedTabHost != null) { CancelEditorTabDrag(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SelectEditorPage(TabPage page)
        {
            TabControl host = page.Parent as TabControl;
            if (host != null) host.SelectedTab = page;
            Form window = page.FindForm();
            if (window != null && window != this) window.Activate();
            if (IsToolPage(page))
            { if (page == tabPageToolbox) listBoxToolbox.Select(); else treeViewProject.Select(); return; }
            scriptViewActive = page == tabPageScript;
            if (scriptViewActive) richTextBoxScript.Select();
            else if (rolloutCanvas != null) rolloutCanvas.Select();
        }

        private void ScriptView_Enter(object sender, EventArgs e) { scriptViewActive = true; }
        private void DesignerView_Enter(object sender, EventArgs e) { scriptViewActive = false; }
    }
}
