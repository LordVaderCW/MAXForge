using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Compiler;
using MAXForge.Designer;
using MaxForge.Language;

internal static class AssetPreviewTests
{
    private static int checks;
    private static void Check(bool value, string text) { if (!value) throw new Exception(text); checks++; }
    private static byte[] Pixels(Color left, Color right)
    {
        using (Bitmap bitmap = new Bitmap(2, 1))
        using (MemoryStream stream = new MemoryStream())
        { bitmap.SetPixel(0, 0, left); bitmap.SetPixel(1, 0, right); bitmap.Save(stream, ImageFormat.Png); return stream.ToArray(); }
    }
    private static MAXForgeRollout Rollout(ProjectSources sources)
    { return RolloutSourceProjection.Create(MaxScriptParser.Parse(new SourceText(sources.ActiveFile.Text, null))).Rollouts[0]; }
    private static PictureBox Picture(Control parent)
    { foreach (Control child in parent.Controls) { if (child is PictureBox) return (PictureBox)child; PictureBox nested = Picture(child); if (nested != null) return nested; } return null; }
    [STAThread]
    private static int Main()
    {
        try
        {
            byte[] pixels = Pixels(Color.Red, Color.Blue), mask = Pixels(Color.Black, Color.White);
            ProjectSources sources = new ProjectSources();
            sources.Add("scripts/main.ms", "global prefix = \"images/\"\nfileIn \"panels/view.ms\"");
            sources.Add("scripts/panels/view.ms", "rollout r \"Assets\" (\nlocal logo = prefix + \"logo.png\"\nbutton b images:#(logo, undefined, 1, 1, 1, 1, 1)\n)");
            sources.Add("unrelated.ms", "global prefix = \"wrong/\"\nrollout other \"Other\" (local logo = \"wrong.png\")");
            sources.AddAsset("scripts/images/logo.png", pixels); sources.Activate("scripts/panels/view.ms");
            MAXForgeRollout rollout = Rollout(sources);
            ProjectFloaterProjection result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.ImagePaths[rollout.Controls[0].Id] == "scripts/images/logo.png", "Linked entry globals/local image expression not resolved");
            Check(rollout.Controls[0].Images.Contains("logo"), "Source expression was replaced");
            sources.ActiveFile.Text = "rollout r \"Assets\" (bitmap b fileName:@\"../images/logo.png\")";
            rollout = Rollout(sources); result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.ImagePaths[rollout.Controls[0].Id] == "scripts/images/logo.png", "Relative/verbatim image reference not resolved");
            sources.ActiveFile.Text = "rollout r \"Assets\" (button b images:#(\"missing.png\", undefined, 1,1,1,1,1))";
            rollout = Rollout(sources); result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.ImagePaths.Count == 0, "Missing asset substituted");
            sources.ActiveFile.Text = "rollout r \"Assets\" (local logo = logo\nbutton b images:#(logo, undefined, 1,1,1,1,1))";
            rollout = Rollout(sources); result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.ImagePaths.Count == 0, "Cyclic asset evaluated");
            sources.ActiveFile.Text = "rollout r \"Assets\" (bitmap b fileName:\"logo.png\")";
            sources.AddAsset("logo.png", pixels); sources.AddAsset("scripts/logo.png", pixels);
            rollout = Rollout(sources); result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.ImagePaths.Count == 0, "Ambiguous packaged image chosen silently");

            sources.ActiveFile.Text = "rollout r \"Text\" (label version \"\"\non r open do (version.text = prefix + \"version\"))";
            rollout = Rollout(sources); result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.TextValues[rollout.Controls[0].Id] == "images/version", "Linked global caption was not resolved");
            sources.ActiveFile.Text = "rollout r \"Text\" (label version \"\"\non r open do (version.text = runtimeVersion()))";
            rollout = Rollout(sources); result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.TextValues.Count == 0, "Runtime caption call was guessed");
            sources.ActiveFile.Text = "rollout r \"Text\" (label version \"\"\non r open do (if runtimeFlag then version.text = \"conditional\"))";
            rollout = Rollout(sources); result = ProjectFloaterProjection.ResolveRolloutImages(sources, rollout);
            Check(result.TextValues.Count == 0, "Conditional caption was guessed");

            MAXForgeControlDefinition definition = new MAXForgeControlDefinition();
            definition.Images = "#(\"image.png\", \"mask.png\", 1, 1, 1, 1, 1)";
            using (MAXForgeDesignerControl visual = new MAXForgeDesignerControl())
            {
                visual.Definition = definition;
                MethodInfo set = typeof(MAXForgeDesignerControl).GetMethod("SetPreviewAssets", BindingFlags.Instance | BindingFlags.NonPublic);
                set.Invoke(visual, new object[] { new ProjectPackageAsset("image.png", pixels), new ProjectPackageAsset("mask.png", mask) });
                PictureBox picture = Picture(visual);
                Check(picture != null && ((Bitmap)picture.Image).GetPixel(0, 0).A == 255 && ((Bitmap)picture.Image).GetPixel(1, 0).A == 0, "Mask transparency incorrect");
                definition.Images = "#(\"image.png\", \"mask.png\", 1, 1, 1, 1, 1, true)";
                visual.SynchronizeFromDefinition();
                Check(((Bitmap)Picture(visual).Image).GetPixel(0, 0).A == 0 && ((Bitmap)Picture(visual).Image).GetPixel(1, 0).A == 255, "Mask inversion incorrect");
                definition.Images = "#(\"image.png\", undefined, 2, 2, 1, 1, 1)";
                set.Invoke(visual, new object[] { new ProjectPackageAsset("image.png", pixels), null });
                Check(Picture(visual).Image.Width == 1 && ((Bitmap)Picture(visual).Image).GetPixel(0, 0).B == 255, "Enabled image strip index ignored");
                definition.Enabled = false; visual.SynchronizeFromDefinition();
                Check(((Bitmap)Picture(visual).Image).GetPixel(0, 0).R == 255, "Disabled image strip index ignored");
                definition.Images = "#(\"image.png\", undefined, countFromRuntime(), 1, 1, 1, 1)";
                visual.SynchronizeFromDefinition();
                Check(Picture(visual) == null && definition.ImagePreviewStatus.Contains("computed"), "Computed strip was guessed");
                definition.Images = "#(\"image.png\", undefined, 1,1,1,1,1)";
                set.Invoke(visual, new object[] { new ProjectPackageAsset("image.png", new byte[] { 1, 2, 3 }), null });
                Check(Picture(visual) == null && definition.ImagePreviewStatus.Contains("unavailable"), "Corrupt bitmap not handled");
                set.Invoke(visual, new object[] { null, null });
                Check(Picture(visual) == null, "Stale image retained after clearing assets");
            }
            string text = "rollout r \"\" (local path = \"logo.png\"\nbutton b images:#(path,undefined,1,1,1,1,1)\non b pressed do print \"keep\")";
            SyntaxTree tree = MaxScriptParser.Parse(new SourceText(text, null));
            MAXForgeProject before = new MAXForgeProject(); before.SourceDocument = text;
            before.AddRollout(RolloutSourceProjection.Create(tree).Rollouts[0]);
            MAXForgeProject after = MAXForgeSourceSynchronizer.Snapshot(before);
            after.Rollouts[0].Controls[0].Images = "#(path,undefined,1,1,1,1,1,true)";
            string edited = MAXForgeSourceSynchronizer.Update(tree, before, after);
            Check(edited.Contains(after.Rollouts[0].Controls[0].Images) && edited.Contains("local path = \"logo.png\"") && edited.Contains("on b pressed do print \"keep\""), "Image property edit lost source");
            Console.WriteLine("PASS: " + checks + " asset preview checks"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
