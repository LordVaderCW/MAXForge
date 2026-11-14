using System;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge
{
    public partial class MainForm
    {
        private MAXForgeWorkspace defaultWorkspace;
        private string activeWorkspace;

        private static double WorkspaceFraction(SplitContainer split)
        {
            int extent = split.Orientation == Orientation.Horizontal ? split.Height : split.Width;
            return (double)split.SplitterDistance / Math.Max(1, extent - split.SplitterWidth);
        }

        private static void RestoreWorkspaceFraction(SplitContainer split, double fraction)
        {
            if (Double.IsNaN(fraction) || Double.IsInfinity(fraction) || fraction <= 0 || fraction >= 1) fraction = 0.5;
            int extent = split.Orientation == Orientation.Horizontal ? split.Height : split.Width;
            SetSplitterDistance(split, (int)((extent - split.SplitterWidth) * fraction));
        }

        private MAXForgeWorkspace CaptureWorkspace(string name)
        {
            return new MAXForgeWorkspace { Name = name,
                SidebarFraction = WorkspaceFraction(splitContainerMain),
                EditorFraction = WorkspaceFraction(splitContainerWorkspace),
                OutputFraction = WorkspaceFraction(splitContainerEditor),
                Editors = CaptureWorkspaceGroup(tabPageDesigner, tabPageScript),
                Tools = CaptureWorkspaceGroup(tabPageToolbox, tabPageProject) };
        }

        private MAXForgeWorkspaceGroup CaptureWorkspaceGroup(TabPage first, TabPage second)
        {
            SplitContainer split = DockWorkspace(first);
            TabControl host = DockFirstHost(first);
            Form firstFloat = first.FindForm() as Forms.MAXForgeFloatingEditorForm;
            Form secondFloat = second.FindForm() as Forms.MAXForgeFloatingEditorForm;
            return new MAXForgeWorkspaceGroup {
                Mode = split.Panel2Collapsed ? 0 : split.Orientation == Orientation.Horizontal ? 2 : 1,
                SecondFirst = host.TabCount > 0 && host.TabPages[0] == second,
                SecondActive = split.Panel2Collapsed ? host.SelectedTab == second :
                    IsToolPage(first) ? second.ContainsFocus : scriptViewActive,
                SplitFraction = WorkspaceFraction(split),
                FirstFloating = firstFloat != null, SecondFloating = secondFloat != null,
                FirstBounds = firstFloat == null ? Rectangle.Empty : firstFloat.Bounds,
                SecondBounds = secondFloat == null ? Rectangle.Empty : secondFloat.Bounds };
        }

        private void RestoreWorkspace(MAXForgeWorkspace workspace)
        {
            if (workspace == null || workspace.Version != 1) return;
            CancelEditorTabDrag();
            FlushDesignerChanges();
            RestoreWorkspaceFraction(splitContainerMain, workspace.SidebarFraction);
            RestoreWorkspaceFraction(splitContainerWorkspace, workspace.EditorFraction);
            RestoreWorkspaceFraction(splitContainerEditor, workspace.OutputFraction);
            RestoreWorkspaceGroup(workspace.Tools ?? new MAXForgeWorkspaceGroup(), tabPageToolbox, tabPageProject);
            RestoreWorkspaceGroup(workspace.Editors ?? new MAXForgeWorkspaceGroup(), tabPageDesigner, tabPageScript);
            activeWorkspace = workspace.Name;
            workspaceDropDown.Text = "Workspace: " + workspace.Name;
            statusLabel.Text = "Workspace restored: " + workspace.Name;
        }

        private void RestoreWorkspaceGroup(MAXForgeWorkspaceGroup state, TabPage first, TabPage second)
        {
            SplitContainer split = DockWorkspace(first);
            TabControl host = DockFirstHost(first), other = DockSecondHost(first);
            TabPage leading = state.SecondFirst ? second : first;
            TabPage active = state.SecondActive ? second : first;
            bool separated = state.Mode == 1 || state.Mode == 2;
            ArrangeDockViews(separated, leading, active, state.Mode == 2 ? Orientation.Horizontal : Orientation.Vertical);
            if (!separated && state.SecondFirst)
            {
                host.TabPages.Remove(second); host.TabPages.Insert(0, second); host.SelectedTab = active;
            }
            if (separated) RestoreWorkspaceFraction(split, state.SplitFraction);
            if (state.FirstFloating) FloatWorkspacePage(first, VisibleWorkspaceBounds(state.FirstBounds));
            if (state.SecondFloating) FloatWorkspacePage(second, VisibleWorkspaceBounds(state.SecondBounds));
            if (host.TabCount == 0 && other.TabCount > 0)
            {
                TabPage remaining = other.TabPages[0]; other.TabPages.Remove(remaining); host.TabPages.Add(remaining);
            }
            if (other.TabCount == 0) split.Panel2Collapsed = true;
            UpdateDockMenu(IsToolPage(first), separated || state.FirstFloating || state.SecondFloating);
            RememberDockDistance(split, IsToolPage(first));
            SelectEditorPage(active);
        }

        private static Rectangle VisibleWorkspaceBounds(Rectangle bounds)
        {
            Rectangle area = Screen.FromRectangle(bounds).WorkingArea;
            int width = Math.Min(area.Width, Math.Max(280, bounds.Width));
            int height = Math.Min(area.Height, Math.Max(220, bounds.Height));
            return new Rectangle(Math.Max(area.Left, Math.Min(bounds.X, area.Right - width)),
                Math.Max(area.Top, Math.Min(bounds.Y, area.Bottom - height)), width, height);
        }

        private MAXForgeWorkspace FindWorkspace(string name)
        {
            foreach (MAXForgeWorkspace workspace in settings.Workspaces)
                if (workspace != null && workspace.Version == 1 && String.Equals(workspace.Name, name, StringComparison.OrdinalIgnoreCase)) return workspace;
            return null;
        }

        private void InitializeWorkspaces()
        {
            defaultWorkspace = CaptureWorkspace("Default");
            MAXForgeWorkspace startup = FindWorkspace(settings.StartupWorkspace);
            if (startup != null) RestoreWorkspace(startup);
            else { activeWorkspace = "Default"; workspaceDropDown.Text = "Workspace: Default"; }
        }

        private void WorkspaceMenu_Opening(object sender, EventArgs e)
        {
            // Only the preset list is dynamic; fixed commands and name input are Designer-owned.
            while (workspacePresets.DropDownItems.Count > 0)
            {
                ToolStripItem old = workspacePresets.DropDownItems[0];
                workspacePresets.DropDownItems.RemoveAt(0); old.Dispose();
            }
            foreach (MAXForgeWorkspace workspace in settings.Workspaces)
            {
                if (workspace == null || workspace.Version != 1 || String.IsNullOrEmpty(workspace.Name)) continue;
                ToolStripMenuItem item = new ToolStripMenuItem(workspace.Name.Replace("&", "&&"));
                item.Tag = workspace;
                item.Checked = String.Equals(activeWorkspace, workspace.Name, StringComparison.OrdinalIgnoreCase);
                item.Click += WorkspacePreset_Click;
                workspacePresets.DropDownItems.Add(item);
            }
            workspacePresets.Enabled = workspacePresets.DropDownItems.Count != 0;
            bool saved = FindWorkspace(activeWorkspace) != null;
            workspaceUpdate.Enabled = workspaceDelete.Enabled = saved;
            workspaceStartup.Checked = String.Equals(settings.StartupWorkspace, saved ? activeWorkspace : null, StringComparison.OrdinalIgnoreCase);
        }

        private void WorkspacePreset_Click(object sender, EventArgs e)
        { RestoreWorkspace((MAXForgeWorkspace)((ToolStripItem)sender).Tag); }
        private void WorkspaceDefault_Click(object sender, EventArgs e)
        { RestoreWorkspace(defaultWorkspace); }
        private void WorkspaceReset_Click(object sender, EventArgs e)
        { RestoreWorkspace(FindWorkspace(activeWorkspace) ?? defaultWorkspace); }

        private bool SaveWorkspaceSettings(MAXForgeSettings updated)
        {
            try { updated.Save(); settings.CopyFrom(updated); return true; }
            catch (Exception exception)
            {
                ShowError("Unable to save workspace settings." + Environment.NewLine + exception.Message);
                return false;
            }
        }

        private void WorkspaceSave_Click(object sender, EventArgs e)
        {
            string name = workspaceName.Text.Trim();
            if (name.Length == 0 || name.Length > 60 || String.Equals(name, "Default", StringComparison.OrdinalIgnoreCase) || FindWorkspace(name) != null)
            { ShowError("Enter a unique workspace name (1–60 characters). Default is reserved. Use Update to replace an existing preset."); return; }
            CancelEditorTabDrag();
            MAXForgeSettings updated = settings.Clone();
            updated.Workspaces.Add(CaptureWorkspace(name));
            if (!SaveWorkspaceSettings(updated)) return;
            activeWorkspace = name; workspaceDropDown.Text = "Workspace: " + name;
            workspaceName.Clear(); workspaceDropDown.HideDropDown();
            statusLabel.Text = "Workspace saved. Choose Use at startup to open it automatically.";
        }

        private void WorkspaceUpdate_Click(object sender, EventArgs e)
        {
            MAXForgeSettings updated = settings.Clone();
            for (int i = 0; i < updated.Workspaces.Count; i++)
                if (String.Equals(updated.Workspaces[i].Name, activeWorkspace, StringComparison.OrdinalIgnoreCase))
                { updated.Workspaces[i] = CaptureWorkspace(activeWorkspace); if (SaveWorkspaceSettings(updated)) statusLabel.Text = "Workspace updated: " + activeWorkspace; return; }
        }

        private void WorkspaceStartup_Click(object sender, EventArgs e)
        {
            MAXForgeSettings updated = settings.Clone();
            updated.StartupWorkspace = FindWorkspace(activeWorkspace) == null ? null : activeWorkspace;
            if (SaveWorkspaceSettings(updated)) statusLabel.Text = "Startup workspace: " + (updated.StartupWorkspace ?? "Default");
        }

        private void WorkspaceDelete_Click(object sender, EventArgs e)
        {
            MAXForgeSettings updated = settings.Clone();
            updated.Workspaces.RemoveAll(delegate(MAXForgeWorkspace item) { return String.Equals(item.Name, activeWorkspace, StringComparison.OrdinalIgnoreCase); });
            if (String.Equals(updated.StartupWorkspace, activeWorkspace, StringComparison.OrdinalIgnoreCase)) updated.StartupWorkspace = null;
            if (SaveWorkspaceSettings(updated)) RestoreWorkspace(defaultWorkspace);
        }
    }
}
