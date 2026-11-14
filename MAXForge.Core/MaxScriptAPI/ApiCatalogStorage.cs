using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace MaxForge.MaxScriptAPI
{
    /// <summary>Strict versioned XML storage. Does not fetch URLs or execute catalogue content.</summary>
    public static class ApiCatalogStorage
    {
        /// <summary>Loads a catalogue and validates its complete contents before returning a snapshot.</summary>
        public static ApiRegistry Load(string path)
        {
            if (path == null) { throw new ArgumentNullException("path"); }
            using (FileStream stream = File.OpenRead(path)) { return Load(stream); }
        }

        /// <summary>Loads from a caller-owned stream, rejecting DTDs, unknown fields and future formats.</summary>
        public static ApiRegistry Load(Stream stream)
        {
            if (stream == null) { throw new ArgumentNullException("stream"); }
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;
            settings.CloseInput = false;
            settings.MaxCharactersInDocument = 32 * 1024 * 1024;
            XmlSerializer serializer = CreateSerializer();
            try
            {
                using (XmlReader reader = XmlReader.Create(stream, settings))
                {
                    reader.MoveToContent();
                    if (reader.LocalName != "MaxScriptApiCatalog" || reader.NamespaceURI.Length != 0 ||
                        (reader.GetAttribute("formatVersion") != "1" && reader.GetAttribute("formatVersion") != "2"))
                    { throw new InvalidDataException("Unsupported or missing API catalogue format version."); }
                    ApiCatalog catalog = (ApiCatalog)serializer.Deserialize(reader);
                    // Consume the rest to reject trailing/malformed XML as well.
                    while (reader.Read()) { }
                    return new ApiRegistry(catalog);
                }
            }
            catch (InvalidOperationException exception)
            {
                throw new InvalidDataException("Invalid API catalogue XML.", exception);
            }
            catch (XmlException exception)
            {
                throw new InvalidDataException("Invalid API catalogue XML.", exception);
            }
        }

        /// <summary>Writes a registry to a caller-owned stream without closing it.</summary>
        public static void Save(ApiRegistry registry, Stream stream)
        {
            if (registry == null) { throw new ArgumentNullException("registry"); }
            if (stream == null) { throw new ArgumentNullException("stream"); }
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = new UTF8Encoding(false);
            settings.Indent = true;
            settings.CloseOutput = false;
            settings.NewLineHandling = NewLineHandling.Entitize;
            using (XmlWriter writer = XmlWriter.Create(stream, settings))
            {
                CreateSerializer().Serialize(writer, registry.Export());
            }
        }

        /// <summary>Safely replaces a file only after successful serialization to a unique sibling file.</summary>
        public static void Save(ApiRegistry registry, string path)
        {
            if (registry == null) { throw new ArgumentNullException("registry"); }
            if (path == null) { throw new ArgumentNullException("path"); }
            string destination = Path.GetFullPath(path);
            string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (FileStream stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                { Save(registry, stream); }
                if (File.Exists(destination)) { File.Replace(temporary, destination, null); }
                else { File.Move(temporary, destination); }
            }
            finally
            {
                if (File.Exists(temporary)) { File.Delete(temporary); }
            }
        }

        private static XmlSerializer CreateSerializer()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(ApiCatalog));
            serializer.UnknownElement += delegate(object sender, XmlElementEventArgs args)
            { throw new InvalidDataException("Unknown API catalogue element: " + args.Element.Name); };
            serializer.UnknownAttribute += delegate(object sender, XmlAttributeEventArgs args)
            { throw new InvalidDataException("Unknown API catalogue attribute: " + args.Attr.Name); };
            serializer.UnknownNode += delegate(object sender, XmlNodeEventArgs args)
            {
                if (args.NodeType == XmlNodeType.Text || args.NodeType == XmlNodeType.CDATA)
                { throw new InvalidDataException("Unexpected text in API catalogue: " + args.Name); }
            };
            return serializer;
        }
    }
}
