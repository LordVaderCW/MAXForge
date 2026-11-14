using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;

namespace MAXForge.Editor
{
    public sealed class MAXScriptCompletionItem
    {
        public MAXScriptCompletionItem(string text, string category, string description)
        { Text = text; Category = category; Description = description; }
        public string Text { get; private set; }
        public string Category { get; private set; }
        public string Description { get; private set; }
    }

    public interface IMAXScriptCompletionProvider
    {
        IList<MAXScriptCompletionItem> GetCompletions(LanguageAnalysis analysis, ApiRegistry registry,
            int position, string prefix, CancellationToken cancellation);
        string GetSignature(LanguageAnalysis analysis, ApiRegistry registry, int position, CancellationToken cancellation);
    }

    public sealed class MAXScriptCompletionProvider : IMAXScriptCompletionProvider
    {
        private static readonly string[] Keywords = ("about and animate as at attributes by case catch collect continue coordsys " +
            "do else exit fn for function global if in local macroscript mapped max not of off on or parameters persistent " +
            "plugin rcmenu return rollout set struct then throw to tool try undo utility when where while with true false undefined ok unsupplied").Split(' ');
        private static readonly string[] Controls = ("label button edittext combobox dropdownlist listbox multilistbox spinner slider " +
            "pickbutton radiobuttons checkbox checkbutton colorpicker mapbutton materialbutton progressbar timer bitmap groupbox " +
            "hyperlink subrollout dotnetcontrol curvecontrol").Split(' ');

        public static bool HasEvidence(ApiSymbol api)
        {
            foreach (ApiEvidence evidence in api.Evidence)
                if ((evidence.Kind == ApiEvidenceKind.Documentation || evidence.Kind == ApiEvidenceKind.RuntimeDiscovery ||
                    evidence.Kind == ApiEvidenceKind.RuntimeTest) && evidence.IsAvailable == true &&
                    evidence.DiscoveryStatus != ApiDiscoveryStatus.Failed && !String.IsNullOrEmpty(evidence.Source)) return true;
            return false;
        }

        public IList<MAXScriptCompletionItem> GetCompletions(LanguageAnalysis analysis, ApiRegistry registry,
            int position, string prefix, CancellationToken cancellation)
        {
            List<MAXScriptCompletionItem> result = new List<MAXScriptCompletionItem>();
            if (InsideLiteral(analysis, position)) return result;
            HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int start = position - prefix.Length;
            bool member = start > 0 && analysis.Tree.Source[start - 1] == '.';
            string owner = null;
            if (member)
            {
                int end = start - 1, begin = end;
                while (begin > 0 && IsWord(analysis.Tree.Source[begin - 1])) begin--;
                string receiver = analysis.Tree.Source.GetText(new SourceSpan(begin, end - begin));
                bool shadowed = false;
                foreach (LanguageSymbol symbol in analysis.GetVisibleSymbols(position))
                    if (String.Equals(symbol.Name, receiver, StringComparison.OrdinalIgnoreCase)) shadowed = true;
                if (!shadowed)
                    foreach (ApiSymbol api in registry.FindByName(receiver))
                        if (api.Kind == ApiSymbolKind.Interface && String.IsNullOrEmpty(api.Owner) && HasEvidence(api)) owner = api.Name;
                if (owner == null) return result; // No guessed receiver types.
            }
            else
            {
                foreach (LanguageSymbol symbol in analysis.GetVisibleSymbols(position))
                    Add(result, used, symbol.Name, symbol.Kind.ToString(), "Declaration in this source.", prefix);
                foreach (string keyword in Keywords) Add(result, used, keyword, "Keyword", "MAXScript language.", prefix);
                foreach (string control in Controls) Add(result, used, control, "Control", "Rollout declaration construct; check target runtime support.", prefix);
            }
            foreach (ApiSearchResult entry in registry.Search(prefix, null, null, cancellation))
            {
                cancellation.ThrowIfCancellationRequested();
                ApiSymbol api = entry.Symbol;
                if (!HasEvidence(api)) continue;
                if (member ? !String.Equals(api.Owner, owner, StringComparison.OrdinalIgnoreCase) :
                    !String.IsNullOrEmpty(api.Owner) && api.Kind != ApiSymbolKind.Control && api.Kind != ApiSymbolKind.Event) continue;
                Add(result, used, api.Name, api.Kind + " (catalogue)", Describe(api), prefix);
                if (result.Count >= 200) break;
            }
            result.Sort(delegate(MAXScriptCompletionItem a, MAXScriptCompletionItem b)
                { return StringComparer.OrdinalIgnoreCase.Compare(a.Text, b.Text); });
            return result;
        }

        private static void Add(List<MAXScriptCompletionItem> result, HashSet<string> used, string name,
            string kind, string description, string prefix)
        {
            if (String.IsNullOrEmpty(name) || !name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !used.Add(name)) return;
            foreach (char c in name) if (!IsWord(c)) return; // Never splice unsafe completion-list syntax into source.
            result.Add(new MAXScriptCompletionItem(name, kind, description));
        }
        internal static bool IsWord(char c) { return Char.IsLetterOrDigit(c) || c == '_'; }
        internal static bool InsideLiteral(LanguageAnalysis analysis, int position)
        {
            foreach (SyntaxToken token in analysis.Tree.Tokens)
                if (token.Span.Start < position && (position < token.Span.End ||
                    (token.IsIncomplete || token.Kind == TokenKind.LineComment) && position == token.Span.End))
                    return token.Kind == TokenKind.String || token.Kind == TokenKind.VerbatimString ||
                        token.Kind == TokenKind.LineComment || token.Kind == TokenKind.BlockComment ||
                        token.Kind == TokenKind.Name || token.Kind == TokenKind.Path || token.Kind == TokenKind.QuotedIdentifier;
            return false;
        }

        public string GetSignature(LanguageAnalysis analysis, ApiRegistry registry, int position, CancellationToken cancellation)
        {
            SyntaxNode call = FindCall(analysis.Tree.Root, position);
            if (call == null || call.Children.Count == 0) return null;
            SyntaxNode name = call.Children[0];
            if (name.Kind == SyntaxKind.PropertyExpression && name.Children.Count > 1) name = name.Children[1];
            SymbolReference reference = analysis.FindReference(name.Span.Start);
            List<ApiSymbol> candidates = new List<ApiSymbol>();
            if (reference != null && reference.Resolution == ReferenceResolution.ApiCandidates)
            {
                foreach (ApiSymbol api in reference.ApiCandidates) if (HasEvidence(api)) candidates.Add(api);
            }
            else if (reference != null && reference.Resolution == ReferenceResolution.SourceSymbol &&
                reference.Symbol.Kind == LanguageSymbolKind.Function)
                candidates.AddRange(analysis.GetVisibleFunctions(position).FindByName(reference.Symbol.Name));
            StringBuilder text = new StringBuilder();
            foreach (ApiSymbol api in candidates)
            {
                cancellation.ThrowIfCancellationRequested();
                if (String.IsNullOrEmpty(api.Signature)) continue;
                if (text.Length > 0) text.AppendLine().AppendLine();
                text.Append(Describe(api));
                if (text.Length > 12000) break;
            }
            return text.Length == 0 ? null : text.ToString();
        }
        private static SyntaxNode FindCall(SyntaxNode node, int position)
        {
            if (position < node.Span.Start || position > node.Span.End) return null;
            foreach (SyntaxNode child in node.Children)
            { SyntaxNode found = FindCall(child, position); if (found != null) return found; }
            return node.Kind == SyntaxKind.CallExpression ? node : null;
        }
        private static string Describe(ApiSymbol api)
        {
            StringBuilder text = new StringBuilder(api.Signature ?? api.Name);
            foreach (ApiParameter parameter in api.Parameters)
            {
                text.AppendLine().Append(parameter.Name);
                if (parameter.Type != null) text.Append(" : ").Append(parameter.Type);
                if (parameter.Optional == true) text.Append(" (optional)");
                if (parameter.DefaultValue != null) text.Append(" = ").Append(parameter.DefaultValue);
                if (parameter.Description != null) text.Append(" — ").Append(parameter.Description);
            }
            if (api.ReturnType != null) text.AppendLine().Append("Returns: ").Append(api.ReturnType);
            foreach (ApiEvidence evidence in api.Evidence)
            {
                text.AppendLine().Append(evidence.Kind).Append(": ").Append(evidence.Source);
                if (evidence.FirstVersion.HasValue) text.Append("; recorded release ").Append(evidence.FirstVersion.Value);
                if (evidence.LastVersion.HasValue) text.Append(" through ").Append(evidence.LastVersion.Value);
            }
            foreach (string dependency in api.Dependencies) text.AppendLine().Append("Requires: ").Append(dependency);
            foreach (string link in api.Documentation) text.AppendLine().Append(link);
            text.AppendLine().Append("Target runtime compatibility is not established by completion.");
            return text.ToString();
        }
    }
}
