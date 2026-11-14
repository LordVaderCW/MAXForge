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
            string extension = System.IO.Path.GetExtension(normalized);
            if (!String.Equals(extension, ".ms", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(extension, ".mcr", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Source files must use .ms or .mcr.");
            return normalized;
        }
    }

    [Serializable]
    public sealed class ProjectSources
    {
        private readonly List<ProjectSourceFile> files = new List<ProjectSourceFile>();
        private string activePath;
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
            foreach (ProjectSourceFile file in files)
            {
                writer.WriteStartElement("File");
                writer.WriteAttributeString("path", file.Path);
                writer.WriteAttributeString("encoding", "base64-utf8");
                writer.WriteString(Convert.ToBase64String(new UTF8Encoding(false, true).GetBytes(file.Text ?? String.Empty)));
                writer.WriteEndElement();
            }
            writer.WriteEndElement();
        }
        public static ProjectSources Read(XmlElement element)
        {
            if (element == null) throw new InvalidDataException("Missing project sources.");
            foreach (XmlAttribute attribute in element.Attributes)
                if (attribute.Name != "entry" && attribute.Name != "active") throw new InvalidDataException("Unsupported source metadata: " + attribute.Name);
            ProjectSources result = new ProjectSources();
            foreach (XmlNode node in element.ChildNodes)
            {
                XmlElement file = node as XmlElement;
                if (file == null) continue;
                if (file.Name != "File" || file.GetAttribute("encoding") != "base64-utf8")
                    throw new InvalidDataException("Unsupported project source entry.");
                foreach (XmlAttribute attribute in file.Attributes)
                    if (attribute.Name != "path" && attribute.Name != "encoding") throw new InvalidDataException("Unsupported file metadata: " + attribute.Name);
                if (file.SelectSingleNode("*") != null) throw new InvalidDataException("Unsupported nested source metadata.");
                result.Add(file.GetAttribute("path"), new UTF8Encoding(false, true).GetString(Convert.FromBase64String(file.InnerText)));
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
    }

    public static class SourceFileLinks
    {
        public static ReadOnlyCollection<SourceFileLink> Find(SyntaxTree tree, string sourcePath)
        {
            List<SourceFileLink> links = new List<SourceFileLink>();
            Visit(tree.Root, sourcePath, links);
            return links.AsReadOnly();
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
