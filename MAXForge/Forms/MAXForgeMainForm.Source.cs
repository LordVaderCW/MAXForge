using System;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Compiler;
using MaxForge.Language;

namespace MAXForge
{
    public partial class MainForm
    {
        private bool displayingSource;
        private string projectedSource;
        private MAXForgeProject designerBaseline;
        private SyntaxTree designerTree;
        private Timer designerSyncTimer;
        private bool designerChangesPending;
        private bool HasSourceDocument { get { return currentProject != null && currentProject.SourceDocument != null; } }

        private void InitializeProjectSource()
        {
            editableAssetRevision++;
            ResetDesignDocuments();
            floaterProjectionRevision++;
            editingFloaterPanel = false;
            requestedFloaterSource = null;
            rolloutCanvas.SetSourceContext(null, null);
            rolloutCanvas.ShowFloaters(null, null);
            if (designerSyncTimer != null) designerSyncTimer.Stop();
            designerChangesPending = false;
            if (!HasSourceDocument)
                currentProject.SourceDocument = currentProject.Rollouts.Count == 0 ? currentProject.GlobalDeclarations ?? String.Empty :
                    new MAXForgeScriptGenerator().Generate(currentProject);
            designerTree = MaxScriptParser.Parse(new SourceText(currentProject.SourceDocument, null));
            designerBaseline = MAXForgeSourceSynchronizer.Snapshot(currentProject);
            projectedSource = null;
        }

        private void DisplaySource(string source)
        {
            displayingSource = true;
            try
            {
                richTextBoxScript.ReadOnly = !HasSourceDocument;
                if (richTextBoxScript.Text != source) richTextBoxScript.Text = source;
            }
            finally { displayingSource = false; }
        }

        private void QueueDesignerChange()
        {
            if (updatingInterface || !HasSourceDocument) return;
            designerChangesPending = true;
            if (designerSyncTimer == null)
            {
                designerSyncTimer = new Timer(components);
                designerSyncTimer.Interval = 200;
                designerSyncTimer.Tick += delegate { if (Control.MouseButtons == MouseButtons.None) FlushDesignerChanges(); };
            }
            designerSyncTimer.Start();
            projectModified = true;
            RefreshApplicationState();
        }

        private void FlushDesignerChanges()
        {
            if (!designerChangesPending) return;
            designerChangesPending = false;
            if (designerSyncTimer != null) designerSyncTimer.Stop();
            SynchronizeDesignerSource();
        }

        private void SynchronizeDesignerSource()
        {
            if (updatingInterface || !HasSourceDocument || designerBaseline == null) return;
            try
            {
                string source = MAXForgeSourceSynchronizer.Update(designerTree, designerBaseline, currentProject);
                displayingSource = true;
                try { richTextBoxScript.ApplySourceChange(currentProject.SourceDocument, source); }
                finally { displayingSource = false; }
                currentProject.SourceDocument = source;
                designerTree = MaxScriptParser.Parse(new SourceText(source, null));
                rolloutCanvas.SetSourceContext(designerTree, currentProject.Sources.ActiveFile == null ? null : currentProject.Sources.ActiveFile.Path);
                designerBaseline = MAXForgeSourceSynchronizer.Snapshot(currentProject);
                projectedSource = source;
                RefreshEvents();
                RefreshEditableAssets();
            }
            catch (InvalidOperationException exception)
            {
                // Roll back the visual transaction, never the user's source document.
                ReplaceDesignerModels(MAXForgeSourceSynchronizer.Snapshot(designerBaseline));
                projectedSource = null;
                statusLabel.Text = "Designer change not applied: " + exception.Message;
                WriteOutput(statusLabel.Text);
            }
        }

        private void ReplaceDesignerModels(MAXForgeProject model)
        {
            string rolloutName = currentRollout == null ? null : currentRollout.Name;
            string rolloutOwner = currentRollout == null ? null : currentRollout.SourceOwner;
            string controlName = rolloutCanvas.SelectedDefinition == null ? null : rolloutCanvas.SelectedDefinition.Name;
            bool previous = updatingInterface;
            updatingInterface = true;
            try
            {
                currentProject.ClearRollouts();
                foreach (MAXForgeRollout rollout in model.Rollouts) currentProject.AddRollout(rollout);
                currentRollout = currentProject.FindRollout(rolloutName, rolloutOwner) ?? currentProject.PrimaryRollout;
                rolloutCanvas.Rollout = currentRollout;
                propertyGrid1.SelectedObject = currentRollout;
                if (currentRollout != null && controlName != null)
                {
                    MAXForgeControlDefinition selected = currentRollout.FindControl(controlName);
                    if (selected != null) { rolloutCanvas.SelectControl(selected.Id); propertyGrid1.SelectedObject = selected; }
                }
                RefreshProjectTree(); RefreshApplicationState();
            }
            finally { updatingInterface = previous; }
        }

        private void ProjectSourceChanged(object sender, EventArgs e)
        {
            if (displayingSource || updatingInterface || !HasSourceDocument) return;
            floaterProjectionRevision++;
            if (designerChangesPending)
            {
                designerChangesPending = false;
                designerSyncTimer.Stop();
                ReplaceDesignerModels(MAXForgeSourceSynchronizer.Snapshot(designerBaseline));
            }
            currentProject.SourceDocument = richTextBoxScript.Text;
            projectModified = true;
            RefreshApplicationState();
            statusLabel.Text = "Source edited; updating designer...";
            RefreshEvents();
        }

        private void ProjectSourceAnalyzed(object sender, EventArgs e)
        {
            if (updatingInterface || designerChangesPending || !HasSourceDocument || richTextBoxScript.LatestAnalysis == null) return;
            SyntaxTree tree = richTextBoxScript.LatestAnalysis.Tree;
            string source = tree.Source.Text;
            if (currentProject.Sources.ActiveFile != null) richTextBoxScript.RefreshRelatedFiles(currentProject.Sources);
            if (source != currentProject.SourceDocument || source == projectedSource) return;
            RolloutSourceProjection projection = richTextBoxScript.LatestRolloutProjection;
            if (projection == null) return;
            projectedSource = source;
            if (!projection.CanApply)
            {
                statusLabel.Text = "Source incomplete: retaining the last valid design. Finish the source before changing its layout.";
                foreach (string message in projection.Messages) WriteOutput(message);
                return;
            }
            MAXForgeProject model = new MAXForgeProject();
            ISourcePropertyEdit selectedHost = propertyGrid1.SelectedObject as ISourcePropertyEdit;
            foreach (MAXForgeRollout rollout in projection.Rollouts)
            {
                MAXForgeRollout old = currentProject.FindRollout(rollout.Name, rollout.SourceOwner);
                if (old != null)
                {
                    rollout.Id = old.Id; rollout.Declarations = old.Declarations; rollout.OpenHandler = old.OpenHandler; rollout.CloseHandler = old.CloseHandler;
                    foreach (MAXForgeControlDefinition control in rollout.Controls)
                    {
                        MAXForgeControlDefinition previous = old.FindControl(control.Name);
                        if (previous != null) { control.Id = previous.Id; foreach (System.Collections.Generic.KeyValuePair<string, string> handler in previous.EventHandlers) control.EventHandlers[handler.Key] = handler.Value; }
                    }
                }
                model.AddRollout(rollout);
            }
            designerTree = tree;
            rolloutCanvas.SetSourceContext(tree, currentProject.Sources.ActiveFile == null ? null : currentProject.Sources.ActiveFile.Path);
            ReplaceDesignerModels(model);
            if (selectedHost != null) RestoreSourcePropertySelection(selectedHost);
            designerBaseline = MAXForgeSourceSynchronizer.Snapshot(currentProject);
            statusLabel.Text = "Source and designer synchronized.";
            SelectRequestedFloaterSource();
            RefreshProjectFloaters(tree);
            RefreshEditableAssets();
            RefreshEvents();
            int count = 0;
            foreach (string message in projection.Messages)
            { if (count++ == 20) break; WriteOutput(message); }
        }
    }
}
