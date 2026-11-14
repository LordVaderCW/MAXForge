using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MaxForge.Language
{
    public enum SyntaxKind
    {
        CompilationUnit, Block, Missing, Unknown, Comment, Identifier, Literal, StringLiteral,
        NameLiteral, PathExpression, GlobalReference, ArrayExpression, BitArrayExpression,
        PointExpression, UnaryExpression, BinaryExpression, AssignmentExpression, CallExpression,
        NamedArgument, PropertyExpression, IndexExpression, Declaration, VariableDeclarator,
        FunctionDefinition, Parameter, IfExpression, WhileExpression, DoWhileExpression,
        ForExpression, CaseExpression, CaseItem, TryExpression, ReturnExpression, ExitExpression,
        ContinueExpression, StructDefinition, StructMember, RolloutDefinition, ControlDefinition,
        EventHandler, MacroScriptDefinition, UtilityDefinition, PluginDefinition,
        AttributesDefinition, ParameterBlock, ParameterDefinition, GroupDefinition,
        ToolDefinition, MenuDefinition, ContextExpression, MaxCommand, ApiReference, VisibilityClause, ContextClause,
        ChangeHandler
    }

    /// <summary>Immutable syntax with exact source and ordered children, including recovery nodes.</summary>
    public sealed class SyntaxNode
    {
        internal SyntaxNode(SyntaxKind kind, SourceText source, SourceSpan span, string name,
            string operation, IList<SyntaxNode> children)
        {
            Kind = kind;
            Source = source;
            Span = span;
            Name = name;
            Operation = operation;
            Children = new ReadOnlyCollection<SyntaxNode>(new List<SyntaxNode>(children));
        }
        public SyntaxKind Kind { get; private set; }
        public SourceText Source { get; private set; }
        public SourceSpan Span { get; private set; }
        public string Name { get; private set; }
        public string Operation { get; private set; }
        public string Text { get { return Source.GetText(Span); } }
        public ReadOnlyCollection<SyntaxNode> Children { get; private set; }
    }

    public sealed class SyntaxTree
    {
        internal SyntaxTree(LexResult lex, SyntaxNode root, List<LanguageDiagnostic> diagnostics)
        {
            Source = lex.Source;
            Tokens = lex.Tokens;
            Root = root;
            Diagnostics = new ReadOnlyCollection<LanguageDiagnostic>(diagnostics.ToArray());
            List<SyntaxNode> comments = new List<SyntaxNode>();
            foreach (SyntaxToken token in lex.Tokens)
                if (token.Kind == TokenKind.LineComment || token.Kind == TokenKind.BlockComment)
                    comments.Add(new SyntaxNode(SyntaxKind.Comment, Source, token.Span, null, null, new SyntaxNode[0]));
            Comments = new ReadOnlyCollection<SyntaxNode>(comments);
        }
        public SourceText Source { get; private set; }
        public SyntaxNode Root { get; private set; }
        public ReadOnlyCollection<SyntaxToken> Tokens { get; private set; }
        public ReadOnlyCollection<SyntaxNode> Comments { get; private set; }
        public ReadOnlyCollection<LanguageDiagnostic> Diagnostics { get; private set; }
    }
}
