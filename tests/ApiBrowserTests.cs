using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MAXForge;
using MAXForge.Forms;
using MaxForge.MaxScriptAPI;

internal static class ApiBrowserTests
{
    internal static void SeedCatalogue()
    {
        ApiRegistry registry = BuiltInApiCatalog.Load();
        Check(registry.Count == 65, "Bundled catalogue did not load all 65 entries.");
        Check(Object.ReferenceEquals(registry, BuiltInApiCatalog.Load()), "Registry is not cached.");
        Check(registry.FindByName("classOf")[0].Parameters.Count == 1, "Function parameter missing.");
        Check(registry.FindByName("pressed")[0].Owner == "button", "Event owner missing.");
        Check(registry.FindByName("fileIn")[0].Parameters[1].Named == true, "Named fileIn argument missing.");
        Check(registry.FindByName("newRolloutFloater")[0].Origin == ApiSymbolOrigin.BuiltIn, "Floater origin missing.");
        foreach (ApiSearchResult result in registry.Search("", null, 2026))
        {
            Check(result.Availability == (result.Symbol.Id.StartsWith("autodesk:events:") ? ApiAvailability.Unknown : ApiAvailability.Available), "Version-specific documentation evidence incorrect.");
            foreach (ApiEvidence evidence in result.Symbol.Evidence)
            {
                Check(evidence.Kind == ApiEvidenceKind.Documentation, "Seed incorrectly claims runtime validation.");
                Check(evidence.FirstVersion == evidence.LastVersion && (evidence.FirstVersion == 2026 || evidence.FirstVersion == 2024 || evidence.FirstVersion == 2020 || evidence.FirstVersion == 2022), "Seed extrapolates versions.");
                Check(new Uri(evidence.Source).Host == "help.autodesk.com", "Seed has no Autodesk provenance.");
            }
        }
        foreach (ApiSearchResult result in registry.Search("", null, 2025))
        { Check(result.Availability == ApiAvailability.Unknown, "Unverified release claimed available."); }
    }

    internal static void MenuAndSearch()
    {
        Exception failure = null;
        bool checkedBrowser = false;
        DateTime deadline = DateTime.UtcNow.AddSeconds(10);
        using (MainForm main = new MainForm())
        using (Timer timer = new Timer())
        {
            main.ShowInTaskbar = false;
            main.Opacity = 0;
            timer.Interval = 20;
            timer.Tick += delegate
            {
                MAXForgeApiBrowserForm browser = null;
                foreach (Form form in Application.OpenForms)
                {
                    browser = form as MAXForgeApiBrowserForm;
                    if (browser != null) { break; }
                }
                if (browser == null) { return; }
                browser.ShowInTaskbar = false;
                browser.Opacity = 0;
                TextBox search = Find<TextBox>(browser, "search");
                if (!search.Enabled && DateTime.UtcNow < deadline) { return; }
                timer.Stop();
                try
                {
                    Check(search.Enabled, "Browser did not finish loading.");
                    DataGridView results = Find<DataGridView>(browser, "results");
                    TextBox version = Find<TextBox>(browser, "version");
                    ComboBox category = Find<ComboBox>(browser, "category");
                    TextBox details = Find<TextBox>(browser, "details");
                    Button help = Find<Button>(browser, "documentation");
                    WaitForSearch(browser);
                    Check(results.Rows.Count == 65, "Initial catalogue results missing.");
                    search.Text = "CLASS";
                    WaitForSearch(browser);
                    Check(results.Rows.Count == 1 && details.Text.Contains("classOf <value>"), "Prefix selection/details failed.");
                    Check(help.Enabled && details.Text.Contains("https://help.autodesk.com/"), "Documentation source missing.");
                    version.Text = "2025";
                    WaitForSearch(browser);
                    Check(Convert.ToString(results.Rows[0].Cells[3].Value) == "Unknown", "Unknown evidence not visible.");
                    version.Text = "bad";
                    Check(results.Rows.Count == 0 && !help.Enabled && details.Text.Length == 0, "Invalid year left stale details.");
                    version.Text = "";
                    WaitForSearch(browser);
                    Check(results.Rows.Count == 1, "Blank release year rejected.");
                    version.Text = "2026";
                    search.Text = "";
                    category.SelectedItem = ApiSymbolKind.Event;
                    WaitForSearch(browser);
                    Check(results.Rows.Count == 50, "Event category filtering failed.");
                    search.Text = "noSuchEntry";
                    WaitForSearch(browser);
                    Check(results.Rows.Count == 0 && !help.Enabled, "Empty results retained a help target.");
                    category.SelectedIndex = 0;
                    search.Text = "";
                    WaitForSearch(browser);
                    Render(browser, "api-browser.png");
                    browser.Size = browser.MinimumSize;
                    browser.PerformLayout();
                    Render(browser, "api-browser-minimum.png");
                    checkedBrowser = true;
                }
                catch (Exception exception) { failure = exception; }
                finally { browser.Close(); }
            };
            main.Shown += delegate
            {
                main.BeginInvoke(new MethodInvoker(delegate
                {
                    try
                    {
                        ToolStripMenuItem tools = (ToolStripMenuItem)main.MainMenuStrip.Items["toolsToolStripMenuItem"];
                        ToolStripMenuItem catalogue = null;
                        foreach (ToolStripItem item in tools.DropDownItems)
                        { if (item.Text == "API Catalogue...") { catalogue = item as ToolStripMenuItem; } }
                        Check(catalogue != null && catalogue.Enabled, "Catalogue menu is unavailable without a project.");
                        timer.Start();
                        catalogue.PerformClick();
                    }
                    catch (Exception exception) { failure = exception; }
                    finally { timer.Stop(); main.Close(); }
                }));
            };
            Application.Run(main);
        }
        if (failure != null) { throw new InvalidOperationException("API browser integration failed.", failure); }
        Check(checkedBrowser, "Browser was not checked.");
    }

    internal static void CloseDuringLoad()
    {
        using (MAXForgeApiBrowserForm browser = new MAXForgeApiBrowserForm())
        {
            browser.ShowInTaskbar = false;
            browser.Opacity = 0;
            browser.Shown += delegate { browser.BeginInvoke(new MethodInvoker(browser.Close)); };
            Application.Run(browser);
        }
        // Drain an already posted completion callback after disposal.
        Application.DoEvents();
    }

    private static void WaitForSearch(Form browser)
    {
        Label status = Find<Label>(browser, "status");
        DateTime deadline = DateTime.UtcNow.AddSeconds(10);
        while (status.Text == "Searching catalogue...")
        {
            Application.DoEvents();
            System.Threading.Thread.Sleep(10);
            Check(DateTime.UtcNow < deadline, "Background catalogue search timed out.");
        }
    }

    private static T Find<T>(Control root, string name) where T : Control
    {
        Control[] matches = root.Controls.Find(name, true);
        Check(matches.Length == 1, "Missing or duplicate control: " + name);
        return (T)matches[0];
    }

    private static void Render(Form form, string name)
    {
        using (Bitmap bitmap = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
            bitmap.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name));
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) { throw new InvalidOperationException(message); }
    }
}
