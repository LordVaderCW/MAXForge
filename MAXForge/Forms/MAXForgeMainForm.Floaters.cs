using System;
using System.ComponentModel;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Designer;
using MaxForge.Language;

namespace MAXForge
{
    public partial class MainForm
    {
        private int floaterProjectionRevision;
        private bool floaterNavigationWired;
        private FloaterSourceRequestedEventArgs requestedFloaterSource;
        private bool editingFloaterPanel;

        private void RefreshProjectFloaters(SyntaxTree tree)
        {
            int revision = ++floaterProjectionRevision;
            if (!floaterNavigationWired)
            { rolloutCanvas.FloaterSourceRequested += OpenFloaterSource; floaterNavigationWired = true; }
            if (editingFloaterPanel || currentProject.Sources.ActiveFile == null || FloaterSourceProjection.Find(tree).Count == 0) return;
            ProjectSources sources = currentProject.Sources.Clone();
            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += delegate(object sender, DoWorkEventArgs e) { e.Result = ProjectFloaterProjection.Create(sources); };
            worker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs e)
            {
                worker.Dispose();
                if (IsDisposed || Disposing || !IsHandleCreated) return;
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (IsDisposed || Disposing || revision != floaterProjectionRevision) return;
                        if (e.Error != null) { WriteOutput("Floater preview unavailable: " + e.Error.Message); return; }
                        ProjectFloaterProjection projection = (ProjectFloaterProjection)e.Result;
                        if (projection.Floaters.Count > 0) ShowDesignOverview();
                        rolloutCanvas.ShowFloaters(projection, sources);
                        if (projection.Floaters.Count > 0)
                            statusLabel.Text = "Script UI preview: click headers to expand; right-click a header or double-click a control to edit its source.";
                    }));
                }
                catch (InvalidOperationException)
                { if (!IsDisposed && !Disposing && IsHandleCreated) throw; }
            };
            worker.RunWorkerAsync();
        }
        private void OpenFloaterSource(object sender, FloaterSourceRequestedEventArgs e)
        {
            MAXForgeProject owner = currentProject;
            // Defer switching until the preview's click handler has returned.
            BeginInvoke(new MethodInvoker(delegate
            {
                if (IsDisposed || currentProject != owner || currentProject == null || currentProject.Sources.Find(e.Path) == null) return;
                if (currentProject.Sources.ActiveFile.Path == e.Path && currentProject.FindRollout(e.RolloutName, e.SourceOwner ?? String.Empty) != null)
                {
                    requestedFloaterSource = e;
                    SelectRequestedFloaterSource();
                }
                else
                {
                    ActivateSourceFile(e.Path);
                    requestedFloaterSource = e;
                }
            }));
        }
        private void SelectRequestedFloaterSource()
        {
            if (requestedFloaterSource == null || currentProject.Sources.ActiveFile == null ||
                currentProject.Sources.ActiveFile.Path != requestedFloaterSource.Path) return;
            FloaterSourceRequestedEventArgs request = requestedFloaterSource; requestedFloaterSource = null;
            MAXForgeRollout target = currentProject.FindRollout(request.RolloutName, request.SourceOwner ?? String.Empty);
            if (target == null) return;
            editingFloaterPanel = true;
            OpenDesignDocument(request, target.Title);
            SelectRollout(target);
            MAXForgeControlDefinition control = target.FindControl(request.ControlName);
            if (control != null) { rolloutCanvas.SelectControl(control.Id); propertyGrid1.SelectedObject = control; }
            if (request.ShowCode)
            {
                SelectEditorPage(tabPageScript);
                richTextBoxScript.SelectSource(request.SourceOffset, request.SourceLength);
            }
            else SelectEditorPage(tabPageDesigner);
        }
    }
}
