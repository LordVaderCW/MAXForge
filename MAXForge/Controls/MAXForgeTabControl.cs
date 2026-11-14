
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Controls
{
    /// <summary>
    /// Graphite-themed TabControl for MAXForge.
    ///
    /// Retains native Windows Forms tab navigation,
    /// selection, keyboard handling and TabPage support.
    ///
    /// Provides custom rendering for tab headers and
    /// the exposed tab-strip background.
    /// </summary>
    [DefaultEvent("SelectedIndexChanged")]
    [DefaultProperty("TabPages")]
    public partial class MAXForgeTabControl : TabControl
    {
        #region Fields

        private int hoveredIndex = -1;
        private bool showAccentLine = true;

        private bool synchronizePageColours = true;

        #endregion

        #region Constructor

        public MAXForgeTabControl()
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            UpdateStyles();

            SynchronizeTabPages();
        }

        #endregion

        #region Public Properties

        [Category("MAXForge Appearance")]
        [DefaultValue(true)]
        [Description(
            "Displays an accent line beneath the selected tab.")]
        public bool ShowAccentLine
        {
            get
            {
                return showAccentLine;
            }
            set
            {
                if (showAccentLine == value)
                {
                    return;
                }

                showAccentLine = value;
                Invalidate();
            }
        }

        [Category("MAXForge Appearance")]
        [DefaultValue(true)]
        [Description(
            "Synchronizes TabPage background colours with the MAXForge theme.")]
        public bool SynchronizePageColours
        {
            get
            {
                return synchronizePageColours;
            }
            set
            {
                if (synchronizePageColours == value)
                {
                    return;
                }

                synchronizePageColours = value;

                if (synchronizePageColours)
                {
                    SynchronizeTabPages();
                }

                Invalidate();
            }
        }

        #endregion

        #region TabPage Management

        protected override void OnControlAdded(
            ControlEventArgs e)
        {
            base.OnControlAdded(e);

            if (synchronizePageColours)
            {
                TabPage page = e.Control as TabPage;

                if (page != null)
                {
                    ConfigureTabPage(page);
                }
            }

            Invalidate();
        }

        private void SynchronizeTabPages()
        {
            if (!synchronizePageColours)
            {
                return;
            }

            foreach (TabPage page in TabPages)
            {
                ConfigureTabPage(page);
            }
        }

        private void ConfigureTabPage(TabPage page)
        {
            if (page == null)
            {
                return;
            }

            page.UseVisualStyleBackColor = false;

            page.BackColor =
                MAXForgePalette.WorkspaceBackground;

            page.ForeColor =
                MAXForgePalette.TextPrimary;
        }

        #endregion

        #region Mouse Interaction

        protected override void OnMouseMove(
            MouseEventArgs e)
        {
            base.OnMouseMove(e);

            int index = HitTestTab(e.Location);

            if (hoveredIndex != index)
            {
                int previousIndex = hoveredIndex;

                hoveredIndex = index;

                InvalidateTab(previousIndex);
                InvalidateTab(hoveredIndex);
            }
        }

        protected override void OnMouseLeave(
            EventArgs e)
        {
            base.OnMouseLeave(e);

            int previousIndex = hoveredIndex;

            hoveredIndex = -1;

            InvalidateTab(previousIndex);
        }

        protected override void OnSelectedIndexChanged(
            EventArgs e)
        {
            base.OnSelectedIndexChanged(e);

            hoveredIndex = -1;

            Invalidate();
        }

        private int HitTestTab(Point location)
        {
            for (int i = 0; i < TabCount; i++)
            {
                Rectangle bounds = GetTabRect(i);

                if (bounds.Contains(location))
                {
                    return i;
                }
            }

            return -1;
        }

        private void InvalidateTab(int index)
        {
            if (index < 0 || index >= TabCount)
            {
                return;
            }

            Rectangle bounds = GetTabRect(index);

            bounds.Inflate(2, 2);

            Invalidate(bounds);
        }

        #endregion

        #region Painting

        protected override void OnPaintBackground(
            PaintEventArgs e)
        {
            using (SolidBrush brush =
                new SolidBrush(
                    MAXForgePalette.WorkspaceBackground))
            {
                e.Graphics.FillRectangle(
                    brush,
                    ClientRectangle);
            }
        }

        protected override void OnPaint(
            PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.Clear(
                MAXForgePalette.WorkspaceBackground);

            DrawTabStrip(graphics);
            DrawTabPageFrame(graphics);

            for (int i = 0; i < TabCount; i++)
            {
                if (i != SelectedIndex)
                {
                    DrawTab(graphics, i);
                }
            }

            if (SelectedIndex >= 0 &&
                SelectedIndex < TabCount)
            {
                DrawTab(graphics, SelectedIndex);
            }
        }

        private void DrawTabStrip(Graphics graphics)
        {
            int stripHeight = GetTabStripHeight();

            Rectangle stripBounds =
                new Rectangle(
                    0,
                    0,
                    Width,
                    stripHeight);

            using (SolidBrush brush =
                new SolidBrush(
                    MAXForgePalette.TabBackground))
            {
                graphics.FillRectangle(
                    brush,
                    stripBounds);
            }

            using (Pen borderPen =
                new Pen(MAXForgePalette.TabBorder))
            {
                graphics.DrawLine(
                    borderPen,
                    0,
                    stripHeight - 1,
                    Width,
                    stripHeight - 1);
            }
        }

        private int GetTabStripHeight()
        {
            if (TabCount == 0)
            {
                return 30;
            }

            int height = 0;

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle bounds = GetTabRect(i);

                if (bounds.Bottom > height)
                {
                    height = bounds.Bottom;
                }
            }

            return Math.Max(1, height);
        }

        private void DrawTabPageFrame(Graphics graphics)
        {
            if (SelectedIndex < 0 ||
                SelectedIndex >= TabCount)
            {
                return;
            }

            Rectangle display = DisplayRectangle;

            if (display.Width <= 0 ||
                display.Height <= 0)
            {
                return;
            }

            using (Pen borderPen =
                new Pen(MAXForgePalette.TabBorder))
            {
                Rectangle border =
                    new Rectangle(
                        display.Left - 1,
                        display.Top - 1,
                        display.Width + 1,
                        display.Height + 1);

                graphics.DrawRectangle(
                    borderPen,
                    border);
            }
        }

        private void DrawTab(
            Graphics graphics,
            int index)
        {
            if (index < 0 || index >= TabCount)
            {
                return;
            }

            Rectangle bounds = GetTabRect(index);

            if (bounds.Width <= 0 ||
                bounds.Height <= 0)
            {
                return;
            }

            bool selected =
                index == SelectedIndex;

            bool hovered =
                index == hoveredIndex;

            Color background =
                MAXForgePalette.GetTabColor(
                    selected,
                    hovered);

            using (SolidBrush brush =
                new SolidBrush(background))
            {
                graphics.FillRectangle(
                    brush,
                    bounds);
            }

            using (Pen borderPen =
                new Pen(MAXForgePalette.TabBorder))
            {
                graphics.DrawLine(
                    borderPen,
                    bounds.Right - 1,
                    bounds.Top + 4,
                    bounds.Right - 1,
                    bounds.Bottom - 4);
            }

            if (selected && showAccentLine)
            {
                using (SolidBrush accentBrush =
                    new SolidBrush(MAXForgePalette.Accent))
                {
                    Rectangle accentBounds =
                        new Rectangle(
                            bounds.Left + 1,
                            bounds.Bottom - 3,
                            Math.Max(0, bounds.Width - 2),
                            3);

                    graphics.FillRectangle(
                        accentBrush,
                        accentBounds);
                }
            }

            Color textColour =
                selected
                    ? MAXForgePalette.TextSelected
                    : MAXForgePalette.TextSecondary;

            Rectangle textBounds =
                new Rectangle(
                    bounds.Left + 8,
                    bounds.Top,
                    Math.Max(0, bounds.Width - 16),
                    bounds.Height);

            TextRenderer.DrawText(
                graphics,
                TabPages[index].Text,
                Font,
                textBounds,
                textColour,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        protected override void OnDrawItem(
            DrawItemEventArgs e)
        {
            // The entire tab strip is rendered in OnPaint.
            // OwnerDrawFixed remains enabled for compatibility.
        }

        #endregion

        #region Layout

        protected override void OnResize(
            EventArgs e)
        {
            base.OnResize(e);

            Invalidate();
        }

        protected override void OnFontChanged(
            EventArgs e)
        {
            base.OnFontChanged(e);

            Invalidate();
        }

        #endregion
    }
}
