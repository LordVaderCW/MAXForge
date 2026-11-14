
using System;
using System.Drawing;
using System.IO;
using System.Xml.Serialization;

namespace MAXForge
{
    /// <summary>
    /// Stores persistent application preferences for MAXForge.
    /// Compatible with C# 4.0 and .NET Framework 4.0.
    /// </summary>
    [Serializable]
    public sealed class MAXForgeSettings
    {
        #region General Settings

        public bool RememberWindowLayout { get; set; }
        public bool LoadLastProject { get; set; }
        public bool ConfirmBeforeExit { get; set; }
        public int RecentProjectsCount { get; set; }
        public System.Collections.Generic.List<MAXForgeWorkspace> Workspaces { get; set; }
        public string StartupWorkspace { get; set; }

        #endregion

        #region Designer Settings

        public bool ShowGrid { get; set; }
        public bool SnapToGrid { get; set; }
        public bool ShowControlNames { get; set; }
        public int GridSize { get; set; }
        public int DesignerBackgroundArgb { get; set; }

        [XmlIgnore]
        public Color DesignerBackgroundColor
        {
            get
            {
                return Color.FromArgb(DesignerBackgroundArgb);
            }
            set
            {
                DesignerBackgroundArgb = value.ToArgb();
            }
        }

        #endregion

        #region MAXScript Generation Settings

        public bool GenerateComments { get; set; }
        public bool GenerateHeader { get; set; }
        public bool GenerateCreateDialog { get; set; }
        public bool UseTabs { get; set; }
        public int IndentSize { get; set; }
        public string LineEndings { get; set; }

        [XmlIgnore]
        public string NewLine
        {
            get
            {
                return LineEndings == "Unix (LF)"
                    ? "\n"
                    : "\r\n";
            }
        }

        #endregion

        #region Editor Settings

        public bool WordWrap { get; set; }
        public bool ShowLineNumbers { get; set; }
        public bool HighlightCurrentLine { get; set; }
        public bool ShowFoldingMargin { get; set; }
        public bool EnableAutocomplete { get; set; }
        public bool EnableBracketMatching { get; set; }
        public bool ShowEditorWhitespace { get; set; }
        public string EditorFontName { get; set; }
        public int EditorFontSize { get; set; }

        #endregion

        #region Project Defaults

        public string DefaultProjectDirectory { get; set; }
        public int DefaultRolloutWidth { get; set; }
        public int DefaultRolloutHeight { get; set; }
        public bool CreateInitialRollout { get; set; }

        #endregion

        #region Constructor

        public MAXForgeSettings()
        {
            RememberWindowLayout = true;
            Workspaces = new System.Collections.Generic.List<MAXForgeWorkspace>();
            LoadLastProject = false;
            ConfirmBeforeExit = true;
            RecentProjectsCount = 10;

            ShowGrid = true;
            SnapToGrid = true;
            ShowControlNames = false;
            GridSize = 8;

            DesignerBackgroundColor =
                Color.FromArgb(224, 227, 231);

            GenerateComments = true;
            GenerateHeader = true;
            GenerateCreateDialog = true;
            UseTabs = false;
            IndentSize = 4;
            LineEndings = "Windows (CRLF)";

            WordWrap = false;
            ShowLineNumbers = true;
            HighlightCurrentLine = true;
            ShowFoldingMargin = true;
            EnableAutocomplete = true;
            EnableBracketMatching = true;
            ShowEditorWhitespace = false;
            EditorFontName = "Consolas";
            EditorFontSize = 10;

            DefaultProjectDirectory = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments),
                "MaxForge Projects");

            DefaultRolloutWidth = 300;
            DefaultRolloutHeight = 200;
            CreateInitialRollout = true;
        }

        #endregion

        #region Cloning and Copying

        public MAXForgeSettings Clone()
        {
            MAXForgeSettings result = (MAXForgeSettings)MemberwiseClone();
            result.Workspaces = CopyWorkspaces(Workspaces);
            return result;
        }

        private static System.Collections.Generic.List<MAXForgeWorkspace> CopyWorkspaces(
            System.Collections.Generic.List<MAXForgeWorkspace> source)
        {
            System.Collections.Generic.List<MAXForgeWorkspace> result = new System.Collections.Generic.List<MAXForgeWorkspace>();
            if (source != null) foreach (MAXForgeWorkspace item in source)
                if (item != null) result.Add(item.Clone());
            return result;
        }

        public void CopyFrom(MAXForgeSettings source)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            RememberWindowLayout = source.RememberWindowLayout;
            Workspaces = CopyWorkspaces(source.Workspaces);
            StartupWorkspace = source.StartupWorkspace;
            LoadLastProject = source.LoadLastProject;
            ConfirmBeforeExit = source.ConfirmBeforeExit;
            RecentProjectsCount = source.RecentProjectsCount;

            ShowGrid = source.ShowGrid;
            SnapToGrid = source.SnapToGrid;
            ShowControlNames = source.ShowControlNames;
            GridSize = source.GridSize;
            DesignerBackgroundArgb =
                source.DesignerBackgroundArgb;

            GenerateComments = source.GenerateComments;
            GenerateHeader = source.GenerateHeader;
            GenerateCreateDialog =
                source.GenerateCreateDialog;
            UseTabs = source.UseTabs;
            IndentSize = source.IndentSize;
            LineEndings = source.LineEndings;

            WordWrap = source.WordWrap;
            ShowLineNumbers = source.ShowLineNumbers;
            HighlightCurrentLine = source.HighlightCurrentLine;
            ShowFoldingMargin = source.ShowFoldingMargin;
            EnableAutocomplete = source.EnableAutocomplete;
            EnableBracketMatching = source.EnableBracketMatching;
            ShowEditorWhitespace = source.ShowEditorWhitespace;
            EditorFontName = source.EditorFontName;
            EditorFontSize = source.EditorFontSize;

            DefaultProjectDirectory =
                source.DefaultProjectDirectory;

            DefaultRolloutWidth = source.DefaultRolloutWidth;
            DefaultRolloutHeight = source.DefaultRolloutHeight;
            CreateInitialRollout = source.CreateInitialRollout;
        }

        #endregion

        #region Persistence

        public static string SettingsFilePath
        {
            get
            {
                string directory = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "MaxForge");

                return Path.Combine(directory, "settings.xml");
            }
        }

        public static MAXForgeSettings Load()
        {
            string path = SettingsFilePath;

            if (!File.Exists(path))
            {
                return new MAXForgeSettings();
            }

            try
            {
                XmlSerializer serializer =
                    new XmlSerializer(typeof(MAXForgeSettings));

                using (FileStream stream = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
                {
                    MAXForgeSettings settings =
                        serializer.Deserialize(stream)
                        as MAXForgeSettings;

                    if (settings == null)
                    {
                        return new MAXForgeSettings();
                    }

                    settings.Normalize();
                    return settings;
                }
            }
            catch (IOException)
            {
                return new MAXForgeSettings();
            }
            catch (UnauthorizedAccessException)
            {
                return new MAXForgeSettings();
            }
            catch (InvalidOperationException)
            {
                return new MAXForgeSettings();
            }
        }

        public void Save()
        {
            MAXForgeSettings snapshot = Clone();
            snapshot.Normalize();

            string path = SettingsFilePath;
            string directory = Path.GetDirectoryName(path);
            string temporaryPath = path + ".tmp";

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            XmlSerializer serializer =
                new XmlSerializer(typeof(MAXForgeSettings));

            try
            {
                using (FileStream stream = new FileStream(
                    temporaryPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None))
                {
                    serializer.Serialize(stream, snapshot);
                    stream.Flush();
                }

                if (File.Exists(path))
                {
                    File.Replace(temporaryPath, path, null);
                }
                else
                {
                    File.Move(temporaryPath, path);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        #endregion

        #region Validation and Normalization

        public void Normalize()
        {
            if (Workspaces == null) Workspaces = new System.Collections.Generic.List<MAXForgeWorkspace>();
            RecentProjectsCount = Clamp(
                RecentProjectsCount, 1, 50);

            GridSize = Clamp(GridSize, 2, 64);
            IndentSize = Clamp(IndentSize, 1, 16);
            EditorFontSize = Clamp(EditorFontSize, 6, 32);

            DefaultRolloutWidth = Clamp(
                DefaultRolloutWidth, 100, 4096);

            DefaultRolloutHeight = Clamp(
                DefaultRolloutHeight, 100, 4096);

            if (LineEndings != "Windows (CRLF)" &&
                LineEndings != "Unix (LF)")
            {
                LineEndings = "Windows (CRLF)";
            }

            if (String.IsNullOrEmpty(EditorFontName))
            {
                EditorFontName = "Consolas";
            }

            if (String.IsNullOrEmpty(DefaultProjectDirectory))
            {
                DefaultProjectDirectory = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "MaxForge Projects");
            }
        }

        private static int Clamp(
            int value,
            int minimum,
            int maximum)
        {
            return Math.Max(
                minimum,
                Math.Min(maximum, value));
        }

        #endregion
    }
}
