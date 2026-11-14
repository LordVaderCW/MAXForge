using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MaxForge.MaxScriptAPI;

namespace MaxForge.Runtime
{
    public sealed class DiscoveryConversion
    {
        internal DiscoveryConversion(ApiRegistry registry, List<string> diagnostics)
        {
            Registry = registry; Diagnostics = diagnostics.AsReadOnly();
        }
        public ApiRegistry Registry { get; private set; }
        public ReadOnlyCollection<string> Diagnostics { get; private set; }
        public bool IsComplete { get { return Diagnostics.Count == 0; } }
    }

    /// <summary>Conservative conversion of inspector output. Original output stays in DiscoveryReport.</summary>
    public static class DiscoveryCatalogConverter
    {
        private static readonly Regex ClassLine = new Regex(@"^([^:\r\n]+?)\s*:\s*([^{}\r\n]+?)\s*\{([^{}]+)\}\s*$", RegexOptions.CultureInvariant);
        private static readonly Regex PropertyLine = new Regex(@"^\.([^:\s]+)\s*:\s*([^:]+?)(?:\s*:\s*(.+))?$", RegexOptions.CultureInvariant);
        private static readonly Regex MethodLine = new Regex(@"^<([^>]+)>\s*([^\s(<]+)(.*)$", RegexOptions.CultureInvariant);
        private static readonly Regex MethodParameter = new Regex(
            @"\G\s*(?:<(?<posType>[^<>]+)>\s*(?<posName>[\p{L}_][\p{L}\p{N}_]*)|(?<keyName>[\p{L}_][\p{L}\p{N}_]*)\s*:\s*<(?<keyType>[^<>]+)>)(?=\s|$)", RegexOptions.CultureInvariant);
        private static readonly Regex DefaultLine = new Regex(@"^([^\s:]+)\s+default value:\s*(.+)$", RegexOptions.CultureInvariant);

        public static DiscoveryConversion Convert(DiscoveryReport report)
        {
            if (report == null) throw new ArgumentNullException("report");
            report.Validate();
            ApiCatalog catalog = new ApiCatalog();
            List<string> diagnostics = new List<string>();
            HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (report.Outcome != DiscoveryOutcome.Succeeded)
                diagnostics.Add("Discovery ended with " + report.Outcome + "; only individually successful observations are converted.");
            foreach (string diagnostic in report.Diagnostics)
                diagnostics.Add("Discovery report: " + diagnostic);
            if (!report.ReleaseYear.HasValue)
                diagnostics.Add("Runtime release year is unknown; imported observations cannot establish version availability.");
            foreach (DiscoveryObservation observation in report.Observations)
            {
                if (observation.Outcome != DiscoveryOutcome.Succeeded)
                {
                    diagnostics.Add(observation.QueryId + ": inspection did not complete; raw output is retained in the report.");
                    continue;
                }
                string owner = null;
                string superClass = null;
                string section = null;
                ApiSymbol previous = null;
                List<ApiSymbol> records = new List<ApiSymbol>();
                int lineNumber = 0;
                string[] lines = (observation.RawOutput ?? String.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
                foreach (string original in lines)
                {
                    lineNumber++;
                    string line = original.Trim();
                    if (line.Length == 0) continue;
                    if (section == "Methods:" && previous != null && previous.Kind == ApiSymbolKind.Function)
                    {
                        Match defaultValue = DefaultLine.Match(line);
                        if (defaultValue.Success && AttachDefault(previous, defaultValue))
                        {
                            previous.Signature += Environment.NewLine + line;
                            continue;
                        }
                    }
                    ApiSymbol symbol = null;
                    if (observation.Operation == DiscoveryOperation.GlobalNames)
                    {
                        symbol = new ApiSymbol { Name = line, Kind = ApiSymbolKind.Variable,
                            Description = "Global name observed in the runtime. Its value, type and signature were not inspected." };
                    }
                    else if (observation.Operation == DiscoveryOperation.ClassPattern)
                    {
                        Match match = ClassLine.Match(line);
                        if (match.Success)
                        {
                            owner = match.Groups[1].Value.Trim(); superClass = match.Groups[2].Value.Trim();
                            symbol = new ApiSymbol { Name = owner, Kind = ApiSymbolKind.Class,
                                Description = "Runtime class listing. Constructor arguments and creatability are not established." };
                            symbol.ApplicableTypes.Add(superClass);
                        }
                        else
                        {
                            Match property = PropertyLine.Match(line);
                            if (property.Success && owner != null)
                            {
                                symbol = Property(property, owner);
                                if (superClass != null) symbol.ApplicableTypes.Add(superClass);
                            }
                            else if (!property.Success)
                            {
                                // An unrecognized class header must not attach following properties
                                // to the previous successfully recognized class.
                                owner = null; superClass = null;
                            }
                        }
                    }
                    else if (observation.Operation == DiscoveryOperation.ClassInterfaces)
                    {
                        if (line.StartsWith("Interface:", StringComparison.Ordinal))
                        {
                            owner = line.Substring("Interface:".Length).Trim(); section = null;
                            if (owner.Length != 0) symbol = new ApiSymbol { Name = owner, Owner = observation.Target,
                                Kind = ApiSymbolKind.Interface, Description = "Interface observed on the requested class value." };
                        }
                        else if (line == "Properties:" || line == "Methods:" || line == "Actions:")
                        { section = line; previous = null; continue; }
                        else if (section == "Properties:" && owner != null)
                        {
                            Match property = PropertyLine.Match(line);
                            if (property.Success) symbol = Property(property, owner);
                        }
                        else if (section == "Methods:" && owner != null)
                        {
                            Match method = MethodLine.Match(line);
                            if (method.Success)
                            {
                                symbol = new ApiSymbol { Name = method.Groups[2].Value, Owner = owner, Kind = ApiSymbolKind.Function,
                                    ReturnType = method.Groups[1].Value, Signature = line,
                                    Description = "Method metadata from runtime inspection; the method was not invoked." };
                                if (!ReadParameters(method.Groups[3].Value, symbol.Parameters))
                                {
                                    symbol.Description += " Parameter normalization is incomplete; consult the original signature.";
                                    diagnostics.Add(observation.QueryId + ": method signature on line " +
                                        lineNumber.ToString(CultureInfo.InvariantCulture) + " retained without normalized parameters.");
                                }
                            }
                        }
                    }
                    if (symbol == null)
                    {
                        previous = null;
                        diagnostics.Add(observation.QueryId + ": unconverted inspector text on line " + lineNumber.ToString(CultureInfo.InvariantCulture) + ".");
                        continue;
                    }
                    if (symbol.Signature == null) symbol.Signature = line;
                    symbol.DisplayName = symbol.Name;
                    // A loaded plugin list is not evidence that any particular plugin owns this symbol.
                    symbol.Origin = ApiSymbolOrigin.Unknown;
                    symbol.Evidence.Add(new ApiEvidence { Kind = report.ReleaseYear.HasValue ? ApiEvidenceKind.RuntimeDiscovery : ApiEvidenceKind.Unverified,
                        Source = "discovery:" + report.Id + "/" + observation.QueryId + ":" + lineNumber.ToString(CultureInfo.InvariantCulture),
                        FirstVersion = report.ReleaseYear, LastVersion = report.ReleaseYear, IsAvailable = true,
                        Confidence = ApiMetadataConfidence.RuntimeObserved, DiscoveryStatus = ApiDiscoveryStatus.Observed,
                        RuntimeVersion = report.RuntimeVersion, PluginConfiguration = report.PluginConfiguration,
                        ObservedUtc = report.CompletedUtc, Notes = "Observed through " + observation.Operation + ". No runtime method invocation or behaviour test was performed." });
                    records.Add(symbol);
                    previous = symbol;
                }
                // Include continuation metadata in the identity so distinct default values are
                // retained even when the first signature line is identical.
                foreach (ApiSymbol symbol in records)
                {
                    symbol.Id = "runtime:" + Hash(report.RuntimeVersion + "\n" + report.PluginConfiguration + "\n" +
                        observation.Operation + "\n" + observation.Target + "\n" + symbol.Owner + "\n" + symbol.Signature);
                    if (ids.Add(symbol.Id)) catalog.Symbols.Add(symbol);
                }
            }
            return new DiscoveryConversion(new ApiRegistry(catalog), diagnostics);
        }

        private static ApiSymbol Property(Match match, string owner)
        {
            return new ApiSymbol { Name = match.Groups[1].Value, Owner = owner, Kind = ApiSymbolKind.Property,
                ReturnType = match.Groups[2].Value.Trim(),
                PropertyAccess = match.Groups[3].Success ? match.Groups[3].Value.Trim() : null,
                Description = "Property metadata from runtime inspection. Property values were not read." };
        }

        private static bool ReadParameters(string suffix, List<ApiParameter> destination)
        {
            string text = suffix.Trim();
            if (text == "()") return true;
            if (text.Length == 0) return false;
            List<ApiParameter> parsed = new List<ApiParameter>();
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int offset = 0;
            while (offset < text.Length)
            {
                Match match = MethodParameter.Match(text, offset);
                if (!match.Success || match.Index != offset || match.Length == 0) return false;
                bool named = match.Groups["keyName"].Success;
                string name = match.Groups[named ? "keyName" : "posName"].Value;
                string type = match.Groups[named ? "keyType" : "posType"].Value.Trim();
                if (!names.Add(name) || type.Length == 0) return false;
                parsed.Add(new ApiParameter { Name = name, Type = type, Named = named,
                    Optional = named ? (bool?)null : false });
                offset += match.Length;
            }
            destination.AddRange(parsed);
            return true;
        }

        private static bool AttachDefault(ApiSymbol method, Match match)
        {
            foreach (ApiParameter parameter in method.Parameters)
                if (parameter.Named == true && String.Equals(parameter.Name, match.Groups[1].Value, StringComparison.OrdinalIgnoreCase))
                {
                    // A conflicting repeated default is left unconverted and diagnosed.
                    if (parameter.DefaultValue != null && parameter.DefaultValue != match.Groups[2].Value) return false;
                    parameter.DefaultValue = match.Groups[2].Value;
                    parameter.Optional = true;
                    return true;
                }
            return false;
        }
        private static string Hash(string text)
        {
            using (SHA256 hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "").ToLowerInvariant();
        }
    }
}
