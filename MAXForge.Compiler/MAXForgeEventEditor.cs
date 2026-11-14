using System;
using System.Collections.Generic;
using MAXForge.Core;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;

namespace MAXForge.Compiler
{
    /// <summary>Edits only a requested handler; user source remains authoritative.</summary>
    public static class MAXForgeEventEditor
    {
        public static List<SyntaxNode> Handlers(SyntaxNode declaration, string target)
        {
            List<SyntaxNode> result = new List<SyntaxNode>();
            if (declaration != null) Collect(declaration, target, result);
            return result;
        }

        private static void Collect(SyntaxNode node, string target, List<SyntaxNode> result)
        {
            foreach (SyntaxNode child in node.Children)
            {
                if (child.Kind == SyntaxKind.EventHandler && Same(child.Name, target) && child.Children.Count >= 2)
                    result.Add(child);
                else if (child.Kind == SyntaxKind.Block || child.Kind == SyntaxKind.GroupDefinition)
                    Collect(child, target, result);
            }
        }

        public static string OpenOrCreate(string source, string rollout, string owner, string target,
            string eventName, ApiSymbol template, out SourceSpan selection)
        {
            SyntaxTree tree = MaxScriptParser.Parse(new SourceText(source, null));
            RequireValid(tree);
            if (!RolloutSourceProjection.Create(tree).CanApply)
                throw new InvalidOperationException("The source has ambiguous or unsupported rollout declarations. Resolve them before editing handlers.");
            SyntaxNode declaration = RolloutSourceProjection.FindDeclaration(tree.Root, rollout, owner);
            if (declaration == null) throw new InvalidOperationException("The selected rollout is no longer present in this source.");
            SyntaxNode found = null;
            foreach (SyntaxNode handler in Handlers(declaration, target))
                if (Same(handler.Children[1].Name, eventName))
                {
                    if (found != null) throw new InvalidOperationException("Multiple handlers have this name. Resolve the duplicate declarations in source first.");
                    found = handler;
                }
            if (found != null) { selection = found.Span; return source; }
            string type = Same(target, rollout) ? "rollout" : ControlType(declaration, target);
            if (template == null || template.Kind != ApiSymbolKind.Event || !Same(template.Name, eventName) || !Same(template.Owner, type))
                throw new InvalidOperationException("No documented handler template exists for this target and event.");
            if (!MAXForgeControlDefinition.IsValidIdentifier(target) || !MAXForgeControlDefinition.IsValidIdentifier(eventName))
                throw new InvalidOperationException("Cannot safely generate this handler identifier.");
            string arguments = String.Empty;
            foreach (ApiParameter parameter in template.Parameters)
            {
                if (parameter.Optional == true) continue;
                if (parameter.Optional != false || !MAXForgeControlDefinition.IsValidIdentifier(parameter.Name))
                    throw new InvalidOperationException("This event has incomplete parameter metadata.");
                arguments += " " + parameter.Name;
            }
            SyntaxNode body = null;
            foreach (SyntaxNode child in declaration.Children) if (child.Kind == SyntaxKind.Block) { body = child; break; }
            if (body == null || body.Span.End == 0 || source[body.Span.End - 1] != ')')
                throw new InvalidOperationException("The rollout body is incomplete.");
            int close = body.Span.End - 1;
            int lineStart = close;
            while (lineStart > 0 && source[lineStart - 1] != '\n' && source[lineStart - 1] != '\r') lineStart--;
            string indent = source.Substring(lineStart, close - lineStart);
            bool ownLine = indent.Trim().Length == 0;
            if (!ownLine) indent = String.Empty;
            string newline = source.Contains("\r\n") ? "\r\n" : source.Contains("\n") ? "\n" : source.Contains("\r") ? "\r" : Environment.NewLine;
            string inner = indent + "    ";
            string expression = Same(type, "rollout") && Same(eventName, "oktoclose") ? "true" : "undefined";
            string insertion = newline + inner + "on " + target + " " + eventName + arguments + " do" + newline +
                inner + "(" + newline + inner + "    " + expression + newline + inner + ")" + newline;
            int offset = ownLine ? lineStart : close;
            string updated = source.Insert(offset, insertion);
            SyntaxTree check = MaxScriptParser.Parse(new SourceText(updated, null));
            RequireValid(check);
            foreach (SyntaxNode handler in Handlers(RolloutSourceProjection.FindDeclaration(check.Root, rollout, owner), target))
                if (Same(handler.Children[1].Name, eventName)) { selection = handler.Span; return updated; }
            throw new InvalidOperationException("The generated handler could not be located; source was not changed.");
        }

        private static string ControlType(SyntaxNode node, string name)
        {
            foreach (SyntaxNode child in node.Children)
            {
                if (child.Kind == SyntaxKind.ControlDefinition && Same(child.Name, name)) return child.Operation;
                if (child.Kind == SyntaxKind.Block || child.Kind == SyntaxKind.GroupDefinition)
                { string found = ControlType(child, name); if (found != null) return found; }
            }
            return null;
        }
        private static void RequireValid(SyntaxTree tree)
        {
            foreach (LanguageDiagnostic diagnostic in tree.Diagnostics)
                if (diagnostic.Severity == LanguageDiagnosticSeverity.Error)
                    throw new InvalidOperationException("Finish correcting source errors before editing handlers: " + diagnostic.Message);
        }
        private static bool Same(string left, string right) { return String.Equals(left, right, StringComparison.OrdinalIgnoreCase); }
    }
}
