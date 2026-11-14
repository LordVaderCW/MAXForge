using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace MaxForge.Runtime
{
    /// <summary>File-based installation information; runtime identity must still be obtained from a discovery run.</summary>
    public sealed class MaxInstallation
    {
        internal MaxInstallation(string executable, string origin)
        {
            ExecutablePath = Path.GetFullPath(executable);
            if (!String.Equals(Path.GetFileName(ExecutablePath), "3dsmax.exe", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Configure 3dsmax.exe or its installation directory.", "executable");
            if (!File.Exists(ExecutablePath)) throw new FileNotFoundException("3ds Max executable not found.", ExecutablePath);
            FileVersionInfo version = FileVersionInfo.GetVersionInfo(ExecutablePath);
            ProductName = version.ProductName;
            ProductVersion = version.ProductVersion;
            FileVersion = version.FileVersion;
            Origin = origin;
            string batch = Path.Combine(Path.GetDirectoryName(ExecutablePath), "3dsmaxbatch.exe");
            if (File.Exists(batch)) BatchExecutablePath = batch;
            // Do not convert an internal major version into an invented release-year mapping.
            Match year = Regex.Match(ProductName ?? String.Empty, @"\b(20\d{2})\b");
            if (year.Success) ProductYearHint = Int32.Parse(year.Value, System.Globalization.CultureInfo.InvariantCulture);
        }
        public string ExecutablePath { get; private set; }
        public string BatchExecutablePath { get; private set; }
        public string ProductName { get; private set; }
        public string ProductVersion { get; private set; }
        public string FileVersion { get; private set; }
        public int? ProductYearHint { get; private set; }
        public string Origin { get; private set; }
    }

    public sealed class InstallationSearchResult
    {
        internal InstallationSearchResult(List<MaxInstallation> installations, List<string> diagnostics)
        {
            Installations = installations.AsReadOnly(); Diagnostics = diagnostics.AsReadOnly();
        }
        public ReadOnlyCollection<MaxInstallation> Installations { get; private set; }
        public ReadOnlyCollection<string> Diagnostics { get; private set; }
    }

    /// <summary>Read-only installation discovery. Does not launch Max or load any plugin.</summary>
    public static class MaxInstallationLocator
    {
        public static MaxInstallation Configure(string path)
        {
            if (String.IsNullOrWhiteSpace(path)) throw new ArgumentException("An installation path is required.", "path");
            string full = Path.GetFullPath(Environment.ExpandEnvironmentVariables(path));
            if (Directory.Exists(full)) full = Path.Combine(full, "3dsmax.exe");
            return new MaxInstallation(full, "Configured path");
        }

        public static InstallationSearchResult FindInstalled()
        {
            List<MaxInstallation> installations = new List<MaxInstallation>();
            List<string> diagnostics = new List<string>();
            HashSet<string> found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (RegistryView view in new RegistryView[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                try
                {
                    using (RegistryKey machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                    using (RegistryKey autodesk = machine.OpenSubKey(@"SOFTWARE\Autodesk"))
                    {
                        if (autodesk == null) continue;
                        foreach (string edition in autodesk.GetSubKeyNames())
                        {
                            if (!edition.StartsWith("3dsMax", StringComparison.OrdinalIgnoreCase) &&
                                !edition.StartsWith("3ds Max", StringComparison.OrdinalIgnoreCase)) continue;
                            using (RegistryKey product = autodesk.OpenSubKey(edition))
                                ScanKey(product, 0, found, installations, diagnostics);
                        }
                    }
                }
                catch (SecurityException error) { diagnostics.Add("Registry discovery denied: " + error.Message); }
                catch (UnauthorizedAccessException error) { diagnostics.Add("Registry discovery denied: " + error.Message); }
                catch (IOException error) { diagnostics.Add("Registry discovery failed: " + error.Message); }
            }
            return new InstallationSearchResult(installations, diagnostics);
        }

        private static void ScanKey(RegistryKey key, int depth, HashSet<string> found,
            List<MaxInstallation> installations, List<string> diagnostics)
        {
            if (key == null || depth > 3) return;
            string directory = key.GetValue("InstallDir") as string;
            if (!String.IsNullOrWhiteSpace(directory))
            {
                try
                {
                    string executable = Path.GetFullPath(Path.Combine(Environment.ExpandEnvironmentVariables(directory), "3dsmax.exe"));
                    if (!found.Contains(executable))
                    {
                        MaxInstallation installation = new MaxInstallation(executable, key.Name);
                        found.Add(executable); installations.Add(installation);
                    }
                }
                catch (ArgumentException error) { diagnostics.Add(key.Name + ": " + error.Message); }
                catch (IOException error) { diagnostics.Add(key.Name + ": " + error.Message); }
                catch (UnauthorizedAccessException error) { diagnostics.Add(key.Name + ": " + error.Message); }
            }
            foreach (string child in key.GetSubKeyNames())
            {
                try
                {
                    using (RegistryKey nested = key.OpenSubKey(child)) ScanKey(nested, depth + 1, found, installations, diagnostics);
                }
                catch (SecurityException error) { diagnostics.Add(key.Name + ": " + error.Message); }
                catch (UnauthorizedAccessException error) { diagnostics.Add(key.Name + ": " + error.Message); }
                catch (IOException error) { diagnostics.Add(key.Name + ": " + error.Message); }
            }
        }
    }
}
