
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using MAXForge.Core;

namespace MAXForge.Compiler
{
    /// <summary>
    /// Specifies the MAXScript output format.
    /// </summary>
    public enum ScriptOutputFormat
    {
        MaxScript = 0,
        MacroScript = 1
    }

    /// <summary>
    /// Coordinates MAXScript generation for an entire
    /// MaxForge project.
    ///
    /// Supports standard MAXScript (.ms) and
    /// macroscript (.mcr) output.
    ///
    /// Compatible with Visual Studio 2010,
    /// C# 4.0 and .NET Framework 4.0.
    /// </summary>
    public sealed class MAXForgeScriptGenerator
    {
        private const string Indent = "    ";

        private readonly MAXForgeRolloutGenerator rolloutGenerator;
        private readonly MAXForgeMacroScriptGenerator macroScriptGenerator;

        /// <summary>
        /// Initializes the script generator.
        /// </summary>
        public MAXForgeScriptGenerator()
        {
            this.rolloutGenerator = new MAXForgeRolloutGenerator();
            this.macroScriptGenerator = new MAXForgeMacroScriptGenerator();
        }

        /// <summary>
        /// Generates a script using the project's
        /// configured output format.
        /// </summary>
        public string Generate(MAXForgeProject project)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            ScriptOutputFormat format =
                project.GenerateMacroScript
                    ? ScriptOutputFormat.MacroScript
                    : ScriptOutputFormat.MaxScript;

            return Generate(project, format);
        }

        /// <summary>
        /// Generates a script in the explicitly requested
        /// output format.
        /// </summary>
        public string Generate(
            MAXForgeProject project,
            ScriptOutputFormat format)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            ValidateProject(project);

            switch (format)
            {
                case ScriptOutputFormat.MaxScript:
                    return GenerateMaxScript(project);

                case ScriptOutputFormat.MacroScript:
                    return macroScriptGenerator.Generate(project);

                default:
                    throw new ArgumentOutOfRangeException(
                        "format",
                        "The requested output format is not supported.");
            }
        }

        /// <summary>
        /// Generates a standard MAXScript source file.
        /// </summary>
        private string GenerateMaxScript(MAXForgeProject project)
        {
            StringBuilder builder = new StringBuilder();

            if (project.GenerateHeader)
            {
                AppendHeader(builder, project);
            }

            if (!string.IsNullOrEmpty(project.GlobalDeclarations))
            {
                builder.AppendLine(project.GlobalDeclarations);
                builder.AppendLine();
            }

            foreach (MAXForgeRollout rollout in project.Rollouts)
            {
                builder.Append(
                    rolloutGenerator.Generate(rollout));

                builder.AppendLine();
            }

            if (project.GenerateCreateDialog)
            {
                AppendCreateDialog(
                    builder,
                    project.PrimaryRollout);
            }

            return builder.ToString();
        }

        /// <summary>
        /// Validates project structure before compilation.
        /// </summary>
        public void ValidateProject(MAXForgeProject project)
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
                    "The project contains no rollouts.");
            }

            HashSet<string> rolloutNames =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<Guid> rolloutIdentifiers =
                new HashSet<Guid>();

            foreach (MAXForgeRollout rollout in project.Rollouts)
            {
                if (rollout == null)
                {
                    throw new InvalidOperationException(
                        "The project contains a null rollout.");
                }

                if (!MAXForgeControlDefinition.IsValidIdentifier(rollout.Name))
                {
                    throw new InvalidOperationException(
                        "Invalid rollout name: " + rollout.Name);
                }

                if (!rolloutNames.Add(rollout.Name))
                {
                    throw new InvalidOperationException(
                        "Duplicate rollout name: " + rollout.Name);
                }

                if (!rolloutIdentifiers.Add(rollout.Id))
                {
                    throw new InvalidOperationException(
                        "Duplicate rollout identifier: " +
                        rollout.Id.ToString());
                }

                ValidateControls(rollout);
            }

            if (project.PrimaryRollout == null)
            {
                throw new InvalidOperationException(
                    "The project does not have a primary rollout.");
            }
        }

        /// <summary>
        /// Validates the controls belonging to a rollout.
        /// </summary>
        private static void ValidateControls(MAXForgeRollout rollout)
        {
            if (rollout.Width < 1 || rollout.Height < 1)
            {
                throw new InvalidOperationException(
                    "Invalid dimensions for rollout: " +
                    rollout.Name);
            }

            HashSet<string> controlNames =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<Guid> controlIdentifiers =
                new HashSet<Guid>();

            foreach (MAXForgeControlDefinition control in rollout.Controls)
            {
                if (control == null)
                {
                    throw new InvalidOperationException(
                        "Null control in rollout: " +
                        rollout.Name);
                }

                if (!MAXForgeControlDefinition.IsValidIdentifier(control.Name))
                {
                    throw new InvalidOperationException(
                        "Invalid control name in rollout: " +
                        rollout.Name);
                }

                if (!controlNames.Add(control.Name))
                {
                    throw new InvalidOperationException(
                        "Duplicate control name '" +
                        control.Name +
                        "' in rollout '" +
                        rollout.Name +
                        "'.");
                }

                if (!controlIdentifiers.Add(control.Id))
                {
                    throw new InvalidOperationException(
                        "Duplicate control identifier in rollout: " +
                        rollout.Name);
                }

                if (string.IsNullOrEmpty(control.ControlType))
                {
                    throw new InvalidOperationException(
                        "Control type is missing: " +
                        control.Name);
                }

                if (control.X < 0 || control.Y < 0)
                {
                    throw new InvalidOperationException(
                        "Invalid position for control: " +
                        control.Name);
                }

                if (control.Width < 0 || control.Height < 0)
                {
                    throw new InvalidOperationException(
                        "Invalid dimensions for control: " +
                        control.Name);
                }

                ValidateControlProperties(control);
                ValidateControlEvents(control);
            }
        }

        /// <summary>
        /// Validates custom property names.
        /// Property values are MAXScript expressions and
        /// are not parsed at this stage.
        /// </summary>
        private static void ValidateControlProperties(
            MAXForgeControlDefinition control)
        {
            if (control.Properties == null)
            {
                throw new InvalidOperationException(
                    "The property collection is missing for control: " +
                    control.Name);
            }

            foreach (KeyValuePair<string, string> property
                in control.Properties)
            {
                if (!MAXForgeControlDefinition.IsValidIdentifier(
                    property.Key))
                {
                    throw new InvalidOperationException(
                        "Invalid property name '" +
                        property.Key +
                        "' on control '" +
                        control.Name +
                        "'.");
                }
            }
        }

        /// <summary>
        /// Validates event names.
        /// Event bodies are stored as native MAXScript.
        /// </summary>
        private static void ValidateControlEvents(
            MAXForgeControlDefinition control)
        {
            if (control.EventHandlers == null)
            {
                throw new InvalidOperationException(
                    "The event collection is missing for control: " +
                    control.Name);
            }

            foreach (KeyValuePair<string, string> handler
                in control.EventHandlers)
            {
                if (!MAXForgeControlDefinition.IsValidIdentifier(
                    handler.Key))
                {
                    throw new InvalidOperationException(
                        "Invalid event name '" +
                        handler.Key +
                        "' on control '" +
                        control.Name +
                        "'.");
                }
            }
        }

        /// <summary>
        /// Writes the project information header.
        /// </summary>
        private static void AppendHeader(
            StringBuilder builder,
            MAXForgeProject project)
        {
            builder.AppendLine(
                "-- ==================================================");

            builder.AppendLine(
                "-- MaxForge Generated MAXScript");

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
                "-- ==================================================");

            builder.AppendLine();
        }

        /// <summary>
        /// Generates the primary rollout's createDialog
        /// statement.
        /// </summary>
        private static void AppendCreateDialog(
            StringBuilder builder,
            MAXForgeRollout rollout)
        {
            if (rollout == null)
            {
                throw new ArgumentNullException("rollout");
            }

            builder.Append("createDialog ");
            builder.Append(rollout.Name);

            builder.Append(" ");
            builder.Append(
                rollout.Width.ToString(
                    CultureInfo.InvariantCulture));

            builder.Append(" ");
            builder.Append(
                rollout.Height.ToString(
                    CultureInfo.InvariantCulture));

            builder.AppendLine();
        }

        /// <summary>
        /// Sanitizes text for single-line MAXScript comments.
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

        /// <summary>
        /// Returns the appropriate output extension.
        /// </summary>
        public static string GetFileExtension(
            ScriptOutputFormat format)
        {
            switch (format)
            {
                case ScriptOutputFormat.MaxScript:
                    return ".ms";

                case ScriptOutputFormat.MacroScript:
                    return ".mcr";

                default:
                    throw new ArgumentOutOfRangeException(
                        "format",
                        "Unsupported script output format.");
            }
        }

        /// <summary>
        /// Returns the output extension corresponding
        /// to the project's generation settings.
        /// </summary>
        public static string GetFileExtension(MAXForgeProject project)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            return project.GenerateMacroScript
                ? ".mcr"
                : ".ms";
        }
    }
}
