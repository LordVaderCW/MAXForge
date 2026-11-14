
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Controls;

namespace MAXForge.Designer
{
    /// <summary>
    /// Visual representation of a MAXScript rollout control.
    ///
    /// Provides graphite-themed previews, selection,
    /// movement and eight-direction resizing.
    ///
    /// MAXForgeRolloutCanvas owns model-coordinate conversion.
    /// </summary>
    public partial class MAXForgeDesignerControl : UserControl
    {
        #region Constants and Fields

        private const int HandleSize = 7;
        private const int MinimumDisplaySize = 16;

        private MAXForgeControlDefinition definition;
        private Control previewControl;

        private bool isSelected;
        private bool isInteracting;
        private bool isResizing;
        private bool isApplyingBounds;

        private Point interactionStartScreen;
        private Rectangle interactionStartBounds;

        private ResizeDirection resizeDirection;
        private Control interactionSource;
        private Rectangle lastDisplayBounds;

        private enum ResizeDirection
        {
            None,
            TopLeft,
            Top,
            TopRight,
            Left,
            Right,
            BottomLeft,
            Bottom,
            BottomRight
        }

        #endregion

        #region Events

        public event EventHandler Selected;
        public event EventHandler DefinitionChanged;
        public event EventHandler BoundsChangedByUser;
        public event EventHandler InteractionCompleted;
        public event EventHandler InteractionStarted;

        #endregion

        #region Constructor

        public MAXForgeDesignerControl()
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            MinimumSize = new Size(
                MinimumDisplaySize,
                MinimumDisplaySize);

            isSelected = false;
            isInteracting = false;
            isResizing = false;
            isApplyingBounds = false;

            resizeDirection = ResizeDirection.None;

            ConfigureSurface();
            ConfigureResizeHandles();

            MouseDown += Surface_MouseDown;
            MouseMove += Surface_MouseMove;
            MouseUp += Surface_MouseUp;

            Paint += DesignerControl_Paint;
        }

        #endregion

        #region Public Properties

        [Browsable(false)]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public MAXForgeControlDefinition Definition
        {
            get
            {
                return definition;
            }
            set
            {
                if (Object.ReferenceEquals(definition, value))
                {
                    return;
                }

                definition = value;
                RefreshPreview();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public bool IsSelected
        {
            get
            {
                return isSelected;
            }
            set
            {
                if (isSelected == value)
                {
                    return;
                }

                isSelected = value;

                SetResizeHandlesVisible(value);

                if (value)
                {
                    BringToFront();
                }

                Invalidate();
            }
        }

        [Browsable(false)]
        public bool IsInteracting
        {
            get
            {
                return isInteracting;
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Applies display-space bounds without modifying
        /// the MAXScript control definition.
        /// </summary>
        public void ApplyDisplayBounds(Rectangle bounds)
        {
            bounds.Width = Math.Max(
                MinimumDisplaySize,
                bounds.Width);

            bounds.Height = Math.Max(
                MinimumDisplaySize,
                bounds.Height);

            isApplyingBounds = true;

            try
            {
                Bounds = bounds;
                UpdateResizeHandlePositions();
            }
            finally
            {
                isApplyingBounds = false;
            }
        }

        /// <summary>
        /// Rebuilds the preview from the current definition.
        /// </summary>
        public void SynchronizeFromDefinition()
        {
            RefreshPreview();
            UpdateResizeHandlePositions();
        }

        /// <summary>
        /// Cancels an active interaction and restores
        /// the original display bounds.
        /// </summary>
        public void CancelInteraction()
        {
            if (!isInteracting)
            {
                return;
            }

            Rectangle originalBounds =
                interactionStartBounds;

            ReleaseInteraction();

            ApplyDisplayBounds(originalBounds);

            OnBoundsChangedByUser();
            OnInteractionCompleted();
        }

        #endregion

        #region Surface Configuration

        private void ConfigureSurface()
        {
            panelControlSurface.Dock = DockStyle.Fill;
            panelControlSurface.Margin = Padding.Empty;

            panelControlSurface.ShowBorder = false;
            panelControlSurface.ShowHeader = false;

            panelControlSurface.BackColor =
                Color.Transparent;

            // The Designer file provides a default preview.
            // Dynamic previews replace it at runtime.
            if (buttonPreview != null)
            {
                panelControlSurface.Controls.Remove(
                    buttonPreview);

                buttonPreview.Dispose();
                buttonPreview = null;
            }

            panelControlSurface.MouseDown +=
                Surface_MouseDown;

            panelControlSurface.MouseMove +=
                Surface_MouseMove;

            panelControlSurface.MouseUp +=
                Surface_MouseUp;
        }

        #endregion

        #region Preview Factory

        /// <summary>
        /// Creates a MAXForge-themed preview for the
        /// corresponding MAXScript control type.
        /// </summary>
        internal Control CreatePreviewControl(
            MAXForgeControlDefinition controlDefinition)
        {
            if (controlDefinition == null)
            {
                throw new ArgumentNullException(
                    "controlDefinition");
            }

            string type = controlDefinition.ControlType;

            if (String.IsNullOrEmpty(type))
            {
                type = String.Empty;
            }

            type = type.Trim().ToLowerInvariant();

            switch (type)
            {
                case "button":
                case "pickbutton":
                    return CreateButtonPreview(
                        controlDefinition.Text);

                case "materialbutton":
                case "mapbutton":
                    return CreateButtonPreview(controlDefinition.Text);

                case "label":
                    return CreateLabelPreview(
                        controlDefinition.Text);

                case "checkbutton":
                    MAXForgeButton toggle = (MAXForgeButton)CreateButtonPreview(controlDefinition.Text);
                    toggle.IsAccent = PreviewBoolean(controlDefinition, "checked", false);
                    return toggle;

                case "hyperlink":
                    return new LinkLabel { Text = controlDefinition.Text, AutoSize = false,
                        BackColor = Color.Transparent, LinkColor = MAXForgePalette.TextPrimary,
                        LinkBehavior = LinkBehavior.AlwaysUnderline };

                case "bitmap":
                    return CreateLabelPreview("[Bitmap: " + (PreviewString(controlDefinition.GetProperty("fileName")) == String.Empty ?
                        "runtime image" : PreviewString(controlDefinition.GetProperty("fileName"))) + "]");

                case "checkbox":
                    MAXForgeCheckBox check = (MAXForgeCheckBox)CreateCheckBoxPreview(controlDefinition.Text);
                    check.Checked = PreviewBoolean(controlDefinition, "checked", false);
                    check.BoxSize = 10; check.BoxSpacing = 3;
                    int state = PreviewInteger(controlDefinition, "triState", check.Checked ? 1 : 0);
                    check.CheckState = (CheckState)Math.Max(0, Math.Min(2, state));
                    check.AutoCheck = false;
                    return check;

                case "radiobuttons":
                    return CreateRadioArrayPreview(controlDefinition);

                case "edittext":
                    return CreateCaptionedInput(controlDefinition, "edittext");

                case "spinner":
                    return CreateCaptionedInput(controlDefinition, "spinner");

                case "slider":
                    return CreateRangeSliderPreview(controlDefinition);

                case "dropdownlist":
                    return CreateItemsPreview(controlDefinition, false, true);

                case "combobox":
                    return CreateItemsPreview(controlDefinition, true, false);

                case "listbox":
                    return CreateItemsPreview(controlDefinition, false, false);

                case "multilistbox":
                    return CreateItemsPreview(controlDefinition, false, false);

                case "groupbox":
                    return CreateGroupBoxPreview(
                        controlDefinition.Text);

                case "colorpicker":
                    return CreateCaptionedInput(controlDefinition, "colorpicker");

                case "progressbar":
                    ProgressBar progress = (ProgressBar)CreateProgressBarPreview();
                    progress.Value = Math.Max(0, Math.Min(100, PreviewInteger(controlDefinition, "value", 0)));
                    return progress;

                case "timer":
                    return CreateLabelPreview("[Timer]");

                case "dotnetcontrol":
                    return CreateLabelPreview("[.NET Control]");

                default:
                    return CreateLabelPreview(
                        "[Unknown: " + type + "]");
            }
        }

        private static Control CreateButtonPreview(
            string text)
        {
            MAXForgeButton button = new MAXForgeButton();

            button.Text = text ?? String.Empty;
            button.IsAccent = false;
            button.UseVisualStyleBackColor = false;

            return button;
        }

        private static Control CreateLabelPreview(
            string text)
        {
            Label label = new Label();

            label.Text = text ?? String.Empty;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.AutoSize = false;

            label.BackColor = Color.Transparent;

            label.ForeColor =
                MAXForgePalette.TextPrimary;

            label.Font = new Font(
                "Segoe UI",
                9.0F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            return label;
        }

        private static Control CreateCheckBoxPreview(
            string text)
        {
            MAXForgeCheckBox checkBox =
                new MAXForgeCheckBox();

            checkBox.Text = text ?? String.Empty;
            checkBox.AutoSize = false;
            checkBox.Checked = false;

            checkBox.CheckAlign =
                ContentAlignment.MiddleLeft;

            checkBox.BackColor = Color.Transparent;

            return checkBox;
        }

        private static Control CreateGroupBoxPreview(
            string text)
        {
            MAXForgeGroupBox groupBox =
                new MAXForgeGroupBox();

            groupBox.Text = String.IsNullOrEmpty(text)
                ? String.Empty
                : text;
            groupBox.BackColor = MAXForgePalette.PanelBackground;
            groupBox.BorderColor = MAXForgePalette.RolloutBorder;

            return groupBox;
        }

        private static Control CreateProgressBarPreview()
        {
            ProgressBar progressBar =
                new ProgressBar();

            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = 50;

            progressBar.Style =
                ProgressBarStyle.Continuous;

            return progressBar;
        }

        #endregion

        #region Preview Lifecycle

        private void RefreshPreview()
        {
            RemovePreview();

            if (definition == null)
            {
                return;
            }

            MAXForgeControlDefinition previewDefinition = definition;
            if (definition.PreviewText != null)
            {
                previewDefinition = definition.Clone();
                previewDefinition.Text = definition.PreviewText;
            }
            previewControl = CreateImagePreview() ?? CreatePreviewControl(previewDefinition);

            previewControl.Name = "previewControl";
            previewControl.Dock = DockStyle.Fill;
            previewControl.Margin = Padding.Empty;
            previewControl.TabStop = false;

            // Keep preview enabled so custom controls
            // paint with their normal graphite colours.
            previewControl.Enabled = true;

            RegisterPreviewMouseEvents(previewControl);

            panelControlSurface.Controls.Add(
                previewControl);

            previewControl.BringToFront();

            UpdateResizeHandlePositions();

            if (isSelected)
            {
                SetResizeHandlesVisible(true);
            }
        }

        private void RemovePreview()
        {
            if (previewControl == null)
            {
                return;
            }

            UnregisterPreviewMouseEvents(
                previewControl);

            if (previewControl.Parent != null)
            {
                previewControl.Parent.Controls.Remove(
                    previewControl);
            }

            previewControl.Dispose();
            previewControl = null;
        }

        private void RegisterPreviewMouseEvents(
            Control control)
        {
            if (control == null)
            {
                return;
            }

            control.MouseDown += Surface_MouseDown;
            control.MouseMove += Surface_MouseMove;
            control.MouseUp += Surface_MouseUp;

            foreach (Control child in control.Controls)
            {
                RegisterPreviewMouseEvents(child);
            }
        }

        private void UnregisterPreviewMouseEvents(
            Control control)
        {
            if (control == null)
            {
                return;
            }

            control.MouseDown -= Surface_MouseDown;
            control.MouseMove -= Surface_MouseMove;
            control.MouseUp -= Surface_MouseUp;

            foreach (Control child in control.Controls)
            {
                UnregisterPreviewMouseEvents(child);
            }
        }

        #endregion

        #region Resize Handles

        private void ConfigureResizeHandles()
        {
            ConfigureHandle(
                panelHandleTopLeft,
                ResizeDirection.TopLeft,
                Cursors.SizeNWSE);

            ConfigureHandle(
                panelHandleTop,
                ResizeDirection.Top,
                Cursors.SizeNS);

            ConfigureHandle(
                panelHandleTopRight,
                ResizeDirection.TopRight,
                Cursors.SizeNESW);

            ConfigureHandle(
                panelHandleLeft,
                ResizeDirection.Left,
                Cursors.SizeWE);

            ConfigureHandle(
                panelHandleRight,
                ResizeDirection.Right,
                Cursors.SizeWE);

            ConfigureHandle(
                panelHandleBottomLeft,
                ResizeDirection.BottomLeft,
                Cursors.SizeNESW);

            ConfigureHandle(
                panelHandleBottom,
                ResizeDirection.Bottom,
                Cursors.SizeNS);

            ConfigureHandle(
                panelHandleBottomRight,
                ResizeDirection.BottomRight,
                Cursors.SizeNWSE);

            SetResizeHandlesVisible(false);
        }

        private void ConfigureHandle(
            Panel handle,
            ResizeDirection direction,
            Cursor cursor)
        {
            handle.Size = new Size(
                HandleSize,
                HandleSize);

            handle.BackColor =
                MAXForgePalette.TextPrimary;

            handle.BorderStyle =
                BorderStyle.FixedSingle;

            handle.Cursor = cursor;
            handle.Tag = direction;

            handle.MouseDown += Handle_MouseDown;
            handle.MouseMove += Handle_MouseMove;
            handle.MouseUp += Handle_MouseUp;

            handle.BringToFront();
        }

        private void SetResizeHandlesVisible(
            bool visible)
        {
            panelHandleTopLeft.Visible = visible;
            panelHandleTop.Visible = visible;
            panelHandleTopRight.Visible = visible;

            panelHandleLeft.Visible = visible;
            panelHandleRight.Visible = visible;

            panelHandleBottomLeft.Visible = visible;
            panelHandleBottom.Visible = visible;
            panelHandleBottomRight.Visible = visible;

            if (visible)
            {
                UpdateResizeHandlePositions();
            }
        }

        private void UpdateResizeHandlePositions()
        {
            if (panelHandleTopLeft == null)
            {
                return;
            }

            int right = Math.Max(
                0,
                Width - HandleSize);

            int bottom = Math.Max(
                0,
                Height - HandleSize);

            int middleX = Math.Max(
                0,
                (Width - HandleSize) / 2);

            int middleY = Math.Max(
                0,
                (Height - HandleSize) / 2);

            panelHandleTopLeft.Location =
                new Point(0, 0);

            panelHandleTop.Location =
                new Point(middleX, 0);

            panelHandleTopRight.Location =
                new Point(right, 0);

            panelHandleLeft.Location =
                new Point(0, middleY);

            panelHandleRight.Location =
                new Point(right, middleY);

            panelHandleBottomLeft.Location =
                new Point(0, bottom);

            panelHandleBottom.Location =
                new Point(middleX, bottom);

            panelHandleBottomRight.Location =
                new Point(right, bottom);

            panelHandleTopLeft.BringToFront();
            panelHandleTop.BringToFront();
            panelHandleTopRight.BringToFront();

            panelHandleLeft.BringToFront();
            panelHandleRight.BringToFront();

            panelHandleBottomLeft.BringToFront();
            panelHandleBottom.BringToFront();
            panelHandleBottomRight.BringToFront();
        }

        #endregion

        #region Mouse Selection and Dragging

        private void Surface_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left ||
                definition == null)
            {
                return;
            }

            RaiseSelected();

            BeginInteraction(
                sender as Control,
                false,
                ResizeDirection.None);
        }

        private void Surface_MouseMove(
            object sender,
            MouseEventArgs e)
        {
            if (!isInteracting || isResizing)
            {
                return;
            }

            Point delta = GetMouseDelta();

            Rectangle bounds = new Rectangle(
                Math.Max(
                    0,
                    interactionStartBounds.X + delta.X),
                Math.Max(
                    0,
                    interactionStartBounds.Y + delta.Y),
                interactionStartBounds.Width,
                interactionStartBounds.Height);

            ApplyUserBounds(bounds);
        }

        private void Surface_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left &&
                isInteracting &&
                !isResizing)
            {
                EndInteraction();
            }
        }

        #endregion

        #region Mouse Resizing

        private void Handle_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left ||
                definition == null)
            {
                return;
            }

            Panel handle = sender as Panel;

            if (handle == null ||
                handle.Tag == null)
            {
                return;
            }

            RaiseSelected();

            BeginInteraction(
                handle,
                true,
                (ResizeDirection)handle.Tag);
        }

        private void Handle_MouseMove(
            object sender,
            MouseEventArgs e)
        {
            if (!isInteracting || !isResizing)
            {
                return;
            }

            Point delta = GetMouseDelta();

            Rectangle bounds = CalculateResize(
                interactionStartBounds,
                delta,
                resizeDirection);

            ApplyUserBounds(bounds);
        }

        private void Handle_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left &&
                isInteracting &&
                isResizing)
            {
                EndInteraction();
            }
        }

        #endregion

        #region Interaction Management

        private void BeginInteraction(
            Control source,
            bool resizing,
            ResizeDirection direction)
        {
            isInteracting = true;
            isResizing = resizing;
            resizeDirection = direction;

            interactionStartScreen = Cursor.Position;
            interactionStartBounds = Bounds;

            EventHandler started = InteractionStarted;
            if (started != null) started(this, EventArgs.Empty);

            interactionSource = source;

            if (interactionSource != null)
            {
                interactionSource.Capture = true;
            }
        }

        private Point GetMouseDelta()
        {
            Point current = Cursor.Position;

            return new Point(
                current.X - interactionStartScreen.X,
                current.Y - interactionStartScreen.Y);
        }

        private void ApplyUserBounds(
            Rectangle bounds)
        {
            if (isApplyingBounds ||
                Bounds == bounds)
            {
                return;
            }

            Bounds = bounds;

            UpdateResizeHandlePositions();

            OnBoundsChangedByUser();
            OnDefinitionChanged();
        }

        private void EndInteraction()
        {
            if (!isInteracting)
            {
                return;
            }

            ReleaseInteraction();

            OnInteractionCompleted();
        }

        private void ReleaseInteraction()
        {
            isInteracting = false;
            isResizing = false;
            resizeDirection = ResizeDirection.None;

            Control source = interactionSource;
            interactionSource = null;

            if (source != null && !source.IsDisposed)
            {
                source.Capture = false;
            }
        }

        #endregion

        #region Resize Calculations

        private static Rectangle CalculateResize(
            Rectangle original,
            Point delta,
            ResizeDirection direction)
        {
            int left = original.Left;
            int top = original.Top;
            int right = original.Right;
            int bottom = original.Bottom;

            bool resizeLeft =
                direction == ResizeDirection.Left ||
                direction == ResizeDirection.TopLeft ||
                direction == ResizeDirection.BottomLeft;

            bool resizeRight =
                direction == ResizeDirection.Right ||
                direction == ResizeDirection.TopRight ||
                direction == ResizeDirection.BottomRight;

            bool resizeTop =
                direction == ResizeDirection.Top ||
                direction == ResizeDirection.TopLeft ||
                direction == ResizeDirection.TopRight;

            bool resizeBottom =
                direction == ResizeDirection.Bottom ||
                direction == ResizeDirection.BottomLeft ||
                direction == ResizeDirection.BottomRight;

            if (resizeLeft)
            {
                left = Math.Max(
                    0,
                    Math.Min(
                        original.Left + delta.X,
                        original.Right - MinimumDisplaySize));
            }

            if (resizeRight)
            {
                right = Math.Max(
                    original.Left + MinimumDisplaySize,
                    original.Right + delta.X);
            }

            if (resizeTop)
            {
                top = Math.Max(
                    0,
                    Math.Min(
                        original.Top + delta.Y,
                        original.Bottom - MinimumDisplaySize));
            }

            if (resizeBottom)
            {
                bottom = Math.Max(
                    original.Top + MinimumDisplaySize,
                    original.Bottom + delta.Y);
            }

            return Rectangle.FromLTRB(
                left,
                top,
                right,
                bottom);
        }

        #endregion

        #region Event Notifications

        private void RaiseSelected()
        {
            IsSelected = true;

            EventHandler handler = Selected;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnBoundsChangedByUser()
        {
            EventHandler handler = BoundsChangedByUser;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnDefinitionChanged()
        {
            EventHandler handler = DefinitionChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnInteractionCompleted()
        {
            EventHandler handler = InteractionCompleted;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Painting and Layout

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            RepaintMovedBounds();
        }

        private void RepaintMovedBounds()
        {
            Rectangle dirty = Rectangle.Union(lastDisplayBounds, Bounds);
            lastDisplayBounds = Bounds;
            Invalidate(true);
            if (Parent != null && !Parent.IsDisposed)
            {
                // Repaint both the uncovered area and overlapping siblings, not
                // just this control's new position. Flush once per drag update.
                Parent.Invalidate(dirty, true);
                if (isInteracting) Parent.Update();
            }
        }

        private void DesignerControl_Paint(
            object sender,
            PaintEventArgs e)
        {
            if (!isSelected)
            {
                return;
            }

            using (Pen pen = new Pen(
                MAXForgePalette.SelectionBorder,
                1.0F))
            {
                pen.DashStyle = DashStyle.Dash;

                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    Math.Max(0, Width - 1),
                    Math.Max(0, Height - 1));
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RepaintMovedBounds();

            if (panelHandleTopLeft != null)
            {
                UpdateResizeHandlePositions();
            }
        }

        #endregion
    }
}
