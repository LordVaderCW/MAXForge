
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Controls;

namespace MAXForge.Designer
{
    /// <summary>
    /// Visual MAXScript rollout design surface.
    ///
    /// Supports control placement, selection, movement,
    /// resizing, grid snapping, zooming and rollout resizing.
    ///
    /// Visual Studio 2010 / C# 4.0 / .NET Framework 4.0.
    /// </summary>
    public partial class MAXForgeRolloutCanvas : UserControl
    {
        #region Constants

        private const int TitleBarHeight = 24;
        private const int WorkspaceMargin = 40;
        private const int DefaultGridSize = 8;

        private const int RolloutResizeGripSize = 12;
        private const int MinimumRolloutWidth = 100;
        private const int MinimumRolloutHeight = 80;

        #endregion

        #region Fields

        private MAXForgeRollout rollout;
        private MAXForgeDesignerControl selectedControl;

        private readonly Dictionary<Guid, MAXForgeDesignerControl>
            visualControls;

        private bool showGrid;
        private bool snapToGrid;
        private int gridSize;
        private int zoomPercentage;
        private bool updatingLayout;

        private bool resizingRollout;
        private Point rolloutResizeStart;
        private Size rolloutResizeOriginalSize;
        private Guid movingGroupId;
        private List<MAXForgeControlDefinition> movingGroupChildren;

        #endregion

        #region Events

        public event EventHandler SelectedControlChanged;
        public event EventHandler RolloutModified;
        public event EventHandler ControlInteractionCompleted;

        #endregion

        #region Constructor

        public MAXForgeRolloutCanvas()
        {
            InitializeComponent();
            ConfigureSourceMenu();

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            visualControls =
                new Dictionary<Guid, MAXForgeDesignerControl>();

            showGrid = true;
            snapToGrid = true;
            gridSize = DefaultGridSize;
            zoomPercentage = 100;

            ConfigureWorkspace();
            ConfigureRolloutResizing();
            ConfigureZoom();

            UpdateRolloutLayout();


        }

        #endregion

        #region Public Properties

        [Browsable(false)]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public MAXForgeRollout Rollout
        {
            get
            {
                return rollout;
            }
            set
            {
                if (floaterProjection != null) ClearFloaterPreview();
                if (Object.ReferenceEquals(rollout, value))
                {
                    return;
                }

                if (resizingRollout)
                {
                    EndRolloutResize(false);
                }

                editableAssetSources = null; editableAssets = null;
                rollout = value;

                RebuildVisualControls();
                UpdateRolloutLayout();
            }
        }

        [Browsable(false)]
        public MAXForgeControlDefinition SelectedDefinition
        {
            get
            {
                return selectedControl == null
                    ? null
                    : selectedControl.Definition;
            }
        }

        [Browsable(false)]
        public int ControlCount
        {
            get
            {
                return rollout == null
                    ? 0
                    : rollout.Controls.Count;
            }
        }

        #endregion

        #region Grid Properties

        [Category("Designer")]
        [DefaultValue(true)]
        public bool ShowGrid
        {
            get
            {
                return showGrid;
            }
            set
            {
                if (showGrid == value)
                {
                    return;
                }

                showGrid = value;

                panelRollout.Invalidate(true);
                UpdateDesignerStatus();
            }
        }

        [Category("Designer")]
        [DefaultValue(true)]
        public bool SnapToGrid
        {
            get
            {
                return snapToGrid;
            }
            set
            {
                if (snapToGrid == value)
                {
                    return;
                }

                snapToGrid = value;

                UpdateDesignerStatus();
            }
        }

        [Category("Designer")]
        [DefaultValue(8)]
        public int GridSize
        {
            get
            {
                return gridSize;
            }
            set
            {
                if (value < 2 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Grid size must be between 2 and 100.");
                }

                if (gridSize == value)
                {
                    return;
                }

                gridSize = value;

                panelRollout.Invalidate(true);
                UpdateDesignerStatus();
            }
        }

        #endregion

        #region Zoom Properties

        [Category("Designer")]
        [DefaultValue(100)]
        public int ZoomPercentage
        {
            get
            {
                return zoomPercentage;
            }
            set
            {
                if (value < 25 || value > 400)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Zoom must be between 25 and 400 percent.");
                }

                if (zoomPercentage == value)
                {
                    return;
                }

                zoomPercentage = value;

                UpdateRolloutLayout();

                string text = value.ToString() + "%";

                if (comboBoxZoom.Items.Contains(text))
                {
                    comboBoxZoom.SelectedItem = text;
                }
            }
        }

        #endregion

        #region Coordinate Conversion

        /// <summary>
        /// Converts MAXScript rollout coordinates to
        /// display coordinates within panelRollout.
        /// </summary>
        public Point ModelToDisplay(Point modelPoint)
        {
            return new Point(
                Scale(modelPoint.X),
                Scale(modelPoint.Y) + Scale(TitleBarHeight));
        }

        /// <summary>
        /// Converts display coordinates back into
        /// MAXScript rollout coordinates.
        /// </summary>
        public Point DisplayToModel(Point displayPoint)
        {
            return new Point(
                Math.Max(0, Unscale(displayPoint.X)),
                Math.Max(
                    0,
                    Unscale(
                        displayPoint.Y - Scale(TitleBarHeight))));
        }

        private int Scale(int value)
        {
            return (int)Math.Round(
                value * zoomPercentage / 100.0,
                MidpointRounding.AwayFromZero);
        }

        private int Unscale(int value)
        {
            return (int)Math.Round(
                value * 100.0 / zoomPercentage,
                MidpointRounding.AwayFromZero);
        }

        private int Snap(int value)
        {
            if (!snapToGrid)
            {
                return Math.Max(0, value);
            }

            return Math.Max(
                0,
                (int)Math.Round(
                    value / (double)gridSize,
                    MidpointRounding.AwayFromZero) * gridSize);
        }

        #endregion

        #region Control Management

        /// <summary>
        /// Adds a model control and its visual representation.
        /// </summary>
        public void AddControl(MAXForgeControlDefinition definition)
        {
            if (rollout == null)
            {
                throw new InvalidOperationException(
                    "No rollout is loaded.");
            }

            if (definition == null)
            {
                throw new ArgumentNullException("definition");
            }

            if (snapToGrid)
            {
                definition.X = Snap(definition.X);
                definition.Y = Snap(definition.Y);
            }

            rollout.AddControl(definition);

            MAXForgeDesignerControl visual =
                CreateVisualControl(definition);

            visualControls.Add(definition.Id, visual);

            panelRollout.Controls.Add(visual);

            ApplyModelBounds(visual);
            SelectVisualControl(visual);

            RaiseRolloutModified();
        }

        public MAXForgeControlDefinition AddControl(
            string controlType,
            int x,
            int y,
            int width,
            int height)
        {
            if (rollout == null)
            {
                throw new InvalidOperationException(
                    "No rollout is loaded.");
            }

            MAXForgeControlDefinition definition =
                new MAXForgeControlDefinition();

            definition.ControlType = controlType;

            definition.Name =
                rollout.GenerateUniqueControlName(controlType);

            definition.Text = controlType;

            definition.X = Math.Max(0, x);
            definition.Y = Math.Max(0, y);

            definition.Width = Math.Max(0, width);
            definition.Height = Math.Max(0, height);

            AddControl(definition);

            return definition;
        }

        public bool RemoveSelectedControl()
        {
            if (selectedControl == null ||
                selectedControl.Definition == null)
            {
                return false;
            }

            return RemoveControl(selectedControl.Definition.Id);
        }

        public bool RemoveControl(Guid controlId)
        {
            if (rollout == null)
            {
                return false;
            }

            MAXForgeDesignerControl visual;

            if (!visualControls.TryGetValue(
                controlId,
                out visual))
            {
                return false;
            }

            if (!rollout.RemoveControl(controlId))
            {
                return false;
            }

            if (Object.ReferenceEquals(selectedControl, visual))
            {
                SelectVisualControl(null);
            }

            visualControls.Remove(controlId);

            panelRollout.Controls.Remove(visual);

            visual.Dispose();

            RaiseRolloutModified();

            return true;
        }

        public bool SelectControl(Guid controlId)
        {
            MAXForgeDesignerControl visual;

            if (!visualControls.TryGetValue(
                controlId,
                out visual))
            {
                return false;
            }

            SelectVisualControl(visual);

            return true;
        }

        public void ClearSelection()
        {
            SelectVisualControl(null);
        }

        public void RefreshFromModel()
        {
            RebuildVisualControls();
            UpdateRolloutLayout();
        }

        /// <summary>
        /// Refreshes visual controls after model property edits.
        /// </summary>
        public void SynchronizeControls()
        {
            if (rollout == null)
            {
                return;
            }

            foreach (MAXForgeDesignerControl visual
                in visualControls.Values)
            {
                visual.SynchronizeFromDefinition();
            }

            UpdateRolloutLayout();
        }

        #endregion

        #region Workspace Configuration

        private void DesignerChrome_Layout(object sender, LayoutEventArgs e)
        {
            if (comboBoxZoom == null || labelGridStatus == null) return;
            int gap = Math.Max(4, Font.Height / 2);
            int zoomWidth = Math.Min(panelHeader.ClientSize.Width, Math.Max(80, Font.Height * 6));
            comboBoxZoom.SetBounds(Math.Max(0, panelHeader.ClientSize.Width - zoomWidth - gap),
                Math.Max(0, (panelHeader.Height - comboBoxZoom.Height) / 2), zoomWidth, comboBoxZoom.Height);
            int available = Math.Max(0, comboBoxZoom.Left - gap * 2);
            int dimensionsWidth = TextRenderer.MeasureText(labelDimensions.Text, labelDimensions.Font).Width + gap;
            labelDimensions.Visible = available >= dimensionsWidth + 90;
            labelDimensions.SetBounds(gap + Math.Max(0, available - dimensionsWidth), 8,
                labelDimensions.Visible ? dimensionsWidth : 0, labelRolloutName.Height);
            labelRolloutName.SetBounds(gap, 8,
                Math.Max(0, available - (labelDimensions.Visible ? dimensionsWidth + gap : 0)), labelRolloutName.Height);
            comboBoxZoom.BringToFront();
            int gridWidth = Math.Min(Math.Max(0, panelFooter.Width - gap * 2),
                TextRenderer.MeasureText(labelGridStatus.Text, labelGridStatus.Font).Width + gap);
            labelGridStatus.SetBounds(Math.Max(gap, panelFooter.Width - gridWidth - gap), 4, gridWidth, labelGridStatus.Height);
            labelDesignerStatus.Width = Math.Max(0, labelGridStatus.Left - labelDesignerStatus.Left - gap);
        }

        private void ConfigureWorkspace()
        {
            panelHeader.BackColor =
                MAXForgePalette.PanelHeader;

            panelFooter.BackColor =
                MAXForgePalette.StatusBackground;

            panelWorkspace.AutoScroll = true;

            panelWorkspace.BackColor =
                MAXForgePalette.WorkspaceBackground;

            panelRollout.BackColor =
                MAXForgePalette.RolloutBackground;

            panelRollout.BorderColor =
                MAXForgePalette.RolloutBorder;

            panelRollout.ShowBorder = true;
            panelRollout.ShowHeader = false;

            labelRolloutTitle.BackColor =
                MAXForgePalette.RolloutHeader;

            labelRolloutTitle.ForeColor =
                MAXForgePalette.TextPrimary;

            panelRollout.Paint += PanelRollout_Paint;
            panelWorkspace.Paint += FloaterWorkspacePaint;

            panelRollout.MouseDown +=
                PanelRollout_MouseDown;

            labelRolloutTitle.MouseDown +=
                LabelRolloutTitle_MouseDown;

            panelWorkspace.Resize +=
                PanelWorkspace_Resize;

            UpdateDesignerStatus();
        }

        private void ConfigureZoom()
        {
            comboBoxZoom.Items.Clear();

            comboBoxZoom.Items.AddRange(
                new object[]
                {
                    "25%",
                    "50%",
                    "75%",
                    "100%",
                    "125%",
                    "150%",
                    "200%",
                    "300%",
                    "400%"
                });

            comboBoxZoom.DropDownStyle =
                ComboBoxStyle.DropDownList;

            comboBoxZoom.SelectedItem = "100%";

            comboBoxZoom.SelectedIndexChanged +=
                ComboBoxZoom_SelectedIndexChanged;
        }

        private void UpdateDesignerStatus()
        {
            panelWorkspace.Invalidate();
            if (floaterProjection != null)
            {
                labelGridStatus.Text = "Static preview | Grid: " + (showGrid ? "On" : "Off");
                return;
            }
            if (rollout == null)
            {
                labelRolloutName.Text = "No Rollout";
                labelDimensions.Text = String.Empty;
            }
            else
            {
                labelRolloutName.Text =
                    String.IsNullOrEmpty(rollout.Title)
                        ? "Untitled Rollout"
                        : rollout.Title;

                labelDimensions.Text =
                    rollout.Width.ToString() +
                    " x " +
                    rollout.Height.ToString();
            }

            labelGridStatus.Text =
                "Grid: " +
                gridSize.ToString() +
                "px | Snap: " +
                (snapToGrid ? "On" : "Off");

            labelGridStatus.ForeColor =
                snapToGrid
                    ? MAXForgePalette.TextSecondary
                    : MAXForgePalette.TextMuted;
        }

        #endregion

        #region Visual Control Creation

        private MAXForgeDesignerControl CreateVisualControl(
            MAXForgeControlDefinition definition)
        {
            MAXForgeDesignerControl visual =
                new MAXForgeDesignerControl();

            visual.Definition = definition;
            ApplyEditableAssets(visual);

            visual.Selected += Visual_Selected;

            visual.BoundsChangedByUser +=
                Visual_BoundsChanged;

            visual.InteractionCompleted +=
                Visual_InteractionCompleted;
            visual.InteractionStarted += Visual_InteractionStarted;

            return visual;
        }

        private void RebuildVisualControls()
        {
            SelectVisualControl(null);

            foreach (MAXForgeDesignerControl visual
                in visualControls.Values)
            {
                panelRollout.Controls.Remove(visual);
                visual.Dispose();
            }

            visualControls.Clear();

            if (rollout == null)
            {
                labelRolloutTitle.Text = "No Rollout";
                return;
            }

            foreach (MAXForgeControlDefinition definition
                in rollout.Controls)
            {
                MAXForgeDesignerControl visual =
                    CreateVisualControl(definition);

                visualControls.Add(definition.Id, visual);

                panelRollout.Controls.Add(visual);
            }
        }

        #endregion

        #region Rollout Layout

        private void UpdateRolloutLayout()
        {
            if (floaterProjection != null) { BuildFloaterWindows(); return; }
            if (updatingLayout)
            {
                return;
            }

            updatingLayout = true;

            try
            {
                int modelWidth =
                    rollout == null ? 300 : rollout.Width;

                int modelHeight =
                    rollout == null ? 200 : rollout.Height;

                // Keep the authored rollout dimensions, but expose every control for editing.
                if (rollout != null)
                    foreach (MAXForgeControlDefinition item in rollout.Controls)
                    {
                        modelWidth = Math.Max(modelWidth, item.X + item.Width + 8);
                        modelHeight = Math.Max(modelHeight, item.Y + MAXForgeDesignerControl.PreviewHeight(item) + 8);
                    }
                int displayWidth = Scale(modelWidth);

                int displayHeight =
                    Scale(modelHeight + TitleBarHeight);

                panelRollout.Size = new Size(
                    displayWidth,
                    displayHeight);

                labelRolloutTitle.Text =
                    rollout == null
                        ? "No Rollout"
                        : rollout.Title;

                labelRolloutTitle.Bounds = new Rectangle(
                    0,
                    0,
                    displayWidth,
                    Scale(TitleBarHeight));

                foreach (MAXForgeDesignerControl visual
                    in visualControls.Values)
                {
                    ApplyModelBounds(visual);
                }

                labelRolloutTitle.BringToFront();

                ArrangeGroupLayers();

                UpdateDesignerStatus();

                // Do not recenter while the user is dragging
                // the resize grip.
                if (!resizingRollout)
                {
                    CenterRollout();
                }

                panelRollout.Invalidate(true);
            }
            finally
            {
                updatingLayout = false;
            }
        }

        private void ApplyModelBounds(
            MAXForgeDesignerControl visual)
        {
            if (visual == null ||
                visual.Definition == null)
            {
                return;
            }

            MAXForgeControlDefinition definition =
                visual.Definition;

            Point location = ModelToDisplay(
                new Point(
                    definition.X,
                    definition.Y));

            Rectangle displayBounds = new Rectangle(
                location.X,
                location.Y,
                Math.Max(16, Scale(definition.Width)),
                Math.Max(16, Scale(MAXForgeDesignerControl.PreviewHeight(definition))));

            visual.ApplyDisplayBounds(displayBounds);
        }

        private void CenterRollout()
        {
            if (floaterProjection != null) { ArrangeFloaterWindows(); return; }
            int width = panelWorkspace.ClientSize.Width;
            int height = panelWorkspace.ClientSize.Height;

            int x = Math.Max(
                WorkspaceMargin,
                (width - panelRollout.Width) / 2);

            int y = Math.Max(
                WorkspaceMargin,
                (height - panelRollout.Height) / 2);

            panelWorkspace.AutoScrollMinSize = Size.Empty;

            panelRollout.Location = new Point(x, y);

            panelWorkspace.AutoScrollMinSize = new Size(
                x + panelRollout.Width + WorkspaceMargin,
                y + panelRollout.Height + WorkspaceMargin);
        }

        #endregion

        #region Model Synchronization

        // Native MAXScript groupBox is a frame, not a lexical/container scope.
        // Designer membership is derived from persisted rollout-space geometry.
        public static MAXForgeControlDefinition FindContainingGroup(MAXForgeRollout model, MAXForgeControlDefinition item)
        {
            MAXForgeControlDefinition result = null;
            long smallest = Int64.MaxValue;
            foreach (MAXForgeControlDefinition group in model.Controls)
            {
                if (group.Id == item.Id || !String.Equals(group.ControlType, "groupbox", StringComparison.OrdinalIgnoreCase)) continue;
                long area = (long)group.Width * group.Height;
                if (area >= smallest || item.X < group.X + 4L || item.Y < group.Y + 18L ||
                    (long)item.X + item.Width > (long)group.X + group.Width - 4 ||
                    (long)item.Y + MAXForgeDesignerControl.PreviewHeight(item) > (long)group.Y + group.Height - 4) continue;
                result = group; smallest = area;
            }
            return result;
        }

        private void MoveGroupChildren(MAXForgeControlDefinition group, int dx, int dy)
        {
            if ((dx == 0 && dy == 0) || !String.Equals(group.ControlType, "groupbox", StringComparison.OrdinalIgnoreCase)) return;
            List<MAXForgeControlDefinition> children = movingGroupId == group.Id && movingGroupChildren != null
                ? movingGroupChildren : GroupChildren(group);
            foreach (MAXForgeControlDefinition child in children)
            {
                child.X = Math.Max(0, child.X + dx); child.Y = Math.Max(0, child.Y + dy);
                MAXForgeDesignerControl visual;
                if (visualControls.TryGetValue(child.Id, out visual)) ApplyModelBounds(visual);
            }
        }

        private List<MAXForgeControlDefinition> GroupChildren(MAXForgeControlDefinition group)
        {
            List<MAXForgeControlDefinition> children = new List<MAXForgeControlDefinition>();
            foreach (MAXForgeControlDefinition item in rollout.Controls)
            {
                MAXForgeControlDefinition parent = FindContainingGroup(rollout, item);
                while (parent != null)
                {
                    if (parent.Id == group.Id) { children.Add(item); break; }
                    parent = FindContainingGroup(rollout, parent);
                }
            }
            return children;
        }

        private void Visual_InteractionStarted(object sender, EventArgs e)
        {
            MAXForgeDesignerControl visual = (MAXForgeDesignerControl)sender;
            movingGroupId = visual.Definition.Id;
            movingGroupChildren = GroupChildren(visual.Definition);
        }

        private void ArrangeGroupLayers()
        {
            List<MAXForgeDesignerControl> groups = new List<MAXForgeDesignerControl>();
            foreach (MAXForgeDesignerControl visual in visualControls.Values)
                if (String.Equals(visual.Definition.ControlType, "groupbox", StringComparison.OrdinalIgnoreCase)) groups.Add(visual);
            groups.Sort(delegate(MAXForgeDesignerControl a, MAXForgeDesignerControl b)
            { return ((long)a.Definition.Width * a.Definition.Height).CompareTo((long)b.Definition.Width * b.Definition.Height); });
            foreach (MAXForgeDesignerControl group in groups) group.SendToBack();
        }

        private void UpdateModelFromVisual(
            MAXForgeDesignerControl visual)
        {
            if (visual == null ||
                visual.Definition == null)
            {
                return;
            }

            MAXForgeControlDefinition definition =
                visual.Definition;

            Point location =
                DisplayToModel(visual.Location);

            int width =
                Math.Max(0, Unscale(visual.Width));

            int height =
                visual.Height == Scale(MAXForgeDesignerControl.PreviewHeight(definition))
                    ? definition.Height
                    : MAXForgeDesignerControl.SourceHeight(definition, Math.Max(0, Unscale(visual.Height)));

            bool changed =
                definition.X != location.X ||
                definition.Y != location.Y ||
                definition.Width != width ||
                definition.Height != height;

            if (!changed)
            {
                return;
            }

            if (definition.Width == width && definition.Height == height)
                MoveGroupChildren(definition, location.X - definition.X, location.Y - definition.Y);
            definition.X = location.X;
            definition.Y = location.Y;

            definition.Width = width;
            definition.Height = height;

            RaiseRolloutModified();
        }

        #endregion

        #region Selection

        private void Visual_Selected(
            object sender,
            EventArgs e)
        {
            SelectVisualControl(
                sender as MAXForgeDesignerControl);
        }

        private void SelectVisualControl(
            MAXForgeDesignerControl visual)
        {
            if (Object.ReferenceEquals(
                selectedControl,
                visual))
            {
                return;
            }

            if (selectedControl != null)
            {
                selectedControl.IsSelected = false;
            }

            selectedControl = visual;

            if (selectedControl != null)
            {
                selectedControl.IsSelected = true;
                selectedControl.BringToFront();
            }

            labelRolloutTitle.BringToFront();

            ArrangeGroupLayers();
            EventHandler handler = SelectedControlChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Designer Control Interaction

        private void Visual_BoundsChanged(
            object sender,
            EventArgs e)
        {
            if (updatingLayout)
            {
                return;
            }

            MAXForgeDesignerControl visual =
                sender as MAXForgeDesignerControl;

            UpdateModelFromVisual(visual);
        }

        private void Visual_InteractionCompleted(
            object sender,
            EventArgs e)
        {
            MAXForgeDesignerControl visual =
                sender as MAXForgeDesignerControl;

            if (visual == null ||
                visual.Definition == null)
            {
                return;
            }

            UpdateModelFromVisual(visual);

            MAXForgeControlDefinition definition =
                visual.Definition;

            if (snapToGrid)
            {
                int newX = Snap(definition.X);
                int newY = Snap(definition.Y);

                if (definition.X != newX ||
                    definition.Y != newY)
                {
                    MoveGroupChildren(definition, newX - definition.X, newY - definition.Y);
                    definition.X = newX;
                    definition.Y = newY;

                    RaiseRolloutModified();
                }
            }

            ApplyModelBounds(visual);

            movingGroupChildren = null;
            movingGroupId = Guid.Empty;
            ArrangeGroupLayers();
            EventHandler handler =
                ControlInteractionCompleted;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Rollout Resizing Configuration

        private void ConfigureRolloutResizing()
        {
            panelRollout.MouseMove +=
                PanelRollout_ResizeMouseMove;

            panelRollout.MouseUp +=
                PanelRollout_ResizeMouseUp;

            panelRollout.MouseLeave +=
                PanelRollout_ResizeMouseLeave;

            panelRollout.MouseCaptureChanged +=
                PanelRollout_MouseCaptureChanged;
        }

        private Rectangle GetRolloutResizeGripBounds()
        {
            return new Rectangle(
                Math.Max(
                    0,
                    panelRollout.ClientSize.Width -
                    RolloutResizeGripSize),
                Math.Max(
                    0,
                    panelRollout.ClientSize.Height -
                    RolloutResizeGripSize),
                RolloutResizeGripSize,
                RolloutResizeGripSize);
        }

        private bool IsOverRolloutResizeGrip(
            Point location)
        {
            return GetRolloutResizeGripBounds()
                .Contains(location);
        }

        #endregion

        #region Rollout Resizing Mouse Events

        private void PanelRollout_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            if (rollout != null &&
                IsOverRolloutResizeGrip(e.Location))
            {
                ClearSelection();

                resizingRollout = true;

                rolloutResizeStart =
                    panelRollout.PointToScreen(e.Location);

                rolloutResizeOriginalSize = new Size(
                    rollout.Width,
                    rollout.Height);

                panelRollout.Cursor = Cursors.SizeNWSE;
                panelRollout.Capture = true;

                return;
            }

            ClearSelection();
        }

        private void PanelRollout_ResizeMouseMove(
            object sender,
            MouseEventArgs e)
        {
            if (!resizingRollout)
            {
                panelRollout.Cursor =
                    rollout != null &&
                    IsOverRolloutResizeGrip(e.Location)
                        ? Cursors.SizeNWSE
                        : Cursors.Default;

                return;
            }

            if (rollout == null)
            {
                EndRolloutResize(false);
                return;
            }

            Point currentScreen =
                panelRollout.PointToScreen(e.Location);

            int deltaX =
                currentScreen.X - rolloutResizeStart.X;

            int deltaY =
                currentScreen.Y - rolloutResizeStart.Y;

            int newWidth = Math.Max(
                MinimumRolloutWidth,
                rolloutResizeOriginalSize.Width +
                Unscale(deltaX));

            int newHeight = Math.Max(
                MinimumRolloutHeight,
                rolloutResizeOriginalSize.Height +
                Unscale(deltaY));

            if (snapToGrid)
            {
                newWidth = Math.Max(
                    MinimumRolloutWidth,
                    Snap(newWidth));

                newHeight = Math.Max(
                    MinimumRolloutHeight,
                    Snap(newHeight));
            }

            if (rollout.Width == newWidth &&
                rollout.Height == newHeight)
            {
                return;
            }

            rollout.Width = newWidth;
            rollout.Height = newHeight;

            UpdateRolloutLayout();

            labelDesignerStatus.Text = String.Format(
                "Resizing rollout: {0} x {1}",
                newWidth,
                newHeight);
        }

        private void PanelRollout_ResizeMouseUp(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left &&
                resizingRollout)
            {
                EndRolloutResize(true);
            }
        }

        private void PanelRollout_ResizeMouseLeave(
            object sender,
            EventArgs e)
        {
            if (!resizingRollout)
            {
                panelRollout.Cursor = Cursors.Default;
            }
        }

        private void PanelRollout_MouseCaptureChanged(
            object sender,
            EventArgs e)
        {
            if (resizingRollout &&
                !panelRollout.Capture)
            {
                EndRolloutResize(true);
            }
        }

        private void EndRolloutResize(bool commit)
        {
            if (!resizingRollout)
            {
                return;
            }

            bool changed =
                rollout != null &&
                (rollout.Width !=
                    rolloutResizeOriginalSize.Width ||
                 rollout.Height !=
                    rolloutResizeOriginalSize.Height);

            resizingRollout = false;

            panelRollout.Cursor = Cursors.Default;
            panelRollout.Capture = false;

            labelDesignerStatus.Text = "Ready";

            UpdateRolloutLayout();

            if (commit && changed)
            {
                RaiseRolloutModified();
            }
        }

        #endregion

        #region Other Mouse Events

        private void LabelRolloutTitle_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ClearSelection();
            }
        }

        private void PanelWorkspace_Resize(
            object sender,
            EventArgs e)
        {
            if (!resizingRollout)
            {
                CenterRollout();
            }
        }

        #endregion

        #region Zoom Events

        private void ComboBoxZoom_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            string selected =
                comboBoxZoom.SelectedItem as string;

            if (String.IsNullOrEmpty(selected))
            {
                return;
            }

            int value;

            if (Int32.TryParse(
                selected.Replace("%", ""),
                out value))
            {
                ZoomPercentage = value;
            }
        }

        #endregion

        #region Rollout Painting

        private void PanelRollout_Paint(
            object sender,
            PaintEventArgs e)
        {
            if (rollout == null)
            {
                return;
            }

            int spacing = Scale(gridSize);
            int contentTop = Scale(TitleBarHeight);

            Rectangle contentBounds = new Rectangle(
                1,
                contentTop,
                Math.Max(
                    0,
                    panelRollout.ClientSize.Width - 2),
                Math.Max(
                    0,
                    panelRollout.ClientSize.Height -
                    contentTop - 1));

            if (showGrid &&
                spacing >= 4 &&
                contentBounds.Width > 0 &&
                contentBounds.Height > 0)
            {
                DrawRolloutGrid(
                    e.Graphics,
                    contentBounds,
                    spacing);
            }

            // Always draw the resize grip, even when
            // the designer grid is disabled.
            PaintSourceGroups(e.Graphics);
            DrawRolloutResizeGrip(e.Graphics);
        }

        private void DrawRolloutGrid(
            Graphics graphics,
            Rectangle contentBounds,
            int spacing)
        {
            Color minorGridColor =
                MAXForgePalette.GridMinor;

            Color majorGridColor =
                MAXForgePalette.GridMajor;

            GraphicsState state = graphics.Save();

            try
            {
                // Transparent children ask the parent to paint into a translated,
                // clipped surface. Never expand that incoming repaint region.
                graphics.SetClip(contentBounds, CombineMode.Intersect);

                using (Pen minorPen =
                    new Pen(minorGridColor))
                using (Pen majorPen =
                    new Pen(majorGridColor))
                {
                    for (int x = 0, column = 0;
                         x < contentBounds.Right;
                         x += spacing, column++)
                    {
                        Pen currentPen =
                            column % 5 == 0
                                ? majorPen
                                : minorPen;

                        graphics.DrawLine(
                            currentPen,
                            x,
                            contentBounds.Top,
                            x,
                            contentBounds.Bottom);
                    }

                    for (int y = contentBounds.Top,
                             row = 0;
                         y < contentBounds.Bottom;
                         y += spacing, row++)
                    {
                        Pen currentPen =
                            row % 5 == 0
                                ? majorPen
                                : minorPen;

                        graphics.DrawLine(
                            currentPen,
                            contentBounds.Left,
                            y,
                            contentBounds.Right,
                            y);
                    }
                }
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        private void DrawRolloutResizeGrip(
            Graphics graphics)
        {
            Rectangle grip =
                GetRolloutResizeGripBounds();

            using (SolidBrush brush =
                new SolidBrush(MAXForgePalette.Accent))
            using (Pen pen =
                new Pen(MAXForgePalette.TextPrimary))
            {
                graphics.FillRectangle(
                    brush,
                    grip);

                graphics.DrawLine(
                    pen,
                    grip.Right - 9,
                    grip.Bottom - 3,
                    grip.Right - 3,
                    grip.Bottom - 9);

                graphics.DrawLine(
                    pen,
                    grip.Right - 6,
                    grip.Bottom - 3,
                    grip.Right - 3,
                    grip.Bottom - 6);
            }
        }

        #endregion

        #region Event Notifications

        private void RaiseRolloutModified()
        {
            EventHandler handler = RolloutModified;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion
    }
}
