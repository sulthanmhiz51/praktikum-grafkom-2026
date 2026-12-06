using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using TacticsBoard.Core;

namespace TacticsBoard.UI
{
    /// <summary>
    /// Main WinForms workspace for the 2D Football Tactics Board &amp; Play Animator.
    /// Layout: ~70% Left Main Pitch Canvas, ~30% Right Dark Slate Sidebar (Zoom Viewport, Tools, Playback).
    /// </summary>
    public class MainForm : Form
    {
        // Sidebar theme colors (from tactical-ui skill)
        private static readonly Color SidebarBg = Color.FromArgb(31, 31, 31);        // #1F1F1F
        private static readonly Color CardBg = Color.FromArgb(42, 42, 42);           // #2A2A2A
        private static readonly Color ButtonBg = Color.FromArgb(54, 54, 54);
        private static readonly Color ActiveButtonBg = Color.FromArgb(0, 32, 93);    // #00205D
        private static readonly Color GoldAccent = Color.FromArgb(212, 175, 55);     // #D4AF37
        private static readonly Color MutedText = Color.FromArgb(176, 184, 193);     // #B0B8C1
        private static readonly Color TurfBg = Color.FromArgb(27, 77, 62);           // #1B4D3E

        private TacticsState state;
        private PitchRenderer pitchRenderer;
        private ZoomViewportRenderer zoomRenderer;
        private PlayAnimator animator;
        private RectBounds pitchBounds;
        private bool hasInitializedPitch;

        // Timer-driven playback (30-60 FPS)
        private Timer playbackTimer;
        private Stopwatch frameStopwatch;

        // Cached fonts disposed in Dispose(bool)
        private Font headerFont;
        private Font uiFont;
        private Font smallFont;

        // Left workspace
        private CanvasPanel mainPitchCanvas;
        private Label lblStatus;

        // Right sidebar — Top (Tactical Zoom Viewport)
        private CanvasPanel zoomViewportCanvas;
        private Label lblZoomInfo;
        private Button btnResetZoom;

        // Right sidebar — Middle (Formations & Tools)
        private ComboBox cmbFormation;
        private Button btnToolDrag;
        private Button btnToolPass;
        private Button btnToolRun;
        private Button btnToolZoom;
        private Button btnMirrorTactic;
        private Button btnClearArrows;
        private CheckBox chkVisionCones;

        // Right sidebar — Bottom (Playback Controls)
        private Label lblKeyframeStatus;
        private Button btnAddKeyframe;
        private Button btnPlayPause;
        private Button btnResetPlayback;
        private Button btnClearKeyframes;
        private ComboBox cmbSpeed;

        // Mouse interaction state
        private bool isDraggingToken;
        private bool isRotatingPlayer;
        private bool isDrawingArrow;
        private bool isDraggingZoom;
        private double dragOffsetX;
        private double dragOffsetY;
        private Point2D arrowDragStart;
        private Point2D zoomDragStart;

        public MainForm()
        {
            this.state = new TacticsState();
            this.pitchRenderer = new PitchRenderer();
            this.zoomRenderer = new ZoomViewportRenderer();
            this.animator = new PlayAnimator();
            this.frameStopwatch = new Stopwatch();
            this.playbackTimer = new Timer();
            this.playbackTimer.Interval = 16; // ~60 FPS
            this.playbackTimer.Tick += new EventHandler(OnPlaybackTick);

            this.headerFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.uiFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            this.smallFont = new Font("Segoe UI", 8f, FontStyle.Regular);

            InitializeComponents();
            InitializePitchAndSquad();
        }

        private void InitializeComponents()
        {
            this.Text = "2D Football Tactics Board & Play Animator — Grafika Komputer";
            this.ClientSize = new Size(1260, 748);
            this.MinimumSize = new Size(1060, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SidebarBg;
            this.ForeColor = Color.White;

            // === LEFT COLUMN (~70%): MAIN PITCH + STATUS BAR ===
            Panel leftHost = new Panel();
            leftHost.Dock = DockStyle.Fill;
            leftHost.BackColor = SidebarBg;

            this.mainPitchCanvas = new CanvasPanel();
            this.mainPitchCanvas.Dock = DockStyle.Fill;
            this.mainPitchCanvas.BackColor = TurfBg;
            this.mainPitchCanvas.Paint += new PaintEventHandler(OnMainPitchPaint);
            this.mainPitchCanvas.Resize += new EventHandler(OnMainPitchResize);
            this.mainPitchCanvas.MouseDown += new MouseEventHandler(OnMainPitchMouseDown);
            this.mainPitchCanvas.MouseMove += new MouseEventHandler(OnMainPitchMouseMove);
            this.mainPitchCanvas.MouseUp += new MouseEventHandler(OnMainPitchMouseUp);

            this.lblStatus = new Label();
            this.lblStatus.Dock = DockStyle.Bottom;
            this.lblStatus.Height = 26;
            this.lblStatus.BackColor = Color.FromArgb(24, 24, 24);
            this.lblStatus.ForeColor = MutedText;
            this.lblStatus.Font = this.smallFont;
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.lblStatus.Padding = new Padding(10, 0, 10, 0);
            this.lblStatus.Text = "Mode: Drag Player | Left-drag: move token | Right-drag player: rotate vision cone.";

            leftHost.Controls.Add(this.mainPitchCanvas);
            leftHost.Controls.Add(this.lblStatus);

            // === RIGHT COLUMN (~30%): SIDEBAR ===
            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Right;
            sidebar.Width = 360;
            sidebar.BackColor = SidebarBg;
            sidebar.Padding = new Padding(12);

            BuildZoomCard(sidebar, 12);
            BuildToolsCard(sidebar, 282);
            BuildPlaybackCard(sidebar, 552);

            // Add Fill control first, Dock.Right second so docking order reserves right column cleanly
            this.Controls.Add(leftHost);
            this.Controls.Add(sidebar);

            UpdateToolButtonStyles();
            UpdatePlaybackStatusLabel();
        }

        private void BuildZoomCard(Panel sidebar, int topY)
        {
            Panel card = CreateCard(sidebar, topY, 260);
            AddCardHeader(card, "TACTICAL ZOOM VIEWPORT");

            this.zoomViewportCanvas = new CanvasPanel();
            this.zoomViewportCanvas.SetBounds(12, 34, 312, 188);
            this.zoomViewportCanvas.BackColor = TurfBg;
            this.zoomViewportCanvas.BorderStyle = BorderStyle.FixedSingle;
            this.zoomViewportCanvas.Paint += new PaintEventHandler(OnZoomViewportPaint);
            card.Controls.Add(this.zoomViewportCanvas);

            this.lblZoomInfo = new Label();
            this.lblZoomInfo.SetBounds(12, 229, 224, 22);
            this.lblZoomInfo.ForeColor = MutedText;
            this.lblZoomInfo.Font = this.smallFont;
            this.lblZoomInfo.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(this.lblZoomInfo);

            this.btnResetZoom = CreateSidebarButton(card, "Reset Zoom", 240, 226, 84, 26);
            this.btnResetZoom.Font = this.smallFont;
            this.btnResetZoom.Click += new EventHandler(OnResetZoomClick);
        }

        private void BuildToolsCard(Panel sidebar, int topY)
        {
            Panel card = CreateCard(sidebar, topY, 260);
            AddCardHeader(card, "FORMATIONS & TACTICAL TOOLS");

            Label lblForm = new Label();
            lblForm.Text = "Formation:";
            lblForm.ForeColor = MutedText;
            lblForm.Font = this.uiFont;
            lblForm.AutoSize = true;
            lblForm.Location = new Point(12, 38);
            card.Controls.Add(lblForm);

            this.cmbFormation = new ComboBox();
            this.cmbFormation.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFormation.Items.AddRange(new object[] { "4-3-3", "4-4-2", "3-5-2" });
            this.cmbFormation.SelectedIndex = 0;
            this.cmbFormation.Font = this.uiFont;
            this.cmbFormation.BackColor = ButtonBg;
            this.cmbFormation.ForeColor = Color.White;
            this.cmbFormation.FlatStyle = FlatStyle.Flat;
            this.cmbFormation.SetBounds(92, 34, 232, 24);
            this.cmbFormation.SelectedIndexChanged += new EventHandler(OnFormationChanged);
            card.Controls.Add(this.cmbFormation);

            this.btnToolDrag = CreateSidebarButton(card, "Drag Player", 12, 68, 152, 32);
            this.btnToolDrag.Click += new EventHandler(OnSelectToolDrag);

            this.btnToolPass = CreateSidebarButton(card, "Draw Pass (Solid)", 172, 68, 152, 32);
            this.btnToolPass.Click += new EventHandler(OnSelectToolPass);

            this.btnToolRun = CreateSidebarButton(card, "Draw Run (Dashed)", 12, 108, 152, 32);
            this.btnToolRun.Click += new EventHandler(OnSelectToolRun);

            this.btnToolZoom = CreateSidebarButton(card, "Set Zoom Window", 172, 108, 152, 32);
            this.btnToolZoom.Click += new EventHandler(OnSelectToolZoom);

            this.btnMirrorTactic = CreateSidebarButton(card, "Mirror Tactic", 12, 152, 152, 32);
            this.btnMirrorTactic.Click += new EventHandler(OnMirrorTacticClick);

            this.btnClearArrows = CreateSidebarButton(card, "Clear Arrows", 172, 152, 152, 32);
            this.btnClearArrows.Click += new EventHandler(OnClearArrowsClick);

            this.chkVisionCones = new CheckBox();
            this.chkVisionCones.Text = "Show Vision Cones (right-drag player to rotate)";
            this.chkVisionCones.Checked = true;
            this.chkVisionCones.ForeColor = Color.White;
            this.chkVisionCones.Font = this.smallFont;
            this.chkVisionCones.AutoSize = true;
            this.chkVisionCones.Location = new Point(12, 194);
            this.chkVisionCones.CheckedChanged += new EventHandler(OnVisionConesChanged);
            card.Controls.Add(this.chkVisionCones);

            Label lblLegend = new Label();
            lblLegend.SetBounds(12, 224, 312, 22);
            lblLegend.ForeColor = MutedText;
            lblLegend.Font = this.smallFont;
            lblLegend.Text = "Pass: Gold Solid  |  Run: Cyan Dashed  |  Home: Navy / Away: Red";
            card.Controls.Add(lblLegend);
        }

        private void BuildPlaybackCard(Panel sidebar, int topY)
        {
            Panel card = CreateCard(sidebar, topY, 182);
            AddCardHeader(card, "PLAYBACK CONTROLS");

            this.lblKeyframeStatus = new Label();
            this.lblKeyframeStatus.SetBounds(12, 34, 312, 20);
            this.lblKeyframeStatus.ForeColor = MutedText;
            this.lblKeyframeStatus.Font = this.smallFont;
            card.Controls.Add(this.lblKeyframeStatus);

            this.btnAddKeyframe = CreateSidebarButton(card, "+ Add Keyframe", 12, 60, 152, 32);
            this.btnAddKeyframe.Click += new EventHandler(OnAddKeyframeClick);

            this.btnPlayPause = CreateSidebarButton(card, "Play", 172, 60, 152, 32);
            this.btnPlayPause.Click += new EventHandler(OnPlayPauseClick);

            this.btnResetPlayback = CreateSidebarButton(card, "Reset", 12, 100, 152, 30);
            this.btnResetPlayback.Click += new EventHandler(OnResetPlaybackClick);

            this.btnClearKeyframes = CreateSidebarButton(card, "Clear Keyframes", 172, 100, 152, 30);
            this.btnClearKeyframes.Click += new EventHandler(OnClearKeyframesClick);

            Label lblSpeed = new Label();
            lblSpeed.Text = "Playback Speed:";
            lblSpeed.ForeColor = MutedText;
            lblSpeed.Font = this.uiFont;
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(12, 144);
            card.Controls.Add(lblSpeed);

            this.cmbSpeed = new ComboBox();
            this.cmbSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSpeed.Items.AddRange(new object[] { "0.5x", "1.0x", "1.5x", "2.0x" });
            this.cmbSpeed.SelectedIndex = 1;
            this.cmbSpeed.Font = this.uiFont;
            this.cmbSpeed.BackColor = ButtonBg;
            this.cmbSpeed.ForeColor = Color.White;
            this.cmbSpeed.FlatStyle = FlatStyle.Flat;
            this.cmbSpeed.SetBounds(128, 140, 196, 24);
            this.cmbSpeed.SelectedIndexChanged += new EventHandler(OnSpeedChanged);
            card.Controls.Add(this.cmbSpeed);
        }

        private Panel CreateCard(Panel sidebar, int topY, int height)
        {
            Panel card = new Panel();
            card.SetBounds(12, topY, 336, height);
            card.BackColor = CardBg;
            card.BorderStyle = BorderStyle.FixedSingle;
            sidebar.Controls.Add(card);
            return card;
        }

        private void AddCardHeader(Panel card, string title)
        {
            Label lbl = new Label();
            lbl.Text = title;
            lbl.Font = this.headerFont;
            lbl.ForeColor = GoldAccent;
            lbl.AutoSize = true;
            lbl.Location = new Point(12, 10);
            card.Controls.Add(lbl);
        }

        private Button CreateSidebarButton(Panel parent, string text, int x, int y, int w, int h)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = this.uiFont;
            btn.BackColor = ButtonBg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(78, 78, 78);
            btn.FlatAppearance.BorderSize = 1;
            btn.SetBounds(x, y, w, h);
            parent.Controls.Add(btn);
            return btn;
        }

        private void InitializePitchAndSquad()
        {
            Size initialSize = this.mainPitchCanvas.ClientSize;
            if (initialSize.Width < 100 || initialSize.Height < 100)
            {
                initialSize = new Size(900, 722);
            }
            this.pitchBounds = PitchRenderer.ComputePitchBounds(initialSize);
            FormationPresets.ApplyFormation(this.state, "4-3-3", this.pitchBounds);
            this.state.ResetDefaultZoomWindow(this.pitchBounds);
            this.hasInitializedPitch = true;
            UpdateZoomInfoLabel();
        }

        private void InvalidateAllCanvases()
        {
            this.mainPitchCanvas.Invalidate();
            this.zoomViewportCanvas.Invalidate();
        }

        private void UpdateZoomInfoLabel()
        {
            if (this.state.HasZoomWindow)
            {
                RectBounds z = this.state.ZoomWindow;
                this.lblZoomInfo.Text = string.Format(
                    "Zoom: ({0:0},{1:0}) -> ({2:0},{3:0})",
                    z.XMin,
                    z.YMin,
                    z.XMax,
                    z.YMax);
            }
            else
            {
                this.lblZoomInfo.Text = "Zoom: None";
            }
        }

        private void UpdateToolButtonStyles()
        {
            SetButtonHighlight(this.btnToolDrag, this.state.ActiveTool == TacticalTool.DragPlayer);
            SetButtonHighlight(this.btnToolPass, this.state.ActiveTool == TacticalTool.DrawPass);
            SetButtonHighlight(this.btnToolRun, this.state.ActiveTool == TacticalTool.DrawRun);
            SetButtonHighlight(this.btnToolZoom, this.state.ActiveTool == TacticalTool.SetZoomWindow);
        }

        private static void SetButtonHighlight(Button btn, bool active)
        {
            btn.BackColor = active ? ActiveButtonBg : ButtonBg;
            btn.ForeColor = active ? GoldAccent : Color.White;
            btn.FlatAppearance.BorderColor = active ? GoldAccent : Color.FromArgb(78, 78, 78);
        }

        private void UpdatePlaybackStatusLabel()
        {
            string playState = this.animator.IsPlaying ? "Playing" : "Idle";
            if (this.animator.KeyframeCount == 0)
            {
                this.lblKeyframeStatus.Text = "Keyframes: 0  |  Move tokens & click + Add Keyframe";
            }
            else
            {
                this.lblKeyframeStatus.Text = string.Format(
                    "Keyframes: {0}  |  Step: {1:0.0}/{2}  |  {3}",
                    this.animator.KeyframeCount,
                    this.animator.CurrentTime + 1.0,
                    this.animator.KeyframeCount,
                    playState);
            }
            this.btnPlayPause.Text = this.animator.IsPlaying ? "Pause" : "Play";
            SetButtonHighlight(this.btnPlayPause, this.animator.IsPlaying);
        }

        private void StopPlayback()
        {
            this.playbackTimer.Stop();
            this.frameStopwatch.Stop();
            this.animator.Pause();
            UpdatePlaybackStatusLabel();
        }

        // === SIDEBAR EVENTS ===

        private void OnResetZoomClick(object sender, EventArgs e)
        {
            this.state.ResetDefaultZoomWindow(this.pitchBounds);
            UpdateZoomInfoLabel();
            this.lblStatus.Text = "Tactical Zoom Window reset to midfield center.";
            InvalidateAllCanvases();
        }

        private void OnFormationChanged(object sender, EventArgs e)
        {
            if (!this.hasInitializedPitch || this.cmbFormation.SelectedItem == null)
            {
                return;
            }
            StopPlayback();
            string formation = this.cmbFormation.SelectedItem.ToString();
            FormationPresets.ApplyFormation(this.state, formation, this.pitchBounds);
            this.state.Arrows.Clear();
            this.animator.ClearKeyframes();
            UpdatePlaybackStatusLabel();
            this.lblStatus.Text = string.Format("Formation applied: {0} (squads reset).", formation);
            InvalidateAllCanvases();
        }

        private void OnSelectToolDrag(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.DragPlayer;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Drag Player | Left-drag: move token | Right-drag player: rotate vision cone.";
        }

        private void OnSelectToolPass(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.DrawPass;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Draw Pass | Click and drag on the pitch to draw a solid gold pass arrow.";
        }

        private void OnSelectToolRun(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.DrawRun;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Draw Run | Click and drag on the pitch to draw a dashed cyan run arrow.";
        }

        private void OnSelectToolZoom(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.SetZoomWindow;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Set Zoom Window | Click and drag a rectangle on the pitch to magnify in the sidebar viewport.";
        }

        private void OnVisionConesChanged(object sender, EventArgs e)
        {
            this.state.ShowVisionCones = this.chkVisionCones.Checked;
            InvalidateAllCanvases();
        }

        private void OnMirrorTacticClick(object sender, EventArgs e)
        {
            StopPlayback();
            double pitchCenterX = this.pitchBounds.XMin + (this.pitchBounds.Width * 0.5);
            this.state.MirrorHorizontally(pitchCenterX);
            this.animator.MirrorAllKeyframes(pitchCenterX);
            this.lblStatus.Text = string.Format(
                "Tactic mirrored across pitch center axis x = {0:0.#} (3x3 Homogeneous Reflection).",
                pitchCenterX);
            InvalidateAllCanvases();
        }

        private void OnClearArrowsClick(object sender, EventArgs e)
        {
            this.state.Arrows.Clear();
            this.state.HasPreviewArrow = false;
            this.state.PreviewArrow = null;
            this.lblStatus.Text = "All tactical pass/run arrows cleared.";
            InvalidateAllCanvases();
        }

        // === PLAYBACK EVENTS ===

        private void OnAddKeyframeClick(object sender, EventArgs e)
        {
            StopPlayback();
            this.animator.AddKeyframe(this.state);
            UpdatePlaybackStatusLabel();
            this.lblStatus.Text = string.Format(
                "Keyframe #{0} recorded. Move players/ball and add another keyframe, then click Play.",
                this.animator.KeyframeCount);
        }

        private void OnPlayPauseClick(object sender, EventArgs e)
        {
            if (this.animator.IsPlaying)
            {
                StopPlayback();
                this.lblStatus.Text = "Playback paused.";
                return;
            }

            if (this.animator.KeyframeCount < 2)
            {
                this.lblStatus.Text = "Record at least 2 keyframes (+ Add Keyframe) before starting playback.";
                return;
            }

            if (this.animator.Start())
            {
                this.frameStopwatch.Reset();
                this.frameStopwatch.Start();
                this.playbackTimer.Start();
                UpdatePlaybackStatusLabel();
                this.lblStatus.Text = "Playing tactical sequence (Main Pitch + Zoom Viewport live)...";
            }
        }

        private void OnResetPlaybackClick(object sender, EventArgs e)
        {
            StopPlayback();
            this.animator.ResetToFirst(this.state);
            UpdatePlaybackStatusLabel();
            this.lblStatus.Text = "Playback reset to Keyframe 1.";
            InvalidateAllCanvases();
        }

        private void OnClearKeyframesClick(object sender, EventArgs e)
        {
            StopPlayback();
            this.animator.ClearKeyframes();
            UpdatePlaybackStatusLabel();
            this.lblStatus.Text = "All keyframes cleared.";
        }

        private void OnSpeedChanged(object sender, EventArgs e)
        {
            if (this.cmbSpeed.SelectedItem == null)
            {
                return;
            }
            string selected = this.cmbSpeed.SelectedItem.ToString();
            if (selected == "0.5x")
            {
                this.animator.SpeedMultiplier = 0.5;
            }
            else if (selected == "1.5x")
            {
                this.animator.SpeedMultiplier = 1.5;
            }
            else if (selected == "2.0x")
            {
                this.animator.SpeedMultiplier = 2.0;
            }
            else
            {
                this.animator.SpeedMultiplier = 1.0;
            }
        }

        private void OnPlaybackTick(object sender, EventArgs e)
        {
            double dt = this.frameStopwatch.Elapsed.TotalSeconds;
            this.frameStopwatch.Reset();
            this.frameStopwatch.Start();

            if (dt > 0.1)
            {
                dt = 0.1;
            }

            bool stillPlaying = this.animator.Step(dt, this.state);
            if (!stillPlaying)
            {
                this.playbackTimer.Stop();
                this.frameStopwatch.Stop();
                this.lblStatus.Text = "Playback finished.";
            }

            UpdatePlaybackStatusLabel();
            InvalidateAllCanvases();
        }

        // === MAIN PITCH & ZOOM VIEWPORT PAINT, RESIZE & INTERACTION ===

        private void OnMainPitchResize(object sender, EventArgs e)
        {
            Size sz = this.mainPitchCanvas.ClientSize;
            if (sz.Width < 100 || sz.Height < 100)
            {
                return;
            }

            RectBounds newBounds = PitchRenderer.ComputePitchBounds(sz);
            if (this.hasInitializedPitch && this.pitchBounds.Width > 0 && this.pitchBounds.Height > 0)
            {
                for (int i = 0; i < this.state.Players.Count; i++)
                {
                    this.state.Players[i].Position = ViewportMapper.MapPoint(
                        this.state.Players[i].Position,
                        this.pitchBounds,
                        newBounds);
                }
                this.state.Ball.Position = ViewportMapper.MapPoint(
                    this.state.Ball.Position,
                    this.pitchBounds,
                    newBounds);
                for (int i = 0; i < this.state.Arrows.Count; i++)
                {
                    this.state.Arrows[i].Segment = ViewportMapper.MapSegment(
                        this.state.Arrows[i].Segment,
                        this.pitchBounds,
                        newBounds);
                }
                if (this.state.HasZoomWindow)
                {
                    Point2D zMin = ViewportMapper.MapPoint(
                        new Point2D(this.state.ZoomWindow.XMin, this.state.ZoomWindow.YMin),
                        this.pitchBounds,
                        newBounds);
                    Point2D zMax = ViewportMapper.MapPoint(
                        new Point2D(this.state.ZoomWindow.XMax, this.state.ZoomWindow.YMax),
                        this.pitchBounds,
                        newBounds);
                    this.state.ZoomWindow = new RectBounds(zMin.X, zMin.Y, zMax.X, zMax.Y);
                    UpdateZoomInfoLabel();
                }
                this.animator.RemapAllKeyframes(this.pitchBounds, newBounds);
            }

            this.pitchBounds = newBounds;
            InvalidateAllCanvases();
        }

        private void OnMainPitchPaint(object sender, PaintEventArgs e)
        {
            this.pitchRenderer.Render(e.Graphics, this.mainPitchCanvas.ClientSize, this.pitchBounds, this.state);
        }

        private void OnZoomViewportPaint(object sender, PaintEventArgs e)
        {
            this.zoomRenderer.Render(e.Graphics, this.zoomViewportCanvas.ClientSize, this.pitchBounds, this.state);
        }

        private void OnMainPitchMouseDown(object sender, MouseEventArgs e)
        {
            Point2D clickPt = new Point2D(e.X, e.Y);

            if (this.animator.IsPlaying)
            {
                StopPlayback();
            }

            // Right-click on any player rotates their vision cone / facing angle
            if (e.Button == MouseButtons.Right && this.state.ActiveTool == TacticalTool.DragPlayer)
            {
                int hitRight = this.state.HitTestPlayer(clickPt);
                if (hitRight >= 0)
                {
                    this.state.SelectedPlayerIndex = hitRight;
                    this.state.IsBallSelected = false;
                    this.isRotatingPlayer = true;
                    InvalidateAllCanvases();
                }
                return;
            }

            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            if (this.state.ActiveTool == TacticalTool.DragPlayer)
            {
                this.state.SelectedPlayerIndex = -1;
                this.state.IsBallSelected = false;
                this.isDraggingToken = false;

                if (this.state.HitTestBall(clickPt))
                {
                    this.state.IsBallSelected = true;
                    this.isDraggingToken = true;
                    this.dragOffsetX = this.state.Ball.Position.X - clickPt.X;
                    this.dragOffsetY = this.state.Ball.Position.Y - clickPt.Y;
                    InvalidateAllCanvases();
                    return;
                }

                int hitIndex = this.state.HitTestPlayer(clickPt);
                if (hitIndex >= 0)
                {
                    this.state.SelectedPlayerIndex = hitIndex;
                    this.isDraggingToken = true;
                    this.dragOffsetX = this.state.Players[hitIndex].Position.X - clickPt.X;
                    this.dragOffsetY = this.state.Players[hitIndex].Position.Y - clickPt.Y;
                    InvalidateAllCanvases();
                }
            }
            else if (this.state.ActiveTool == TacticalTool.DrawPass || this.state.ActiveTool == TacticalTool.DrawRun)
            {
                double sx = Clamp(e.X, this.pitchBounds.XMin, this.pitchBounds.XMax);
                double sy = Clamp(e.Y, this.pitchBounds.YMin, this.pitchBounds.YMax);
                this.arrowDragStart = new Point2D(sx, sy);
                this.isDrawingArrow = true;
                bool isPass = (this.state.ActiveTool == TacticalTool.DrawPass);
                this.state.PreviewArrow = new TacticalArrow(new Segment2D(this.arrowDragStart, this.arrowDragStart), isPass);
                this.state.HasPreviewArrow = true;
            }
            else if (this.state.ActiveTool == TacticalTool.SetZoomWindow)
            {
                double zx = Clamp(e.X, 0.0, this.mainPitchCanvas.ClientSize.Width - 1.0);
                double zy = Clamp(e.Y, 0.0, this.mainPitchCanvas.ClientSize.Height - 1.0);
                this.zoomDragStart = new Point2D(zx, zy);
                this.isDraggingZoom = true;
                this.state.PreviewZoomWindow = new RectBounds(zx, zy, zx, zy);
                this.state.HasPreviewZoomWindow = true;
            }
        }

        private void OnMainPitchMouseMove(object sender, MouseEventArgs e)
        {
            if (this.isRotatingPlayer && this.state.SelectedPlayerIndex >= 0 && this.state.SelectedPlayerIndex < this.state.Players.Count)
            {
                PlayerToken p = this.state.Players[this.state.SelectedPlayerIndex];
                double dx = e.X - p.Position.X;
                double dy = e.Y - p.Position.Y;
                if (((dx * dx) + (dy * dy)) > 4.0)
                {
                    p.FacingAngleDeg = TacticsState.NormalizeAngleDeg(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                    InvalidateAllCanvases();
                }
            }
            else if (this.isDraggingToken)
            {
                double nx = Clamp(e.X + this.dragOffsetX, this.pitchBounds.XMin, this.pitchBounds.XMax);
                double ny = Clamp(e.Y + this.dragOffsetY, this.pitchBounds.YMin, this.pitchBounds.YMax);

                if (this.state.IsBallSelected)
                {
                    this.state.Ball.Position = new Point2D(nx, ny);
                }
                else if (this.state.SelectedPlayerIndex >= 0 && this.state.SelectedPlayerIndex < this.state.Players.Count)
                {
                    this.state.Players[this.state.SelectedPlayerIndex].Position = new Point2D(nx, ny);
                }

                InvalidateAllCanvases();
            }
            else if (this.isDrawingArrow && this.state.PreviewArrow != null)
            {
                double ex = Clamp(e.X, this.pitchBounds.XMin, this.pitchBounds.XMax);
                double ey = Clamp(e.Y, this.pitchBounds.YMin, this.pitchBounds.YMax);
                this.state.PreviewArrow.Segment = new Segment2D(this.arrowDragStart, new Point2D(ex, ey));
                InvalidateAllCanvases();
            }
            else if (this.isDraggingZoom)
            {
                double ex = Clamp(e.X, 0.0, this.mainPitchCanvas.ClientSize.Width - 1.0);
                double ey = Clamp(e.Y, 0.0, this.mainPitchCanvas.ClientSize.Height - 1.0);
                this.state.PreviewZoomWindow = new RectBounds(this.zoomDragStart.X, this.zoomDragStart.Y, ex, ey);
                this.mainPitchCanvas.Invalidate();
            }

            this.lblStatus.Text = string.Format(
                "Mode: {0}  |  Cursor: ({1}, {2})  |  Arrows: {3}  |  Keyframes: {4}",
                this.state.ActiveTool.ToString(),
                e.X,
                e.Y,
                this.state.Arrows.Count,
                this.animator.KeyframeCount);
        }

        private void OnMainPitchMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && this.isRotatingPlayer)
            {
                this.isRotatingPlayer = false;
                return;
            }

            if (e.Button == MouseButtons.Left && this.isDraggingToken)
            {
                this.isDraggingToken = false;
            }
            else if (e.Button == MouseButtons.Left && this.isDrawingArrow)
            {
                this.isDrawingArrow = false;
                if (this.state.PreviewArrow != null)
                {
                    Segment2D seg = this.state.PreviewArrow.Segment;
                    double dx = seg.End.X - seg.Start.X;
                    double dy = seg.End.Y - seg.Start.Y;
                    if (((dx * dx) + (dy * dy)) >= 64.0)
                    {
                        this.state.Arrows.Add(this.state.PreviewArrow.Clone());
                    }
                }
                this.state.HasPreviewArrow = false;
                this.state.PreviewArrow = null;
                InvalidateAllCanvases();
            }
            else if (e.Button == MouseButtons.Left && this.isDraggingZoom)
            {
                this.isDraggingZoom = false;
                RectBounds candidate = this.state.PreviewZoomWindow;
                this.state.HasPreviewZoomWindow = false;

                if (candidate.Width >= 24.0 && candidate.Height >= 24.0)
                {
                    this.state.ZoomWindow = candidate;
                    this.state.HasZoomWindow = true;
                    UpdateZoomInfoLabel();
                    this.lblStatus.Text = string.Format(
                        "Zoom Window updated: ({0:0},{1:0}) -> ({2:0},{3:0})",
                        candidate.XMin,
                        candidate.YMin,
                        candidate.XMax,
                        candidate.YMax);
                }
                else
                {
                    this.lblStatus.Text = "Zoom Window must be at least 24x24 pixels.";
                }

                InvalidateAllCanvases();
            }
        }

        private static double Clamp(double val, double min, double max)
        {
            if (val < min)
            {
                return min;
            }
            if (val > max)
            {
                return max;
            }
            return val;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.playbackTimer != null)
                {
                    this.playbackTimer.Stop();
                    this.playbackTimer.Dispose();
                    this.playbackTimer = null;
                }
                if (this.pitchRenderer != null)
                {
                    this.pitchRenderer.Dispose();
                    this.pitchRenderer = null;
                }
                if (this.zoomRenderer != null)
                {
                    this.zoomRenderer.Dispose();
                    this.zoomRenderer = null;
                }
                if (this.headerFont != null)
                {
                    this.headerFont.Dispose();
                    this.headerFont = null;
                }
                if (this.uiFont != null)
                {
                    this.uiFont.Dispose();
                    this.uiFont = null;
                }
                if (this.smallFont != null)
                {
                    this.smallFont.Dispose();
                    this.smallFont = null;
                }
            }
            base.Dispose(disposing);
        }
    }
}
