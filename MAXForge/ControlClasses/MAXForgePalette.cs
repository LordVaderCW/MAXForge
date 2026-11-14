
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MAXForge.Controls
{
    /// <summary>
    /// Central colour palette and drawing utilities for
    /// the MAXForge Graphite user interface.
    ///
    /// All custom MAXForge controls must obtain their
    /// shared colours and measurements from this class.
    ///
    /// This class contains no visual components and
    /// requires no Windows Forms Designer support.
    /// </summary>
    public static class MAXForgePalette
    {
        #region Window Colours

        public static readonly Color WindowBackground =
            Color.FromArgb(41, 43, 46);

        public static readonly Color WindowBorder =
            Color.FromArgb(31, 33, 36);

        public static readonly Color MenuBackground =
            Color.FromArgb(56, 59, 63);

        public static readonly Color ToolbarBackground =
            Color.FromArgb(52, 55, 59);

        public static readonly Color StatusBackground =
            Color.FromArgb(52, 55, 59);

        #endregion

        #region Workspace Colours

        public static readonly Color WorkspaceBackground =
            Color.FromArgb(48, 51, 56);

        public static readonly Color PanelBackground =
            Color.FromArgb(46, 49, 53);

        public static readonly Color PanelAlternate =
            Color.FromArgb(56, 59, 64);

        public static readonly Color PanelHeader =
            Color.FromArgb(58, 62, 67);

        public static readonly Color PanelBorder =
            Color.FromArgb(86, 92, 99);

        public static readonly Color Splitter =
            Color.FromArgb(35, 38, 42);

        #endregion

        #region Designer Colours

        public static readonly Color DesignerBackground =
            Color.FromArgb(70, 74, 80);

        public static readonly Color RolloutBackground =
            Color.FromArgb(64, 68, 74);

        public static readonly Color RolloutHeader =
            Color.FromArgb(79, 84, 91);

        public static readonly Color RolloutBorder =
            Color.FromArgb(112, 118, 126);

        public static readonly Color GridMajor =
            Color.FromArgb(107, 112, 120);

        public static readonly Color GridMinor =
            Color.FromArgb(91, 96, 104);

        #endregion

        #region Tab Colours

        public static readonly Color TabBackground =
            Color.FromArgb(48, 51, 56);

        public static readonly Color TabSelected =
            Color.FromArgb(69, 73, 78);

        public static readonly Color TabHover =
            Color.FromArgb(61, 65, 70);

        public static readonly Color TabBorder =
            Color.FromArgb(86, 92, 99);

        #endregion

        #region Button Colours

        public static readonly Color ButtonBackground =
            Color.FromArgb(104, 110, 118);

        public static readonly Color ButtonHover =
            Color.FromArgb(118, 125, 134);

        public static readonly Color ButtonPressed =
            Color.FromArgb(82, 89, 97);

        public static readonly Color ButtonDisabled =
            Color.FromArgb(65, 69, 74);

        public static readonly Color ButtonBorder =
            Color.FromArgb(138, 145, 154);

        #endregion

        #region Input Colours

        public static readonly Color InputBackground =
            Color.FromArgb(53, 57, 62);

        public static readonly Color InputHover =
            Color.FromArgb(62, 67, 73);

        public static readonly Color InputBorder =
            Color.FromArgb(119, 125, 133);

        public static readonly Color InputFocusedBorder =
            Color.FromArgb(85, 145, 190);

        public static readonly Color InputDisabled =
            Color.FromArgb(48, 51, 55);

        #endregion

        #region Text Colours

        public static readonly Color TextPrimary =
            Color.FromArgb(228, 230, 232);

        public static readonly Color TextSecondary =
            Color.FromArgb(176, 183, 191);

        public static readonly Color TextMuted =
            Color.FromArgb(146, 153, 162);

        public static readonly Color TextDisabled =
            Color.FromArgb(115, 121, 129);

        public static readonly Color TextSelected =
            Color.White;

        #endregion

        #region Selection Colours

        public static readonly Color Accent =
            Color.FromArgb(85, 145, 190);

        public static readonly Color AccentHover =
            Color.FromArgb(105, 165, 210);

        public static readonly Color AccentPressed =
            Color.FromArgb(65, 119, 160);

        public static readonly Color SelectionBackground =
            Color.FromArgb(70, 113, 151);

        public static readonly Color SelectionBorder =
            Color.FromArgb(112, 166, 208);

        public static readonly Color SelectionForeground =
            Color.White;

        #endregion

        #region Editor Colours

        public static readonly Color EditorBackground =
            Color.FromArgb(31, 34, 38);

        public static readonly Color EditorForeground =
            Color.FromArgb(220, 224, 229);

        public static readonly Color EditorLineHighlight =
            Color.FromArgb(43, 47, 53);

        public static readonly Color EditorLineNumbers =
            Color.FromArgb(119, 128, 138);

        public static readonly Color EditorSelection =
            Color.FromArgb(58, 91, 121);

        #endregion

        #region Property Grid Colours

        public static readonly Color PropertyBackground =
            Color.FromArgb(46, 49, 53);

        public static readonly Color PropertyCategory =
            Color.FromArgb(58, 62, 67);

        public static readonly Color PropertyValue =
            Color.FromArgb(53, 57, 62);

        public static readonly Color PropertyGridLines =
            Color.FromArgb(75, 80, 86);

        public static readonly Color PropertyHelpBackground =
            Color.FromArgb(43, 46, 50);

        #endregion

        #region Feedback Colours

        public static readonly Color Success =
            Color.FromArgb(110, 174, 119);

        public static readonly Color Warning =
            Color.FromArgb(222, 175, 91);

        public static readonly Color Error =
            Color.FromArgb(208, 105, 105);

        public static readonly Color Information =
            Color.FromArgb(116, 166, 205);

        #endregion

        #region Shared Measurements

        public const int StandardControlHeight = 24;
        public const int CompactControlHeight = 20;

        public const int ToolbarHeight = 30;
        public const int MenuHeight = 28;
        public const int StatusHeight = 22;

        public const int StandardPadding = 6;
        public const int CompactPadding = 4;

        public const int BorderThickness = 1;
        public const int CornerRadius = 4;

        #endregion

        #region Rounded Rectangle Geometry

        /// <summary>
        /// Creates a rounded rectangle path.
        ///
        /// The caller owns the returned GraphicsPath
        /// and must dispose it when finished.
        /// </summary>
        public static GraphicsPath CreateRoundedRectangle(
            Rectangle rectangle,
            int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (rectangle.Width <= 0 ||
                rectangle.Height <= 0)
            {
                return path;
            }

            if (radius <= 0)
            {
                path.AddRectangle(rectangle);
                return path;
            }

            int maximumRadius = Math.Min(
                rectangle.Width,
                rectangle.Height) / 2;

            radius = Math.Min(radius, maximumRadius);

            if (radius <= 0)
            {
                path.AddRectangle(rectangle);
                return path;
            }

            int diameter = radius * 2;

            path.AddArc(
                rectangle.Left,
                rectangle.Top,
                diameter,
                diameter,
                180.0F,
                90.0F);

            path.AddArc(
                rectangle.Right - diameter,
                rectangle.Top,
                diameter,
                diameter,
                270.0F,
                90.0F);

            path.AddArc(
                rectangle.Right - diameter,
                rectangle.Bottom - diameter,
                diameter,
                diameter,
                0.0F,
                90.0F);

            path.AddArc(
                rectangle.Left,
                rectangle.Bottom - diameter,
                diameter,
                diameter,
                90.0F,
                90.0F);

            path.CloseFigure();

            return path;
        }

        #endregion

        #region Drawing Utilities

        /// <summary>
        /// Fills a rounded rectangle with a solid colour.
        /// </summary>
        public static void FillRoundedRectangle(
            Graphics graphics,
            Rectangle rectangle,
            int radius,
            Color colour)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException("graphics");
            }

            if (rectangle.Width <= 0 ||
                rectangle.Height <= 0)
            {
                return;
            }

            using (GraphicsPath path =
                CreateRoundedRectangle(rectangle, radius))
            using (SolidBrush brush =
                new SolidBrush(colour))
            {
                SmoothingMode previousMode =
                    graphics.SmoothingMode;

                try
                {
                    graphics.SmoothingMode =
                        SmoothingMode.AntiAlias;

                    graphics.FillPath(brush, path);
                }
                finally
                {
                    graphics.SmoothingMode = previousMode;
                }
            }
        }

        /// <summary>
        /// Draws a one-pixel rounded rectangle border.
        /// </summary>
        public static void DrawRoundedRectangle(
            Graphics graphics,
            Rectangle rectangle,
            int radius,
            Color colour)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException("graphics");
            }

            if (rectangle.Width <= 0 ||
                rectangle.Height <= 0)
            {
                return;
            }

            using (GraphicsPath path =
                CreateRoundedRectangle(rectangle, radius))
            using (Pen pen =
                new Pen(colour, 1.0F))
            {
                SmoothingMode previousMode =
                    graphics.SmoothingMode;

                try
                {
                    graphics.SmoothingMode =
                        SmoothingMode.AntiAlias;

                    graphics.DrawPath(pen, path);
                }
                finally
                {
                    graphics.SmoothingMode = previousMode;
                }
            }
        }

        /// <summary>
        /// Draws a standard one-pixel rectangular border.
        /// </summary>
        public static void DrawBorder(
            Graphics graphics,
            Rectangle rectangle,
            Color colour)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException("graphics");
            }

            if (rectangle.Width <= 0 ||
                rectangle.Height <= 0)
            {
                return;
            }

            using (Pen pen = new Pen(colour, 1.0F))
            {
                graphics.DrawRectangle(
                    pen,
                    rectangle.Left,
                    rectangle.Top,
                    Math.Max(0, rectangle.Width - 1),
                    Math.Max(0, rectangle.Height - 1));
            }
        }

        #endregion

        #region Control State Colours

        /// <summary>
        /// Returns the appropriate text colour for
        /// an enabled or disabled control.
        /// </summary>
        public static Color GetTextColor(bool enabled)
        {
            return enabled
                ? TextPrimary
                : TextDisabled;
        }

        /// <summary>
        /// Returns the appropriate button background
        /// for its current interaction state.
        /// </summary>
        public static Color GetButtonColor(
            bool enabled,
            bool hovered,
            bool pressed)
        {
            if (!enabled)
            {
                return ButtonDisabled;
            }

            if (pressed)
            {
                return ButtonPressed;
            }

            if (hovered)
            {
                return ButtonHover;
            }

            return ButtonBackground;
        }

        /// <summary>
        /// Returns the appropriate input border colour.
        /// </summary>
        public static Color GetInputBorderColor(
            bool enabled,
            bool focused,
            bool hovered)
        {
            if (!enabled)
            {
                return PanelBorder;
            }

            if (focused)
            {
                return InputFocusedBorder;
            }

            if (hovered)
            {
                return SelectionBorder;
            }

            return InputBorder;
        }

        /// <summary>
        /// Returns the appropriate tab background.
        /// </summary>
        public static Color GetTabColor(
            bool selected,
            bool hovered)
        {
            if (selected)
            {
                return TabSelected;
            }

            if (hovered)
            {
                return TabHover;
            }

            return TabBackground;
        }

        #endregion

        #region Colour Utilities

        /// <summary>
        /// Returns a high-contrast foreground colour
        /// for the specified background.
        /// </summary>
        public static Color GetContrastText(Color background)
        {
            int brightness =
                (background.R * 299 +
                 background.G * 587 +
                 background.B * 114) / 1000;

            return brightness < 145
                ? Color.White
                : Color.Black;
        }

        /// <summary>
        /// Blends two colours using a normalized
        /// interpolation factor between 0 and 1.
        /// </summary>
        public static Color Blend(
            Color first,
            Color second,
            float amount)
        {
            amount = Math.Max(
                0.0F,
                Math.Min(1.0F, amount));

            int alpha = Interpolate(
                first.A, second.A, amount);

            int red = Interpolate(
                first.R, second.R, amount);

            int green = Interpolate(
                first.G, second.G, amount);

            int blue = Interpolate(
                first.B, second.B, amount);

            return Color.FromArgb(
                alpha,
                red,
                green,
                blue);
        }

        private static int Interpolate(
            int first,
            int second,
            float amount)
        {
            return (int)Math.Round(
                first + (second - first) * amount);
        }

        #endregion
    }
}
