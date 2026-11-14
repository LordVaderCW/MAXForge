using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace MaxForge.Runtime
{
    internal static class DiscoveryPayloadReader
    {
        internal static DiscoveryReport Read(string path, string id, MaxInstallation installation, DiscoveryRequest request)
        {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;
            settings.MaxCharactersInDocument = 32 * 1024 * 1024;
            XDocument document;
            using (XmlReader reader = XmlReader.Create(path, settings)) document = XDocument.Load(reader);
            XElement root = document.Root;
            if (root == null || root.Name != "DiscoveryPayload" || (string)root.Attribute("version") != "1")
                throw new InvalidDataException("Unknown discovery payload format.");
            CheckFields(root, "version", "Id RuntimeVersion ReleaseYear Capabilities Plugins Observations Complete");
            if (Single(root, "Id", true) != id || Single(root, "Complete", true) != "true")
                throw new InvalidDataException("Discovery payload is incomplete or belongs to another run.");
            DiscoveryReport report = new DiscoveryReport();
            report.Id = id;
            report.ExecutablePath = installation.ExecutablePath;
            report.RuntimeVersion = Single(root, "RuntimeVersion", true);
            string release = Single(root, "ReleaseYear", false);
            if (release != null)
            {
                int year;
                if (!Int32.TryParse(release, NumberStyles.Integer, CultureInfo.InvariantCulture, out year))
                    throw new InvalidDataException("Invalid observed release year.");
                report.ReleaseYear = year;
            }
            report.Outcome = DiscoveryOutcome.Succeeded;
            report.CompletedUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            XElement capabilities = Element(root, "Capabilities");
            CheckFields(capabilities, "", "Capability");
            foreach (XElement entry in capabilities.Elements())
            {
                if (entry.Name != "Capability") throw new InvalidDataException("Unknown capability record.");
                CheckFields(entry, "name", "");
                bool available;
                if (!Boolean.TryParse(entry.Value, out available)) throw new InvalidDataException("Invalid capability status.");
                report.Capabilities.Add(new RuntimeCapability { Name = (string)entry.Attribute("name"), Available = available,
                    Notes = "Global name presence only; valid invocation depends on symbol category." });
            }
            XElement plugins = Element(root, "Plugins");
            CheckFields(plugins, "", "Error Plugin");
            List<string> inventory = new List<string>();
            foreach (XElement plugin in plugins.Elements())
            {
                if (plugin.Name == "Error")
                {
                    CheckFields(plugin, "", "");
                    report.Diagnostics.Add("Native plugin inventory incomplete: " + plugin.Value);
                }
                else if (plugin.Name == "Plugin")
                {
                    CheckFields(plugin, "loaded fileVersion", "");
                    inventory.Add(plugin.ToString(SaveOptions.DisableFormatting));
                }
                else throw new InvalidDataException("Unknown plugin inventory entry.");
            }
            inventory.Sort(StringComparer.Ordinal);
            using (SHA256 hash = SHA256.Create()) report.PluginConfiguration = BitConverter.ToString(hash.ComputeHash(
                Encoding.UTF8.GetBytes(String.Join("\n", inventory.ToArray())))).Replace("-", "").ToLowerInvariant();
            report.PluginConfigurationVerified = false;
            report.Diagnostics.Add("Plugin fingerprint covers the reported native DLL inventory only; scripted plugins and startup configuration are not fully enumerated.");
            if (!String.IsNullOrEmpty(request.ExpectedPluginConfiguration) &&
                !String.Equals(request.ExpectedPluginConfiguration, report.PluginConfiguration, StringComparison.Ordinal))
            {
                report.Outcome = DiscoveryOutcome.Incomplete;
                report.Diagnostics.Add("Observed plugin fingerprint differs from the requested configuration; results must not be cached as a successful match.");
            }
            Dictionary<string, DiscoveryQuery> expected = new Dictionary<string, DiscoveryQuery>(StringComparer.Ordinal);
            foreach (DiscoveryQuery query in request.Queries) expected.Add(query.Id, query);
            XElement observations = Element(root, "Observations");
            CheckFields(observations, "", "Observation");
            foreach (XElement observation in observations.Elements())
            {
                if (observation.Name != "Observation") throw new InvalidDataException("Unknown observation entry.");
                CheckFields(observation, "id operation target", "Outcome RawOutput Error");
                string queryId = (string)observation.Attribute("id");
                DiscoveryQuery query;
                if (queryId == null || !expected.TryGetValue(queryId, out query)) throw new InvalidDataException("Unexpected or repeated discovery query.");
                expected.Remove(queryId);
                if ((string)observation.Attribute("operation") != query.Operation.ToString() ||
                    (string)observation.Attribute("target") != (query.Target ?? String.Empty))
                    throw new InvalidDataException("Discovery query identity does not match its request.");
                string outcome = Single(observation, "Outcome", true);
                if (outcome != "Succeeded" && outcome != "Failed") throw new InvalidDataException("Unknown inspection result.");
                report.Observations.Add(new DiscoveryObservation { QueryId = queryId, Operation = query.Operation, Target = query.Target,
                    Outcome = outcome == "Succeeded" ? DiscoveryOutcome.Succeeded : DiscoveryOutcome.Failed,
                    RawOutput = Single(observation, "RawOutput", true), Error = Single(observation, "Error", false) });
                if (outcome != "Succeeded") report.Outcome = DiscoveryOutcome.Incomplete;
            }
            if (expected.Count != 0) throw new InvalidDataException("Discovery results are missing queries.");
            report.Validate();
            return report;
        }

        private static XElement Element(XElement parent, string name)
        {
            XElement found = null;
            foreach (XElement element in parent.Elements(name))
            {
                if (found != null) throw new InvalidDataException("Duplicate discovery field: " + name);
                found = element;
            }
            if (found == null) throw new InvalidDataException("Missing discovery field: " + name);
            return found;
        }
        private static string Single(XElement parent, string name, bool required)
        {
            if (!required && parent.Element(name) == null) return null;
            XElement element = Element(parent, name);
            CheckFields(element, "", "");
            return element.Value;
        }

        private static void CheckFields(XElement element, string attributes, string children)
        {
            HashSet<string> allowedAttributes = new HashSet<string>(attributes.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
            HashSet<string> allowedChildren = new HashSet<string>(children.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
            foreach (XAttribute attribute in element.Attributes())
                if (attribute.Name.NamespaceName.Length != 0 || !allowedAttributes.Contains(attribute.Name.LocalName))
                    throw new InvalidDataException("Unknown discovery attribute: " + attribute.Name);
            foreach (XElement child in element.Elements())
                if (child.Name.NamespaceName.Length != 0 || !allowedChildren.Contains(child.Name.LocalName))
                    throw new InvalidDataException("Unknown discovery field: " + child.Name);
            if (allowedChildren.Count > 0)
                foreach (XNode node in element.Nodes())
                {
                    XText text = node as XText;
                    if (text != null && !String.IsNullOrWhiteSpace(text.Value))
                        throw new InvalidDataException("Unexpected text in discovery container: " + element.Name);
                }
        }
    }
}
