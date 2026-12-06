using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Praktikum3.Core;

namespace Praktikum3
{
    /// <summary>
    /// Form utama Praktikum 3 — Windowing Dan Clipping (Cohen-Sutherland + Viewport Mapping).
    /// </summary>
    public class MainForm : Form
    {
        private enum DrawMode
        {
            None,
            DrawLine,
            DrawWindow,
            DrawViewport
        }

        private class CanvasPanel : Panel
        {
            public CanvasPanel()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
                this.BackColor = Color.White;
                this.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private CanvasPanel windowCanvas;
        private CanvasPanel viewportCanvas;
        private Label lblWindowCoord;
        private Label lblViewportCoord;

        private Button btnDrawLine;
        private Button btnDrawWindow;
        private Button btnClip;
        private Button btnClearWindow;
        private Button btnDrawViewport;
        private Button btnClearViewport;

        private DrawMode activeMode = DrawMode.None;

        // Data Window
        private List<LineSegment> windowLines = new List<LineSegment>();
        private bool hasWindow = false;
        private RectBounds windowRect;

        // Data Viewport
        private List<LineSegment> viewportLines = new List<LineSegment>();
        private bool hasViewport = false;
        private RectBounds viewportRect;

        // State mouse drag untuk pratinjau langsung
        private bool isDraggingWindow = false;
        private bool isDraggingViewport = false;
        private Point dragStart;
        private Point dragCurrent;

        public MainForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Praktikum 3 — Windowing Dan Clipping";
            this.ClientSize = new Size(820, 490);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // === KANVAS WINDOW (KIRI) ===
            Label lblWinTitle = new Label();
            lblWinTitle.Text = "Window";
            lblWinTitle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblWinTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblWinTitle.SetBounds(20, 12, 380, 20);
            this.Controls.Add(lblWinTitle);

            this.windowCanvas = new CanvasPanel();
            this.windowCanvas.SetBounds(20, 36, 380, 300);
            this.windowCanvas.Paint += new PaintEventHandler(OnWindowCanvasPaint);
            this.windowCanvas.MouseDown += new MouseEventHandler(OnWindowMouseDown);
            this.windowCanvas.MouseMove += new MouseEventHandler(OnWindowMouseMove);
            this.windowCanvas.MouseUp += new MouseEventHandler(OnWindowMouseUp);
            this.Controls.Add(this.windowCanvas);

            this.lblWindowCoord = new Label();
            this.lblWindowCoord.Text = "Koordinat Window: x=0, y=0";
            this.lblWindowCoord.SetBounds(20, 342, 380, 20);
            this.Controls.Add(this.lblWindowCoord);

            // === KANVAS VIEWPORT (KANAN) ===
            Label lblVpTitle = new Label();
            lblVpTitle.Text = "Viewport";
            lblVpTitle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblVpTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblVpTitle.SetBounds(420, 12, 380, 20);
            this.Controls.Add(lblVpTitle);

            this.viewportCanvas = new CanvasPanel();
            this.viewportCanvas.SetBounds(420, 36, 380, 300);
            this.viewportCanvas.Paint += new PaintEventHandler(OnViewportCanvasPaint);
            this.viewportCanvas.MouseDown += new MouseEventHandler(OnViewportMouseDown);
            this.viewportCanvas.MouseMove += new MouseEventHandler(OnViewportMouseMove);
            this.viewportCanvas.MouseUp += new MouseEventHandler(OnViewportMouseUp);
            this.Controls.Add(this.viewportCanvas);

            this.lblViewportCoord = new Label();
            this.lblViewportCoord.Text = "Koordinat Viewport: x=0, y=0";
            this.lblViewportCoord.SetBounds(420, 342, 380, 20);
            this.Controls.Add(this.lblViewportCoord);

            // === KENDALI WINDOW ===
            GroupBox grpWindow = new GroupBox();
            grpWindow.Text = "Kendali Window";
            grpWindow.SetBounds(20, 370, 380, 102);
            this.Controls.Add(grpWindow);

            this.btnDrawLine = new Button();
            this.btnDrawLine.Text = "Gambar Garis";
            this.btnDrawLine.SetBounds(16, 24, 166, 30);
            this.btnDrawLine.Click += new EventHandler(OnSelectDrawLine);
            grpWindow.Controls.Add(this.btnDrawLine);

            this.btnDrawWindow = new Button();
            this.btnDrawWindow.Text = "Gambar Window";
            this.btnDrawWindow.SetBounds(196, 24, 166, 30);
            this.btnDrawWindow.Click += new EventHandler(OnSelectDrawWindow);
            grpWindow.Controls.Add(this.btnDrawWindow);

            this.btnClip = new Button();
            this.btnClip.Text = "Clip";
            this.btnClip.SetBounds(16, 60, 166, 30);
            this.btnClip.Click += new EventHandler(OnClipClick);
            grpWindow.Controls.Add(this.btnClip);

            this.btnClearWindow = new Button();
            this.btnClearWindow.Text = "Clear Window";
            this.btnClearWindow.SetBounds(196, 60, 166, 30);
            this.btnClearWindow.Click += new EventHandler(OnClearWindowClick);
            grpWindow.Controls.Add(this.btnClearWindow);

            // === KENDALI VIEWPORT ===
            GroupBox grpViewport = new GroupBox();
            grpViewport.Text = "Kendali Viewport";
            grpViewport.SetBounds(420, 370, 380, 102);
            this.Controls.Add(grpViewport);

            this.btnDrawViewport = new Button();
            this.btnDrawViewport.Text = "Gambar Viewport";
            this.btnDrawViewport.SetBounds(16, 24, 166, 30);
            this.btnDrawViewport.Click += new EventHandler(OnSelectDrawViewport);
            grpViewport.Controls.Add(this.btnDrawViewport);

            this.btnClearViewport = new Button();
            this.btnClearViewport.Text = "Clear Viewport";
            this.btnClearViewport.SetBounds(196, 24, 166, 30);
            this.btnClearViewport.Click += new EventHandler(OnClearViewportClick);
            grpViewport.Controls.Add(this.btnClearViewport);

            SetMode(DrawMode.DrawWindow);
        }

        private void SetMode(DrawMode mode)
        {
            this.activeMode = mode;
            this.btnDrawLine.BackColor = mode == DrawMode.DrawLine ? Color.LightSkyBlue : SystemColors.Control;
            this.btnDrawWindow.BackColor = mode == DrawMode.DrawWindow ? Color.LightSkyBlue : SystemColors.Control;
            this.btnDrawViewport.BackColor = mode == DrawMode.DrawViewport ? Color.LightSkyBlue : SystemColors.Control;
        }

        private void OnSelectDrawLine(object sender, EventArgs e)
        {
            SetMode(DrawMode.DrawLine);
        }

        private void OnSelectDrawWindow(object sender, EventArgs e)
        {
            SetMode(DrawMode.DrawWindow);
        }

        private void OnSelectDrawViewport(object sender, EventArgs e)
        {
            SetMode(DrawMode.DrawViewport);
        }

        private void OnClearWindowClick(object sender, EventArgs e)
        {
            this.windowLines.Clear();
            this.hasWindow = false;
            this.isDraggingWindow = false;
            this.windowCanvas.Invalidate();
        }

        private void OnClearViewportClick(object sender, EventArgs e)
        {
            this.viewportLines.Clear();
            this.hasViewport = false;
            this.isDraggingViewport = false;
            this.viewportCanvas.Invalidate();
        }

        private void OnClipClick(object sender, EventArgs e)
        {
            if (!this.hasWindow || this.windowRect.Width <= 0 || this.windowRect.Height <= 0)
            {
                MessageBox.Show("Gambar persegi Window terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!this.hasViewport || this.viewportRect.Width <= 0 || this.viewportRect.Height <= 0)
            {
                MessageBox.Show("Gambar persegi Viewport terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (this.windowLines.Count == 0)
            {
                MessageBox.Show("Gambar minimal satu garis pada kanvas Window terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            this.viewportLines.Clear();
            for (int i = 0; i < this.windowLines.Count; i++)
            {
                ClippedLine clipped = CohenSutherlandClipper.Clip(this.windowLines[i], this.windowRect);
                if (clipped.IsVisible)
                {
                    Point2D mappedStart = ViewportMapper.MapPoint(clipped.Start, this.windowRect, this.viewportRect);
                    Point2D mappedEnd = ViewportMapper.MapPoint(clipped.End, this.windowRect, this.viewportRect);
                    this.viewportLines.Add(new LineSegment(mappedStart, mappedEnd));
                }
            }

            this.viewportCanvas.Invalidate();
        }

        // === EVENT MOUSE KANVAS WINDOW ===
        private void OnWindowMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            if (this.activeMode == DrawMode.DrawLine || this.activeMode == DrawMode.DrawWindow)
            {
                this.isDraggingWindow = true;
                this.dragStart = e.Location;
                this.dragCurrent = e.Location;
            }
        }

        private void OnWindowMouseMove(object sender, MouseEventArgs e)
        {
            this.lblWindowCoord.Text = string.Format("Koordinat Window: x={0}, y={1}", e.X, e.Y);
            if (this.isDraggingWindow)
            {
                this.dragCurrent = ClampPoint(e.Location, this.windowCanvas.ClientSize);
                this.windowCanvas.Invalidate();
            }
        }

        private void OnWindowMouseUp(object sender, MouseEventArgs e)
        {
            if (!this.isDraggingWindow || e.Button != MouseButtons.Left)
            {
                return;
            }

            this.isDraggingWindow = false;
            Point endPt = ClampPoint(e.Location, this.windowCanvas.ClientSize);

            if (this.activeMode == DrawMode.DrawLine)
            {
                this.windowLines.Add(new LineSegment(
                    new Point2D(this.dragStart.X, this.dragStart.Y),
                    new Point2D(endPt.X, endPt.Y)));
            }
            else if (this.activeMode == DrawMode.DrawWindow)
            {
                RectBounds rect = new RectBounds(this.dragStart.X, this.dragStart.Y, endPt.X, endPt.Y);
                if (rect.Width >= 2 && rect.Height >= 2)
                {
                    this.windowRect = rect;
                    this.hasWindow = true;
                }
            }

            this.windowCanvas.Invalidate();
        }

        // === EVENT MOUSE KANVAS VIEWPORT ===
        private void OnViewportMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            if (this.activeMode == DrawMode.DrawViewport)
            {
                this.isDraggingViewport = true;
                this.dragStart = e.Location;
                this.dragCurrent = e.Location;
            }
        }

        private void OnViewportMouseMove(object sender, MouseEventArgs e)
        {
            this.lblViewportCoord.Text = string.Format("Koordinat Viewport: x={0}, y={1}", e.X, e.Y);
            if (this.isDraggingViewport)
            {
                this.dragCurrent = ClampPoint(e.Location, this.viewportCanvas.ClientSize);
                this.viewportCanvas.Invalidate();
            }
        }

        private void OnViewportMouseUp(object sender, MouseEventArgs e)
        {
            if (!this.isDraggingViewport || e.Button != MouseButtons.Left)
            {
                return;
            }

            this.isDraggingViewport = false;
            Point endPt = ClampPoint(e.Location, this.viewportCanvas.ClientSize);

            RectBounds rect = new RectBounds(this.dragStart.X, this.dragStart.Y, endPt.X, endPt.Y);
            if (rect.Width >= 2 && rect.Height >= 2)
            {
                this.viewportRect = rect;
                this.hasViewport = true;
                this.viewportLines.Clear();
            }

            this.viewportCanvas.Invalidate();
        }

        // === EVENT PAINT ===
        private void OnWindowCanvasPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen rectPen = new Pen(Color.RoyalBlue, 2f))
            using (Pen linePen = new Pen(Color.Black, 1.8f))
            using (Font coordFont = new Font("Segoe UI", 7.5f, FontStyle.Regular))
            using (SolidBrush coordBrush = new SolidBrush(Color.Red))
            {
                if (this.hasWindow)
                {
                    DrawRectBounds(g, rectPen, this.windowRect);
                }

                for (int i = 0; i < this.windowLines.Count; i++)
                {
                    DrawLineWithLabels(g, linePen, coordFont, coordBrush, this.windowLines[i]);
                }

                // Pratinjau saat drag mouse
                if (this.isDraggingWindow)
                {
                    using (Pen previewPen = new Pen(Color.Gray, 1.5f))
                    {
                        previewPen.DashStyle = DashStyle.Dash;
                        if (this.activeMode == DrawMode.DrawLine)
                        {
                            g.DrawLine(previewPen, this.dragStart, this.dragCurrent);
                        }
                        else if (this.activeMode == DrawMode.DrawWindow)
                        {
                            RectBounds previewRect = new RectBounds(
                                this.dragStart.X, this.dragStart.Y,
                                this.dragCurrent.X, this.dragCurrent.Y);
                            DrawRectBounds(g, previewPen, previewRect);
                        }
                    }
                }
            }
        }

        private void OnViewportCanvasPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen rectPen = new Pen(Color.ForestGreen, 2f))
            using (Pen linePen = new Pen(Color.Black, 1.8f))
            using (Font coordFont = new Font("Segoe UI", 7.5f, FontStyle.Regular))
            using (SolidBrush coordBrush = new SolidBrush(Color.Red))
            {
                if (this.hasViewport)
                {
                    DrawRectBounds(g, rectPen, this.viewportRect);
                }

                for (int i = 0; i < this.viewportLines.Count; i++)
                {
                    DrawLineWithLabels(g, linePen, coordFont, coordBrush, this.viewportLines[i]);
                }

                if (this.isDraggingViewport)
                {
                    using (Pen previewPen = new Pen(Color.Gray, 1.5f))
                    {
                        previewPen.DashStyle = DashStyle.Dash;
                        RectBounds previewRect = new RectBounds(
                            this.dragStart.X, this.dragStart.Y,
                            this.dragCurrent.X, this.dragCurrent.Y);
                        DrawRectBounds(g, previewPen, previewRect);
                    }
                }
            }
        }

        private static void DrawRectBounds(Graphics g, Pen pen, RectBounds rect)
        {
            g.DrawRectangle(
                pen,
                (float)rect.XMin,
                (float)rect.YMin,
                (float)rect.Width,
                (float)rect.Height);
        }

        private static void DrawLineWithLabels(Graphics g, Pen pen, Font font, Brush textBrush, LineSegment seg)
        {
            float x1 = (float)seg.Start.X;
            float y1 = (float)seg.Start.Y;
            float x2 = (float)seg.End.X;
            float y2 = (float)seg.End.Y;

            g.DrawLine(pen, x1, y1, x2, y2);
            g.DrawString(seg.Start.ToString(), font, textBrush, x1 + 3f, y1 - 12f);
            g.DrawString(seg.End.ToString(), font, textBrush, x2 + 3f, y2 + 2f);
        }

        private static Point ClampPoint(Point p, Size bounds)
        {
            int x = Math.Max(0, Math.Min(bounds.Width - 1, p.X));
            int y = Math.Max(0, Math.Min(bounds.Height - 1, p.Y));
            return new Point(x, y);
        }
    }
}
