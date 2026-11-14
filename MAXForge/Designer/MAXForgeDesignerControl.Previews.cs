using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Controls;
using MaxForge.Language;

namespace MAXForge.Designer
{
    public partial class MAXForgeDesignerControl
    {
        // Literal inspection only: scene-dependent expressions never run in the designer.
        private static List<SyntaxToken> PreviewTokens(string expression)
        {
            List<SyntaxToken> result = new List<SyntaxToken>();
            if (String.IsNullOrWhiteSpace(expression)) return result;
            LexResult lex = MaxScriptLexer.Lex(new SourceText(expression, null));
            if (lex.Diagnostics.Count != 0) return result;
            foreach (SyntaxToken token in lex.Tokens)
                if (!token.IsTrivia && token.Kind != TokenKind.NewLine && token.Kind != TokenKind.EndOfFile) result.Add(token);
            return result;
        }

        private static string DecodePreviewString(SyntaxToken token)
        {
            if (token.Kind == TokenKind.VerbatimString) return token.Text.Substring(2, token.Text.Length - 3);
            StringBuilder value = new StringBuilder();
            string text = token.Text;
            for (int i = 1; i < text.Length - 1; i++)
            {
                char c = text[i];
                if (c == '\\' && i + 1 < text.Length - 1)
                {
                    c = text[++i];
                    if (c == 'n') c = '\n'; else if (c == 'r') c = '\r'; else if (c == 't') c = '\t';
                }
                value.Append(c);
            }
            return value.ToString();
        }

        private static string PreviewString(string expression)
        {
            List<SyntaxToken> tokens = PreviewTokens(expression);
            return tokens.Count == 1 && (tokens[0].Kind == TokenKind.String || tokens[0].Kind == TokenKind.VerbatimString)
                ? DecodePreviewString(tokens[0]) : String.Empty;
        }

        private static string[] PreviewStrings(string expression)
        {
            List<SyntaxToken> tokens = PreviewTokens(expression);
            if (tokens.Count < 2 || tokens[0].Kind != TokenKind.ArrayStart || tokens[tokens.Count - 1].Kind != TokenKind.CloseParen) return null;
            List<string> values = new List<string>();
            for (int i = 1; i < tokens.Count - 1; i++)
            {
                if (values.Count >= 200 || (tokens[i].Kind != TokenKind.String && tokens[i].Kind != TokenKind.VerbatimString)) return null;
                values.Add(DecodePreviewString(tokens[i]));
                if (i + 1 < tokens.Count - 1 && tokens[++i].Kind != TokenKind.Comma) return null;
            }
            return values.ToArray();
        }

        private static bool PreviewBoolean(MAXForgeControlDefinition item, string name, bool fallback)
        { bool value; return Boolean.TryParse(item.GetProperty(name), out value) ? value : fallback; }
        private static int PreviewInteger(MAXForgeControlDefinition item, string name, int fallback)
        { int value; return Int32.TryParse(item.GetProperty(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : fallback; }
        private static decimal[] PreviewTriple(string expression, decimal[] fallback)
        {
            if (String.IsNullOrEmpty(expression)) return fallback;
            string text = expression.Trim();
            if (!text.StartsWith("[") || !text.EndsWith("]")) return fallback;
            string[] parts = text.Substring(1, text.Length - 2).Split(',');
            if (parts.Length != 3) return fallback;
            decimal[] values = new decimal[3];
            for (int i = 0; i < 3; i++)
                if (!Decimal.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i])) return fallback;
            return values;
        }

        private static Panel PreviewPanel()
        { return new MAXForgePanel { BackColor = Color.Transparent, Margin = Padding.Empty, ShowBorder = false, ShowHeader = false }; }

        private static Control WithCaption(MAXForgeControlDefinition item, Control field, bool above, int fieldWidth)
        {
            Panel panel = PreviewPanel();
            Label label = (Label)CreateLabelPreview(item.Text);
            label.AutoEllipsis = true; label.Name = "caption"; field.Name = "field";
            panel.Controls.Add(field); panel.Controls.Add(label);
            panel.Layout += delegate
            {
                int captionHeight = String.IsNullOrEmpty(item.Text) ? 0 : label.Font.Height + 2;
                TextBoxBase textField = field as TextBoxBase;
                bool fixedHeight = field is NumericUpDown || field is ComboBox || (textField != null && !textField.Multiline);
                if (above)
                {
                    label.SetBounds(0, 0, panel.Width, captionHeight);
                    field.SetBounds(0, captionHeight, panel.Width, fixedHeight ? field.Height : Math.Max(1, panel.Height - captionHeight));
                }
                else
                {
                    int captionWidth = String.IsNullOrEmpty(item.Text) ? 0 : TextRenderer.MeasureText(item.Text, label.Font).Width + 2;
                    int width = fieldWidth > 0 ? Math.Min(panel.Width, fieldWidth) : Math.Max(1, panel.Width - captionWidth);
                    int left = Math.Max(0, panel.Width - width);
                    label.SetBounds(0, 0, left, Math.Min(panel.Height, label.Font.Height + 4));
                    field.SetBounds(left, 0, width, fixedHeight ? field.Height : Math.Max(1, panel.Height));
                }
            };
            return panel;
        }

        private static Control CreateCaptionedInput(MAXForgeControlDefinition item, string kind)
        {
            Control field;
            if (kind == "edittext")
            {
                field = new MAXForgeTextBox { Text = PreviewString(item.GetProperty("text")), ReadOnly = true,
                    Multiline = PreviewBoolean(item, "multiLine", item.Height > 17) };
            }
            else if (kind == "spinner")
            {
                decimal[] range = PreviewTriple(item.GetProperty("range"), new decimal[] { 0, 100, 0 });
                decimal minimum = Math.Min(range[0], range[1]), maximum = Math.Max(range[0], range[1]);
                MAXForgeNumericUpDown spinner = new MAXForgeNumericUpDown { ReadOnly = true, InterceptArrowKeys = false,
                    DecimalPlaces = String.Equals(item.GetProperty("type"), "#integer", StringComparison.OrdinalIgnoreCase) ? 0 : 1,
                    TextAlign = HorizontalAlignment.Left };
                spinner.Minimum = minimum; spinner.Maximum = maximum;
                spinner.Value = Math.Max(minimum, Math.Min(maximum, range[2]));
                field = spinner;
            }
            else
            {
                decimal[] color = PreviewTriple(item.GetProperty("color"), new decimal[] { 0, 0, 255 });
                // Color is script content, not an application theme color.
                field = new MAXForgePanel { ShowHeader = false, ShowBorder = true,
                    BackColor = Color.FromArgb((int)Math.Max(0, Math.Min(255, color[0])), (int)Math.Max(0, Math.Min(255, color[1])), (int)Math.Max(0, Math.Min(255, color[2]))) };
            }
            return WithCaption(item, field, kind == "edittext" && PreviewBoolean(item, "labelOnTop", false),
                PreviewInteger(item, "fieldWidth", kind == "colorpicker" ? 40 : 0));
        }

        private static Control CreateRangeSliderPreview(MAXForgeControlDefinition item)
        {
            decimal[] range = PreviewTriple(item.GetProperty("range"), new decimal[] { 0, 100, 0 });
            // Convert before subtracting so extreme finite literals cannot overflow decimal.
            double minimum = (double)range[0], maximum = (double)range[1];
            int value = maximum > minimum ? (int)Math.Max(0, Math.Min(1000, ((double)range[2] - minimum) / (maximum - minimum) * 1000)) : 0;
            int ticks = Math.Max(0, Math.Min(100, PreviewInteger(item, "ticks", 10)));
            TrackBar slider = new TrackBar { Minimum = 0, Maximum = 1000, Value = value, AutoSize = false,
                TickStyle = ticks == 0 ? TickStyle.None : TickStyle.TopLeft, TickFrequency = ticks == 0 ? 1000 : Math.Max(1, 1000 / ticks),
                Orientation = String.Equals(item.GetProperty("orient"), "#vertical", StringComparison.OrdinalIgnoreCase) ? Orientation.Vertical : Orientation.Horizontal,
                BackColor = MAXForgePalette.RolloutBackground };
            return WithCaption(item, slider, true, 0);
        }

        private static Control CreateRadioArrayPreview(MAXForgeControlDefinition item)
        {
            string[] labels = PreviewStrings(item.GetProperty("labels"));
            if (labels == null) return CreateLabelPreview(String.IsNullOrWhiteSpace(item.GetProperty("labels")) ? "[Missing labels array]" : "[Computed labels]");
            Panel panel = PreviewPanel();
            int columns = PreviewInteger(item, "columns", 0);
            int widest = 1;
            foreach (string label in labels) widest = Math.Max(widest, TextRenderer.MeasureText(label, panel.Font).Width + 24);
            int selected = PreviewInteger(item, "default", 1);
            foreach (string label in labels)
            {
                MAXForgeRadioButton radio = new MAXForgeRadioButton { Text = label, AutoSize = false, AutoCheck = false,
                    BackColor = Color.Transparent, IndicatorSize = 10, IndicatorSpacing = 3, Padding = Padding.Empty };
                panel.Controls.Add(radio);
                radio.Checked = panel.Controls.Count == selected;
            }
            panel.Layout += delegate
            {
                int count = columns > 0 ? Math.Min(columns, Math.Max(1, labels.Length)) : widest * labels.Length <= panel.Width ? Math.Max(1, labels.Length) : 1;
                int top = String.IsNullOrEmpty(item.Text) ? 0 : panel.Font.Height + 2;
                for (int i = 0; i < panel.Controls.Count; i++) panel.Controls[i].SetBounds((i % count) * widest, top + (i / count) * 22, widest, 22);
            };
            panel.Paint += delegate(object sender, PaintEventArgs args)
            { TextRenderer.DrawText(args.Graphics, item.Text, panel.Font, new Point(0, 0), MAXForgePalette.TextPrimary,
                TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform); };
            return panel;
        }

        private static Control CreateItemsPreview(MAXForgeControlDefinition item, bool editable, bool dropdown)
        {
            string[] values = PreviewStrings(item.GetProperty("items"));
            if (values == null) values = String.IsNullOrWhiteSpace(item.GetProperty("items")) ? new string[0] : new[] { "[Computed items]" };
            int selection = PreviewInteger(item, "selection", 1) - 1;
            if (dropdown)
            {
                MAXForgeComboBox combo = new MAXForgeComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                combo.Items.AddRange(values);
                combo.SelectedIndex = selection >= 0 && selection < values.Length ? selection : -1;
                return WithCaption(item, combo, true, 0);
            }
            MAXForgeListBox list = new MAXForgeListBox { IntegralHeight = false, ItemHeight = 16,
                SelectionMode = item.ControlType == "multilistbox" ? SelectionMode.MultiExtended : SelectionMode.One };
            list.Items.AddRange(values);
            if (selection >= 0 && selection < values.Length) list.SelectedIndex = selection;
            if (!editable) return WithCaption(item, list, true, 0);
            Panel contents = PreviewPanel();
            MAXForgeTextBox edit = new MAXForgeTextBox { ReadOnly = true, Dock = DockStyle.Top,
                Text = item.GetProperty("text") == null ? (selection >= 0 && selection < values.Length ? values[selection] : String.Empty) : PreviewString(item.GetProperty("text")) };
            list.Dock = DockStyle.Fill; contents.Controls.Add(list); contents.Controls.Add(edit);
            return WithCaption(item, contents, true, 0);
        }

        public static int PreviewHeight(MAXForgeControlDefinition item)
        {
            string type = item.ControlType.ToLowerInvariant();
            int caption = String.IsNullOrEmpty(item.Text) ? 0 : 18;
            if (type == "dropdownlist") return 24 + caption;
            if (type == "slider" && !String.Equals(item.GetProperty("orient"), "#vertical", StringComparison.OrdinalIgnoreCase)) return 30 + caption;
            if (type == "listbox" || type == "multilistbox" || type == "combobox") return (int)Math.Min(10000L, Math.Max(1L, item.Height) * 16 + caption + 4);
            return item.Height;
        }

        public static int SourceHeight(MAXForgeControlDefinition item, int pixels)
        {
            string type = item.ControlType.ToLowerInvariant();
            if (type == "dropdownlist") return item.Height;
            if (type == "slider" && !String.Equals(item.GetProperty("orient"), "#vertical", StringComparison.OrdinalIgnoreCase)) return item.Height;
            if (type == "listbox" || type == "multilistbox" || type == "combobox")
                return Math.Max(1, (int)Math.Round((pixels - (String.IsNullOrEmpty(item.Text) ? 0 : 18) - 4) / 16.0));
            return pixels;
        }
    }
}
