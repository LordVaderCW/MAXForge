using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace MaxForge.MaxScriptAPI
{
    public sealed class ApiMergeResult
    {
        internal ApiMergeResult(ApiRegistry registry, List<string> conflicts, int added, int unchanged)
        {
            Registry = registry; Conflicts = conflicts.AsReadOnly(); Added = added; Unchanged = unchanged;
        }
        public ApiRegistry Registry { get; private set; }
        public ReadOnlyCollection<string> Conflicts { get; private set; }
        public int Added { get; private set; }
        public int Unchanged { get; private set; }
    }

    /// <summary>Preserves independent records rather than overwriting documented signatures with discovery guesses.</summary>
    public static class ApiCatalogMerger
    {
        public static ApiMergeResult Merge(ApiRegistry existing, ApiRegistry incoming)
        {
            if (existing == null) throw new ArgumentNullException("existing");
            if (incoming == null) throw new ArgumentNullException("incoming");
            ApiCatalog result = existing.Export();
            Dictionary<string, ApiSymbol> ids = new Dictionary<string, ApiSymbol>(StringComparer.OrdinalIgnoreCase);
            foreach (ApiSymbol symbol in result.Symbols) ids.Add(symbol.Id, symbol);
            List<string> conflicts = new List<string>();
            int added = 0;
            int unchanged = 0;
            foreach (ApiSymbol symbol in incoming.Export().Symbols)
            {
                ApiSymbol previous;
                if (ids.TryGetValue(symbol.Id, out previous))
                {
                    string content = Serialize(symbol);
                    if (content == Serialize(previous)) { unchanged++; continue; }
                    string original = symbol.Id;
                    string suffix = Fingerprint(content);
                    symbol.Id = original + ":variant:" + suffix;
                    if (ids.TryGetValue(symbol.Id, out previous))
                    {
                        if (Serialize(symbol) == Serialize(previous)) { unchanged++; continue; }
                        throw new InvalidDataException("Conflicting catalogue variant identifier: " + symbol.Id);
                    }
                    conflicts.Add("Preserved differing metadata for '" + original + "' as '" + symbol.Id + "'.");
                }
                ids.Add(symbol.Id, symbol);
                result.Symbols.Add(symbol);
                added++;
            }
            return new ApiMergeResult(new ApiRegistry(result), conflicts, added, unchanged);
        }

        private static string Serialize(ApiSymbol symbol)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(ApiSymbol));
            using (StringWriter writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture))
            {
                serializer.Serialize(writer, symbol);
                return writer.ToString();
            }
        }
        private static string Fingerprint(string content)
        {
            using (SHA256 algorithm = SHA256.Create())
                return BitConverter.ToString(algorithm.ComputeHash(Encoding.UTF8.GetBytes(content))).Replace("-", "").ToLowerInvariant();
        }
    }
}
