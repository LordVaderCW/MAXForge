using System;
using System.IO;
using System.Text;

namespace MaxForge.Runtime
{
    /// <summary>Builds a fixed inspection program; target data is always quoted, never evaluated as source.</summary>
    public static class DiscoveryScript
    {
        public static string Create(DiscoveryRequest request, string reportId, string outputPath)
        {
            if (request == null) throw new ArgumentNullException("request");
            request.Validate();
            if (String.IsNullOrWhiteSpace(reportId)) throw new ArgumentException("Report identifier is required.", "reportId");
            string path = Path.GetFullPath(outputPath);
            StringBuilder script = new StringBuilder();
            script.AppendLine("(");
            script.AppendLine("    local writer = undefined");
            script.AppendLine("    local buffer = undefined");
            script.AppendLine("    try");
            script.AppendLine("    (");
            script.AppendLine("        local settings = dotNetObject \"System.Xml.XmlWriterSettings\"");
            script.AppendLine("        settings.Indent = true");
            script.AppendLine("        settings.CheckCharacters = true");
            script.AppendLine("        writer = (dotNetClass \"System.Xml.XmlWriter\").Create " + Quote(path) + " settings");
            script.AppendLine("        writer.WriteStartDocument()");
            script.AppendLine("        writer.WriteStartElement \"DiscoveryPayload\"");
            script.AppendLine("        writer.WriteAttributeString \"version\" \"1\"");
            script.AppendLine("        writer.WriteElementString \"Id\" " + Quote(reportId));
            script.AppendLine("        local versionInfo = maxVersion()");
            script.AppendLine("        writer.WriteElementString \"RuntimeVersion\" (versionInfo as string)");
            script.AppendLine("        if versionInfo.count >= 8 do writer.WriteElementString \"ReleaseYear\" (versionInfo[8] as string)");
            script.AppendLine("        writer.WriteStartElement \"Capabilities\"");
            script.AppendLine("        for capability in #(#showClass, #showProperties, #showInterfaces, #showMethods, #getPropNames, #getProperty, #isProperty, #classOf, #superClassOf, #getClassInstances) do");
            script.AppendLine("        (");
            script.AppendLine("            writer.WriteStartElement \"Capability\"");
            script.AppendLine("            writer.WriteAttributeString \"name\" (capability as string)");
            script.AppendLine("            writer.WriteString ((globalVars.isGlobal capability) as string)");
            script.AppendLine("            writer.WriteEndElement()");
            script.AppendLine("        )");
            script.AppendLine("        writer.WriteEndElement()");
            script.AppendLine("        writer.WriteStartElement \"Plugins\"");
            script.AppendLine("        try");
            script.AppendLine("        (");
            script.AppendLine("            for i = 1 to pluginManager.pluginDllCount do");
            script.AppendLine("            (");
            script.AppendLine("                local pluginPath = (dotNetClass \"System.IO.Path\").Combine (pluginManager.pluginDllDirectory i) (pluginManager.pluginDllName i)");
            // Read metadata before opening an XML entry so a failed inspector cannot leave
            // the writer inside a partially written Plugin element.
            script.AppendLine("                local pluginLoaded = (pluginManager.isPluginDllLoaded i) as string");
            script.AppendLine("                local pluginVersion = (getFileVersion pluginPath) as string");
            script.AppendLine("                writer.WriteStartElement \"Plugin\"");
            script.AppendLine("                writer.WriteAttributeString \"loaded\" pluginLoaded");
            script.AppendLine("                writer.WriteAttributeString \"fileVersion\" pluginVersion");
            script.AppendLine("                writer.WriteString pluginPath");
            script.AppendLine("                writer.WriteEndElement()");
            script.AppendLine("            )");
            script.AppendLine("        ) catch (writer.WriteElementString \"Error\" (getCurrentException()))");
            script.AppendLine("        writer.WriteEndElement()");
            script.AppendLine("        writer.WriteStartElement \"Observations\"");
            foreach (DiscoveryQuery query in request.Queries)
            {
                script.AppendLine("        writer.WriteStartElement \"Observation\"");
                script.AppendLine("        writer.WriteAttributeString \"id\" " + Quote(query.Id));
                script.AppendLine("        writer.WriteAttributeString \"operation\" " + Quote(query.Operation.ToString()));
                script.AppendLine("        writer.WriteAttributeString \"target\" " + Quote(query.Target ?? String.Empty));
                script.AppendLine("        buffer = stringStream \"\"");
                script.AppendLine("        try");
                script.AppendLine("        (");
                switch (query.Operation)
                {
                    case DiscoveryOperation.ClassPattern:
                        script.AppendLine("            showClass " + Quote(query.Target) + " to:buffer"); break;
                    case DiscoveryOperation.ClassInterfaces:
                        script.AppendLine("            local targetName = " + Quote(query.Target) + " as name");
                        script.AppendLine("            if not (globalVars.isGlobal targetName) do throw \"Requested class is not a global value.\"");
                        script.AppendLine("            if (globalVars.getTypeTag targetName) == 12 do throw \"System-global getters are excluded from passive discovery.\"");
                        script.AppendLine("            showInterfaces (globalVars.get targetName) to:buffer"); break;
                    case DiscoveryOperation.GlobalNames:
                        script.AppendLine("            for globalName in (globalVars.gather()) do format \"%\\n\" (globalName as string) to:buffer"); break;
                }
                script.AppendLine("            writer.WriteElementString \"Outcome\" \"Succeeded\"");
                script.AppendLine("        ) catch");
                script.AppendLine("        (");
                script.AppendLine("            writer.WriteElementString \"Outcome\" \"Failed\"");
                script.AppendLine("            writer.WriteElementString \"Error\" (getCurrentException())");
                script.AppendLine("        )");
                script.AppendLine("        writer.WriteElementString \"RawOutput\" (buffer as string)");
                script.AppendLine("        close buffer");
                script.AppendLine("        buffer = undefined");
                script.AppendLine("        writer.WriteEndElement()");
                script.AppendLine("        writer.Flush()");
            }
            script.AppendLine("        writer.WriteEndElement()");
            script.AppendLine("        writer.WriteElementString \"Complete\" \"true\"");
            script.AppendLine("        writer.WriteEndElement()");
            script.AppendLine("        writer.WriteEndDocument()");
            script.AppendLine("        writer.Close()");
            script.AppendLine("    ) catch");
            script.AppendLine("    (");
            script.AppendLine("        local failure = getCurrentException()");
            script.AppendLine("        if buffer != undefined do close buffer");
            script.AppendLine("        if writer != undefined do writer.Close()");
            script.AppendLine("        throw failure");
            script.AppendLine("    )");
            script.AppendLine(")");
            return script.ToString();
        }

        internal static string Quote(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            StringBuilder result = new StringBuilder("\"");
            foreach (char c in value)
            {
                switch (c)
                {
                    case '\\': result.Append("\\\\"); break;
                    case '"': result.Append("\\\""); break;
                    case '\r': result.Append("\\r"); break;
                    case '\n': result.Append("\\n"); break;
                    case '\t': result.Append("\\t"); break;
                    default:
                        if (Char.IsControl(c)) throw new ArgumentException("Control character in discovery data.");
                        result.Append(c); break;
                }
            }
            return result.Append('"').ToString();
        }
    }
}
