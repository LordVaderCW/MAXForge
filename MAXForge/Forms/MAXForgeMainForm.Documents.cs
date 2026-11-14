using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MAXForge.Core;
using MaxForge.Language;

namespace MAXForge
{
    public partial class MainForm
    {
        private void OpenScriptSource(string path)
        {
            System.ComponentModel.BackgroundWorker reader = new System.ComponentModel.BackgroundWorker();
            reader.DoWork += delegate(object sender, System.ComponentModel.DoWorkEventArgs e)
            { e.Result = ScriptPackage.Read((string)e.Argument); };
            reader.RunWorkerCompleted += delegate(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
            {
                reader.Dispose();
                if (IsDisposed || Disposing || !IsHandleCreated) return;
                // Do not rely on the caller's SynchronizationContext. It can have
                // been replaced by another component or absent during startup.
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (IsDisposed || Disposing) return;
                        Enabled = true; UseWaitCursor = false;
                        if (e.Error != null) { ShowError("Unable to open source. " + e.Error.Message); return; }
                        try { LoadScriptSource((LoadedScriptSource)e.Result); }
                        catch (Exception error) { ShowError("Unable to open source. " + error.Message); }
                    }));
                }
                catch (InvalidOperationException)
                {
                    // Closing the window can destroy its handle before posting.
                    if (!IsDisposed && !Disposing && IsHandleCreated) throw;
                }
            };
            Enabled = false; UseWaitCursor = true;
            reader.RunWorkerAsync(path);
        }

        private void LoadScriptSource(LoadedScriptSource source)
        {
            MAXForgeProject project = new MAXForgeProject();
            string name = Path.GetFileNameWithoutExtension(source.FullPath);
            // The filename is retained verbatim; only the project identifier needs sanitizing.
            string identifier = System.Text.RegularExpressions.Regex.Replace(name, "[^A-Za-z0-9_]", "_");
            if (!MAXForgeControlDefinition.IsValidIdentifier(identifier)) identifier = "Script_" + identifier;
            project.Name = identifier;
            project.ProjectDirectory = Path.GetDirectoryName(source.FullPath);
            project.GenerateCreateDialog = false;
            project.GenerateHeader = false;
            project.GenerateComments = false;
            project.GenerateMacroScript = String.Equals(Path.GetExtension(source.FullPath), ".mcr", StringComparison.OrdinalIgnoreCase);
            if (source.Sources != null) project.RestoreSources(source.Sources);
            else project.Sources.Add(Path.GetFileName(source.FullPath), source.Text);
            LoadProjectIntoWorkspace(project, null);
            SelectEditorPage(tabPageScript);
            WriteOutput("Opened source: " + source.FullPath + " [" + source.EncodingName + "]");
            WriteOutput("Loaded " + project.Sources.Files.Count + " source files and " + project.Sources.Assets.Count + " supporting assets. Save retains them in the MAXForge project; Export Project Sources preserves their folder structure.");
            if (project.Sources.IsMaxDirectoryLayout) WriteOutput("Package layout: legacy 3ds Max directories (scripts and UI). Path matches are static project navigation, not runtime validation.");
        }

        private void AddFloaterNodes(TreeNode projectNode)
        {
            if (designerTree == null || designerTree.Source.Text != currentProject.SourceDocument) return;
            foreach (FloaterSourceDefinition floater in FloaterSourceProjection.Find(designerTree))
            {
                TreeNode node = new TreeNode("Floater: " + floater.Name);
                node.Tag = floater; projectNode.Nodes.Add(node);
            }
            foreach (FloaterPanelSourceDefinition panel in FloaterSourceProjection.FindPanels(designerTree))
            {
                TreeNode node = new TreeNode("Panel: " + panel.Rollout + " → " + panel.Host);
                node.Tag = panel; projectNode.Nodes.Add(node);
            }
        }

        private bool ApplyFloaterPropertyEdit()
        {
            ISourcePropertyEdit floater = propertyGrid1.SelectedObject as ISourcePropertyEdit;
            if (floater == null) return false;
            try
            {
                string source = floater.Apply(currentProject.SourceDocument);
                richTextBoxScript.ApplySourceChange(currentProject.SourceDocument, source);
            }
            catch (InvalidOperationException error) { WriteOutput("Floater edit not applied: " + error.Message); }
            return true;
        }

        private void RestoreSourcePropertySelection(ISourcePropertyEdit previous)
        {
            if (treeViewProject.Nodes.Count == 0) return;
            foreach (TreeNode node in treeViewProject.Nodes[0].Nodes)
            {
                ISourcePropertyEdit item = node.Tag as ISourcePropertyEdit;
                if (item != null && item.Offset == previous.Offset && item.GetType() == previous.GetType())
                { propertyGrid1.SelectedObject = item; return; }
            }
        }

        private void EnsureSourceFiles()
        {
            if (currentProject.Sources.Files.Count == 0)
            {
                currentProject.Sources.Add(currentProject.Name + (currentProject.GenerateMacroScript ? ".mcr" : ".ms"), currentProject.SourceDocument);
                projectModified = true;
                bool previous = updatingInterface; updatingInterface = true;
                try { richTextBoxScript.ShowDocument(currentProject.Sources.ActiveFile.Path, currentProject.SourceDocument); }
                finally { updatingInterface = previous; }
                richTextBoxScript.ShowSourceFiles(currentProject.Sources);
                RefreshProjectTree(); RefreshApplicationState();
            }
        }

        private void NewSourceFile(object sender, EventArgs e)
        {
            if (currentProject == null) return;
            if (String.IsNullOrEmpty(currentProjectPath) && !SaveCurrentProject()) return;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "New project source file";
                dialog.Filter = "MAXScript (*.ms)|*.ms|MacroScript (*.mcr)|*.mcr";
                dialog.DefaultExt = "ms";
                dialog.InitialDirectory = Path.GetDirectoryName(currentProjectPath);
                dialog.FileName = "NewScript.ms";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    string root = Path.GetFullPath(Path.GetDirectoryName(currentProjectPath)).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                    string path = Path.GetFullPath(dialog.FileName);
                    if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Choose a path inside the project directory.");
                    if (File.Exists(path)) throw new InvalidOperationException("This file already exists. Choose a new source path.");
                    FlushDesignerChanges(); EnsureSourceFiles();
                    ProjectSourceFile file = currentProject.Sources.Add(path.Substring(root.Length), String.Empty);
                    ActivateSourceFile(file.Path);
                    projectModified = true; RefreshApplicationState();
                    WriteOutput("Added project source: " + file.Path + ". Save Project retains its contents; Export Project Sources writes the files.");
                }
                catch (Exception error) { ShowError("Unable to add source file. " + error.Message); }
            }
        }

        private void SourceDocumentRequested(object sender, MAXForge.Controls.SourceDocumentEventArgs e)
        {
            if (currentProject != null) ActivateSourceFile(e.Path);
        }

        private void ActivateSourceFile(string path)
        {
            if (currentProject.Sources.Find(path) == null) return;
            FlushDesignerChanges();
            bool previous = updatingInterface;
            updatingInterface = true;
            try
            {
                currentProject.Sources.Activate(path);
                currentProject.ClearRollouts(); currentRollout = null;
                rolloutCanvas.Rollout = null; propertyGrid1.SelectedObject = null;
                InitializeProjectSource();
                richTextBoxScript.ShowDocument(path, currentProject.SourceDocument);
                richTextBoxScript.ShowSourceFiles(currentProject.Sources);
                RefreshProjectTree(); RefreshApplicationState();
                SelectEditorPage(tabPageScript);
            }
            finally { updatingInterface = previous; }
        }

        private void ExportProjectSources(object sender, EventArgs e)
        {
            if (currentProject == null) return;
            FlushDesignerChanges();
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Choose an empty folder for the project sources and package assets, preserving their directory structure.";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (Directory.GetFileSystemEntries(dialog.SelectedPath).Length != 0)
                        throw new InvalidOperationException("Choose an empty destination folder.");
                    EnsureSourceFiles();
                    ScriptPackage.Export(currentProject.Sources, dialog.SelectedPath);
                    WriteOutput("Exported project sources and assets: " + dialog.SelectedPath);
                }
                catch (Exception error) { ShowError("Source export failed; any files already written remain in the destination. " + error.Message); }
            }
        }
    }
}
