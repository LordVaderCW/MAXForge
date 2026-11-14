using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Xml;
using MaxForge.Language;

namespace MAXForge.Core
{
    [Serializable]
    public sealed class ProjectSourceFile
    {
        public ProjectSourceFile(string path, string text)
        {
            Path = NormalizePath(path);
            Text = text ?? String.Empty;
        }
        public string Path { get; private set; }
        public string Text { get; set; }
        public override string ToString() { return Path; }

        public static string NormalizePath(string path)
        {
            string normalized = NormalizeRelativePath(path);
            string extension = System.IO.Path.GetExtension(normalized);
            if (!String.Equals(extension, ".ms", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(extension, ".mcr", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Source files must use .ms or .mcr.");
            return normalized;
        }

        public static string NormalizeRelativePath(string path)
        {
            if (String.IsNullOrWhiteSpace(path) || System.IO.Path.IsPathRooted(path))
                throw new ArgumentException("A project-relative source path is required.");
            string normalized = path.Replace('\\', '/');
            foreach (string part in normalized.Split('/'))
            {
                if (part.Length == 0 || part == "." || part == ".." || part.EndsWith(".") || part.EndsWith(" ") ||
                    part.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
                    throw new ArgumentException("Invalid source path: " + path);
                string stem = System.IO.Path.GetFileNameWithoutExtension(part).ToUpperInvariant();
                if (stem == "CON" || stem == "PRN" || stem == "AUX" || stem == "NUL" ||
                    (stem.Length == 4 && (stem.StartsWith("COM") || stem.StartsWith("LPT")) && stem[3] >= '1' && stem[3] <= '9'))
                    throw new ArgumentException("Reserved source path: " + path);
            }
            return normalized;
        }
    }

    [Serializable]
    public sealed class ProjectSources
    {
        private readonly List<ProjectSourceFile> files = new List<ProjectSourceFile>();
        private string activePath;
        private readonly List<ProjectPackageAsset> assets = new List<ProjectPackageAsset>();
        public bool IsMaxDirectoryLayout { get; set; }
        public ReadOnlyCollection<ProjectPackageAsset> Assets { get { return assets.AsReadOnly(); } }
        public void AddAsset(string path, byte[] data)
        {
            ProjectPackageAsset asset = new ProjectPackageAsset(path, data);
            if (Find(asset.Path) != null) throw new InvalidOperationException("Duplicate package path: " + path);
            foreach (ProjectPackageAsset existing in assets)
                if (String.Equals(existing.Path, asset.Path, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Duplicate package path: " + path);
            assets.Add(asset);
        }
        public ReadOnlyCollection<ProjectSourceFile> Files { get { return files.AsReadOnly(); } }
        public ProjectSourceFile ActiveFile { get { return Find(activePath); } }
        public string EntryPath { get; private set; }
        public ProjectSourceFile Find(string path)
        {
            if (path == null) return null;
            foreach (ProjectSourceFile file in files)
                if (String.Equals(file.Path, path.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase)) return file;
            return null;
        }
        public ProjectSourceFile Add(string path, string text)
        {
            ProjectSourceFile file = new ProjectSourceFile(path, text);
            foreach (ProjectPackageAsset asset in assets)
                if (String.Equals(asset.Path, file.Path, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Duplicate package path: " + path);
            if (Find(file.Path) != null) throw new InvalidOperationException("The project already contains " + file.Path);
            files.Add(file);
            if (EntryPath == null) EntryPath = activePath = file.Path;
            return file;
        }
        public void Activate(string path)
        {
            ProjectSourceFile file = Find(path);
            if (file == null) throw new InvalidOperationException("Source file is not part of this project: " + path);
            activePath = file.Path;
        }
        public void SetEntry(string path)
        {
            ProjectSourceFile file = Find(path);
            if (file == null) throw new InvalidOperationException("Entry file is not part of this project.");
            EntryPath = file.Path;
        }
        public ProjectSources Clone()
        {
            ProjectSources copy = new ProjectSources();
            copy.IsMaxDirectoryLayout = IsMaxDirectoryLayout;
            // Assets are immutable; editing snapshots can share them without copying megabytes.
            copy.assets.AddRange(assets);
            foreach (ProjectSourceFile file in files) copy.Add(file.Path, file.Text);
            if (files.Count > 0) { copy.Activate(activePath); copy.SetEntry(EntryPath); }
            return copy;
        }
        public void Write(XmlWriter writer)
        {
            if (files.Count == 0) throw new InvalidOperationException("A source project needs an entry file.");
            writer.WriteStartElement("Sources");
            writer.WriteAttributeString("entry", EntryPath);
            writer.WriteAttributeString("active", activePath);
            if (IsMaxDirectoryLayout) writer.WriteAttributeString("layout", "max-directories");
            foreach (ProjectSourceFile file in files)
            {
                writer.WriteStartElement("File");
                writer.WriteAttributeString("path", file.Path);
                writer.WriteAttributeString("encoding", "base64-utf8");
                writer.WriteString(Convert.ToBase64String(new UTF8Encoding(false, true).GetBytes(file.Text ?? String.Empty)));
                writer.WriteEndElement();
            }
            foreach (ProjectPackageAsset asset in assets)
            {
                writer.WriteStartElement("Asset");
                writer.WriteAttributeString("path", asset.Path);
                writer.WriteAttributeString("encoding", "base64");
                writer.WriteString(Convert.ToBase64String(asset.GetBytes()));
                writer.WriteEndElement();
            }
            writer.WriteEndElement();
        }
        public static ProjectSources Read(XmlElement element)
        { return Read(element, false); }
        public static ProjectSources Read(XmlElement element, bool allowPackage)
        {
            if (element == null) throw new InvalidDataException("Missing project sources.");
            foreach (XmlAttribute attribute in element.Attributes)
                if (attribute.Name != "entry" && attribute.Name != "active" && !(allowPackage && attribute.Name == "layout")) throw new InvalidDataException("Unsupported source metadata: " + attribute.Name);
            ProjectSources result = new ProjectSources();
            if (element.HasAttribute("layout"))
            {
                if (element.GetAttribute("layout") != "max-directories") throw new InvalidDataException("Unsupported package layout.");
                result.IsMaxDirectoryLayout = true;
            }
            foreach (XmlNode node in element.ChildNodes)
            {
                XmlElement file = node as XmlElement;
                if (file == null) continue;
                bool asset = allowPackage && file.Name == "Asset";
                if ((!asset && file.Name != "File") || file.GetAttribute("encoding") != (asset ? "base64" : "base64-utf8"))
                    throw new InvalidDataException("Unsupported project source entry.");
                foreach (XmlAttribute attribute in file.Attributes)
                    if (attribute.Name != "path" && attribute.Name != "encoding") throw new InvalidDataException("Unsupported file metadata: " + attribute.Name);
                if (file.SelectSingleNode("*") != null) throw new InvalidDataException("Unsupported nested source metadata.");
                byte[] bytes = Convert.FromBase64String(file.InnerText);
                if (asset) result.AddAsset(file.GetAttribute("path"), bytes);
                else result.Add(file.GetAttribute("path"), new UTF8Encoding(false, true).GetString(bytes));
            }
            result.SetEntry(element.GetAttribute("entry"));
            result.Activate(element.GetAttribute("active"));
            return result;
        }
    }

    public sealed class SourceFileLink
    {
        public string Expression { get; internal set; }
        public string TargetPath { get; internal set; }
        public int Offset { get; internal set; }
        public string Resolution { get; internal set; }
    }

    public static class SourceFileLinks
    {
        public static ReadOnlyCollection<SourceFileLink> Find(SyntaxTree tree, string sourcePath)
        {
            List<SourceFileLink> links = new List<SourceFileLink>();
            Visit(tree.Root, sourcePath, links);
            return links.AsReadOnly();
        }
        public static ReadOnlyCollection<SourceFileLink> Find(SyntaxTree tree, string sourcePath, ProjectSources sources)
        {
            List<SourceFileLink> links = new List<SourceFileLink>();
            Dictionary<string, List<string>> values = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            if (sources.IsMaxDirectoryLayout) values.Add("scriptsPath", new List<string>(new string[] { "scripts/" }));
            CollectValues(tree.Root, values);
            VisitProject(tree.Root, sourcePath, sources, values, links);
            return links.AsReadOnly();
        }
        // Collect only authored string alternatives. These are navigation candidates,
        // not an evaluator: unknown assignments invalidate the name, and ambiguity is retained.
        private static void CollectValues(SyntaxNode node, Dictionary<string, List<string>> values)
        {
            string name = null;
            SyntaxNode expression = null;
            if (node.Kind == SyntaxKind.VariableDeclarator)
            {
                name = node.Name;
                if (node.Children.Count > 1) expression = node.Children[1];
            }
            else if (node.Kind == SyntaxKind.AssignmentExpression && node.Children.Count == 2 && node.Children[0].Kind == SyntaxKind.Identifier)
            {
                name = node.Children[0].Name;
                if (node.Operation == "=") expression = node.Children[1];
            }
            else if (node.Kind == SyntaxKind.Parameter) name = node.Name;
            if (name != null)
            {
                string value;
                List<string> alternatives;
                if (expression == null || !TryLiteral(expression, out value)) values[name] = null;
                else if (!values.TryGetValue(name, out alternatives)) values[name] = new List<string>(new string[] { value });
                else if (alternatives != null && !alternatives.Contains(value))
                {
                    if (alternatives.Count >= 16) values[name] = null;
                    else alternatives.Add(value);
                }
            }
            foreach (SyntaxNode child in node.Children) CollectValues(child, values);
        }
        private static List<string> EvaluateCandidates(SyntaxNode node, Dictionary<string, List<string>> values)
        {
            string literal;
            if (TryLiteral(node, out literal)) return new List<string>(new string[] { literal });
            if (node.Kind == SyntaxKind.Block && node.Children.Count == 1) return EvaluateCandidates(node.Children[0], values);
            List<string> result;
            if (node.Kind == SyntaxKind.Identifier) return values.TryGetValue(node.Name, out result) ? result : null;
            if (node.Kind != SyntaxKind.BinaryExpression || node.Operation != "+" || node.Children.Count != 2) return null;
            List<string> left = EvaluateCandidates(node.Children[0], values), right = EvaluateCandidates(node.Children[1], values);
            if (left == null || right == null || left.Count * right.Count > 64) return null;
            result = new List<string>();
            foreach (string a in left) foreach (string b in right) result.Add(a + b);
            return result;
        }
        private static void VisitProject(SyntaxNode node, string sourcePath, ProjectSources sources,
            Dictionary<string, List<string>> values, List<SourceFileLink> links)
        {
            if (node.Kind == SyntaxKind.CallExpression && node.Children.Count >= 2 && node.Children[0].Kind == SyntaxKind.Identifier &&
                (String.Equals(node.Children[0].Name, "fileIn", StringComparison.OrdinalIgnoreCase) || String.Equals(node.Children[0].Name, "include", StringComparison.OrdinalIgnoreCase)))
            {
                SyntaxNode argument = node.Children[1];
                bool include = String.Equals(node.Children[0].Name, "include", StringComparison.OrdinalIgnoreCase);
                List<string> candidates = include && argument.Kind != SyntaxKind.StringLiteral ? null : EvaluateCandidates(argument, values);
                HashSet<string> matches = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (candidates != null)
                    foreach (string candidate in candidates)
                    {
                        Match(sources, Path.GetDirectoryName(sourcePath), candidate, matches);
                        if (sources.IsMaxDirectoryLayout)
                        {
                            Match(sources, "scripts", candidate, matches);
                            Match(sources, "", candidate, matches);
                        }
                    }
                string target = null;
                if (matches.Count == 1) foreach (string match in matches) target = match;
                links.Add(new SourceFileLink { Expression = argument.Text, Offset = argument.Span.Start, TargetPath = target,
                    Resolution = target != null ? "Static project match (runtime paths may differ)" : matches.Count > 1 ? "Ambiguous project paths" : candidates == null ? "Runtime/computed path" : "File not found in project" });
            }
            foreach (SyntaxNode child in node.Children) VisitProject(child, sourcePath, sources, values, links);
        }
        private static void Match(ProjectSources sources, string directory, string candidate, HashSet<string> matches)
        {
            try
            {
                if (Path.IsPathRooted(candidate)) return;
                List<string> parts = new List<string>();
                foreach (string part in ((directory ?? "") + "/" + candidate).Replace('\\', '/').Split('/'))
                {
                    if (part == "" || part == ".") continue;
                    if (part == "..") { if (parts.Count == 0) return; parts.RemoveAt(parts.Count - 1); }
                    else parts.Add(part);
                }
                ProjectSourceFile file = sources.Find(ProjectSourceFile.NormalizePath(String.Join("/", parts.ToArray())));
                if (file != null) matches.Add(file.Path);
            }
            catch (ArgumentException) { /* Invalid/absolute runtime paths remain unresolved. */ }
        }
        private static void Visit(SyntaxNode node, string sourcePath, List<SourceFileLink> links)
        {
            if (node.Kind == SyntaxKind.CallExpression && node.Children.Count >= 2 &&
                node.Children[0].Kind == SyntaxKind.Identifier &&
                (String.Equals(node.Children[0].Name, "fileIn", StringComparison.OrdinalIgnoreCase) ||
                 String.Equals(node.Children[0].Name, "include", StringComparison.OrdinalIgnoreCase)))
            {
                SyntaxNode argument = node.Children[1];
                string literal;
                string target = null;
                bool include = String.Equals(node.Children[0].Name, "include", StringComparison.OrdinalIgnoreCase);
                if ((!include || argument.Kind == SyntaxKind.StringLiteral) && TryLiteral(argument, out literal))
                {
                    try
                    {
                        // This is a project-local candidate, not an assertion about Max's search path.
                        if (!Path.IsPathRooted(literal))
                        {
                            string directory = Path.GetDirectoryName(sourcePath) ?? String.Empty;
                            List<string> parts = new List<string>();
                            foreach (string part in (directory + "/" + literal).Replace('\\', '/').Split('/'))
                            {
                                if (part == "" || part == ".") continue;
                                if (part == "..") { if (parts.Count == 0) throw new ArgumentException(); parts.RemoveAt(parts.Count - 1); }
                                else parts.Add(part);
                            }
                            target = ProjectSourceFile.NormalizePath(String.Join("/", parts.ToArray()));
                        }
                    }
                    catch (ArgumentException) { target = null; }
                }
                links.Add(new SourceFileLink { Expression = argument.Text, TargetPath = target, Offset = argument.Span.Start });
            }
            foreach (SyntaxNode child in node.Children) Visit(child, sourcePath, links);
        }
        private static bool TryLiteral(SyntaxNode node, out string value)
        {
            value = null;
            if (node.Kind == SyntaxKind.Block && node.Children.Count == 1) return TryLiteral(node.Children[0], out value);
            if (node.Kind == SyntaxKind.BinaryExpression && node.Operation == "+" && node.Children.Count == 2)
            {
                string left, right;
                if (TryLiteral(node.Children[0], out left) && TryLiteral(node.Children[1], out right)) { value = left + right; return true; }
                return false;
            }
            if (node.Kind != SyntaxKind.StringLiteral) return false;
            string text = node.Text;
            if (text.Length < 2 || text[text.Length - 1] != '"') return false;
            if (text.StartsWith("@\"", StringComparison.Ordinal) && text.Length < 3) return false;
            if (text.StartsWith("@\"", StringComparison.Ordinal)) { value = text.Substring(2, text.Length - 3); return true; }
            StringBuilder decoded = new StringBuilder();
            for (int i = 1; i < text.Length - 1; i++)
            {
                char c = text[i];
                if (c == '\\')
                {
                    if (++i >= text.Length - 1) return false;
                    c = text[i];
                    if (c != '\\' && c != '"') return false;
                }
                decoded.Append(c);
            }
            value = decoded.ToString(); return true;
        }
    }
}
