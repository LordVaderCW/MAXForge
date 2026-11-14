using System;
using System.Windows.Forms;
using MAXForge;
using MAXForge.Core;
using MAXForge.Compiler;

internal static class BuildSmokeTests
{
    private static int failures;

    [STAThread]
    private static int Main(string[] args)
    {
        Run("Clone preserves independent source", TestClone);
        Run("Compiler preserves source in both formats", TestGeneration);
        Run("Compiler rejects duplicate control names", TestDuplicateNames);
        Run("Radio labels generation and source-preserving edits", TestRadioLabels);
        Run("Group frame movement preserves flat declarations and handlers", TestGroupPositions);
        Run("API lookup, overloads and snapshot isolation", ApiRegistryTests.LookupAndIsolation);
        Run("API evidence and version boundaries", ApiRegistryTests.EvidenceAndVersions);
        Run("API invalid metadata rejection", ApiRegistryTests.InvalidMetadata);
        Run("API storage round trip and failed save", ApiRegistryTests.StorageRoundTrip);
        Run("API unsafe and unknown XML rejection", ApiRegistryTests.UnsafeAndUnknownXml);
        Run("Bundled Autodesk catalogue provenance", ApiBrowserTests.SeedCatalogue);
        if (Array.IndexOf(args, "--startup") >= 0)
        {
            Run("MainForm initializes and closes", TestStartup);
            Run("API catalogue menu, search and details", ApiBrowserTests.MenuAndSearch);
            Run("API catalogue closes during loading", ApiBrowserTests.CloseDuringLoad);
        }
        Console.WriteLine("Failures: " + failures);
        return failures == 0 ? 0 : 1;
    }

    private static void Run(string name, Action test)
    {
        try
        {
            test();
            Console.WriteLine("PASS: " + name);
        }
        catch (Exception exception)
        {
            failures++;
            Console.Error.WriteLine("FAIL: " + name + Environment.NewLine + exception);
        }
    }

    private static MAXForgeProject CreateProject()
    {
        MAXForgeProject project = new MAXForgeProject();
        project.Name = "SmokeUtility";
        project.GlobalDeclarations = "global smokeValue = 1";
        MAXForgeRollout rollout = new MAXForgeRollout();
        rollout.Name = "smokeRollout";
        rollout.Declarations = "local localValue = 2";
        MAXForgeControlDefinition button = new MAXForgeControlDefinition();
        button.Name = "smokeButton";
        button.ControlType = "button";
        button.SetEventHandler("pressed", "localValue = localValue + 1");
        button.SetProperty("tooltip", "\"Smoke test\"");
        rollout.AddControl(button);
        project.AddRollout(rollout);
        return project;
    }

    private static void TestClone()
    {
        MAXForgeProject original = CreateProject();
        MAXForgeProject copy = original.Clone();
        MAXForgeControlDefinition originalButton = original.PrimaryRollout.Controls[0];
        MAXForgeControlDefinition copiedButton = copy.PrimaryRollout.Controls[0];
        Require(copy.Id != original.Id && copy.PrimaryRollout.Id != original.PrimaryRollout.Id &&
            copiedButton.Id != originalButton.Id, "Cloned identities must be independent.");
        Require(copy.GlobalDeclarations == original.GlobalDeclarations &&
            copiedButton.GetEventHandler("pressed") == originalButton.GetEventHandler("pressed"),
            "Source was lost during cloning.");
        copiedButton.SetEventHandler("pressed", "localValue = 0");
        copiedButton.SetProperty("tooltip", "\"Changed\"");
        Require(originalButton.GetEventHandler("pressed") == "localValue = localValue + 1" &&
            originalButton.GetProperty("tooltip") == "\"Smoke test\"", "Clone changed the original.");
    }

    private static void TestGeneration()
    {
        MAXForgeProject project = CreateProject();
        MAXForgeScriptGenerator generator = new MAXForgeScriptGenerator();
        foreach (bool macro in new bool[] { false, true })
        {
            project.GenerateMacroScript = macro;
            string source = generator.Generate(project);
            Require(source.Contains(project.GlobalDeclarations) &&
                source.Contains(project.PrimaryRollout.Declarations) &&
                source.Contains("on smokeButton pressed do") &&
                source.Contains("localValue = localValue + 1"), "Generation lost stored source.");
            Require(source.Contains("macroScript SmokeUtility") == macro, "Incorrect output format.");
            Require(MAXForgeScriptGenerator.GetFileExtension(project) == (macro ? ".mcr" : ".ms"),
                "Incorrect export extension.");
        }
    }

    private static void TestDuplicateNames()
    {
        MAXForgeProject project = CreateProject();
        MAXForgeControlDefinition second = new MAXForgeControlDefinition();
        second.Name = "secondButton";
        project.PrimaryRollout.AddControl(second);
        second.Name = "SMOKEBUTTON";
        try
        {
            new MAXForgeScriptGenerator().Generate(project);
        }
        catch (InvalidOperationException)
        {
            return;
        }
        throw new InvalidOperationException("Duplicate names were accepted.");
    }

    private static void TestRadioLabels()
    {
        MAXForgeRollout rollout = new MAXForgeRollout();
        MAXForgeControlDefinition radio = new MAXForgeControlDefinition { Name = "choices", ControlType = "radiobuttons" };
        rollout.AddControl(radio);
        string generated = new MAXForgeRolloutGenerator().Generate(rollout);
        Require(generated.Contains("labels:" + MAXForgeControlDefinition.DefaultRadioLabels), "Missing required radio labels.");
        radio.Labels = "#(\"Small\", \"Large\")";
        generated = new MAXForgeRolloutGenerator().Generate(rollout);
        Require(generated.Contains("labels:" + radio.Labels) && generated.IndexOf("labels:") == generated.LastIndexOf("labels:"), "Labels duplicated or replaced.");
        string source = "rollout r \"R\" (radiobuttons choices \"Size\" labels:#(\"Old\")\n on choices changed n do print n)\n-- keep me";
        MaxForge.Language.SyntaxTree tree = MaxForge.Language.MaxScriptParser.Parse(new MaxForge.Language.SourceText(source, null));
        MAXForgeProject project = new MAXForgeProject { SourceDocument = source };
        project.AddRollout(MaxForge.Language.RolloutSourceProjection.Create(tree).Rollouts[0]);
        MAXForgeProject before = MAXForgeSourceSynchronizer.Snapshot(project);
        project.PrimaryRollout.Controls[0].Labels = radio.Labels;
        string edited = MAXForgeSourceSynchronizer.Update(tree, before, project);
        Require(edited.Contains("labels:" + radio.Labels) && edited.Contains("on choices changed n do print n") && edited.EndsWith("-- keep me"), "Labels edit lost custom source.");
        Require(project.Clone().PrimaryRollout.Controls[0].Labels == radio.Labels, "Labels lost on clone.");
    }

    private static void TestGroupPositions()
    {
        string source = "rollout r \"R\" (\n groupBox frame \"Group\" pos:[20,20] width:200 height:120\n button child \"Child\" pos:[40,60] width:80 height:24\n on child pressed do print \"preserved\"\n)\n-- custom footer";
        MaxForge.Language.SyntaxTree tree = MaxForge.Language.MaxScriptParser.Parse(new MaxForge.Language.SourceText(source, null));
        MAXForgeProject project = new MAXForgeProject { SourceDocument = source };
        project.AddRollout(MaxForge.Language.RolloutSourceProjection.Create(tree).Rollouts[0]);
        MAXForgeProject before = MAXForgeSourceSynchronizer.Snapshot(project);
        foreach (MAXForgeControlDefinition item in project.PrimaryRollout.Controls) { item.X += 30; item.Y += 20; }
        string updated = MAXForgeSourceSynchronizer.Update(tree, before, project);
        Require(updated.Contains("pos:[50,40]") && updated.Contains("pos:[70,80]") && updated.Contains("on child pressed do print \"preserved\"") && updated.EndsWith("-- custom footer"), "Moving frame/children lost positions or authored source.");
        Require(MaxForge.Language.RolloutSourceProjection.Create(MaxForge.Language.MaxScriptParser.Parse(new MaxForge.Language.SourceText(updated, null))).Rollouts[0].Controls.Count == 2, "Flat native control declarations were changed into unsupported nesting.");
    }

    private static void TestStartup()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        bool shown = false;
        using (MainForm form = new MainForm())
        {
            form.ShowInTaskbar = false;
            form.Opacity = 0;
            form.Shown += delegate
            {
                shown = true;
                form.BeginInvoke(new MethodInvoker(form.Close));
            };
            Application.Run(form);
        }
        Require(shown, "The form did not reach its Shown event.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
