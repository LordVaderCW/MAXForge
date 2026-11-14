
using System;
using System.Text;
using MAXForge.Core;

namespace MAXForge.Compiler
{
    /// <summary>
    /// Generates native MAXScript macroScript definitions
    /// for registering MaxForge utilities in 3ds Max.
    /// </summary>
    public sealed class MAXForgeMacroScriptGenerator
    {
        private const string Indent = "    ";

        private readonly MAXForgeRolloutGenerator rolloutGenerator;

        /// <summary>
        /// Initializes the macroscript generator.
        /// </summary>
        public MAXForgeMacroScriptGenerator()
        {
            this.rolloutGenerator = new MAXForgeRolloutGenerator();
        }

        /// <summary>
        /// Generates a complete, self-contained macroscript
        /// containing the project's rollout declarations.
        /// </summary>
        public string Generate(MAXForgeProject project)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            if (!MAXForgeControlDefinition.IsValidIdentifier(project.Name))
            {
                throw new InvalidOperationException(
                    "The project name is not a valid MAXScript identifier.");
            }

            if (project.Rollouts.Count == 0)
            {
                throw new InvalidOperationException(
                    "A macroscript requires at least one rollout.");
            }

            MAXForgeRollout primaryRollout = project.PrimaryRollout;

            if (primaryRollout == null)
            {
                throw new InvalidOperationException(
                    "The project has no primary rollout.");
            }

            StringBuilder builder = new StringBuilder();

            AppendMacroHeader(builder, project);

            builder.Append("macroScript ");
            builder.Append(project.Name);
            builder.AppendLine();

            builder.Append(Indent);
            builder.Append("category:\"");
            builder.Append(
                MAXForgeRolloutGenerator.EscapeString(
                    project.MacroScriptCategory));
            builder.AppendLine("\"");

            if (!string.IsNullOrEmpty(project.MacroScriptTooltip))
            {
                builder.Append(Indent);
                builder.Append("toolTip:\"");
                builder.Append(
                    MAXForgeRolloutGenerator.EscapeString(
                        project.MacroScriptTooltip));
                builder.AppendLine("\"");
            }

            if (!string.IsNullOrEmpty(project.MacroScriptButtonText))
            {
                builder.Append(Indent);
                builder.Append("buttonText:\"");
                builder.Append(
                    MAXForgeRolloutGenerator.EscapeString(
                        project.MacroScriptButtonText));
                builder.AppendLine("\"");
            }

            builder.AppendLine("(");

            AppendGlobalDeclarations(builder, project);

            foreach (MAXForgeRollout rollout in project.Rollouts)
            {
                AppendIndentedBlock(
                    builder,
                    rolloutGenerator.Generate(rollout),
                    1);

                builder.AppendLine();
            }

            AppendExecutionHandler(
                builder,
                primaryRollout);

            builder.AppendLine(")");

            return builder.ToString();
        }

        /// <summary>
        /// Generates an informational comment header.
        /// </summary>
        private static void AppendMacroHeader(
            StringBuilder builder,
            MAXForgeProject project)
        {
            if (!project.GenerateHeader)
            {
                return;
            }

            builder.AppendLine(
                "-- ===============================================");

            builder.AppendLine(
                "-- MaxForge Generated MacroScript");

            builder.Append("-- Project: ");
            builder.AppendLine(
                SanitizeComment(project.Name));

            builder.Append("-- Version: ");
            builder.AppendLine(
                SanitizeComment(project.Version));

            if (!string.IsNullOrEmpty(project.Author))
            {
                builder.Append("-- Author: ");
                builder.AppendLine(
                    SanitizeComment(project.Author));
            }

            if (!string.IsNullOrEmpty(project.Description))
            {
                builder.Append("-- Description: ");
                builder.AppendLine(
                    SanitizeComment(project.Description));
            }

            builder.AppendLine(
                "-- ===============================================");

            builder.AppendLine();
        }

        /// <summary>
        /// Writes project-level MAXScript declarations.
        /// </summary>
        private static void AppendGlobalDeclarations(
            StringBuilder builder,
            MAXForgeProject project)
        {
            if (string.IsNullOrEmpty(
                project.GlobalDeclarations))
            {
                return;
            }

            AppendIndentedBlock(
                builder,
                project.GlobalDeclarations,
                1);

            builder.AppendLine();
        }

        /// <summary>
        /// Writes the macroscript execution handler.
        /// </summary>
        private static void AppendExecutionHandler(
            StringBuilder builder,
            MAXForgeRollout primaryRollout)
        {
            builder.Append(Indent);
            builder.AppendLine("on execute do");
            builder.Append(Indent);
            builder.AppendLine("(");

            builder.Append(Indent);
            builder.Append(Indent);
            builder.Append("try (destroyDialog ");
            builder.Append(primaryRollout.Name);
            builder.AppendLine(") catch ()");

            builder.Append(Indent);
            builder.Append(Indent);
            builder.Append("createDialog ");
            builder.Append(primaryRollout.Name);
            builder.Append(" ");
            builder.Append(primaryRollout.Width);
            builder.Append(" ");
            builder.Append(primaryRollout.Height);
            builder.AppendLine();

            builder.Append(Indent);
            builder.AppendLine(")");
        }

        /// <summary>
        /// Appends MAXScript with the requested indentation.
        /// </summary>
        private static void AppendIndentedBlock(
            StringBuilder builder,
            string script,
            int indentationLevel)
        {
            if (string.IsNullOrEmpty(script))
            {
                return;
            }

            string normalized =
                script.Replace("\r\n", "\n")
                      .Replace("\r", "\n");

            string[] lines = normalized.Split('\n');

            string prefix = new string(
                ' ',
                indentationLevel * Indent.Length);

            foreach (string line in lines)
            {
                if (line.Length == 0)
                {
                    builder.AppendLine();
                }
                else
                {
                    builder.Append(prefix);
                    builder.AppendLine(line);
                }
            }
        }

        /// <summary>
        /// Removes line breaks from generated comment metadata.
        /// </summary>
        private static string SanitizeComment(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value.Replace("\r", " ")
                        .Replace("\n", " ");
        }
    }
}
