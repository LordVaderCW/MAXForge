
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Shared graphite renderer for MAXForge MenuStrip,
    /// ToolStrip, StatusStrip and their dropdown menus.
    ///
    /// Compatible with .NET Framework 4.0.
    /// </summary>
    public class MAXForgeToolStripRenderer :
        ToolStripProfessionalRenderer
    {
        #region Constructor

        public MAXForgeToolStripRenderer()
            : base(new MAXForgeColorTable())
        {
            RoundedEdges = false;
        }

        #endregion

        #region Background Painting

        protected override void OnRenderToolStripBackground(
            ToolStripRenderEventArgs e)
        {
            Color background =
                MAXForgePalette.ToolbarBackground;

            if (e.ToolStrip is MenuStrip)
            {
                background =
                    MAXForgePalette.MenuBackground;
            }
            else if (e.ToolStrip is StatusStrip)
            {
                background =
                    MAXForgePalette.StatusBackground;
            }
            else if (e.ToolStrip is ToolStripDropDown)
            {
                background =
                    MAXForgePalette.MenuBackground;
            }

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                e.Graphics.FillRectangle(
                    brush,
                    e.AffectedBounds);
            }
        }

        protected override void OnRenderToolStripBorder(
            ToolStripRenderEventArgs e)
        {
            ToolStripDropDown dropdown =
                e.ToolStrip as ToolStripDropDown;

            if (dropdown != null)
            {
                Rectangle bounds = new Rectangle(
                    0,
                    0,
                    e.ToolStrip.Width - 1,
                    e.ToolStrip.Height - 1);

                using (Pen pen =
                    new Pen(MAXForgePalette.PanelBorder))
                {
                    e.Graphics.DrawRectangle(
                        pen,
                        bounds);
                }

                return;
            }

            using (Pen pen =
                new Pen(MAXForgePalette.WindowBorder))
            {
                e.Graphics.DrawLine(
                    pen,
                    0,
                    e.ToolStrip.Height - 1,
                    e.ToolStrip.Width,
                    e.ToolStrip.Height - 1);
            }
        }

        #endregion

        #region Menu Item Painting

        protected override void OnRenderMenuItemBackground(
            ToolStripItemRenderEventArgs e)
        {
            ToolStripMenuItem item =
                e.Item as ToolStripMenuItem;

            if (item == null)
            {
                base.OnRenderMenuItemBackground(e);
                return;
            }

            Rectangle bounds = new Rectangle(
                0,
                0,
                item.Width,
                item.Height);

            Color background =
                MAXForgePalette.MenuBackground;

            if (item.Enabled &&
                (item.Selected || item.Pressed))
            {
                background =
                    item.Pressed
                        ? MAXForgePalette.SelectionBackground
                        : MAXForgePalette.TabHover;
            }

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                e.Graphics.FillRectangle(
                    brush,
                    bounds);
            }

            if (item.Selected && item.Enabled)
            {
                using (Pen pen =
                    new Pen(MAXForgePalette.PanelBorder))
                {
                    e.Graphics.DrawRectangle(
                        pen,
                        0,
                        0,
                        Math.Max(0, bounds.Width - 1),
                        Math.Max(0, bounds.Height - 1));
                }
            }
        }

        protected override void OnRenderItemText(
            ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled
                ? MAXForgePalette.TextPrimary
                : MAXForgePalette.TextDisabled;

            base.OnRenderItemText(e);
        }

        protected override void OnRenderItemCheck(
            ToolStripItemImageRenderEventArgs e)
        {
            Rectangle bounds = e.ImageRectangle;

            using (SolidBrush brush =
                new SolidBrush(
                    MAXForgePalette.SelectionBackground))
            {
                e.Graphics.FillRectangle(
                    brush,
                    bounds);
            }

            using (Pen pen = new Pen(
                MAXForgePalette.TextSelected,
                2.0F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                Point[] points = new Point[]
                {
                    new Point(
                        bounds.Left + 3,
                        bounds.Top + bounds.Height / 2),

                    new Point(
                        bounds.Left + bounds.Width / 2 - 1,
                        bounds.Bottom - 4),

                    new Point(
                        bounds.Right - 3,
                        bounds.Top + 3)
                };

                e.Graphics.DrawLines(pen, points);
            }
        }

        #endregion

        #region Button Painting

        protected override void OnRenderButtonBackground(
            ToolStripItemRenderEventArgs e)
        {
            ToolStripButton button =
                e.Item as ToolStripButton;

            if (button == null)
            {
                base.OnRenderButtonBackground(e);
                return;
            }

            Color background =
                MAXForgePalette.ToolbarBackground;

            if (button.Checked)
            {
                background =
                    MAXForgePalette.SelectionBackground;
            }
            else if (button.Pressed)
            {
                background =
                    MAXForgePalette.ButtonPressed;
            }
            else if (button.Selected)
            {
                background =
                    MAXForgePalette.TabHover;
            }

            if (!button.Enabled)
            {
                background =
                    MAXForgePalette.ToolbarBackground;
            }

            Rectangle bounds = new Rectangle(
                0,
                0,
                button.Width,
                button.Height);

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                e.Graphics.FillRectangle(
                    brush,
                    bounds);
            }

            if (button.Selected || button.Checked)
            {
                MAXForgePalette.DrawBorder(
                    e.Graphics,
                    bounds,
                    MAXForgePalette.PanelBorder);
            }
        }

        protected override void OnRenderDropDownButtonBackground(
            ToolStripItemRenderEventArgs e)
        {
            DrawToolbarItemBackground(e);
        }

        protected override void OnRenderSplitButtonBackground(
            ToolStripItemRenderEventArgs e)
        {
            DrawToolbarItemBackground(e);
        }

        private void DrawToolbarItemBackground(
            ToolStripItemRenderEventArgs e)
        {
            Color background =
                MAXForgePalette.ToolbarBackground;

            if (e.Item.Pressed)
            {
                background =
                    MAXForgePalette.ButtonPressed;
            }
            else if (e.Item.Selected)
            {
                background =
                    MAXForgePalette.TabHover;
            }

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                e.Graphics.FillRectangle(
                    brush,
                    new Rectangle(
                        0,
                        0,
                        e.Item.Width,
                        e.Item.Height));
            }
        }

        #endregion

        #region Separators and Arrows

        protected override void OnRenderSeparator(
            ToolStripSeparatorRenderEventArgs e)
        {
            bool vertical = e.Vertical;

            using (Pen pen =
                new Pen(MAXForgePalette.PanelBorder))
            {
                if (vertical)
                {
                    int x = e.Item.Width / 2;

                    e.Graphics.DrawLine(
                        pen,
                        x,
                        4,
                        x,
                        e.Item.Height - 5);
                }
                else
                {
                    int y = e.Item.Height / 2;

                    e.Graphics.DrawLine(
                        pen,
                        6,
                        y,
                        e.Item.Width - 7,
                        y);
                }
            }
        }

        protected override void OnRenderArrow(
            ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item.Enabled
                ? MAXForgePalette.TextSecondary
                : MAXForgePalette.TextDisabled;

            base.OnRenderArrow(e);
        }

        #endregion

        #region Grip and Overflow

        protected override void OnRenderGrip(
            ToolStripGripRenderEventArgs e)
        {
            // MAXForge uses fixed, non-movable toolbars.
        }

        protected override void OnRenderOverflowButtonBackground(
            ToolStripItemRenderEventArgs e)
        {
            // The framework also draws the overflow chevrons here. Omitting them
            // hides the way to reach linked files that do not fit in the strip.
            base.OnRenderOverflowButtonBackground(e);
        }

        #endregion

        #region Colour Table

        private sealed class MAXForgeColorTable :
            ProfessionalColorTable
        {
            public override Color ToolStripGradientBegin
            {
                get { return MAXForgePalette.ToolbarBackground; }
            }

            public override Color ToolStripGradientMiddle
            {
                get { return MAXForgePalette.ToolbarBackground; }
            }

            public override Color ToolStripGradientEnd
            {
                get { return MAXForgePalette.ToolbarBackground; }
            }

            public override Color MenuStripGradientBegin
            {
                get { return MAXForgePalette.MenuBackground; }
            }

            public override Color MenuStripGradientEnd
            {
                get { return MAXForgePalette.MenuBackground; }
            }

            public override Color ToolStripDropDownBackground
            {
                get { return MAXForgePalette.MenuBackground; }
            }

            public override Color ImageMarginGradientBegin
            {
                get { return MAXForgePalette.MenuBackground; }
            }

            public override Color ImageMarginGradientMiddle
            {
                get { return MAXForgePalette.MenuBackground; }
            }

            public override Color ImageMarginGradientEnd
            {
                get { return MAXForgePalette.MenuBackground; }
            }

            public override Color MenuItemSelected
            {
                get { return MAXForgePalette.TabHover; }
            }

            public override Color MenuItemBorder
            {
                get { return MAXForgePalette.PanelBorder; }
            }

            public override Color MenuItemSelectedGradientBegin
            {
                get { return MAXForgePalette.TabHover; }
            }

            public override Color MenuItemSelectedGradientEnd
            {
                get { return MAXForgePalette.TabHover; }
            }

            public override Color MenuItemPressedGradientBegin
            {
                get { return MAXForgePalette.SelectionBackground; }
            }

            public override Color MenuItemPressedGradientMiddle
            {
                get { return MAXForgePalette.SelectionBackground; }
            }

            public override Color MenuItemPressedGradientEnd
            {
                get { return MAXForgePalette.SelectionBackground; }
            }

            public override Color SeparatorDark
            {
                get { return MAXForgePalette.PanelBorder; }
            }

            public override Color SeparatorLight
            {
                get { return MAXForgePalette.PanelAlternate; }
            }

            public override Color ButtonSelectedHighlight
            {
                get { return MAXForgePalette.TabHover; }
            }

            public override Color ButtonSelectedBorder
            {
                get { return MAXForgePalette.PanelBorder; }
            }

            public override Color ButtonPressedHighlight
            {
                get { return MAXForgePalette.ButtonPressed; }
            }

            public override Color ButtonPressedBorder
            {
                get { return MAXForgePalette.SelectionBorder; }
            }

            public override Color CheckBackground
            {
                get { return MAXForgePalette.SelectionBackground; }
            }

            public override Color CheckSelectedBackground
            {
                get { return MAXForgePalette.SelectionBackground; }
            }

            public override Color CheckPressedBackground
            {
                get { return MAXForgePalette.AccentPressed; }
            }

            public override Color ToolStripBorder
            {
                get { return MAXForgePalette.PanelBorder; }
            }

            public override Color MenuBorder
            {
                get { return MAXForgePalette.PanelBorder; }
            }
        }

        #endregion
    }
}
