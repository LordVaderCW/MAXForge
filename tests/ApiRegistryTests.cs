using System;
using System.IO;
using System.Text;
using MaxForge.MaxScriptAPI;

// All names and signatures here are synthetic test data, not Autodesk API claims.
internal static class ApiRegistryTests
{
    internal static void LookupAndIsolation()
    {
        ApiCatalog catalog = Catalog();
        ApiSymbol overload = Symbol("fixture:overload", "fixtureCommand");
        overload.Owner = "fixtureInterface";
        catalog.Symbols.Add(overload);
        catalog.Symbols.Add(Symbol("fixture:other", "zetaFixture"));
        ApiRegistry registry = new ApiRegistry(catalog);
        catalog.Symbols[0].Name = "changed";
        catalog.Symbols[0].Parameters[0].Name = "changed";
        Check(registry.FindByName("FIXTURECOMMAND").Count == 2, "Overloads or case-insensitive lookup lost.");
        ApiSymbol found = registry.FindById("FIXTURE:PRIMARY");
        found.Name = "changedAgain";
        found.Evidence[0].Source = "changed";
        found.Parameters.Clear();
        registry.Export().Symbols.Clear();
        Check(registry.FindById("fixture:primary").Parameters[0].Name == "value", "Registry mutated through a copy.");
        Check(registry.FindById("fixture:primary").Evidence[0].Source == "test-fixture:documentation", "Evidence mutated.");
        Check(registry.Search("fix", ApiSymbolKind.Function, null).Count == 2, "Prefix/category search failed.");
        Check(registry.Search("z", null, null).Count == 1, "Binary prefix boundary failed.");
        Check(registry.Search("zz", null, null).Count == 0, "Unexpected prefix result.");
        Check(registry.Search("", null, null).Count == 3, "Empty prefix lost records.");
        Check(registry.Search("fix", ApiSymbolKind.Property, null).Count == 0, "Kind filtering failed.");
        Check(registry.FindById("missing") == null, "Missing ID returned a record.");
    }

    internal static void EvidenceAndVersions()
    {
        ApiCatalog catalog = Catalog();
        Check(Status(catalog, 2024) == ApiAvailability.Available, "Inclusive first version failed.");
        Check(Status(catalog, 2025) == ApiAvailability.Available, "Inclusive last version failed.");
        Check(Status(catalog, 2023) == ApiAvailability.Unknown, "Extrapolated availability before evidence.");
        Check(Status(catalog, 2026) == ApiAvailability.Unknown, "Extrapolated availability after evidence.");
        Check(Status(catalog, null) == ApiAvailability.Unknown, "Missing target treated as verified.");
        ApiEvidence observed = new ApiEvidence();
        observed.Kind = ApiEvidenceKind.RuntimeDiscovery;
        observed.Source = "test-fixture:runtime";
        observed.FirstVersion = 2025;
        observed.LastVersion = 2025;
        observed.IsAvailable = false;
        catalog.Symbols[0].Evidence.Add(observed);
        Check(Status(catalog, 2025) == ApiAvailability.Conflicting, "Conflicting sources were collapsed.");
        catalog.Symbols[0].Evidence.RemoveAt(0);
        Check(Status(catalog, 2025) == ApiAvailability.Unavailable, "Explicit absence lost.");
        Check(Status(catalog, 2024) == ApiAvailability.Unknown, "Runtime observation extrapolated.");
        observed.Kind = ApiEvidenceKind.Inference;
        Check(Status(catalog, 2025) == ApiAvailability.Unknown, "Inference treated as verified.");
        observed.Kind = ApiEvidenceKind.Documentation;
        observed.LastVersion = null;
        Check(Status(catalog, 2025) == ApiAvailability.Unknown, "Incomplete range treated as verified.");
    }

    internal static void InvalidMetadata()
    {
        ApiCatalog duplicate = Catalog();
        duplicate.Symbols.Add(Symbol("FIXTURE:PRIMARY", "other"));
        Reject(delegate { new ApiRegistry(duplicate); });
        ApiCatalog reversed = Catalog();
        reversed.Symbols[0].Evidence[0].LastVersion = 2020;
        Reject(delegate { new ApiRegistry(reversed); });
        ApiCatalog unboundedRuntime = Catalog();
        unboundedRuntime.Symbols[0].Evidence[0].Kind = ApiEvidenceKind.RuntimeTest;
        Reject(delegate { new ApiRegistry(unboundedRuntime); });
        ApiCatalog missingSource = Catalog();
        missingSource.Symbols[0].Evidence[0].Source = " ";
        Reject(delegate { new ApiRegistry(missingSource); });
        ApiCatalog missingCollection = Catalog();
        missingCollection.Symbols[0].Parameters = null;
        Reject(delegate { new ApiRegistry(missingCollection); });
        ApiCatalog invalidKind = Catalog();
        invalidKind.Symbols[0].Kind = (ApiSymbolKind)999;
        Reject(delegate { new ApiRegistry(invalidKind); });
        ApiCatalog duplicateParameter = Catalog();
        duplicateParameter.Symbols[0].Parameters.Add(new ApiParameter { Name = "VALUE" });
        Reject(delegate { new ApiRegistry(duplicateParameter); });
    }

    internal static void StorageRoundTrip()
    {
        ApiCatalog catalog = Catalog();
        catalog.Symbols[0].Description = "Unicode: \u03bb\r\n<metadata> & \"quotes\"";
        ApiRegistry registry = new ApiRegistry(catalog);
        using (MemoryStream stream = new MemoryStream())
        {
            ApiCatalogStorage.Save(registry, stream);
            byte[] first = stream.ToArray();
            stream.Position = 0;
            ApiRegistry loaded = ApiCatalogStorage.Load(stream);
            Check(stream.CanRead, "Loader closed caller stream.");
            ApiSymbol symbol = loaded.FindById("fixture:primary");
            Check(symbol.Description == catalog.Symbols[0].Description, "Text or line endings changed.");
            Check(symbol.Parameters[0].Optional == null && symbol.Parameters[0].DefaultValue == null,
                "Unknown parameter data was invented.");
            Check(symbol.Dependencies[0] == "fixture-plugin" && symbol.Owner == "fixtureOwner", "Metadata lost.");
            using (MemoryStream savedAgain = new MemoryStream())
            {
                ApiCatalogStorage.Save(loaded, savedAgain);
                Check(Encoding.UTF8.GetString(first) == Encoding.UTF8.GetString(savedAgain.ToArray()), "Round trip changed metadata.");
            }
        }
        string directory = Path.Combine(Path.GetTempPath(), "MAXForge-api-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "catalog.xml");
        try
        {
            ApiCatalogStorage.Save(registry, path);
            ApiCatalogStorage.Save(registry, path);
            Check(ApiCatalogStorage.Load(path).Count == 1, "File replacement round trip failed.");
            byte[] original = File.ReadAllBytes(path);
            ApiCatalog invalidText = Catalog();
            invalidText.Symbols[0].Description = "invalid XML \u0001";
            bool failed = false;
            try { ApiCatalogStorage.Save(new ApiRegistry(invalidText), path); }
            catch (InvalidOperationException) { failed = true; }
            catch (ArgumentException) { failed = true; }
            Check(failed, "Invalid XML text was accepted.");
            Check(Convert.ToBase64String(original) == Convert.ToBase64String(File.ReadAllBytes(path)), "Failed save damaged the destination.");
            Check(Directory.GetFiles(directory).Length == 1, "Temporary file leaked.");
        }
        finally
        {
            File.Delete(path);
            Directory.Delete(directory);
        }
    }

    internal static void UnsafeAndUnknownXml()
    {
        RejectXml("<MaxScriptApiCatalog formatVersion=\"3\" />");
        RejectXml("<MaxScriptApiCatalog />");
        RejectXml("<MaxScriptApiCatalog formatVersion=\"1\"><FutureData /></MaxScriptApiCatalog>");
        RejectXml("<MaxScriptApiCatalog formatVersion=\"1\" future=\"value\" />");
        RejectXml("<MaxScriptApiCatalog formatVersion=\"1\">unexpected text</MaxScriptApiCatalog>");
        RejectXml("<!DOCTYPE x [<!ENTITY value SYSTEM 'file:///nonexistent'>]><MaxScriptApiCatalog formatVersion=\"1\">&value;</MaxScriptApiCatalog>");
        RejectXml("<MaxScriptApiCatalog formatVersion=\"1\">");
        RejectXml("<MaxScriptApiCatalog formatVersion=\"1\"/><extra />");
    }

    private static ApiCatalog Catalog()
    {
        ApiCatalog catalog = new ApiCatalog();
        ApiSymbol symbol = Symbol("fixture:primary", "fixtureCommand");
        symbol.Owner = "fixtureOwner";
        symbol.Signature = "fixture signature; test data only";
        symbol.ReturnType = "fixtureType";
        symbol.DeprecatedVersion = 2025;
        symbol.Parameters.Add(new ApiParameter { Name = "value" });
        symbol.ApplicableTypes.Add("fixtureClass");
        symbol.Dependencies.Add("fixture-plugin");
        symbol.Evidence.Add(new ApiEvidence {
            Kind = ApiEvidenceKind.Documentation, Source = "test-fixture:documentation",
            FirstVersion = 2024, LastVersion = 2025, IsAvailable = true
        });
        catalog.Symbols.Add(symbol);
        return catalog;
    }

    private static ApiSymbol Symbol(string id, string name)
    {
        return new ApiSymbol { Id = id, Name = name, Kind = ApiSymbolKind.Function };
    }

    private static ApiAvailability Status(ApiCatalog catalog, int? version)
    {
        return new ApiRegistry(catalog).Search("fixtureCommand", null, version)[0].Availability;
    }

    private static void RejectXml(string xml)
    {
        Reject(delegate {
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
            { ApiCatalogStorage.Load(stream); }
        });
    }

    private static void Reject(Action action)
    {
        try { action(); }
        catch (InvalidDataException) { return; }
        throw new InvalidOperationException("Invalid metadata was accepted.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) { throw new InvalidOperationException(message); }
    }
}
