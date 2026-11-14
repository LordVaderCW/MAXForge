
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using MAXForge.Core;

namespace MAXForge.Compiler
{
    /// <summary>
    /// Generates native MAXScript rollout declarations
    /// from MaxForge rollout definitions.
    ///
    /// Compatible with C# 4.0 and .NET Framework 4.0.
    /// </summary>
    public sealed class MAXForgeRolloutGenerator
    {
        private const string Indent = "    ";

        /// <summary>
        /// Generates a complete MAXScript rollout declaration.
        /// </summary>
        public string Generate(MAXForgeRollout rollout)
        {
            if (rollout == null)
            {
                throw new ArgumentNullException("rollout");
            }

            ValidateRollout(rollout);

            StringBuilder builder = new StringBuilder();

            builder.Append("rollout ");
            builder.Append(rollout.Name);
            builder.Append(" \"");
            builder.Append(EscapeString(rollout.Title));
            builder.AppendLine("\"");
            builder.AppendLine("(");

            AppendDeclarations(builder, rollout);

            foreach (MAXForgeControlDefinition control in rollout.Controls)
            {
                AppendControl(builder, control);
            }

            AppendControlEvents(builder, rollout);
            AppendRolloutEvents(builder, rollout);

            builder.AppendLine(")");

            return builder.ToString();
        }

        /// <summary>
        /// Validates rollout identifiers and controls.
        /// </summary>
        private static void ValidateRollout(MAXForgeRollout rollout)
        {
            if (!MAXForgeControlDefinition.IsValidIdentifier(rollout.Name))
            {
                throw new InvalidOperationException(
                    "The rollout has an invalid MAXScript identifier.");
            }

            if (rollout.Width < 1 || rollout.Height < 1)
            {
                throw new InvalidOperationException(
                    "The rollout dimensions are invalid.");
            }

            HashSet<string> names =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (MAXForgeControlDefinition control in rollout.Controls)
            {
                if (control == null)
                {
                    throw new InvalidOperationException(
                        "The rollout contains a null control.");
                }

                if (!MAXForgeControlDefinition.IsValidIdentifier(control.Name))
                {
                    throw new InvalidOperationException(
                        "A control has an invalid MAXScript identifier.");
                }

                if (!names.Add(control.Name))
                {
                    throw new InvalidOperationException(
                        "Duplicate control name: " + control.Name);
                }

                if (string.IsNullOrEmpty(control.ControlType))
                {
                    throw new InvalidOperationException(
                        "Control type is missing: " + control.Name);
                }

                if (control.X < 0 || control.Y < 0 ||
                    control.Width < 0 || control.Height < 0)
                {
                    throw new InvalidOperationException(
                        "Invalid control dimensions: " + control.Name);
                }
            }
        }

        /// <summary>
        /// Writes additional rollout-level declarations.
        /// </summary>
        private static void AppendDeclarations(
            StringBuilder builder,
            MAXForgeRollout rollout)
        {
            if (string.IsNullOrEmpty(rollout.Declarations))
            {
                return;
            }

            AppendIndentedScript(
                builder,
                rollout.Declarations,
                1);

            builder.AppendLine();
        }

        /// <summary>
        /// Writes a native MAXScript control declaration.
        /// </summary>
        private static void AppendControl(
            StringBuilder builder,
            MAXForgeControlDefinition control)
        {
            string type = control.ControlType;

            builder.Append(Indent);
            builder.Append(type);
            builder.Append(" ");
            builder.Append(control.Name);

            if (RequiresCaption(type))
            {
                builder.Append(" \"");
                builder.Append(EscapeString(control.Text));
                builder.Append("\"");
            }

            if (RequiresItems(type))
            {
                string items = control.GetProperty("items");

                if (string.IsNullOrEmpty(items))
                {
                    items = "#()";
                }

                builder.Append(" items:");
                builder.Append(items);
            }

            if (String.Equals(type, "radiobuttons", StringComparison.OrdinalIgnoreCase) &&
                String.IsNullOrWhiteSpace(control.GetProperty("labels")))
            {
                builder.Append(" labels:");
                builder.Append(MAXForgeControlDefinition.DefaultRadioLabels);
            }

            if (string.Equals(
                type,
                "dotNetControl",
                StringComparison.OrdinalIgnoreCase))
            {
                string className =
                    control.GetProperty("className");

                if (string.IsNullOrEmpty(className))
                {
                    throw new InvalidOperationException(
                        "dotNetControl requires a className property: " +
                        control.Name);
                }

                builder.Append(" \"");
                builder.Append(EscapeString(className));
                builder.Append("\"");
            }

            if (!string.Equals(
                type,
                "timer",
                StringComparison.OrdinalIgnoreCase))
            {
                builder.Append(" pos:[");
                builder.Append(FormatInteger(control.X));
                builder.Append(",");
                builder.Append(FormatInteger(control.Y));
                builder.Append("]");

                builder.Append(" width:");
                builder.Append(FormatInteger(control.Width));

                builder.Append(" height:");
                builder.Append(FormatInteger(control.Height));
            }

            foreach (KeyValuePair<string, string> property
                in control.Properties)
            {
                if (IsReservedProperty(property.Key, type))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(property.Value))
                {
                    continue;
                }

                builder.Append(" ");
                builder.Append(property.Key);
                builder.Append(":");
                builder.Append(property.Value);
            }

            if (!control.Enabled)
            {
                builder.Append(" enabled:false");
            }

            builder.AppendLine();
        }

        /// <summary>
        /// Determines whether a control accepts a caption.
        /// </summary>
        private static bool RequiresCaption(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "button":
                case "checkbutton":
                case "hyperlink":
                case "bitmap":
                case "label":
                case "checkbox":
                case "radiobuttons":
                case "spinner":
                case "slider":
                case "groupbox":
                case "pickbutton":
                case "materialbutton":
                case "colorpicker":
                case "mapbutton":
                case "edittext":
                case "dropdownlist":
                case "combobox":
                case "listbox":
                case "multilistbox":
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Determines whether a control requires an items array.
        /// </summary>
        private static bool RequiresItems(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "dropdownlist":
                case "combobox":
                case "listbox":
                case "multilistbox":
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Prevents properties already emitted by the generator
        /// from being written a second time.
        /// </summary>
        private static bool IsReservedProperty(
            string propertyName,
            string type)
        {
            if (string.Equals(
                propertyName,
                "pos",
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(
                propertyName,
                "width",
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(
                propertyName,
                "height",
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(
                propertyName,
                "enabled",
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (RequiresItems(type) &&
                string.Equals(
                    propertyName,
                    "items",
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(
                type,
                "dotNetControl",
                StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    propertyName,
                    "className",
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Generates event handlers for every control.
        /// </summary>
        private static void AppendControlEvents(
            StringBuilder builder,
            MAXForgeRollout rollout)
        {
            bool wroteEvents = false;

            foreach (MAXForgeControlDefinition control in rollout.Controls)
            {
                foreach (KeyValuePair<string, string> handler
                    in control.EventHandlers)
                {
                    if (string.IsNullOrEmpty(handler.Value))
                    {
                        continue;
                    }

                    if (!wroteEvents)
                    {
                        builder.AppendLine();
                        wroteEvents = true;
                    }

                    builder.Append(Indent);
                    builder.Append("on ");
                    builder.Append(control.Name);
                    builder.Append(" ");
                    builder.Append(handler.Key);
                    builder.AppendLine(" do");
                    builder.Append(Indent);
                    builder.AppendLine("(");

                    AppendIndentedScript(
                        builder,
                        handler.Value,
                        2);

                    builder.Append(Indent);
                    builder.AppendLine(")");
                    builder.AppendLine();
                }
            }
        }

        /// <summary>
        /// Generates rollout open and close event handlers.
        /// </summary>
        private static void AppendRolloutEvents(
            StringBuilder builder,
            MAXForgeRollout rollout)
        {
            if (!string.IsNullOrEmpty(rollout.OpenHandler))
            {
                builder.Append(Indent);
                builder.Append("on ");
                builder.Append(rollout.Name);
                builder.AppendLine(" open do");

                builder.Append(Indent);
                builder.AppendLine("(");

                AppendIndentedScript(
                    builder,
                    rollout.OpenHandler,
                    2);

                builder.Append(Indent);
                builder.AppendLine(")");
                builder.AppendLine();
            }

            if (!string.IsNullOrEmpty(rollout.CloseHandler))
            {
                builder.Append(Indent);
                builder.Append("on ");
                builder.Append(rollout.Name);
                builder.AppendLine(" close do");

                builder.Append(Indent);
                builder.AppendLine("(");

                AppendIndentedScript(
                    builder,
                    rollout.CloseHandler,
                    2);

                builder.Append(Indent);
                builder.AppendLine(")");
                builder.AppendLine();
            }
        }

        /// <summary>
        /// Appends multiline MAXScript with indentation.
        /// </summary>
        private static void AppendIndentedScript(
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
        /// Escapes text for MAXScript string literals.
        /// </summary>
        public static string EscapeString(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return value.Replace("\\", "\\\\")
                        .Replace("\"", "\\\"")
                        .Replace("\r", "\\r")
                        .Replace("\n", "\\n");
        }

        private static string FormatInteger(int value)
        {
            return value.ToString(
                CultureInfo.InvariantCulture);
        }
    }
}
