using System;
using System.IO;

namespace MaxForge.MaxScriptAPI
{
    /// <summary>Loads the small bundled documentation catalogue without network access or execution.</summary>
    public static class BuiltInApiCatalog
    {
        private static readonly Lazy<ApiRegistry> registry = new Lazy<ApiRegistry>(LoadResource);

        /// <summary>Returns a cached immutable registry. Call from a worker thread on first use.</summary>
        public static ApiRegistry Load()
        {
            return registry.Value;
        }

        private static ApiRegistry LoadResource()
        {
            using (Stream stream = typeof(BuiltInApiCatalog).Assembly.GetManifestResourceStream(
                "MAXForge.Core.MaxScriptAPI.BuiltInCatalog.xml"))
            {
                if (stream == null) { throw new InvalidDataException("The bundled API catalogue is missing."); }
                return ApiCatalogStorage.Load(stream);
            }
        }
    }
}
