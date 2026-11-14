using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using MaxForge.MaxScriptAPI;

namespace MaxForge.Language
{
    /// <summary>A source snapshot and its static bindings. No source is executed or rewritten.</summary>
    public sealed class LanguageAnalysis
    {
        private LanguageAnalysis(SyntaxTree tree, SemanticModel semantics)
        {
            Tree = tree;
            Semantics = semantics;
            List<LanguageDiagnostic> diagnostics = new List<LanguageDiagnostic>(tree.Diagnostics);
            diagnostics.AddRange(semantics.Diagnostics);
            Diagnostics = diagnostics.AsReadOnly();
        }

        public SyntaxTree Tree { get; private set; }
        public SemanticModel Semantics { get; private set; }
        public ReadOnlyCollection<LanguageDiagnostic> Diagnostics { get; private set; }

        public static LanguageAnalysis Analyze(SourceText source, ApiRegistry registry, CancellationToken cancellation)
        {
            if (source == null) throw new ArgumentNullException("source");
            cancellation.ThrowIfCancellationRequested();
            SyntaxTree tree = MaxScriptParser.Parse(source, cancellation);
            SemanticModel semantics = SemanticModel.Analyze(tree, registry, cancellation);
            return new LanguageAnalysis(tree, semantics);
        }

        /// <summary>Runs against immutable snapshots. The caller must marshal results to its UI thread.</summary>
        public static Task<LanguageAnalysis> Start(SourceText source, ApiRegistry registry, CancellationToken cancellation)
        {
            if (source == null) throw new ArgumentNullException("source");
            return Task.Factory.StartNew(delegate { return Analyze(source, registry, cancellation); },
                cancellation, TaskCreationOptions.None, TaskScheduler.Default);
        }

        public SymbolReference FindReference(int offset)
        {
            CheckOffset(offset);
            SymbolReference found = null;
            foreach (SymbolReference reference in Semantics.References)
                if (reference.Syntax.Span.Contains(offset) &&
                    (found == null || reference.Syntax.Span.Length < found.Syntax.Span.Length))
                    found = reference;
            return found;
        }

        /// <summary>Returns visible declarations, with the nearest declaration hiding outer names.</summary>
        public ReadOnlyCollection<LanguageSymbol> GetVisibleSymbols(int offset)
        {
            CheckOffset(offset);
            LanguageScope scope = FindScope(Semantics.GlobalScope, offset);
            LanguageScope lookupScope = scope;
            List<LanguageSymbol> result = new List<LanguageSymbol>();
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (; scope != null; scope = scope.Parent)
                for (int i = scope.Symbols.Count - 1; i >= 0; i--)
                {
                    LanguageSymbol symbol = scope.Symbols[i];
                    if (symbol.Declaration.Span.Start <= offset && names.Add(symbol.Name) &&
                        SemanticModel.IsAccessible(symbol, lookupScope)) result.Add(symbol);
                }
            result.Sort(delegate(LanguageSymbol left, LanguageSymbol right)
                { return StringComparer.OrdinalIgnoreCase.Compare(left.Name, right.Name); });
            return result.AsReadOnly();
        }

        /// <summary>
        /// Builds a contextual function catalogue from source declarations. Do not persist this
        /// as a global runtime catalogue: nested functions are visible only at the requested offset.
        /// </summary>
        public ApiRegistry GetVisibleFunctions(int offset)
        {
            ApiCatalog catalog = new ApiCatalog();
            foreach (LanguageSymbol symbol in GetVisibleSymbols(offset))
            {
                if (symbol.Kind != LanguageSymbolKind.Function) continue;
                SyntaxNode declaration = symbol.Declaration;
                if (HasError(declaration.Span) || declaration.Children.Count < 2) continue;
                ApiSymbol api = new ApiSymbol();
                api.Id = "source:" + (Tree.Source.FileName ?? "<memory>") + ":" +
                    declaration.Span.Start.ToString(CultureInfo.InvariantCulture);
                api.Name = symbol.Name;
                api.DisplayName = symbol.Name;
                api.Kind = ApiSymbolKind.Function;
                api.Origin = ApiSymbolOrigin.UserDefined;
                api.Categories.Add("User-defined functions");
                // Keep the authored header, including mapped and quoted names, without the body.
                int headerEnd = declaration.Children[0].Span.End;
                bool valid = true;
                HashSet<string> parameterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (SyntaxNode parameter in declaration.Children)
                {
                    if (parameter.Kind != SyntaxKind.Parameter) continue;
                    string name = NormalizeName(parameter.Name);
                    if (String.IsNullOrWhiteSpace(name) || !parameterNames.Add(name)) { valid = false; break; }
                    ApiParameter metadata = new ApiParameter();
                    metadata.Name = name;
                    metadata.Optional = parameter.Operation == "named";
                    metadata.Named = parameter.Operation == "named";
                    metadata.Description = parameter.Operation == "named" ? "Named parameter declared in source." :
                        "Positional parameter declared in source.";
                    if (parameter.Children.Count > 1) metadata.DefaultValue = parameter.Children[1].Text;
                    api.Parameters.Add(metadata);
                    headerEnd = parameter.Span.End;
                }
                if (!valid) continue;
                api.Signature = Tree.Source.GetText(new SourceSpan(declaration.Span.Start, headerEnd - declaration.Span.Start));
                api.Evidence.Add(new ApiEvidence
                {
                    Kind = ApiEvidenceKind.Inference,
                    Source = api.Id,
                    Confidence = ApiMetadataConfidence.Inferred,
                    DiscoveryStatus = ApiDiscoveryStatus.NotAttempted,
                    Notes = "Parsed source declaration; no runtime execution, type inference or version compatibility claim."
                });
                catalog.Symbols.Add(api);
            }
            return new ApiRegistry(catalog);
        }

        private bool HasError(SourceSpan span)
        {
            foreach (LanguageDiagnostic diagnostic in Diagnostics)
                if (diagnostic.Severity == LanguageDiagnosticSeverity.Error &&
                    diagnostic.Span.Start <= span.End && diagnostic.Span.End >= span.Start) return true;
            return false;
        }

        private static string NormalizeName(string name)
        {
            return name != null && name.Length >= 2 && name[0] == '\'' && name[name.Length - 1] == '\''
                ? name.Substring(1, name.Length - 2) : name;
        }

        private LanguageScope FindScope(LanguageScope scope, int offset)
        {
            foreach (LanguageScope child in scope.Children)
                if (child.Owner.Span.Contains(offset) ||
                    (offset == Tree.Source.Length && child.Owner.Span.End == offset && IsUnclosed(child.Owner)))
                    return FindScope(child, offset);
            return scope;
        }

        private static bool IsUnclosed(SyntaxNode node)
        {
            // An incomplete block at EOF retains its lexical environment for editor queries.
            return node.Kind == SyntaxKind.Block && !node.Text.TrimEnd().EndsWith(")", StringComparison.Ordinal);
        }

        private void CheckOffset(int offset)
        {
            if (offset < 0 || offset > Tree.Source.Length) throw new ArgumentOutOfRangeException("offset");
        }
    }
}
