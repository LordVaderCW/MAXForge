using System;
using System.IO;

namespace MaxForge.Runtime
{
    /// <summary>Successful observations cached by exact runtime, plugin fingerprint and ordered query set.</summary>
    public sealed class DiscoveryCache
    {
        private readonly string directory;
        public DiscoveryCache(string directory)
        {
            if (String.IsNullOrWhiteSpace(directory)) throw new ArgumentException("Cache directory is required.", "directory");
            this.directory = Path.GetFullPath(directory);
        }

        public string Store(DiscoveryReport report, DiscoveryRequest request)
        {
            if (report == null) throw new ArgumentNullException("report");
            report.Validate();
            if (report.Outcome != DiscoveryOutcome.Succeeded)
                throw new InvalidOperationException("Only successful discovery reports can enter the success cache.");
            MatchQueries(report, request);
            string key = DiscoveryCacheIdentity.Create(report.ExecutablePath, report.RuntimeVersion, report.PluginConfiguration, request);
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, key + ".xml");
            DiscoveryReportStorage.Save(report, path);
            return path;
        }

        /// <summary>Incomplete plugin inventories require explicit opt-in and are never promoted to verified inventories.</summary>
        public DiscoveryReport LoadMatching(string executable, string runtimeVersion, string pluginConfiguration,
            DiscoveryRequest request, TimeSpan maximumAge, bool allowIncompletePluginInventory)
        {
            if (maximumAge < TimeSpan.Zero) throw new ArgumentOutOfRangeException("maximumAge");
            string key = DiscoveryCacheIdentity.Create(executable, runtimeVersion, pluginConfiguration, request);
            string path = Path.Combine(directory, key + ".xml");
            if (!File.Exists(path)) return null;
            DiscoveryReport report = DiscoveryReportStorage.Load(path);
            if (report.Outcome != DiscoveryOutcome.Succeeded ||
                (!report.PluginConfigurationVerified && !allowIncompletePluginInventory)) return null;
            if (!String.Equals(Path.GetFullPath(report.ExecutablePath), Path.GetFullPath(executable), StringComparison.OrdinalIgnoreCase) ||
                report.RuntimeVersion != runtimeVersion || report.PluginConfiguration != pluginConfiguration)
                throw new InvalidDataException("Cached report identity does not match its cache key.");
            MatchQueries(report, request);
            DateTime completed;
            if (!DateTime.TryParse(report.CompletedUtc, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.RoundtripKind, out completed)) return null;
            TimeSpan age = DateTime.UtcNow - completed.ToUniversalTime();
            if (age < TimeSpan.Zero || age > maximumAge) return null;
            return report;
        }

        private static void MatchQueries(DiscoveryReport report, DiscoveryRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");
            request.Validate();
            if (request.Queries.Count != report.Observations.Count) throw new InvalidDataException("Report query count does not match request.");
            for (int i = 0; i < request.Queries.Count; i++)
            {
                DiscoveryQuery expected = request.Queries[i];
                DiscoveryObservation actual = report.Observations[i];
                if (actual.QueryId != expected.Id || actual.Operation != expected.Operation ||
                    (actual.Target ?? String.Empty) != (expected.Target ?? String.Empty))
                    throw new InvalidDataException("Report queries do not match request.");
            }
        }
    }
}
