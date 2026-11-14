using System;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using MAXForge.Controls;
using MaxForge.MaxScriptAPI;
using MaxForge.Runtime;

namespace MAXForge.Forms
{
    /// <summary>Search, evidence inspection and explicit catalogue import/export.</summary>
    public sealed partial class MAXForgeApiBrowserForm : Form
    {
        private readonly BackgroundWorker loader = new BackgroundWorker();
        private readonly BackgroundWorker searchWorker = new BackgroundWorker();
        private ReadOnlyCollection<ApiSearchResult> visibleMatches;
        private SearchWork pendingSearch;
        private SearchWork activeSearch;
        private long searchGeneration;
        private string operationMessage;
        private string operationDetails;
        private readonly Font browserFont;
        private ApiRegistry registry;
        private Uri documentationUri;
        private bool loadingStarted;

        private sealed class CatalogueWork
        {
            internal ApiRegistry Registry;
            internal string Path;
            internal bool DiscoveryReport;
            internal bool Export;
        }

        private sealed class CatalogueResult
        {
            internal ApiRegistry Registry;
            internal string Message;
            internal string Details;
        }

        private sealed class SearchWork
        {
            internal ApiRegistry Registry;
            internal string Prefix;
            internal ApiSymbolKind? Kind;
            internal int? Version;
            internal long Generation;
            private readonly CancellationTokenSource cancellation = new CancellationTokenSource();
            private readonly object gate = new object();
            private bool finished;
            internal CancellationToken Token { get; private set; }
            internal SearchWork() { Token = cancellation.Token; }
            internal void Cancel() { lock (gate) { if (!finished) cancellation.Cancel(); } }
            internal void Finish() { lock (gate) { if (!finished) { finished = true; cancellation.Dispose(); } } }
        }

        /// <summary>Creates the browser; the catalogue loads only when the window is first shown.</summary>
        public MAXForgeApiBrowserForm()
        {
            InitializeComponent();
            browserFont = Font;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) { return; }
            category.Items.Add("All categories");
            foreach (ApiSymbolKind kind in Enum.GetValues(typeof(ApiSymbolKind))) { category.Items.Add(kind); }
            category.SelectedIndex = 0;
            MAXForgeThemeManager.Register(this);
            loader.DoWork += LoadCatalogue;
            loader.RunWorkerCompleted += CatalogueLoaded;
            searchWorker.DoWork += SearchCatalogue;
            searchWorker.RunWorkerCompleted += SearchCompleted;
        }

        private void CloseBrowser(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>Starts background loading after a UI synchronization context exists.</summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!loadingStarted && !IsDisposed && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                loadingStarted = true;
                loader.RunWorkerAsync();
            }
        }

        private static void LoadCatalogue(object sender, DoWorkEventArgs e)
        {
            CatalogueWork work = e.Argument as CatalogueWork;
            if (work == null)
            {
                e.Result = new CatalogueResult { Registry = MAXForge.Services.ApiCatalogueSession.Snapshot() };
                return;
            }
            if (work.Export)
            {
                ApiCatalogStorage.Save(work.Registry, work.Path);
                e.Result = new CatalogueResult { Registry = work.Registry, Message = "Catalogue exported.", Details = work.Path };
                return;
            }
            ApiRegistry incoming;
            StringBuilder notes = new StringBuilder();
            if (work.DiscoveryReport)
            {
                DiscoveryReport report = DiscoveryReportStorage.Load(work.Path);
                DiscoveryConversion conversion = DiscoveryCatalogConverter.Convert(report);
                incoming = conversion.Registry;
                notes.AppendLine("Discovery report: " + report.Id + " (" + report.Outcome + ")");
                foreach (string diagnostic in conversion.Diagnostics) notes.AppendLine(diagnostic);
            }
            else incoming = ApiCatalogStorage.Load(work.Path);
            ApiMergeResult merge = MAXForge.Services.ApiCatalogueSession.Import(incoming);
            foreach (string conflict in merge.Conflicts) notes.AppendLine(conflict);
            notes.AppendLine("Source: " + work.Path);
            notes.AppendLine("Export to retain imported records after closing MAXForge.");
            e.Result = new CatalogueResult { Registry = merge.Registry,
                Message = String.Format(CultureInfo.InvariantCulture, "Imported {0} records; {1} unchanged. Export to retain this session.",
                    merge.Added, merge.Unchanged), Details = notes.ToString() };
        }

        private void CatalogueLoaded(object sender, RunWorkerCompletedEventArgs e)
        {
            if (IsDisposed || Disposing) { return; }
            if (e.Error != null)
            {
                status.Text = "Catalogue operation failed. Existing records were retained.";
                details.Text = e.Error.Message;
                SetFiltersEnabled(registry != null);
                importCatalogue.Enabled = true;
                importReport.Enabled = true;
                return;
            }
            CatalogueResult result = (CatalogueResult)e.Result;
            registry = result.Registry;
            SetFiltersEnabled(true);
            RefreshResults(this, EventArgs.Empty);
            operationMessage = result.Message;
            operationDetails = result.Details;
            if (result.Message != null) status.Text = result.Message;
            if (result.Details != null)
            {
                details.Text = result.Details;
                documentationUri = null;
                documentation.Enabled = false;
            }
            search.Focus();
        }

        private void ImportCatalogue(object sender, EventArgs e) { ChooseImport(false); }
        private void ImportReport(object sender, EventArgs e) { ChooseImport(true); }

        private void DiscoverRuntime(object sender, EventArgs e)
        {
            if (loader.IsBusy) return;
            using (MAXForgeDiscoveryForm dialog = new MAXForgeDiscoveryForm())
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.ReportPath != null)
                    BeginCatalogueWork(new CatalogueWork { Registry = registry ?? new ApiRegistry(new ApiCatalog()),
                        Path = dialog.ReportPath, DiscoveryReport = true });
        }

        private void ChooseImport(bool report)
        {
            if (loader.IsBusy) return;
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = report ? "Import MAXForge discovery report" : "Import API catalogue";
                dialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                BeginCatalogueWork(new CatalogueWork { Registry = registry ?? new ApiRegistry(new ApiCatalog()),
                    Path = dialog.FileName, DiscoveryReport = report });
            }
        }

        private void ExportCatalogue(object sender, EventArgs e)
        {
            if (loader.IsBusy || registry == null) return;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Export API catalogue";
                dialog.Filter = "API catalogue (*.xml)|*.xml";
                dialog.DefaultExt = "xml";
                dialog.AddExtension = true;
                dialog.FileName = "MAXForgeApiCatalog.xml";
                dialog.OverwritePrompt = true;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                BeginCatalogueWork(new CatalogueWork { Registry = registry, Path = dialog.FileName, Export = true });
            }
        }

        private void BeginCatalogueWork(CatalogueWork work)
        {
            searchGeneration++;
            if (activeSearch != null) activeSearch.Cancel();
            if (pendingSearch != null) pendingSearch.Finish();
            pendingSearch = null;
            SetFiltersEnabled(false);
            documentation.Enabled = false;
            status.Text = work.Export ? "Exporting catalogue..." : "Importing and merging catalogue...";
            loader.RunWorkerAsync(work);
        }

        private void SetFiltersEnabled(bool enabled)
        {
            search.Enabled = enabled;
            category.Enabled = enabled;
            version.Enabled = enabled;
            results.Enabled = enabled;
            importCatalogue.Enabled = enabled;
            importReport.Enabled = enabled;
            exportCatalogue.Enabled = enabled;
            discoverRuntime.Enabled = enabled;
        }

        private void RefreshResults(object sender, EventArgs e)
        {
            if (registry == null) { return; }
            searchGeneration++;
            if (activeSearch != null) activeSearch.Cancel();
            if (pendingSearch != null) pendingSearch.Finish();
            pendingSearch = null;
            operationMessage = null;
            operationDetails = null;
            visibleMatches = null;
            results.RowCount = 0;
            details.Clear();
            documentation.Enabled = false;
            documentationUri = null;
            int parsed;
            int? target = null;
            if (!String.IsNullOrWhiteSpace(version.Text))
            {
                if (!Int32.TryParse(version.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out parsed) ||
                    parsed < 1000 || parsed > 9999)
                {
                    status.Text = "Enter a four-digit release year, or leave it blank.";
                    return;
                }
                target = parsed;
            }
            ApiSymbolKind? kind = category.SelectedItem is ApiSymbolKind
                ? (ApiSymbolKind?)category.SelectedItem : null;
            pendingSearch = new SearchWork { Registry = registry, Prefix = search.Text.Trim(), Kind = kind,
                Version = target, Generation = searchGeneration };
            status.Text = "Searching catalogue...";
            StartPendingSearch();
        }

        private void StartPendingSearch()
        {
            if (searchWorker.IsBusy || pendingSearch == null || IsDisposed || Disposing) return;
            activeSearch = pendingSearch;
            pendingSearch = null;
            searchWorker.RunWorkerAsync(activeSearch);
        }

        private static void SearchCatalogue(object sender, DoWorkEventArgs e)
        {
            SearchWork work = (SearchWork)e.Argument;
            try { e.Result = work.Registry.Search(work.Prefix, work.Kind, work.Version, work.Token); }
            catch (OperationCanceledException) { e.Cancel = true; }
            finally { work.Finish(); }
        }

        private void SearchCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (IsDisposed || Disposing) return;
            bool current = activeSearch != null && activeSearch.Generation == searchGeneration;
            activeSearch = null;
            if (!current || e.Cancelled) { StartPendingSearch(); return; }
            if (e.Error != null)
            {
                status.Text = "Catalogue search failed.";
                details.Text = e.Error.Message;
                StartPendingSearch();
                return;
            }
            visibleMatches = (ReadOnlyCollection<ApiSearchResult>)e.Result;
            results.RowCount = visibleMatches.Count;
            results.Invalidate();
            status.Text = String.Format(CultureInfo.InvariantCulture,
                "{0} of {1} entries.", results.Rows.Count, registry.Count);
            if (results.Rows.Count > 0)
            {
                results.CurrentCell = results.Rows[0].Cells[0];
                results.Rows[0].Selected = true;
                ShowSelection(this, EventArgs.Empty);
            }
            if (operationMessage != null) status.Text = operationMessage;
            if (operationDetails != null)
            {
                details.Text = operationDetails;
                documentationUri = null;
                documentation.Enabled = false;
            }
            StartPendingSearch();
        }

        private void ResultCellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (visibleMatches == null || e.RowIndex < 0 || e.RowIndex >= visibleMatches.Count) return;
            ApiSearchResult match = visibleMatches[e.RowIndex];
            switch (e.ColumnIndex)
            {
                case 0: e.Value = match.Symbol.Name; break;
                case 1: e.Value = match.Symbol.Owner ?? "Global"; break;
                case 2: e.Value = match.Symbol.Kind.ToString(); break;
                case 3: e.Value = AvailabilityText(match.Availability); break;
            }
        }

        private static string AvailabilityText(ApiAvailability availability)
        {
            return availability == ApiAvailability.Available ? "Documented / observed" : availability.ToString();
        }

        private void ShowSelection(object sender, EventArgs e)
        {
            documentationUri = null;
            documentation.Enabled = false;
            int row = results.CurrentCell == null ? -1 : results.CurrentCell.RowIndex;
            ApiSearchResult match = visibleMatches == null || row < 0 || row >= visibleMatches.Count ? null : visibleMatches[row];
            if (match == null) { details.Clear(); return; }
            ApiSymbol symbol = match.Symbol;
            StringBuilder text = new StringBuilder();
            text.AppendLine(symbol.DisplayName ?? symbol.Name);
            text.AppendLine(symbol.Signature ?? "Signature not recorded.");
            text.AppendLine();
            text.AppendLine(symbol.Description);
            text.AppendLine("Origin: " + symbol.Origin);
            foreach (string domain in symbol.Categories) text.AppendLine("Domain: " + domain);
            foreach (string type in symbol.ApplicableTypes) text.AppendLine("Applicable type: " + type);
            foreach (string dependency in symbol.Dependencies) text.AppendLine("Dependency: " + dependency);
            if (symbol.DeprecatedVersion.HasValue) text.AppendLine("Deprecated in: " + symbol.DeprecatedVersion.Value);
            if (!String.IsNullOrWhiteSpace(symbol.ReturnType)) { text.AppendLine("Returns: " + symbol.ReturnType); }
            if (!String.IsNullOrEmpty(symbol.PropertyAccess)) { text.AppendLine("Access: " + symbol.PropertyAccess); }
            foreach (ApiParameter parameter in symbol.Parameters)
            {
                text.AppendLine("Parameter: " + parameter.Name + " | " + (parameter.Type ?? "Type unknown") +
                    " | " + (parameter.Optional.HasValue ? (parameter.Optional.Value ? "Optional" : "Required") : "Optionality unknown"));
                if (parameter.Named.HasValue) text.AppendLine(parameter.Named.Value ? "  Named argument" : "  Positional argument");
                if (parameter.DefaultValue != null) text.AppendLine("  Default: " + parameter.DefaultValue);
                if (parameter.Description != null) text.AppendLine("  " + parameter.Description);
            }
            text.AppendLine();
            text.AppendLine("Evidence: " + AvailabilityText(match.Availability));
            foreach (ApiEvidence evidence in symbol.Evidence)
            {
                text.AppendLine(evidence.Kind + " | " + evidence.FirstVersion + " - " + evidence.LastVersion);
                text.AppendLine(evidence.Notes);
                text.AppendLine(evidence.Source);
                if (evidence.DiscoveryStatus != ApiDiscoveryStatus.NotAttempted)
                    text.AppendLine("Discovery: " + evidence.DiscoveryStatus);
                if (evidence.RuntimeVersion != null) text.AppendLine("Runtime: " + evidence.RuntimeVersion);
                if (evidence.PluginConfiguration != null) text.AppendLine("Plugin fingerprint: " + evidence.PluginConfiguration);
                if (evidence.ObservedUtc != null) text.AppendLine("Observed UTC: " + evidence.ObservedUtc);
                Uri uri;
                if (documentationUri == null && evidence.Kind == ApiEvidenceKind.Documentation &&
                    Uri.TryCreate(evidence.Source, UriKind.Absolute, out uri) &&
                    uri.Scheme == Uri.UriSchemeHttps && uri.Host == "help.autodesk.com") { documentationUri = uri; }
            }
            foreach (string reference in symbol.Documentation) text.AppendLine("Documentation: " + reference);
            details.Text = text.ToString();
            documentation.Enabled = documentationUri != null;
        }

        private void OpenDocumentation(object sender, EventArgs e)
        {
            if (documentationUri == null) { return; }
            try
            {
                ProcessStartInfo start = new ProcessStartInfo(documentationUri.AbsoluteUri);
                start.UseShellExecute = true;
                using (Process process = Process.Start(start)) { }
            }
            catch (Win32Exception exception) { status.Text = "Unable to open help: " + exception.Message; }
            catch (InvalidOperationException exception) { status.Text = "Unable to open help: " + exception.Message; }
        }

        /// <summary>Releases event subscriptions and owned UI resources, including during loading.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                loader.DoWork -= LoadCatalogue;
                loader.RunWorkerCompleted -= CatalogueLoaded;
                loader.Dispose();
                searchGeneration++;
                if (activeSearch != null) activeSearch.Cancel();
                if (pendingSearch != null) pendingSearch.Finish();
                pendingSearch = null;
                searchWorker.DoWork -= SearchCatalogue;
                searchWorker.RunWorkerCompleted -= SearchCompleted;
                searchWorker.Dispose();
                MAXForgeThemeManager.Unregister(this);
                if (components != null) { components.Dispose(); }
            }
            base.Dispose(disposing);
            if (disposing && browserFont != null) { browserFont.Dispose(); }
        }
    }
}
