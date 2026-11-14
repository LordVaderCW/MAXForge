using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace MaxForge.MaxScriptAPI
{
    /// <summary>Describes the kind of a MAXScript-accessible symbol.</summary>
    public enum ApiSymbolKind
    {
        Unknown, Function, Class, Constructor, Property, Interface, Event, Struct, Control, Variable, Constant
    }

    public enum ApiMetadataConfidence { Unknown, Inferred, SourceVerified, RuntimeObserved }
    public enum ApiDiscoveryStatus { NotAttempted, Observed, Incomplete, Failed }
    public enum ApiSymbolOrigin { Unknown, BuiltIn, UserDefined, PluginProvided }

    /// <summary>Identifies the origin of an availability claim.</summary>
    public enum ApiEvidenceKind
    {
        Unverified, Documentation, RuntimeDiscovery, RuntimeTest, Inference
    }

    /// <summary>Availability according to recorded evidence, not the current installation.</summary>
    public enum ApiAvailability
    {
        Unknown, Available, Unavailable, Conflicting
    }

    /// <summary>Parameter metadata; null values mean unspecified information.</summary>
    public sealed class ApiParameter
    {
        /// <summary>Parameter name as provided by the metadata source.</summary>
        public string Name { get; set; }
        /// <summary>Documented type expression, without an invented type mapping.</summary>
        public string Type { get; set; }
        /// <summary>Description of this parameter.</summary>
        public string Description { get; set; }
        /// <summary>Whether omission is supported; null means unknown.</summary>
        public bool? Optional { get; set; }
        /// <summary>Whether the caller supplies this parameter by name; null means unknown.</summary>
        public bool? Named { get; set; }
        /// <summary>MAXScript source for the default value; null means unknown.</summary>
        public string DefaultValue { get; set; }

        internal ApiParameter Copy()
        {
            return (ApiParameter)MemberwiseClone();
        }
    }

    /// <summary>A source-attributed claim covering an explicit inclusive release-year interval.</summary>
    public sealed class ApiEvidence
    {
        /// <summary>How the claim was obtained.</summary>
        public ApiEvidenceKind Kind { get; set; }
        /// <summary>Documentation URL, discovery report identifier or other source reference.</summary>
        public string Source { get; set; }
        /// <summary>First covered 3ds Max release year; null means unspecified.</summary>
        public int? FirstVersion { get; set; }
        /// <summary>Last covered 3ds Max release year; null means unspecified.</summary>
        public int? LastVersion { get; set; }
        /// <summary>True for presence, false for absence, null for an incomplete claim.</summary>
        public bool? IsAvailable { get; set; }
        /// <summary>Plugin configuration, limitations or explanatory source notes.</summary>
        public string Notes { get; set; }
        /// <summary>Confidence in this particular claim, not a global truth score.</summary>
        public ApiMetadataConfidence Confidence { get; set; }
        public ApiDiscoveryStatus DiscoveryStatus { get; set; }
        /// <summary>Exact runtime build and plugin-set fingerprint, if observed.</summary>
        public string RuntimeVersion { get; set; }
        public string PluginConfiguration { get; set; }
        public string ObservedUtc { get; set; }

        internal ApiEvidence Copy()
        {
            return (ApiEvidence)MemberwiseClone();
        }
    }

    /// <summary>One symbol/signature record. Give overloads and conflicting signatures distinct IDs.</summary>
    public sealed class ApiSymbol
    {
        /// <summary>Creates empty metadata collections.</summary>
        public ApiSymbol()
        {
            Parameters = new List<ApiParameter>();
            ApplicableTypes = new List<string>();
            Dependencies = new List<string>();
            Evidence = new List<ApiEvidence>();
            Categories = new List<string>();
            Documentation = new List<string>();
        }

        /// <summary>Stable catalogue identifier, unique independently of the symbol name.</summary>
        public string Id { get; set; }
        /// <summary>MAXScript symbol spelling. Not restricted to C# identifier syntax.</summary>
        public string Name { get; set; }
        /// <summary>Optional human-readable label.</summary>
        public string DisplayName { get; set; }
        /// <summary>Owning interface, class, struct or namespace, where known.</summary>
        public string Owner { get; set; }
        /// <summary>Symbol category.</summary>
        public ApiSymbolKind Kind { get; set; }
        public ApiSymbolOrigin Origin { get; set; }
        /// <summary>Extensible domains such as scene, node, animation, rendering or assets.</summary>
        public List<string> Categories { get; set; }
        public List<string> Documentation { get; set; }
        /// <summary>Independent description or source-attributed metadata summary.</summary>
        public string Description { get; set; }
        /// <summary>Signature or event syntax verbatim from the metadata provider.</summary>
        public string Signature { get; set; }
        /// <summary>Return information where known.</summary>
        public string ReturnType { get; set; }
        /// <summary>Property access semantics where known.</summary>
        public string PropertyAccess { get; set; }
        /// <summary>Release year of deprecation, if known; does not imply removal.</summary>
        public int? DeprecatedVersion { get; set; }
        /// <summary>Ordered parameter descriptions.</summary>
        public List<ApiParameter> Parameters { get; set; }
        /// <summary>Applicable object classes or type expressions.</summary>
        public List<string> ApplicableTypes { get; set; }
        /// <summary>Required plugin/renderer identifiers; this registry does not detect installations.</summary>
        public List<string> Dependencies { get; set; }
        /// <summary>Independent claims retaining their provenance, including conflicts.</summary>
        public List<ApiEvidence> Evidence { get; set; }

        internal ApiSymbol Copy()
        {
            ApiSymbol copy = (ApiSymbol)MemberwiseClone();
            copy.Parameters = Parameters.ConvertAll(delegate(ApiParameter value) { return value.Copy(); });
            copy.Evidence = Evidence.ConvertAll(delegate(ApiEvidence value) { return value.Copy(); });
            copy.ApplicableTypes = new List<string>(ApplicableTypes);
            copy.Dependencies = new List<string>(Dependencies);
            copy.Categories = new List<string>(Categories);
            copy.Documentation = new List<string>(Documentation);
            return copy;
        }
    }

    /// <summary>Versioned standalone catalogue; unrelated to the .maxforge project format.</summary>
    [XmlRoot("MaxScriptApiCatalog")]
    public sealed class ApiCatalog
    {
        /// <summary>Creates an empty version 2 catalogue; version 1 remains readable.</summary>
        public ApiCatalog()
        {
            FormatVersion = 2;
            Symbols = new List<ApiSymbol>();
        }

        /// <summary>Storage schema version. Unsupported versions are rejected.</summary>
        [XmlAttribute("formatVersion")]
        public int FormatVersion { get; set; }
        /// <summary>Catalogue records.</summary>
        public List<ApiSymbol> Symbols { get; set; }
    }
}
