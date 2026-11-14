using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using MaxForge.Language;

namespace MAXForge.Core
{
    [Serializable]
    public sealed class ProjectPackageAsset
    {
        private readonly byte[] data;
        public ProjectPackageAsset(string path, byte[] bytes)
        {
            Path = ProjectSourceFile.NormalizeRelativePath(path);
            if (bytes == null) throw new ArgumentNullException("bytes");
            data = (byte[])bytes.Clone();
        }
        public string Path { get; private set; }
        public byte[] GetBytes() { return (byte[])data.Clone(); }
    }

    /// <summary>Imports and exports source data, never executes an installer or script.</summary>
    public static class ScriptPackage
    {
        public static LoadedScriptSource Read(string path)
        {
            LoadedScriptSource main = ScriptSourceReader.Read(path);
            string root = Path.GetDirectoryName(main.FullPath);
            bool layout = false;
            for (DirectoryInfo parent = new DirectoryInfo(root); parent != null; parent = parent.Parent)
            {
                if (Directory.Exists(Path.Combine(parent.FullName, "scripts")) &&
                    Directory.Exists(Path.Combine(parent.FullName, "UI", "MacroScripts")))
                {
                    // An installed Max tree can contain unrelated tools. Do not import it as one package.
                    if (File.Exists(Path.Combine(parent.FullName, "3dsmax.exe"))) break;
                    root = parent.FullName; layout = true; break;
                }
            }
            ProjectSources sources = new ProjectSources();
            sources.IsMaxDirectoryLayout = layout;
            int count = 0; long bytes = 0;
            if (layout)
            {
                ImportDirectory(sources, root, Path.Combine(root, "scripts"), true, ref count, ref bytes);
                ImportDirectory(sources, root, Path.Combine(root, "UI"), true, ref count, ref bytes);
            }
            else
            {
                ProjectSources catalog = new ProjectSources();
                CatalogDirectory(catalog, root, root);
                Queue<string> pending = new Queue<string>();
                pending.Enqueue(Path.GetFileName(main.FullPath));
                while (pending.Count > 0)
                {
                    string relative = pending.Dequeue();
                    if (sources.Find(relative) != null) continue;
                    LoadedScriptSource loaded = ScriptSourceReader.Read(Path.Combine(root, relative));
                    bytes += new FileInfo(loaded.FullPath).Length;
                    if (bytes > 128L * 1024 * 1024) throw new InvalidDataException("Linked sources exceed 128 MB.");
                    sources.Add(relative, loaded.Text);
                    foreach (SourceFileLink link in SourceFileLinks.Find(MaxScriptParser.Parse(new SourceText(loaded.Text, relative)), relative, catalog))
                        if (link.TargetPath != null && sources.Find(link.TargetPath) == null) pending.Enqueue(link.TargetPath);
                }
            }
            string entry = main.FullPath.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1).Replace('\\', '/');
            sources.SetEntry(entry); sources.Activate(entry);
            main.Sources = sources;
            return main;
        }

        private static void CatalogDirectory(ProjectSources catalog, string root, string directory)
        {
            if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0) return;
            foreach (string file in Directory.GetFiles(directory))
            {
                string extension = Path.GetExtension(file);
                if (!String.Equals(extension, ".ms", StringComparison.OrdinalIgnoreCase) && !String.Equals(extension, ".mcr", StringComparison.OrdinalIgnoreCase)) continue;
                if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0) continue;
                if (catalog.Files.Count >= 4096) throw new InvalidDataException("The source folder exceeds 4096 script files. Open a smaller tool folder.");
                catalog.Add(file.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1), String.Empty);
            }
            foreach (string child in Directory.GetDirectories(directory)) CatalogDirectory(catalog, root, child);
        }

        private static void ImportDirectory(ProjectSources sources, string root, string directory, bool assets, ref int count, ref long bytes)
        {
            if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Package folders must not be directory links: " + directory);
            foreach (string file in Directory.GetFiles(directory))
            {
                string extension = Path.GetExtension(file);
                bool script = String.Equals(extension, ".ms", StringComparison.OrdinalIgnoreCase) || String.Equals(extension, ".mcr", StringComparison.OrdinalIgnoreCase);
                if (!script && !assets) continue;
                if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("Package files must not be links: " + file);
                bytes += new FileInfo(file).Length;
                if (++count > 4096 || bytes > 128L * 1024 * 1024) throw new InvalidDataException("The source folder exceeds the import limit (4096 files / 128 MB). Open a smaller tool folder.");
                string relative = file.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1);
                if (script) sources.Add(relative, ScriptSourceReader.Read(file).Text);
                else sources.AddAsset(relative, File.ReadAllBytes(file));
            }
            foreach (string child in Directory.GetDirectories(directory))
                ImportDirectory(sources, root, child, assets, ref count, ref bytes);
        }

        public static void Export(ProjectSources sources, string directory)
        {
            if (!Directory.Exists(directory) || Directory.GetFileSystemEntries(directory).Length != 0)
                throw new InvalidOperationException("Choose an existing empty destination folder.");
            foreach (ProjectSourceFile file in sources.Files)
                Write(directory, file.Path, new UTF8Encoding(false, true).GetBytes(file.Text));
            foreach (ProjectPackageAsset asset in sources.Assets) Write(directory, asset.Path, asset.GetBytes());
        }
        private static void Write(string root, string relative, byte[] bytes)
        {
            string destination = Path.Combine(root, ProjectSourceFile.NormalizeRelativePath(relative).Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            using (FileStream stream = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                stream.Write(bytes, 0, bytes.Length);
        }
    }
}
