using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using MaxForge.MaxScriptAPI;

namespace MaxForge.Language
{
    public enum LanguageSymbolKind { Variable, Parameter, Function, Struct, Rollout, Control, Plugin, Attributes, Definition }
    public enum ReferenceResolution { SourceSymbol, ApiCandidates, Unresolved, DynamicMember, InaccessibleSourceSymbol }

    public sealed class LanguageSymbol
    {
        internal LanguageSymbol(string name, LanguageSymbolKind kind, SyntaxNode declaration, LanguageScope scope, bool implicitDeclaration)
        {
            Name = name; Kind = kind; Declaration = declaration; Scope = scope; IsImplicit = implicitDeclaration;
        }
        public string Name { get; private set; }
        public LanguageSymbolKind Kind { get; private set; }
        public SyntaxNode Declaration { get; private set; }
        public LanguageScope Scope { get; private set; }
        public bool IsImplicit { get; private set; }
    }

    public sealed class LanguageScope
    {
        private readonly List<LanguageSymbol> symbols = new List<LanguageSymbol>();
        private readonly List<LanguageScope> children = new List<LanguageScope>();
        internal LanguageScope(LanguageScope parent, SyntaxNode owner, bool changeHandlerScope = false)
        {
            Parent = parent; Owner = owner;
            IsChangeHandlerScope = changeHandlerScope;
            Symbols = symbols.AsReadOnly(); Children = children.AsReadOnly();
            if (parent != null) parent.children.Add(this);
        }
        public LanguageScope Parent { get; private set; }
        public SyntaxNode Owner { get; private set; }
        internal bool IsChangeHandlerScope { get; private set; }
        public ReadOnlyCollection<LanguageSymbol> Symbols { get; private set; }
        public ReadOnlyCollection<LanguageScope> Children { get; private set; }
        internal void Add(LanguageSymbol symbol) { symbols.Add(symbol); }
        public LanguageSymbol Find(string name, int offset)
        {
            for (int i = symbols.Count - 1; i >= 0; i--)
                if (symbols[i].Declaration.Span.Start <= offset && String.Equals(symbols[i].Name, name, StringComparison.OrdinalIgnoreCase))
                    return symbols[i];
            return Parent == null ? null : Parent.Find(name, offset);
        }
    }

    public sealed class SymbolReference
    {
        internal SymbolReference(SyntaxNode syntax, LanguageScope scope, ReferenceResolution resolution,
            LanguageSymbol symbol, IList<ApiSymbol> candidates)
        {
            Syntax = syntax; Scope = scope; Resolution = resolution; Symbol = symbol;
            ApiCandidates = new ReadOnlyCollection<ApiSymbol>(new List<ApiSymbol>(candidates));
        }
        public SyntaxNode Syntax { get; private set; }
        public LanguageScope Scope { get; private set; }
        public ReferenceResolution Resolution { get; private set; }
        public LanguageSymbol Symbol { get; private set; }
        public ReadOnlyCollection<ApiSymbol> ApiCandidates { get; private set; }
    }

    /// <summary>Static lexical bindings. Unresolved names can be supplied by runtime globals or plugins.</summary>
    public sealed class SemanticModel
    {
        private readonly List<SymbolReference> references = new List<SymbolReference>();
        private readonly List<LanguageDiagnostic> diagnostics = new List<LanguageDiagnostic>();
        private readonly ApiRegistry registry;
        private readonly CancellationToken cancellation;

        private SemanticModel(SyntaxTree tree, ApiRegistry registry, CancellationToken cancellation)
        {
            Tree = tree; this.registry = registry; this.cancellation = cancellation;
            GlobalScope = new LanguageScope(null, tree.Root);
            References = references.AsReadOnly();
            Diagnostics = diagnostics.AsReadOnly();
            Visit(tree.Root, GlobalScope);
        }
        public SyntaxTree Tree { get; private set; }
        public LanguageScope GlobalScope { get; private set; }
        public ReadOnlyCollection<SymbolReference> References { get; private set; }
        public ReadOnlyCollection<LanguageDiagnostic> Diagnostics { get; private set; }
        public static SemanticModel Analyze(SyntaxTree tree, ApiRegistry registry, CancellationToken cancellation)
        {
            if (tree == null) throw new ArgumentNullException("tree");
            return new SemanticModel(tree, registry, cancellation);
        }

        private static string Normalize(string name)
        {
            if (name != null && name.Length >= 2 && name[0] == '\'' && name[name.Length - 1] == '\'')
                return name.Substring(1, name.Length - 2);
            return name;
        }
        private LanguageSymbol Declare(SyntaxNode node, LanguageScope scope, LanguageSymbolKind kind, bool implicitDeclaration)
        {
            string name = Normalize(node.Name);
            if (String.IsNullOrEmpty(name)) return null;
            LanguageSymbol symbol = new LanguageSymbol(name, kind, node, scope, implicitDeclaration);
            scope.Add(symbol); return symbol;
        }
        private void Bind(SyntaxNode node, LanguageScope scope, bool global)
        {
            string name = Normalize(node.Name);
            LanguageScope lookup = global ? GlobalScope : scope;
            LanguageSymbol symbol = lookup.Find(name, node.Span.Start);
            List<ApiSymbol> candidates = new List<ApiSymbol>();
            if (symbol == null && registry != null && name != null)
                foreach (ApiSymbol api in registry.FindByName(name))
                    if (String.IsNullOrEmpty(api.Owner)) candidates.Add(api);
            bool accessible = symbol == null || IsAccessible(symbol, scope);
            if (!accessible)
                diagnostics.Add(new LanguageDiagnostic("MXS001", LanguageDiagnosticSeverity.Error,
                    "A change handler cannot capture an outer stack local.", Tree.Source, node.Span,
                    name, "Use a handler parameter, a global, or a rollout/utility member."));
            references.Add(new SymbolReference(node, scope, !accessible ? ReferenceResolution.InaccessibleSourceSymbol :
                symbol != null ? ReferenceResolution.SourceSymbol :
                candidates.Count > 0 ? ReferenceResolution.ApiCandidates : ReferenceResolution.Unresolved, symbol, candidates));
        }

        internal static bool IsAccessible(LanguageSymbol symbol, LanguageScope scope)
        {
            bool crossedHandler = false;
            for (LanguageScope current = scope; current != null; current = current.Parent)
            {
                if (current == symbol.Scope)
                    return !crossedHandler || current.Parent == null ||
                        current.Owner.Kind == SyntaxKind.RolloutDefinition || current.Owner.Kind == SyntaxKind.UtilityDefinition;
                if (current.IsChangeHandlerScope) crossedHandler = true;
            }
            return false;
        }

        private void BindMember(SyntaxNode receiver, SyntaxNode member, LanguageScope scope)
        {
            List<ApiSymbol> candidates = new List<ApiSymbol>();
            SyntaxNode name = receiver;
            LanguageScope lookup = scope;
            if (receiver.Kind == SyntaxKind.GlobalReference && receiver.Children.Count > 0)
            { name = receiver.Children[0]; lookup = GlobalScope; }
            // Only a catalogue-declared global interface supplies an owner here. An object's
            // runtime class cannot be inferred merely from the spelling of its variable.
            if (name.Kind == SyntaxKind.Identifier && registry != null && member.Name != null &&
                lookup.Find(Normalize(name.Name), name.Span.Start) == null)
            {
                HashSet<string> owners = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (ApiSymbol api in registry.FindByName(Normalize(name.Name)))
                    if (api.Kind == ApiSymbolKind.Interface && String.IsNullOrEmpty(api.Owner)) owners.Add(api.Name);
                foreach (ApiSymbol api in registry.FindByName(Normalize(member.Name)))
                    if (api.Owner != null && owners.Contains(api.Owner)) candidates.Add(api);
            }
            references.Add(new SymbolReference(member, scope, candidates.Count > 0 ?
                ReferenceResolution.ApiCandidates : ReferenceResolution.DynamicMember, null, candidates));
        }

        private void Visit(SyntaxNode node, LanguageScope scope)
        {
            cancellation.ThrowIfCancellationRequested();
            switch (node.Kind)
            {
                case SyntaxKind.AssignmentExpression:
                    if (node.Children.Count > 0)
                    {
                        SyntaxNode destination = node.Children[0];
                        LanguageScope assignmentScope = scope;
                        if (destination.Kind == SyntaxKind.GlobalReference && destination.Children.Count > 0)
                        { destination = destination.Children[0]; assignmentScope = GlobalScope; }
                        if (destination.Kind == SyntaxKind.Identifier &&
                            assignmentScope.Find(Normalize(destination.Name), destination.Span.Start) == null)
                        {
                            // An assignment introduces a source binding; dynamic runtime globals remain a separate concern.
                            Declare(destination, assignmentScope, LanguageSymbolKind.Variable, true);
                        }
                    }
                    break;
                case SyntaxKind.Identifier: Bind(node, scope, false); return;
                case SyntaxKind.GlobalReference:
                    if (node.Children.Count > 0) Bind(node.Children[0], scope, true); return;
                case SyntaxKind.PropertyExpression:
                    if (node.Children.Count > 0) Visit(node.Children[0], scope);
                    if (node.Children.Count > 1)
                        BindMember(node.Children[0], node.Children[1], scope);
                    return;
                case SyntaxKind.Declaration:
                    LanguageScope target = node.Operation == "global" || node.Operation == "persistent global" ? GlobalScope : scope;
                    foreach (SyntaxNode variable in node.Children)
                    {
                        Declare(variable, target, LanguageSymbolKind.Variable, false);
                        for (int i = 1; i < variable.Children.Count; i++) Visit(variable.Children[i], scope);
                    }
                    return;
                case SyntaxKind.FunctionDefinition:
                    Declare(node, scope, LanguageSymbolKind.Function, false);
                    LanguageScope function = new LanguageScope(scope, node);
                    for (int i = 1; i < node.Children.Count; i++)
                    {
                        SyntaxNode child = node.Children[i];
                        if (child.Kind == SyntaxKind.Parameter)
                        {
                            Declare(child, function, LanguageSymbolKind.Parameter, false);
                            for (int j = 1; j < child.Children.Count; j++) Visit(child.Children[j], function);
                        }
                        else Visit(child, function);
                    }
                    return;
                case SyntaxKind.StructDefinition: case SyntaxKind.RolloutDefinition: case SyntaxKind.UtilityDefinition:
                case SyntaxKind.MacroScriptDefinition: case SyntaxKind.PluginDefinition: case SyntaxKind.AttributesDefinition:
                case SyntaxKind.ToolDefinition: case SyntaxKind.MenuDefinition:
                    LanguageSymbolKind kind = node.Kind == SyntaxKind.StructDefinition ? LanguageSymbolKind.Struct :
                        node.Kind == SyntaxKind.RolloutDefinition ? LanguageSymbolKind.Rollout :
                        node.Kind == SyntaxKind.PluginDefinition ? LanguageSymbolKind.Plugin :
                        node.Kind == SyntaxKind.AttributesDefinition ? LanguageSymbolKind.Attributes : LanguageSymbolKind.Definition;
                    Declare(node, scope, kind, false);
                    LanguageScope definition = new LanguageScope(scope, node);
                    foreach (SyntaxNode child in node.Children)
                    {
                        if (child.Kind == SyntaxKind.Block) Visit(child, definition);
                        else if (child.Kind != SyntaxKind.Identifier) Visit(child, scope);
                    }
                    return;
                case SyntaxKind.StructMember: case SyntaxKind.ParameterDefinition: case SyntaxKind.ControlDefinition:
                    Declare(node, scope, node.Kind == SyntaxKind.ControlDefinition ? LanguageSymbolKind.Control : LanguageSymbolKind.Variable, false);
                    for (int i = 1; i < node.Children.Count; i++) Visit(node.Children[i], scope);
                    return;
                case SyntaxKind.ParameterBlock:
                    foreach (SyntaxNode child in node.Children) if (child.Kind != SyntaxKind.Identifier) Visit(child, scope);
                    return;
                case SyntaxKind.ChangeHandler:
                    SyntaxNode changeBody = node.Children[node.Children.Count - 1];
                    LanguageScope changeHandler = new LanguageScope(scope, changeBody, true);
                    for (int i = 0; i < node.Children.Count; i++)
                    {
                        SyntaxNode child = node.Children[i];
                        if (child.Kind == SyntaxKind.Parameter)
                            Declare(child, changeHandler, LanguageSymbolKind.Parameter, false);
                        else Visit(child, i == node.Children.Count - 1 ? changeHandler : scope);
                    }
                    return;
                case SyntaxKind.EventHandler:
                    LanguageScope handler = new LanguageScope(scope, node);
                    // The parser identifies parameters using the enclosing declaration category.
                    foreach (SyntaxNode parameter in node.Children)
                        if (parameter.Kind == SyntaxKind.Parameter)
                            Declare(parameter, handler, LanguageSymbolKind.Parameter, false);
                    if (node.Children.Count > 0) Visit(node.Children[node.Children.Count - 1], handler);
                    return;
                case SyntaxKind.ForExpression:
                    LanguageScope loop = new LanguageScope(scope, node);
                    int first = 0;
                    while (first < node.Children.Count && node.Children[first].Kind == SyntaxKind.Parameter)
                    {
                        Declare(node.Children[first], loop, LanguageSymbolKind.Variable, false); first++;
                    }
                    for (int i = first; i < node.Children.Count; i++) Visit(node.Children[i], loop);
                    return;
                case SyntaxKind.Block:
                    if (scope.Parent == null) scope = new LanguageScope(scope, node);
                    break;
            }
            foreach (SyntaxNode child in node.Children) Visit(child, scope);
        }
    }
}
