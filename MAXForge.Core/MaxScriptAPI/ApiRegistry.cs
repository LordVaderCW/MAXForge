using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading;

namespace MaxForge.MaxScriptAPI
{
    /// <summary>A detached search result; availability is evidence-based, not runtime validation.</summary>
    public sealed class ApiSearchResult
    {
        internal ApiSearchResult(ApiSymbol symbol, ApiAvailability availability)
        {
            Symbol = symbol.Copy();
            Availability = availability;
        }

        /// <summary>A metadata copy safe for callers to edit.</summary>
        public ApiSymbol Symbol { get; private set; }
        /// <summary>Availability for the requested release year, or Unknown without a target.</summary>
        public ApiAvailability Availability { get; private set; }
    }

    /// <summary>
    /// Immutable catalogue snapshot with case-insensitive ID/name lookup and prefix search.
    /// Build a new snapshot off the UI thread for imports; concurrent reads are supported.
    /// </summary>
    public sealed class ApiRegistry
    {
        private readonly Dictionary<string, ApiSymbol> byId =
            new Dictionary<string, ApiSymbol>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<ApiSymbol>> byName =
            new Dictionary<string, List<ApiSymbol>>(StringComparer.OrdinalIgnoreCase);
        private readonly List<ApiSymbol> sorted = new List<ApiSymbol>();

        /// <summary>Validates and copies a catalogue. Invalid input never partially updates a registry.</summary>
        public ApiRegistry(ApiCatalog catalog)
        {
            if (catalog == null) { throw new ArgumentNullException("catalog"); }
            if (catalog.FormatVersion != 1 && catalog.FormatVersion != 2) { throw new InvalidDataException("Unsupported API catalogue version."); }
            if (catalog.Symbols == null) { throw new InvalidDataException("Missing API symbol collection."); }
            foreach (ApiSymbol input in catalog.Symbols)
            {
                Validate(input);
                if (byId.ContainsKey(input.Id))
                {
                    throw new InvalidDataException("Duplicate API identifier: " + input.Id);
                }
                ApiSymbol symbol = input.Copy();
                byId.Add(symbol.Id, symbol);
                List<ApiSymbol> overloads;
                if (!byName.TryGetValue(symbol.Name, out overloads))
                {
                    overloads = new List<ApiSymbol>();
                    byName.Add(symbol.Name, overloads);
                }
                overloads.Add(symbol);
                sorted.Add(symbol);
            }
            sorted.Sort(CompareSymbols);
            foreach (List<ApiSymbol> overloads in byName.Values) { overloads.Sort(CompareSymbols); }
        }

        /// <summary>Number of signature records, including overloads.</summary>
        public int Count { get { return sorted.Count; } }

        /// <summary>Finds a detached record by its stable identifier, or null when absent.</summary>
        public ApiSymbol FindById(string id)
        {
            if (id == null) { throw new ArgumentNullException("id"); }
            ApiSymbol symbol;
            return byId.TryGetValue(id, out symbol) ? symbol.Copy() : null;
        }

        /// <summary>Returns every matching owner/signature without conflating overloads.</summary>
        public ReadOnlyCollection<ApiSymbol> FindByName(string name)
        {
            if (name == null) { throw new ArgumentNullException("name"); }
            List<ApiSymbol> matches;
            List<ApiSymbol> result = new List<ApiSymbol>();
            if (byName.TryGetValue(name, out matches))
            {
                foreach (ApiSymbol symbol in matches) { result.Add(symbol.Copy()); }
            }
            return result.AsReadOnly();
        }

        /// <summary>
        /// Searches a name prefix and optional kind. Keeps unknown, unavailable and conflicting
        /// records visible with their status; callers must not present them as verified completion.
        /// </summary>
        public ReadOnlyCollection<ApiSearchResult> Search(string prefix, ApiSymbolKind? kind, int? version)
        {
            return Search(prefix, kind, version, CancellationToken.None);
        }

        /// <summary>Cancellation-aware lookup for editor and browser background searches.</summary>
        public ReadOnlyCollection<ApiSearchResult> Search(string prefix, ApiSymbolKind? kind, int? version, CancellationToken cancellation)
        {
            if (prefix == null) { throw new ArgumentNullException("prefix"); }
            if (kind.HasValue && !Enum.IsDefined(typeof(ApiSymbolKind), kind.Value))
            {
                throw new ArgumentOutOfRangeException("kind");
            }
            if (version.HasValue && version.Value <= 0) { throw new ArgumentOutOfRangeException("version"); }
            List<ApiSearchResult> results = new List<ApiSearchResult>();
            cancellation.ThrowIfCancellationRequested();
            // Binary lower bound keeps prefix lookup from scanning unrelated earlier names.
            int low = 0;
            int high = sorted.Count;
            while (low < high)
            {
                int middle = low + (high - low) / 2;
                if (StringComparer.OrdinalIgnoreCase.Compare(sorted[middle].Name, prefix) < 0)
                { low = middle + 1; }
                else { high = middle; }
            }
            for (int index = low; index < sorted.Count; index++)
            {
                cancellation.ThrowIfCancellationRequested();
                ApiSymbol symbol = sorted[index];
                if (!symbol.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) { break; }
                if (!kind.HasValue || kind.Value == symbol.Kind)
                {
                    results.Add(new ApiSearchResult(symbol, GetAvailability(symbol, version)));
                }
            }
            return results.AsReadOnly();
        }

        /// <summary>Exports a detached snapshot for storage or editing.</summary>
        public ApiCatalog Export()
        {
            ApiCatalog catalog = new ApiCatalog();
            foreach (ApiSymbol symbol in sorted) { catalog.Symbols.Add(symbol.Copy()); }
            return catalog;
        }

        /// <summary>
        /// Evaluates one record for a concrete target. Runtime observations apply only to the
        /// exact build and plugin fingerprint supplied; unknown context cannot prove availability.
        /// Documentation remains applicable to its recorded inclusive release interval.
        /// </summary>
        public ApiAvailability GetTargetAvailability(string id, int releaseYear, string runtimeVersion, string pluginConfiguration)
        {
            if (id == null) throw new ArgumentNullException("id");
            if (releaseYear <= 0) throw new ArgumentOutOfRangeException("releaseYear");
            ApiSymbol symbol;
            if (!byId.TryGetValue(id, out symbol)) return ApiAvailability.Unknown;
            bool present = false;
            bool absent = false;
            foreach (ApiEvidence evidence in symbol.Evidence)
            {
                if (evidence.Kind == ApiEvidenceKind.Unverified || evidence.Kind == ApiEvidenceKind.Inference ||
                    !evidence.IsAvailable.HasValue || !evidence.FirstVersion.HasValue || !evidence.LastVersion.HasValue ||
                    releaseYear < evidence.FirstVersion.Value || releaseYear > evidence.LastVersion.Value) continue;
                if (evidence.Kind == ApiEvidenceKind.RuntimeDiscovery || evidence.Kind == ApiEvidenceKind.RuntimeTest)
                {
                    if (String.IsNullOrEmpty(runtimeVersion) || String.IsNullOrEmpty(pluginConfiguration) ||
                        !String.Equals(evidence.RuntimeVersion, runtimeVersion, StringComparison.Ordinal) ||
                        !String.Equals(evidence.PluginConfiguration, pluginConfiguration, StringComparison.Ordinal) ||
                        evidence.DiscoveryStatus == ApiDiscoveryStatus.Failed || evidence.DiscoveryStatus == ApiDiscoveryStatus.Incomplete)
                        continue;
                }
                if (evidence.IsAvailable.Value) present = true; else absent = true;
            }
            if (present && absent) return ApiAvailability.Conflicting;
            return present ? ApiAvailability.Available : absent ? ApiAvailability.Unavailable : ApiAvailability.Unknown;
        }

        private static ApiAvailability GetAvailability(ApiSymbol symbol, int? version)
        {
            if (!version.HasValue) { return ApiAvailability.Unknown; }
            bool present = false;
            bool absent = false;
            foreach (ApiEvidence evidence in symbol.Evidence)
            {
                if (evidence.Kind == ApiEvidenceKind.Unverified || evidence.Kind == ApiEvidenceKind.Inference ||
                    !evidence.FirstVersion.HasValue || !evidence.LastVersion.HasValue ||
                    !evidence.IsAvailable.HasValue || version.Value < evidence.FirstVersion.Value ||
                    version.Value > evidence.LastVersion.Value) { continue; }
                if (evidence.IsAvailable.Value) { present = true; }
                else { absent = true; }
            }
            if (present && absent) { return ApiAvailability.Conflicting; }
            if (present) { return ApiAvailability.Available; }
            return absent ? ApiAvailability.Unavailable : ApiAvailability.Unknown;
        }

        private static int CompareSymbols(ApiSymbol left, ApiSymbol right)
        {
            int comparison = StringComparer.OrdinalIgnoreCase.Compare(left.Name, right.Name);
            return comparison != 0 ? comparison : StringComparer.OrdinalIgnoreCase.Compare(left.Id, right.Id);
        }

        private static void Validate(ApiSymbol symbol)
        {
            if (symbol == null) { throw new InvalidDataException("Null API symbol."); }
            RequireText(symbol.Id, "API identifier");
            RequireText(symbol.Name, "API name");
            if (!Enum.IsDefined(typeof(ApiSymbolKind), symbol.Kind))
            { throw new InvalidDataException("Unknown API kind: " + symbol.Id); }
            if (symbol.Parameters == null || symbol.ApplicableTypes == null ||
                symbol.Dependencies == null || symbol.Evidence == null || symbol.Categories == null || symbol.Documentation == null)
            { throw new InvalidDataException("Missing metadata collection: " + symbol.Id); }
            ValidateVersion(symbol.DeprecatedVersion);
            if (!Enum.IsDefined(typeof(ApiSymbolOrigin), symbol.Origin))
            { throw new InvalidDataException("Unknown API origin: " + symbol.Id); }
            foreach (string category in symbol.Categories) { RequireText(category, "Category"); }
            foreach (string reference in symbol.Documentation) { RequireText(reference, "Documentation reference"); }
            HashSet<string> parameters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ApiParameter parameter in symbol.Parameters)
            {
                if (parameter == null) { throw new InvalidDataException("Null API parameter: " + symbol.Id); }
                RequireText(parameter.Name, "Parameter name");
                if (!parameters.Add(parameter.Name)) { throw new InvalidDataException("Duplicate API parameter: " + parameter.Name); }
            }
            foreach (string type in symbol.ApplicableTypes) { RequireText(type, "Applicable type"); }
            foreach (string dependency in symbol.Dependencies) { RequireText(dependency, "Dependency"); }
            foreach (ApiEvidence evidence in symbol.Evidence)
            {
                if (evidence == null) { throw new InvalidDataException("Null API evidence: " + symbol.Id); }
                if (!Enum.IsDefined(typeof(ApiEvidenceKind), evidence.Kind))
                { throw new InvalidDataException("Unknown evidence kind: " + symbol.Id); }
                RequireText(evidence.Source, "Evidence source");
                if (!Enum.IsDefined(typeof(ApiMetadataConfidence), evidence.Confidence) ||
                    !Enum.IsDefined(typeof(ApiDiscoveryStatus), evidence.DiscoveryStatus))
                { throw new InvalidDataException("Unknown evidence confidence or discovery status: " + symbol.Id); }
                ValidateVersion(evidence.FirstVersion);
                ValidateVersion(evidence.LastVersion);
                if (evidence.FirstVersion.HasValue && evidence.LastVersion.HasValue &&
                    evidence.FirstVersion.Value > evidence.LastVersion.Value)
                { throw new InvalidDataException("Reversed evidence version range: " + symbol.Id); }
                if ((evidence.Kind == ApiEvidenceKind.RuntimeDiscovery || evidence.Kind == ApiEvidenceKind.RuntimeTest) &&
                    (!evidence.FirstVersion.HasValue || evidence.FirstVersion != evidence.LastVersion))
                { throw new InvalidDataException("Runtime evidence must identify one observed release: " + symbol.Id); }
            }
        }

        private static void RequireText(string value, string field)
        {
            if (String.IsNullOrWhiteSpace(value)) { throw new InvalidDataException(field + " is required."); }
        }

        private static void ValidateVersion(int? version)
        {
            if (version.HasValue && version.Value <= 0) { throw new InvalidDataException("Version must be a positive release year."); }
        }
    }
}
