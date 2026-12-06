using System;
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
        private RectBounds pitchBounds;
        private bool hasInitializedPitch;

        // Cached fonts disposed in Dispose(bool)
        private Font headerFont;
        private Font uiFont;
        private Font smallFont;

        // Left workspace
        private CanvasPanel mainPitchCanvas;
        private Label lblStatus;

        // Right sidebar — Top (Zoom Viewport container)
        private CanvasPanel zoomViewportCanvas;
        private Label lblZoomInfo;

        // Right sidebar — Middle (Formations & Tools)
        private ComboBox cmbFormation;
        private Button btnToolDrag;
        private Button btnToolPass;
        private Button btnToolRun;
        private Button btnToolZoom;
        private Button btnMirrorTactic;
        private Button btnClearArrows;

        // Right sidebar — Bottom (Playback Controls)
        private Label lblKeyframeStatus;
        private Button btnAddKeyframe;
        private Button btnPlayPause;
        private Button btnResetPlayback;
        private ComboBox cmbSpeed;

        // Drag state
        private bool isDraggingToken;
        private double dragOffsetX;
        private double dragOffsetY;

        public MainForm()
        {
            this.state = new TacticsState();
            this.pitchRenderer = new PitchRenderer();
            this.headerFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.uiFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            this.smallFont = new Font("Segoe UI", 8f, FontStyle.Regular);

            InitializeComponents();
            InitializePitchAndSquad();
        }

        private void InitializeComponents()
        {
            this.Text = "2D Football Tactics Board & Play Animator — Grafika Komputer";
            this.ClientSize = new Size(1260, 740);
            this.MinimumSize = new Size(1060, 660);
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
            this.lblStatus.Text = "Mode: Drag Player | Drag any player token or the ball to reposition.";

            leftHost.Controls.Add(this.mainPitchCanvas);
            leftHost.Controls.Add(this.lblStatus);

            // === RIGHT COLUMN (~30%): SIDEBAR ===
            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Right;
            sidebar.Width = 360;
            sidebar.BackColor = SidebarBg;
            sidebar.Padding = new Padding(12);

            BuildZoomCard(sidebar, 12);
            BuildToolsCard(sidebar, 286);
            BuildPlaybackCard(sidebar, 536);

            // Add Fill control first, Dock.Right second so docking order reserves right column cleanly
            this.Controls.Add(leftHost);
            this.Controls.Add(sidebar);

            UpdateToolButtonStyles();
        }

        private void BuildZoomCard(Panel sidebar, int topY)
        {
            Panel card = CreateCard(sidebar, topY, 262);
            AddCardHeader(card, "TACTICAL ZOOM VIEWPORT");

            this.zoomViewportCanvas = new CanvasPanel();
            this.zoomViewportCanvas.SetBounds(12, 34, 312, 192);
            this.zoomViewportCanvas.BackColor = TurfBg;
            this.zoomViewportCanvas.BorderStyle = BorderStyle.FixedSingle;
            this.zoomViewportCanvas.Paint += new PaintEventHandler(OnZoomViewportPaint);
            card.Controls.Add(this.zoomViewportCanvas);

            this.lblZoomInfo = new Label();
            this.lblZoomInfo.SetBounds(12, 232, 312, 20);
            this.lblZoomInfo.ForeColor = MutedText;
            this.lblZoomInfo.Font = this.smallFont;
            this.lblZoomInfo.Text = "Zoom Window: Ready for Task 04 (Cohen-Sutherland)";
            card.Controls.Add(this.lblZoomInfo);
        }

        private void BuildToolsCard(Panel sidebar, int topY)
        {
            Panel card = CreateCard(sidebar, topY, 238);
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

            this.btnToolDrag = CreateSidebarButton(card, "Drag Player", 12, 72, 152, 34);
            this.btnToolDrag.Click += new EventHandler(OnSelectToolDrag);

            this.btnToolPass = CreateSidebarButton(card, "Draw Pass", 172, 72, 152, 34);
            this.btnToolPass.Click += new EventHandler(OnSelectToolPass);

            this.btnToolRun = CreateSidebarButton(card, "Draw Run", 12, 114, 152, 34);
            this.btnToolRun.Click += new EventHandler(OnSelectToolRun);

            this.btnToolZoom = CreateSidebarButton(card, "Set Zoom Window", 172, 114, 152, 34);
            this.btnToolZoom.Click += new EventHandler(OnSelectToolZoom);

            this.btnMirrorTactic = CreateSidebarButton(card, "Mirror Tactic", 12, 162, 152, 34);
            this.btnMirrorTactic.Click += new EventHandler(OnMirrorTacticClick);

            this.btnClearArrows = CreateSidebarButton(card, "Clear Arrows", 172, 162, 152, 34);
            this.btnClearArrows.Click += new EventHandler(OnClearArrowsClick);

            Label lblLegend = new Label();
            lblLegend.SetBounds(12, 206, 312, 20);
            lblLegend.ForeColor = MutedText;
            lblLegend.Font = this.smallFont;
            lblLegend.Text = "Home: Navy/Gold (1-11)  |  Away: Red/Amber (1-11)";
            card.Controls.Add(lblLegend);
        }

        private void BuildPlaybackCard(Panel sidebar, int topY)
        {
            Panel card = CreateCard(sidebar, topY, 168);
            AddCardHeader(card, "PLAYBACK CONTROLS");

            this.lblKeyframeStatus = new Label();
            this.lblKeyframeStatus.SetBounds(12, 36, 312, 20);
            this.lblKeyframeStatus.ForeColor = MutedText;
            this.lblKeyframeStatus.Font = this.smallFont;
            this.lblKeyframeStatus.Text = "Keyframes: 0  |  Idle (Playback enabled in Task 03)";
            card.Controls.Add(this.lblKeyframeStatus);

            this.btnAddKeyframe = CreateSidebarButton(card, "+ Add Keyframe", 12, 64, 152, 32);
            this.btnPlayPause = CreateSidebarButton(card, "Play / Pause", 172, 64, 152, 32);
            this.btnResetPlayback = CreateSidebarButton(card, "Reset", 12, 106, 110, 32);

            Label lblSpeed = new Label();
            lblSpeed.Text = "Speed:";
            lblSpeed.ForeColor = MutedText;
            lblSpeed.Font = this.uiFont;
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(142, 113);
            card.Controls.Add(lblSpeed);

            this.cmbSpeed = new ComboBox();
            this.cmbSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSpeed.Items.AddRange(new object[] { "0.5x", "1.0x", "1.5x", "2.0x" });
            this.cmbSpeed.SelectedIndex = 1;
            this.cmbSpeed.Font = this.uiFont;
            this.cmbSpeed.BackColor = ButtonBg;
            this.cmbSpeed.ForeColor = Color.White;
            this.cmbSpeed.FlatStyle = FlatStyle.Flat;
            this.cmbSpeed.SetBounds(196, 110, 128, 24);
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
                initialSize = new Size(900, 714);
            }
            this.pitchBounds = PitchRenderer.ComputePitchBounds(initialSize);
            FormationPresets.ApplyFormation(this.state, "4-3-3", this.pitchBounds);
            this.hasInitializedPitch = true;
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

        // === SIDEBAR EVENTS ===

        private void OnFormationChanged(object sender, EventArgs e)
        {
            if (!this.hasInitializedPitch || this.cmbFormation.SelectedItem == null)
            {
                return;
            }
            string formation = this.cmbFormation.SelectedItem.ToString();
            FormationPresets.ApplyFormation(this.state, formation, this.pitchBounds);
            this.lblStatus.Text = string.Format("Formation applied: {0} (11v11 reset).", formation);
            this.mainPitchCanvas.Invalidate();
        }

        private void OnSelectToolDrag(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.DragPlayer;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Drag Player | Drag any player token or the ball.";
        }

        private void OnSelectToolPass(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.DrawPass;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Draw Pass | Pass arrow drawing will be enabled in Task 03.";
        }

        private void OnSelectToolRun(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.DrawRun;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Draw Run | Dashed run arrow drawing will be enabled in Task 03.";
        }

        private void OnSelectToolZoom(object sender, EventArgs e)
        {
            this.state.ActiveTool = TacticalTool.SetZoomWindow;
            UpdateToolButtonStyles();
            this.lblStatus.Text = "Mode: Set Zoom Window | Tactical zoom selection will be enabled in Task 04.";
        }

        private void OnMirrorTacticClick(object sender, EventArgs e)
        {
            this.lblStatus.Text = "Mirror Tactic (3x3 Homogeneous Reflection) will be wired in Task 03.";
        }

        private void OnClearArrowsClick(object sender, EventArgs e)
        {
            this.lblStatus.Text = "Clear Arrows will be wired in Task 03.";
        }

        // === MAIN PITCH PAINT, RESIZE & DRAG-AND-DROP ===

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
                // Remap existing token positions proportionally via Core.ViewportMapper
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
            }

            this.pitchBounds = newBounds;
            this.mainPitchCanvas.Invalidate();
        }

        private void OnMainPitchPaint(object sender, PaintEventArgs e)
        {
            this.pitchRenderer.Render(e.Graphics, this.mainPitchCanvas.ClientSize, this.pitchBounds, this.state);
        }

        private void OnZoomViewportPaint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(TurfBg);
            using (SolidBrush brush = new SolidBrush(MutedText))
            using (StringFormat fmt = new StringFormat())
            {
                fmt.Alignment = StringAlignment.Center;
                fmt.LineAlignment = StringAlignment.Center;
                RectangleF rect = new RectangleF(0, 0, this.zoomViewportCanvas.ClientSize.Width, this.zoomViewportCanvas.ClientSize.Height);
                e.Graphics.DrawString("Tactical Zoom Viewport\n(Task 04: Cohen-Sutherland + ViewportMapper)", this.smallFont, brush, rect, fmt);
            }
        }

        private void OnMainPitchMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || this.state.ActiveTool != TacticalTool.DragPlayer)
            {
                return;
            }

            Point2D clickPt = new Point2D(e.X, e.Y);
            this.state.SelectedPlayerIndex = -1;
            this.state.IsBallSelected = false;
            this.isDraggingToken = false;

            // Prioritize picking the ball first if overlapping a player
            if (this.state.HitTestBall(clickPt))
            {
                this.state.IsBallSelected = true;
                this.isDraggingToken = true;
                this.dragOffsetX = this.state.Ball.Position.X - clickPt.X;
                this.dragOffsetY = this.state.Ball.Position.Y - clickPt.Y;
                this.mainPitchCanvas.Invalidate();
                return;
            }

            int hitIndex = this.state.HitTestPlayer(clickPt);
            if (hitIndex >= 0)
            {
                this.state.SelectedPlayerIndex = hitIndex;
                this.isDraggingToken = true;
                this.dragOffsetX = this.state.Players[hitIndex].Position.X - clickPt.X;
                this.dragOffsetY = this.state.Players[hitIndex].Position.Y - clickPt.Y;
                this.mainPitchCanvas.Invalidate();
            }
        }

        private void OnMainPitchMouseMove(object sender, MouseEventArgs e)
        {
            if (this.isDraggingToken)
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

                this.mainPitchCanvas.Invalidate();
            }

            this.lblStatus.Text = string.Format(
                "Mode: {0}  |  Cursor: ({1}, {2})  |  Formation: {3}",
                this.state.ActiveTool.ToString(),
                e.X,
                e.Y,
                this.state.ActiveFormation);
        }

        private void OnMainPitchMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.isDraggingToken)
            {
                this.isDraggingToken = false;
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
                if (this.pitchRenderer != null)
                {
                    this.pitchRenderer.Dispose();
                    this.pitchRenderer = null;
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
