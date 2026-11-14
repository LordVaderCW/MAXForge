using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using MAXForge.Controls;
using MaxForge.Runtime;

namespace MAXForge.Forms
{
    public sealed partial class MAXForgeDiscoveryForm : Form
    {
        private readonly BackgroundWorker worker = new BackgroundWorker();
        private CancellationTokenSource cancellation;
        private bool closeWhenFinished;
        private readonly System.Drawing.Font ownedFont;

        private sealed class Work
        {
            internal string Installation;
            internal DiscoveryRequest Request;
            internal CancellationToken Cancellation;
        }

        public MAXForgeDiscoveryForm()
        {
            InitializeComponent();
            ownedFont = Font;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            operation.Items.Add("Class names and properties");
            operation.Items.Add("Interfaces on a named class");
            operation.Items.Add("Global names (no values)");
            operation.SelectedIndex = 0;
            worker.DoWork += DoWork;
            worker.RunWorkerCompleted += WorkCompleted;
            MAXForgeThemeManager.Register(this);
        }

        [Browsable(false)]
        public string ReportPath { get; private set; }

        private void DetectInstallations(object sender, EventArgs e)
        {
            if (worker.IsBusy) return;
            SetBusy(true);
            output.Text = "Searching registered installations...";
            worker.RunWorkerAsync();
        }

        private void BrowseInstallation(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select 3ds Max installation";
                dialog.Filter = "3ds Max (3dsmax.exe)|3dsmax.exe";
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) == DialogResult.OK) installation.Text = dialog.FileName;
            }
        }

        private void OperationChanged(object sender, EventArgs e)
        {
            targets.Enabled = operation.SelectedIndex != 2;
        }

        private void RunDiscovery(object sender, EventArgs e)
        {
            if (worker.IsBusy) return;
            int seconds;
            if (!Int32.TryParse(timeout.Text, NumberStyles.None, CultureInfo.InvariantCulture, out seconds) || seconds < 1 || seconds > 3600)
            { output.Text = "Timeout must be between 1 and 3600 seconds."; return; }
            if (String.IsNullOrWhiteSpace(installation.Text))
            { output.Text = "Select or enter the path to 3dsmax.exe."; return; }
            DiscoveryRequest request = new DiscoveryRequest { TimeoutSeconds = seconds };
            DiscoveryOperation selected = operation.SelectedIndex == 2 ? DiscoveryOperation.GlobalNames :
                operation.SelectedIndex == 1 ? DiscoveryOperation.ClassInterfaces : DiscoveryOperation.ClassPattern;
            if (selected == DiscoveryOperation.GlobalNames)
                request.Queries.Add(new DiscoveryQuery { Id = "globals", Operation = selected });
            else
                foreach (string line in targets.Lines)
                    if (!String.IsNullOrWhiteSpace(line)) request.Queries.Add(new DiscoveryQuery
                    {
                        Id = "query-" + (request.Queries.Count + 1).ToString(CultureInfo.InvariantCulture),
                        Operation = selected, Target = line.Trim()
                    });
            try { request.Validate(); }
            catch (ArgumentException error) { output.Text = error.Message; return; }
            cancellation = new CancellationTokenSource();
            ReportPath = null;
            SetBusy(true);
            output.Text = "Starting isolated 3ds Max Batch inspection. Logs and reports will be retained.";
            worker.RunWorkerAsync(new Work { Installation = installation.Text.Trim(), Request = request,
                Cancellation = cancellation.Token });
        }

        private static void DoWork(object sender, DoWorkEventArgs e)
        {
            Work work = e.Argument as Work;
            if (work == null) { e.Result = MaxInstallationLocator.FindInstalled(); return; }
            MaxInstallation selected = MaxInstallationLocator.Configure(work.Installation);
            string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MAXForge", "Discovery");
            DiscoveryRun run;
            try { run = new MaxDiscoveryService().Start(selected, work.Request, root, work.Cancellation).Result; }
            catch (AggregateException error) { throw new InvalidOperationException("Discovery failed.", error.Flatten()); }
            if (run.Report.Outcome == DiscoveryOutcome.Succeeded)
            {
                try { new DiscoveryCache(Path.Combine(root, "Cache")).Store(run.Report, work.Request); }
                catch (IOException error) { run.Report.Diagnostics.Add("Cache write failed: " + error.Message); }
                catch (UnauthorizedAccessException error) { run.Report.Diagnostics.Add("Cache write denied: " + error.Message); }
            }
            e.Result = run;
        }

        private void WorkCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (IsDisposed || Disposing) return;
            if (cancellation != null) { cancellation.Dispose(); cancellation = null; }
            if (e.Error != null)
                output.Text = "Operation failed: " + e.Error.GetBaseException().Message;
            else
            {
                InstallationSearchResult found = e.Result as InstallationSearchResult;
                if (found != null)
                {
                    string configured = installation.Text;
                    installation.Items.Clear();
                    StringBuilder text = new StringBuilder();
                    foreach (MaxInstallation item in found.Installations)
                    {
                        installation.Items.Add(item.ExecutablePath);
                        text.AppendLine(item.ProductName + " | " + item.ProductVersion + " | " + item.ExecutablePath);
                        if (item.BatchExecutablePath == null) text.AppendLine("Standalone Batch is unavailable for this installation.");
                    }
                    if (String.IsNullOrWhiteSpace(configured) && installation.Items.Count > 0) installation.SelectedIndex = 0;
                    else installation.Text = configured;
                    foreach (string diagnostic in found.Diagnostics) text.AppendLine(diagnostic);
                    if (found.Installations.Count == 0) text.AppendLine("No registered installation found. Browse to 3dsmax.exe to configure one.");
                    output.Text = text.ToString();
                }
                else ShowRun((DiscoveryRun)e.Result);
            }
            SetBusy(false);
            if (closeWhenFinished) Close();
        }

        private void ShowRun(DiscoveryRun run)
        {
            DiscoveryReport report = run.Report;
            StringBuilder text = new StringBuilder();
            text.AppendLine("Outcome: " + report.Outcome);
            text.AppendLine("Runtime: " + (report.RuntimeVersion ?? "Not identified"));
            text.AppendLine("Release year: " + (report.ReleaseYear.HasValue ? report.ReleaseYear.Value.ToString(CultureInfo.InvariantCulture) : "Unknown"));
            text.AppendLine("Plugin fingerprint: " + report.PluginConfiguration);
            text.AppendLine("Complete plugin inventory: " + report.PluginConfigurationVerified);
            foreach (RuntimeCapability capability in report.Capabilities)
                text.AppendLine(capability.Name + ": " + (capability.Available ? "present" : "not observed") + ". " + capability.Notes);
            foreach (DiscoveryObservation observation in report.Observations)
            {
                text.AppendLine(observation.QueryId + ": " + observation.Outcome + " | " + observation.Target);
                if (observation.Error != null) text.AppendLine(observation.Error);
            }
            foreach (string diagnostic in report.Diagnostics) text.AppendLine(diagnostic);
            if (run.ArtifactDirectory != null)
            {
                text.AppendLine("Artifacts: " + run.ArtifactDirectory);
                string path = Path.Combine(run.ArtifactDirectory, "report.xml");
                if (File.Exists(path) && report.Observations.Count > 0) ReportPath = path;
            }
            output.Text = text.ToString();
        }

        private void SetBusy(bool busy)
        {
            installation.Enabled = !busy;
            operation.Enabled = !busy;
            targets.Enabled = !busy && operation.SelectedIndex != 2;
            timeout.Enabled = !busy;
            detect.Enabled = !busy;
            browse.Enabled = !busy;
            run.Enabled = !busy;
            cancel.Enabled = busy && cancellation != null;
            import.Enabled = !busy && ReportPath != null;
        }

        private void CancelDiscovery(object sender, EventArgs e)
        {
            if (cancellation != null) cancellation.Cancel();
            cancel.Enabled = false;
        }
        private void ImportResult(object sender, EventArgs e)
        {
            if (worker.IsBusy || ReportPath == null) return;
            DialogResult = DialogResult.OK;
            Close();
        }
        private void CloseWindow(object sender, EventArgs e) { Close(); }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (worker.IsBusy)
            {
                closeWhenFinished = true;
                CancelDiscovery(this, EventArgs.Empty);
                e.Cancel = true;
                output.AppendText(Environment.NewLine + "Waiting for the owned discovery operation to stop...");
            }
            base.OnFormClosing(e);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (cancellation != null) cancellation.Cancel();
                worker.DoWork -= DoWork;
                worker.RunWorkerCompleted -= WorkCompleted;
                worker.Dispose();
                MAXForgeThemeManager.Unregister(this);
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
            if (disposing && ownedFont != null) ownedFont.Dispose();
        }
    }
}
