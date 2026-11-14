using System;
using System.ComponentModel;
using System.Windows.Forms;
using MAXForge.Core;
using MaxForge.Language;

namespace MAXForge
{
    public partial class MainForm
    {
        private int editableAssetRevision;

        private void RefreshEditableAssets()
        {
            int revision = ++editableAssetRevision;
            rolloutCanvas.SetEditableAssets(null, null);
            if (!HasSourceDocument || currentRollout == null || !IsHandleCreated) return;
            if (currentRollout.Controls.Count == 0) return;
            MAXForgeProject project = currentProject;
            MAXForgeRollout target = currentRollout;
            string source = project.SourceDocument;
            ProjectSources sources = project.Sources.Clone();
            if (sources.ActiveFile == null) sources.Add("preview.ms", source);
            MAXForgeRollout snapshot = target.Clone();
            foreach (MAXForgeControlDefinition control in snapshot.Controls) control.Id = target.FindControl(control.Name).Id;
            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += delegate(object sender, DoWorkEventArgs e) { e.Result = ProjectFloaterProjection.ResolveRolloutImages(sources, snapshot); };
            worker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs e)
            {
                worker.Dispose();
                if (IsDisposed || Disposing || !IsHandleCreated) return;
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (IsDisposed || Disposing || revision != editableAssetRevision || currentProject != project ||
                            currentRollout != target || project.SourceDocument != source) return;
                        if (e.Error != null) { WriteOutput("Asset preview unavailable: " + e.Error.Message); return; }
                        rolloutCanvas.SetEditableAssets(sources, (ProjectFloaterProjection)e.Result);
                        propertyGrid1.Refresh();
                    }));
                }
                catch (InvalidOperationException) { if (!IsDisposed && !Disposing && IsHandleCreated) throw; }
            };
            worker.RunWorkerAsync();
        }
    }
}
