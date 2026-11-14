using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace MaxForge.Runtime
{
    /// <summary>Versioned, bounded report persistence. Report contents are never evaluated.</summary>
    public static class DiscoveryReportStorage
    {
        public static DiscoveryReport Load(string path)
        {
            if (path == null) throw new ArgumentNullException("path");
            using (FileStream stream = File.OpenRead(path)) return Load(stream);
        }
        public static DiscoveryReport Load(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException("stream");
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.XmlResolver = null;
            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.MaxCharactersInDocument = 32 * 1024 * 1024;
            settings.CloseInput = false;
            try
            {
                using (XmlReader reader = XmlReader.Create(stream, settings))
                {
                    reader.MoveToContent();
                    if (reader.LocalName != "MaxForgeDiscoveryReport" || reader.NamespaceURI.Length != 0 || reader.GetAttribute("formatVersion") != "1")
                        throw new InvalidDataException("Unsupported discovery report format.");
                    DiscoveryReport report = (DiscoveryReport)Serializer().Deserialize(reader);
                    while (reader.Read()) { }
                    report.Validate();
                    return report;
                }
            }
            catch (InvalidOperationException error) { throw new InvalidDataException("Invalid discovery report XML.", error); }
            catch (XmlException error) { throw new InvalidDataException("Invalid discovery report XML.", error); }
        }
        public static void Save(DiscoveryReport report, Stream stream)
        {
            if (report == null) throw new ArgumentNullException("report");
            if (stream == null) throw new ArgumentNullException("stream");
            report.Validate();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = new UTF8Encoding(false);
            settings.Indent = true;
            settings.CloseOutput = false;
            settings.NewLineHandling = NewLineHandling.Entitize;
            using (XmlWriter writer = XmlWriter.Create(stream, settings)) Serializer().Serialize(writer, report);
        }
        public static void Save(DiscoveryReport report, string path)
        {
            if (report == null) throw new ArgumentNullException("report");
            report.Validate();
            string destination = Path.GetFullPath(path);
            string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (FileStream stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None)) Save(report, stream);
                if (File.Exists(destination)) File.Replace(temporary, destination, null);
                else File.Move(temporary, destination);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        private static XmlSerializer Serializer()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(DiscoveryReport));
            serializer.UnknownElement += delegate(object sender, XmlElementEventArgs e)
            { throw new InvalidDataException("Unknown report element: " + e.Element.Name); };
            serializer.UnknownAttribute += delegate(object sender, XmlAttributeEventArgs e)
            { throw new InvalidDataException("Unknown report attribute: " + e.Attr.Name); };
            serializer.UnknownNode += delegate(object sender, XmlNodeEventArgs e)
            {
                if (e.NodeType == XmlNodeType.Text || e.NodeType == XmlNodeType.CDATA)
                    throw new InvalidDataException("Unexpected report text: " + e.Name);
            };
            return serializer;
        }
    }
}
