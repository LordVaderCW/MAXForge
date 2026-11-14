using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace MaxForge.Runtime
{
    public enum DiscoveryOperation { ClassPattern, ClassInterfaces, GlobalNames }
    public enum DiscoveryOutcome { Pending, Succeeded, Incomplete, Failed, Cancelled, Unavailable }

    /// <summary>Only data-bearing inspection requests; no user-provided expressions or method calls.</summary>
    public sealed class DiscoveryQuery
    {
        public string Id { get; set; }
        public DiscoveryOperation Operation { get; set; }
        public string Target { get; set; }
    }

    public sealed class DiscoveryRequest
    {
        public DiscoveryRequest()
        {
            Queries = new List<DiscoveryQuery>();
            TimeoutSeconds = 120;
        }
        public List<DiscoveryQuery> Queries { get; set; }
        public int TimeoutSeconds { get; set; }
        /// <summary>Optional expected inventory fingerprint. A mismatch makes the discovery incomplete.</summary>
        public string ExpectedPluginConfiguration { get; set; }

        public void Validate()
        {
            if (Queries == null || Queries.Count == 0 || Queries.Count > 1024)
                throw new ArgumentException("Supply between 1 and 1024 discovery queries.");
            if (TimeoutSeconds < 1 || TimeoutSeconds > 3600) throw new ArgumentOutOfRangeException("TimeoutSeconds");
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (DiscoveryQuery query in Queries)
            {
                if (query == null || String.IsNullOrWhiteSpace(query.Id) || !ids.Add(query.Id))
                    throw new ArgumentException("Every discovery query requires a unique identifier.");
                if (!Enum.IsDefined(typeof(DiscoveryOperation), query.Operation))
                    throw new ArgumentException("Unknown discovery operation.");
                if (query.Operation != DiscoveryOperation.GlobalNames && String.IsNullOrWhiteSpace(query.Target))
                    throw new ArgumentException("The inspection target is required.");
                if (query.Target != null && (query.Target.Length > 1024 || query.Target.IndexOf('\0') >= 0))
                    throw new ArgumentException("The inspection target is too long or contains a null character.");
            }
        }
    }

    public sealed class RuntimeCapability
    {
        public string Name { get; set; }
        public bool Available { get; set; }
        public string Notes { get; set; }
    }

    public sealed class DiscoveryObservation
    {
        public string QueryId { get; set; }
        public DiscoveryOperation Operation { get; set; }
        public string Target { get; set; }
        public DiscoveryOutcome Outcome { get; set; }
        /// <summary>Original inspector output, retained even if structured conversion is incomplete.</summary>
        public string RawOutput { get; set; }
        public string Error { get; set; }
    }

    [XmlRoot("MaxForgeDiscoveryReport")]
    public sealed class DiscoveryReport
    {
        public DiscoveryReport()
        {
            FormatVersion = 1;
            Capabilities = new List<RuntimeCapability>();
            Observations = new List<DiscoveryObservation>();
            Diagnostics = new List<string>();
        }
        [XmlAttribute("formatVersion")]
        public int FormatVersion { get; set; }
        public string Id { get; set; }
        public string ExecutablePath { get; set; }
        public string RuntimeVersion { get; set; }
        public int? ReleaseYear { get; set; }
        public string PluginConfiguration { get; set; }
        public bool PluginConfigurationVerified { get; set; }
        public string CompletedUtc { get; set; }
        public DiscoveryOutcome Outcome { get; set; }
        public List<RuntimeCapability> Capabilities { get; set; }
        public List<DiscoveryObservation> Observations { get; set; }
        public List<string> Diagnostics { get; set; }

        public void Validate()
        {
            if (FormatVersion != 1) throw new InvalidDataException("Unsupported discovery report version.");
            if (String.IsNullOrWhiteSpace(Id)) throw new InvalidDataException("Missing discovery report identifier.");
            if (!Enum.IsDefined(typeof(DiscoveryOutcome), Outcome)) throw new InvalidDataException("Invalid discovery outcome.");
            if (Capabilities == null || Observations == null || Diagnostics == null)
                throw new InvalidDataException("Missing discovery report collections.");
            if (ReleaseYear.HasValue && (ReleaseYear.Value < 1990 || ReleaseYear.Value > 9999))
                throw new InvalidDataException("Invalid observed release year.");
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (DiscoveryObservation observation in Observations)
            {
                if (observation == null || String.IsNullOrWhiteSpace(observation.QueryId) || !ids.Add(observation.QueryId) ||
                    !Enum.IsDefined(typeof(DiscoveryOperation), observation.Operation) || !Enum.IsDefined(typeof(DiscoveryOutcome), observation.Outcome))
                    throw new InvalidDataException("Invalid or duplicate discovery observation.");
                if (Outcome == DiscoveryOutcome.Succeeded && observation.Outcome != DiscoveryOutcome.Succeeded)
                    throw new InvalidDataException("A successful report contains an unsuccessful observation.");
            }
            ids.Clear();
            foreach (RuntimeCapability capability in Capabilities)
                if (capability == null || String.IsNullOrWhiteSpace(capability.Name) || !ids.Add(capability.Name))
                    throw new InvalidDataException("Invalid or duplicate runtime capability.");
            if (Outcome == DiscoveryOutcome.Succeeded && (Observations.Count == 0 || String.IsNullOrWhiteSpace(RuntimeVersion)))
                throw new InvalidDataException("Successful discovery requires observations and a runtime version.");
            if (!String.IsNullOrEmpty(CompletedUtc))
            {
                DateTime completed;
                if (!DateTime.TryParse(CompletedUtc, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out completed))
                    throw new InvalidDataException("Invalid discovery completion timestamp.");
            }
        }
    }

    public static class DiscoveryCacheIdentity
    {
        /// <summary>Cache reuse requires exact observed runtime and plugin configuration, never just the release year.</summary>
        public static string Create(string executable, string runtimeVersion, string pluginConfiguration, DiscoveryRequest request)
        {
            if (String.IsNullOrWhiteSpace(executable) || String.IsNullOrWhiteSpace(runtimeVersion) || String.IsNullOrWhiteSpace(pluginConfiguration))
                throw new ArgumentException("Cache identity requires installation, runtime version and plugin configuration.");
            if (request == null) throw new ArgumentNullException("request");
            request.Validate();
            StringBuilder text = new StringBuilder("MAXForge-discovery-1\n");
            Append(text, Path.GetFullPath(executable).ToUpperInvariant());
            Append(text, runtimeVersion); Append(text, pluginConfiguration);
            foreach (DiscoveryQuery query in request.Queries)
            {
                Append(text, query.Id); Append(text, query.Operation.ToString()); Append(text, query.Target ?? String.Empty);
            }
            using (SHA256 hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()))).Replace("-", "").ToLowerInvariant();
        }
        private static void Append(StringBuilder builder, string value)
        {
            builder.Append(value.Length.ToString(CultureInfo.InvariantCulture)).Append(':').Append(value).Append('\n');
        }
    }
}
