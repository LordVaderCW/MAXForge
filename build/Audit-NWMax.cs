// Read-only corpus audit. Compile against the freshly built MAXForge.Core.dll.
// Does not execute MAXScript or alter the input installation.
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Collections.Generic;
using System.Security.Cryptography;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;

internal static class AuditNWMax
{
    private static string Cell(object value)
    {
        return Convert.ToString(value).Replace("\t", " ").Replace("\r", " ").Replace("\n", " ");
    }

    private static void Walk(SyntaxNode node, Dictionary<string, int> counts)
    {
        string key = node.Kind.ToString();
        if (node.Kind == SyntaxKind.ControlDefinition) key += ":" + node.Operation.ToLowerInvariant();
        if (!counts.ContainsKey(key)) counts[key] = 0;
        counts[key]++;
        foreach (SyntaxNode child in node.Children) Walk(child, counts);
    }

    private static int Count(Dictionary<string, int> counts, string key)
    {
        int result;
        return counts.TryGetValue(key, out result) ? result : 0;
    }

    private static int Main(string[] args)
    {
        if (args.Length != 2) { Console.Error.WriteLine("Usage: Audit-NWMax.exe <NWMax root> <new output directory>"); return 2; }
        string root = Path.GetFullPath(args[0]).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (Directory.Exists(args[1])) throw new IOException("Use a new output directory to preserve earlier results.");
        Directory.CreateDirectory(args[1]);
        string[] files = Directory.GetFiles(root, "*", SearchOption.AllDirectories);
        Array.Sort(files, StringComparer.OrdinalIgnoreCase);
        ApiRegistry registry = BuiltInApiCatalog.Load();
        Console.WriteLine("Bundled API signature records: " + registry.Count);
        int scripts = 0, failures = 0;
        using (StreamWriter inventory = new StreamWriter(Path.Combine(args[1], "inventory.tsv"), false, Encoding.UTF8))
        using (StreamWriter summary = new StreamWriter(Path.Combine(args[1], "analysis.tsv"), false, Encoding.UTF8))
        using (StreamWriter diagnostics = new StreamWriter(Path.Combine(args[1], "diagnostics.tsv"), false, Encoding.UTF8))
        using (StreamWriter nodes = new StreamWriter(Path.Combine(args[1], "syntax-counts.tsv"), false, Encoding.UTF8))
        {
            inventory.WriteLine("File\tBytes\tSHA256");
            summary.WriteLine("File\tLines\tErrors\tWarnings\tRolloutsParsed\tPluginsParsed\tPreviewApplicable\tRolloutsPreviewed\tMilliseconds\tPreviewMessages");
            diagnostics.WriteLine("File\tLine\tColumn\tSeverity\tCode\tMessage");
            nodes.WriteLine("File\tKind\tCount");
            foreach (string file in files)
            {
                string relative = file.Substring(root.Length);
                byte[] bytes = File.ReadAllBytes(file);
                using (SHA256 hash = SHA256.Create())
                    inventory.WriteLine(Cell(relative) + "\t" + bytes.Length + "\t" + BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", ""));
                string extension = Path.GetExtension(file);
                if (!extension.Equals(".ms", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".mcr", StringComparison.OrdinalIgnoreCase)) continue;
                scripts++;
                try
                {
                    // Legacy corpus: Windows-1252 fallback; StreamReader detects Unicode BOMs.
                    string text;
                    using (StreamReader reader = new StreamReader(file, Encoding.GetEncoding(1252), true)) text = reader.ReadToEnd();
                    SourceText source = new SourceText(text, relative);
                    Stopwatch clock = Stopwatch.StartNew();
                    LanguageAnalysis analysis = LanguageAnalysis.Analyze(source, registry, CancellationToken.None);
                    RolloutSourceProjection projection = RolloutSourceProjection.Create(analysis.Tree);
                    clock.Stop();
                    int errors = 0, warnings = 0;
                    foreach (LanguageDiagnostic diagnostic in analysis.Diagnostics)
                    {
                        if (diagnostic.Severity == LanguageDiagnosticSeverity.Error) errors++;
                        if (diagnostic.Severity == LanguageDiagnosticSeverity.Warning) warnings++;
                        diagnostics.WriteLine(Cell(relative) + "\t" + diagnostic.Position.Line + "\t" + diagnostic.Position.Column + "\t" + diagnostic.Severity + "\t" + diagnostic.Code + "\t" + Cell(diagnostic.Message));
                    }
                    Dictionary<string, int> counts = new Dictionary<string, int>();
                    Walk(analysis.Tree.Root, counts);
                    List<string> keys = new List<string>(counts.Keys);
                    keys.Sort(StringComparer.Ordinal);
                    foreach (string key in keys) nodes.WriteLine(Cell(relative) + "\t" + key + "\t" + counts[key]);
                    summary.WriteLine(Cell(relative) + "\t" + source.LineCount + "\t" + errors + "\t" + warnings + "\t" + Count(counts, "RolloutDefinition") + "\t" + Count(counts, "PluginDefinition") + "\t" + projection.CanApply + "\t" + projection.Rollouts.Count + "\t" + clock.ElapsedMilliseconds + "\t" + Cell(String.Join(" | ", new List<string>(projection.Messages).ToArray())));
                }
                catch (Exception error)
                {
                    failures++;
                    diagnostics.WriteLine(Cell(relative) + "\t0\t0\tException\tAUDIT_FAILURE\t" + Cell(error.ToString()));
                    Console.Error.WriteLine(relative + ": " + error.Message);
                }
            }
        }
        Console.WriteLine("Files: " + files.Length + "; scripts analyzed: " + scripts + "; exceptions: " + failures);
        return failures == 0 ? 0 : 1;
    }
}
