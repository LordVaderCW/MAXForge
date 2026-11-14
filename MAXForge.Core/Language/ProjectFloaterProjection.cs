using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using MAXForge.Core;

namespace MaxForge.Language
{
    public sealed class ProjectFloaterPanel
    {
        public string SourcePath { get; internal set; }
        public string Name { get; internal set; }
        public MAXForgeRollout Rollout { get; internal set; }
        public bool Collapsed { get; internal set; }
        public string Diagnostic { get; internal set; }
        public SyntaxNode Declaration { get; internal set; }
    }
    public sealed class ProjectFloater
    {
        public string Name { get; internal set; }
        public string Title { get; internal set; }
        public int Width { get; internal set; }
        public int Height { get; internal set; }
        public readonly List<ProjectFloaterPanel> Panels = new List<ProjectFloaterPanel>();
    }
    public sealed class ProjectFloaterProjection
    {
        private readonly List<ProjectFloater> floaters = new List<ProjectFloater>();
        private readonly Dictionary<string, List<SyntaxNode>> values = new Dictionary<string, List<SyntaxNode>>(StringComparer.OrdinalIgnoreCase);
        public ReadOnlyCollection<ProjectFloater> Floaters { get { return floaters.AsReadOnly(); } }
        public readonly Dictionary<Guid, string> ImagePaths = new Dictionary<Guid, string>();
        public readonly Dictionary<Guid, string> MaskPaths = new Dictionary<Guid, string>();
        public readonly Dictionary<Guid, string> TextValues = new Dictionary<Guid, string>();

        /// <summary>Resolves packaged assets for an editable rollout without executing source.</summary>
        public static ProjectFloaterProjection ResolveRolloutImages(ProjectSources sources, MAXForgeRollout rollout)
        {
            ProjectFloaterProjection result = new ProjectFloaterProjection();
            if (sources.ActiveFile == null) return result;
            HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Queue<ProjectSourceFile> pending = new Queue<ProjectSourceFile>();
            ProjectSourceFile entry = sources.Find(sources.EntryPath);
            if (entry != null) pending.Enqueue(entry);
            pending.Enqueue(sources.ActiveFile);
            SyntaxTree active = null;
            while (pending.Count > 0)
            {
                ProjectSourceFile file = pending.Dequeue();
                if (!visited.Add(file.Path)) continue;
                SyntaxTree tree = MaxScriptParser.Parse(new SourceText(file.Text, file.Path));
                if (!Valid(tree)) continue;
                if (file.Path == sources.ActiveFile.Path) active = tree;
                result.CollectGlobals(tree.Root);
                foreach (SourceFileLink link in SourceFileLinks.Find(tree, file.Path, sources))
                { ProjectSourceFile target = sources.Find(link.TargetPath); if (target != null) pending.Enqueue(target); }
            }
            if (active == null) return result;
            SyntaxNode declaration = RolloutSourceProjection.FindDeclaration(active.Root, rollout.Name, rollout.SourceOwner);
            if (declaration == null) return result;
            // Rollout-local variables shadow project globals, but other rollouts' locals do not.
            foreach (SyntaxNode body in declaration.Children)
                if (body.Kind == SyntaxKind.Block)
                    foreach (SyntaxNode statement in body.Children)
                        if (statement.Kind == SyntaxKind.Declaration)
                        {
                            foreach (SyntaxNode variable in statement.Children)
                                if (variable.Kind == SyntaxKind.VariableDeclarator) result.values.Remove(variable.Name);
                            result.Collect(statement);
                        }
            result.Decorate(new ProjectFloaterPanel { Name = rollout.Name, SourcePath = sources.ActiveFile.Path,
                Rollout = rollout, Declaration = declaration }, sources);
            return result;
        }

        private void CollectGlobals(SyntaxNode node)
        {
            if (node.Kind == SyntaxKind.RolloutDefinition || node.Kind == SyntaxKind.FunctionDefinition ||
                node.Kind == SyntaxKind.StructDefinition || node.Kind == SyntaxKind.PluginDefinition ||
                node.Kind == SyntaxKind.MacroScriptDefinition || node.Kind == SyntaxKind.AttributesDefinition ||
                node.Kind == SyntaxKind.EventHandler) return;
            if (node.Kind == SyntaxKind.VariableDeclarator || node.Kind == SyntaxKind.AssignmentExpression)
            { Collect(node); return; }
            foreach (SyntaxNode child in node.Children) CollectGlobals(child);
        }

        public static ProjectFloaterProjection Create(ProjectSources sources)
        {
            ProjectFloaterProjection result = new ProjectFloaterProjection();
            if (sources.ActiveFile == null) return result;
            SyntaxTree main = MaxScriptParser.Parse(new SourceText(sources.ActiveFile.Text, sources.ActiveFile.Path));
            if (!Valid(main)) return result;
            var hosts = FloaterSourceProjection.Find(main);
            if (hosts.Count == 0) return result;
            Dictionary<string, SyntaxTree> trees = new Dictionary<string, SyntaxTree>(StringComparer.OrdinalIgnoreCase);
            Queue<ProjectSourceFile> pending = new Queue<ProjectSourceFile>(); pending.Enqueue(sources.ActiveFile);
            while (pending.Count > 0)
            {
                ProjectSourceFile file = pending.Dequeue();
                if (trees.ContainsKey(file.Path)) continue;
                SyntaxTree tree = file == sources.ActiveFile ? main : MaxScriptParser.Parse(new SourceText(file.Text, file.Path));
                trees.Add(file.Path, tree);
                if (!Valid(tree)) continue;
                result.Collect(tree.Root);
                foreach (SourceFileLink link in SourceFileLinks.Find(tree, file.Path, sources))
                {
                    ProjectSourceFile target = sources.Find(link.TargetPath);
                    if (target != null && !trees.ContainsKey(target.Path)) pending.Enqueue(target);
                }
            }
            Dictionary<string, List<ProjectFloaterPanel>> declarations = new Dictionary<string, List<ProjectFloaterPanel>>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, SyntaxTree> item in trees)
            {
                RolloutSourceProjection projection = RolloutSourceProjection.Create(item.Value);
                if (!projection.CanApply) continue;
                foreach (MAXForgeRollout rollout in projection.Rollouts)
                {
                    // Plugin-owned rollout identifiers are not global floater panels.
                    if (!String.IsNullOrEmpty(rollout.SourceOwner)) continue;
                    List<ProjectFloaterPanel> entries;
                    if (!declarations.TryGetValue(rollout.Name, out entries)) declarations.Add(rollout.Name, entries = new List<ProjectFloaterPanel>());
                    entries.Add(new ProjectFloaterPanel { Name = rollout.Name, SourcePath = item.Key, Rollout = rollout,
                        Declaration = RolloutSourceProjection.FindDeclaration(item.Value.Root, rollout.Name, String.Empty) });
                }
            }
            foreach (FloaterSourceDefinition host in hosts)
            {
                if (result.floaters.Count == 16) break;
                ProjectFloater floater = new ProjectFloater { Name = host.Name, Title = Unquote(host.TitleExpression),
                    Width = Dimension(host.WidthExpression, 240), Height = Dimension(host.HeightExpression, 600) };
                foreach (FloaterPanelSourceDefinition panel in FloaterSourceProjection.FindPanels(main))
                {
                    if (!String.Equals(panel.Host, host.Name, StringComparison.OrdinalIgnoreCase) || floater.Panels.Count >= 100) continue;
                    List<ProjectFloaterPanel> entries;
                    ProjectFloaterPanel view = new ProjectFloaterPanel { Name = panel.Rollout, Collapsed = Unwrap(panel.RolledUpExpression).Equals("true", StringComparison.OrdinalIgnoreCase) };
                    if (declarations.TryGetValue(panel.Rollout, out entries) && entries.Count == 1)
                    {
                        view.SourcePath = entries[0].SourcePath; view.Rollout = entries[0].Rollout.Clone(); view.Declaration = entries[0].Declaration;
                        result.Decorate(view, sources);
                    }
                    else view.Diagnostic = entries != null && entries.Count > 1 ? "Ambiguous rollout definition" : "Rollout definition unavailable";
                    floater.Panels.Add(view);
                }
                result.floaters.Add(floater);
            }
            return result;
        }
        private static bool Valid(SyntaxTree tree)
        { foreach (LanguageDiagnostic d in tree.Diagnostics) if (d.Severity == LanguageDiagnosticSeverity.Error) return false; return true; }
        private static int Dimension(string text, int fallback)
        { int value; return Int32.TryParse(Unwrap(text), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value > 0 && value <= 2000 ? value : fallback; }
        private static string Unwrap(string text)
        {
            text = text.Trim();
            while (text.Length > 1 && text[0] == '(' && text[text.Length - 1] == ')') text = text.Substring(1, text.Length - 2).Trim();
            return text;
        }
        private static string Unquote(string text)
        { return text.Length >= 2 && text[0] == '"' && text[text.Length - 1] == '"' ? text.Substring(1, text.Length - 2) : text; }
        private void Collect(SyntaxNode node)
        {
            string name = node.Kind == SyntaxKind.VariableDeclarator ? node.Name :
                node.Kind == SyntaxKind.AssignmentExpression && node.Children.Count == 2 && node.Children[0].Kind == SyntaxKind.Identifier ? node.Children[0].Name : null;
            if (name != null)
            {
                List<SyntaxNode> definitions;
                if (!values.TryGetValue(name, out definitions)) values.Add(name, definitions = new List<SyntaxNode>());
                definitions.Add(node.Children.Count == 2 && (node.Kind != SyntaxKind.AssignmentExpression || node.Operation == "=") ? node.Children[1] : null);
            }
            foreach (SyntaxNode child in node.Children) Collect(child);
        }
        private List<string> Strings(SyntaxNode node, HashSet<string> visiting)
        {
            if (node == null || visiting.Count > 16) return null;
            if (node.Kind == SyntaxKind.StringLiteral)
            {
                bool verbatim = node.Text.StartsWith("@\"", StringComparison.Ordinal);
                string literal = Unquote(verbatim ? node.Text.Substring(1) : node.Text);
                return new List<string>(new string[] { verbatim ? literal : literal.Replace("\\\\", "\\") });
            }
            if (node.Kind == SyntaxKind.Block && node.Children.Count == 1) return Strings(node.Children[0], visiting);
            List<string> result = new List<string>();
            if (node.Kind == SyntaxKind.Identifier)
            {
                List<SyntaxNode> definitions;
                if (!visiting.Add(node.Name)) return null;
                if (values.TryGetValue(node.Name, out definitions))
                    foreach (SyntaxNode definition in definitions)
                    {
                        List<string> strings = Strings(definition, visiting);
                        if (strings == null) { visiting.Remove(node.Name); return null; }
                        foreach (string value in strings) if (!result.Contains(value)) result.Add(value);
                        if (result.Count > 32) { visiting.Remove(node.Name); return null; }
                    }
                visiting.Remove(node.Name); return result.Count == 0 ? null : result;
            }
            if (node.Kind == SyntaxKind.BinaryExpression && node.Operation == "+" && node.Children.Count == 2)
            {
                List<string> left = Strings(node.Children[0], visiting), right = Strings(node.Children[1], visiting);
                if (left == null || right == null || left.Count * right.Count > 32) return null;
                foreach (string a in left) foreach (string b in right) result.Add(a + b);
                return result;
            }
            return null;
        }
        private void Decorate(ProjectFloaterPanel panel, ProjectSources sources)
        {
            // Only direct, unconditional text assignments in the rollout's open
            // handler are considered; calls and control-flow are never executed.
            foreach (SyntaxNode body in panel.Declaration.Children)
                if (body.Kind == SyntaxKind.Block)
                    foreach (SyntaxNode handler in body.Children)
                        if (handler.Kind == SyntaxKind.EventHandler && handler.Children.Count >= 3 &&
                            String.Equals(handler.Name, panel.Name, StringComparison.OrdinalIgnoreCase) &&
                            String.Equals(handler.Children[1].Name, "open", StringComparison.OrdinalIgnoreCase))
                            foreach (SyntaxNode statement in handler.Children) DecorateText(statement, panel.Rollout);
            foreach (MAXForgeControlDefinition control in panel.Rollout.Controls)
            {
                string expression = control.GetProperty("images");
                if (String.IsNullOrEmpty(expression)) expression = control.GetProperty("fileName");
                if (String.IsNullOrEmpty(expression)) continue;
                SyntaxTree parsed = MaxScriptParser.Parse(new SourceText(expression, null));
                if (!Valid(parsed) || parsed.Root.Children.Count != 1) continue;
                SyntaxNode value = parsed.Root.Children[0];
                if (value.Kind == SyntaxKind.ArrayExpression && value.Children.Count > 0)
                {
                    if (value.Children.Count > 1)
                    {
                        string mask = ResolveAsset(value.Children[1], panel.SourcePath, sources);
                        if (mask != null) MaskPaths[control.Id] = mask;
                    }
                    value = value.Children[0];
                }
                string image = ResolveAsset(value, panel.SourcePath, sources);
                if (image != null) ImagePaths[control.Id] = image;
            }
        }
        private string ResolveAsset(SyntaxNode value, string sourcePath, ProjectSources sources)
        {
                List<string> candidates = Strings(value, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
                if (candidates == null) return null;
                HashSet<string> matches = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string candidate in candidates)
                    foreach (string directory in new string[] { Path.GetDirectoryName(sourcePath), Path.GetDirectoryName(sources.ActiveFile.Path), Path.GetDirectoryName(sources.EntryPath), "scripts", "" })
                    {
                        if (Path.IsPathRooted(candidate)) continue;
                        string relative = NormalizeAssetPath(directory, candidate);
                        if (relative == null) continue;
                        foreach (ProjectPackageAsset asset in sources.Assets)
                            if (String.Equals(asset.Path, relative, StringComparison.OrdinalIgnoreCase)) matches.Add(asset.Path);
                    }
                if (matches.Count == 1) foreach (string match in matches) return match;
                return null;
        }
        private static string NormalizeAssetPath(string directory, string candidate)
        {
            List<string> parts = new List<string>();
            foreach (string part in ((directory ?? "") + "/" + candidate).Replace('\\', '/').Split('/'))
            {
                if (part.Length == 0 || part == ".") continue;
                if (part == "..") { if (parts.Count == 0) return null; parts.RemoveAt(parts.Count - 1); }
                else parts.Add(part);
            }
            return String.Join("/", parts.ToArray());
        }
        private void DecorateText(SyntaxNode node, MAXForgeRollout rollout)
        {
            if (node.Kind == SyntaxKind.Block)
            { foreach (SyntaxNode child in node.Children) DecorateText(child, rollout); return; }
            if (node.Kind != SyntaxKind.AssignmentExpression || node.Operation != "=" || node.Children.Count != 2) return;
            SyntaxNode member = node.Children[0];
            if (member.Kind != SyntaxKind.PropertyExpression || member.Children.Count != 2 ||
                member.Children[0].Kind != SyntaxKind.Identifier || !String.Equals(member.Children[1].Name, "text", StringComparison.OrdinalIgnoreCase)) return;
            MAXForgeControlDefinition control = rollout.FindControl(member.Children[0].Name);
            if (control == null) return;
            List<string> candidates = Strings(node.Children[1], new HashSet<string>(StringComparer.OrdinalIgnoreCase));
            if (candidates != null && candidates.Count == 1)
            { control.Text = candidates[0]; TextValues[control.Id] = candidates[0]; }
        }
    }
}
