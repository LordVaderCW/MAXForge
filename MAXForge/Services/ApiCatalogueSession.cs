using System;
using MaxForge.MaxScriptAPI;

namespace MAXForge.Services
{
    /// <summary>Application-session catalogue snapshots shared by browsing and language analysis.</summary>
    internal static class ApiCatalogueSession
    {
        private static readonly object gate = new object();
        private static ApiRegistry current;

        /// <summary>First use can load resources; callers use a background worker.</summary>
        internal static ApiRegistry Snapshot()
        {
            lock (gate) { if (current != null) return current; }
            ApiRegistry initial = BuiltInApiCatalog.Load();
            lock (gate)
            {
                if (current == null) current = initial;
                return current;
            }
        }

        /// <summary>Publishes only a completed merge, retaining concurrent imports.</summary>
        internal static ApiMergeResult Import(ApiRegistry incoming)
        {
            if (incoming == null) throw new ArgumentNullException("incoming");
            while (true)
            {
                ApiRegistry baseline = Snapshot();
                ApiMergeResult merged = ApiCatalogMerger.Merge(baseline, incoming);
                lock (gate)
                {
                    if (!Object.ReferenceEquals(current, baseline)) continue;
                    current = merged.Registry;
                    return merged;
                }
            }
        }
    }
}
