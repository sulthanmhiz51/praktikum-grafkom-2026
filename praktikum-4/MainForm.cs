using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Praktikum4.Core;

namespace Praktikum4
{
    /// <summary>
    /// Form utama Praktikum 4 — Transformasi Dua Dimensi (Dasar &amp; Homogen 3x3).
    /// </summary>
    public class MainForm : Form
    {
        private class CartesianCanvas : Panel
        {
            public const float GridScale = 15f; // 15 piksel per 1 satuan Kartesius

            public List<Point2D> PolygonPoints = new List<Point2D>();
            public Color StrokeColor = Color.RoyalBlue;
            public Color FillColor = Color.FromArgb(45, 65, 105, 225);

            public bool ShowRotationCenter = false;
            public Point2D RotationCenter;

            public bool ShowReflectionLine = false;
            public bool IsVerticalLine = false;
            public double LineM = 0.0;
            public double LineC = 0.0;
            public double LineK = 0.0;

            public CartesianCanvas()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
                this.BackColor = Color.White;
                this.BorderStyle = BorderStyle.FixedSingle;
            }

            public PointF ToScreen(Point2D p)
            {
                float cx = this.ClientSize.Width / 2f;
                float cy = this.ClientSize.Height / 2f;
                return new PointF(cx + (float)(p.X * GridScale), cy - (float)(p.Y * GridScale));
            }

            public Point2D ToCartesian(Point screenPt)
            {
                float cx = this.ClientSize.Width / 2f;
                float cy = this.ClientSize.Height / 2f;
                double x = Math.Round((screenPt.X - cx) / GridScale);
                double y = Math.Round((cy - screenPt.Y) / GridScale);
                return new Point2D(x, y);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int w = this.ClientSize.Width;
                int h = this.ClientSize.Height;
                float cx = w / 2f;
                float cy = h / 2f;

                // 1. Grid Kartesius
                using (Pen gridPen = new Pen(Color.FromArgb(236, 240, 244), 1f))
                {
                    int maxUnitsX = (int)Math.Ceiling(cx / GridScale);
                    int maxUnitsY = (int)Math.Ceiling(cy / GridScale);

                    for (int i = -maxUnitsX; i <= maxUnitsX; i++)
                    {
                        float x = cx + (i * GridScale);
                        g.DrawLine(gridPen, x, 0, x, h);
                    }
                    for (int j = -maxUnitsY; j <= maxUnitsY; j++)
                    {
                        float y = cy - (j * GridScale);
                        g.DrawLine(gridPen, 0, y, w, y);
                    }
                }

                // 2. Sumbu X dan Y + tanda tick tiap 2 satuan
                using (Pen axisPen = new Pen(Color.DimGray, 1.5f))
                using (Font tickFont = new Font("Segoe UI", 7f, FontStyle.Regular))
                using (SolidBrush tickBrush = new SolidBrush(Color.DimGray))
                {
                    g.DrawLine(axisPen, 0, cy, w, cy);
                    g.DrawLine(axisPen, cx, 0, cx, h);

                    int maxUnitsX = (int)(cx / GridScale);
                    int maxUnitsY = (int)(cy / GridScale);

                    for (int i = -maxUnitsX; i <= maxUnitsX; i += 2)
                    {
                        if (i == 0)
                        {
                            continue;
                        }
                        float x = cx + (i * GridScale);
                        g.DrawLine(axisPen, x, cy - 3, x, cy + 3);
                        g.DrawString(i.ToString(), tickFont, tickBrush, x - 6, cy + 4);
                    }
                    for (int j = -maxUnitsY; j <= maxUnitsY; j += 2)
                    {
                        if (j == 0)
                        {
                            continue;
                        }
                        float y = cy - (j * GridScale);
                        g.DrawLine(axisPen, cx - 3, y, cx + 3, y);
                        g.DrawString(j.ToString(), tickFont, tickBrush, cx + 4, y - 6);
                    }

                    g.DrawString("X", tickFont, tickBrush, w - 14, cy - 14);
                    g.DrawString("Y", tickFont, tickBrush, cx + 6, 4);
                    g.DrawString("0", tickFont, tickBrush, cx + 3, cy + 3);
                }

                // 3. Garis sumbu refleksi (opsional)
                if (this.ShowReflectionLine)
                {
                    using (Pen refPen = new Pen(Color.DarkOrange, 1.5f))
                    {
                        refPen.DashStyle = DashStyle.Dash;
                        if (this.IsVerticalLine)
                        {
                            float sx = cx + (float)(this.LineK * GridScale);
                            g.DrawLine(refPen, sx, 0, sx, h);
                        }
                        else
                        {
                            double minX = -cx / GridScale - 1.0;
                            double maxX = cx / GridScale + 1.0;
                            PointF p1 = ToScreen(new Point2D(minX, (this.LineM * minX) + this.LineC));
                            PointF p2 = ToScreen(new Point2D(maxX, (this.LineM * maxX) + this.LineC));
                            g.DrawLine(refPen, p1, p2);
                        }
                    }
                }

                // 4. Penanda pusat rotasi (opsional)
                if (this.ShowRotationCenter)
                {
                    PointF centerScreen = ToScreen(this.RotationCenter);
                    using (Pen markerPen = new Pen(Color.Crimson, 1.8f))
                    using (Font f = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                    using (SolidBrush b = new SolidBrush(Color.Crimson))
                    {
                        g.DrawLine(markerPen, centerScreen.X - 5, centerScreen.Y, centerScreen.X + 5, centerScreen.Y);
                        g.DrawLine(markerPen, centerScreen.X, centerScreen.Y - 5, centerScreen.X, centerScreen.Y + 5);
                        g.DrawString("P" + this.RotationCenter.ToString(), f, b, centerScreen.X + 6, centerScreen.Y - 12);
                    }
                }

                // 5. Poligon objek dan label koordinat tiap titik sudut
                if (this.PolygonPoints.Count > 0)
                {
                    PointF[] screenPts = new PointF[this.PolygonPoints.Count];
                    for (int i = 0; i < this.PolygonPoints.Count; i++)
                    {
                        screenPts[i] = ToScreen(this.PolygonPoints[i]);
                    }

                    if (screenPts.Length >= 3)
                    {
                        using (SolidBrush fillBrush = new SolidBrush(this.FillColor))
                        {
                            g.FillPolygon(fillBrush, screenPts);
                        }
                        using (Pen strokePen = new Pen(this.StrokeColor, 2f))
                        {
                            g.DrawPolygon(strokePen, screenPts);
                        }
                    }
                    else if (screenPts.Length == 2)
                    {
                        using (Pen strokePen = new Pen(this.StrokeColor, 2f))
                        {
                            g.DrawLine(strokePen, screenPts[0], screenPts[1]);
                        }
                    }

                    using (SolidBrush dotBrush = new SolidBrush(this.StrokeColor))
                    using (Font labelFont = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                    using (SolidBrush labelBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
                    {
                        for (int i = 0; i < screenPts.Length; i++)
                        {
                            g.FillEllipse(dotBrush, screenPts[i].X - 3f, screenPts[i].Y - 3f, 6f, 6f);
                            g.DrawString(
                                this.PolygonPoints[i].ToString(),
                                labelFont,
                                labelBrush,
                                screenPts[i].X + 4f,
                                screenPts[i].Y - 12f);
                        }
                    }
                }
            }
        }

        // Kontrol Objek
        private ComboBox cmbShape;
        private CheckBox chkMouseDraw;

        // Kanvas Asal & Hasil
        private CartesianCanvas sourceCanvas;
        private CartesianCanvas resultCanvas;
        private Label lblSourceCoord;

        // Tab Operasi Transformasi
        private TabControl tabOps;

        // Translasi
        private TextBox txtTx;
        private TextBox txtTy;

        // Rotasi
        private TextBox txtTheta;
        private RadioButton rbCw;
        private RadioButton rbCcw;
        private TextBox txtCenterX;
        private TextBox txtCenterY;
        private CheckBox chkPickCenter;

        // Refleksi
        private RadioButton rbRefX;
        private RadioButton rbRefY;
        private RadioButton rbRefYX;
        private RadioButton rbRefYNegX;
        private RadioButton rbRefLine;
        private RadioButton rbRefVert;
        private TextBox txtLineM;
        private TextBox txtLineC;
        private TextBox txtLineK;

        // Dilatasi
        private TextBox txtSx;
        private TextBox txtSy;

        public MainForm()
        {
            InitializeComponents();
            LoadPresetShape();
        }

        private void InitializeComponents()
        {
            this.Text = "Praktikum 4 — Transformasi Dua Dimensi (Dasar & Homogen 3x3)";
            this.ClientSize = new Size(950, 470);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // === PANEL KIRI: GAMBARKAN OBJEK ===
            GroupBox grpObject = new GroupBox();
            grpObject.Text = "Gambarkan Objek";
            grpObject.SetBounds(14, 12, 260, 118);
            this.Controls.Add(grpObject);

            this.cmbShape = new ComboBox();
            this.cmbShape.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbShape.Items.AddRange(new object[] { "Segitiga", "Persegi", "Persegi Panjang", "Segilima" });
            this.cmbShape.SelectedIndex = 0;
            this.cmbShape.SetBounds(14, 24, 232, 24);
            grpObject.Controls.Add(this.cmbShape);

            this.chkMouseDraw = new CheckBox();
            this.chkMouseDraw.Text = "Mouse Click Draw (klik kanvas asal)";
            this.chkMouseDraw.AutoSize = true;
            this.chkMouseDraw.Location = new Point(14, 54);
            this.chkMouseDraw.CheckedChanged += new EventHandler(OnMouseDrawChanged);
            grpObject.Controls.Add(this.chkMouseDraw);

            Button btnDraw = new Button();
            btnDraw.Text = "Draw";
            btnDraw.SetBounds(14, 80, 110, 26);
            btnDraw.Click += new EventHandler(OnDrawClick);
            grpObject.Controls.Add(btnDraw);

            Button btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.SetBounds(136, 80, 110, 26);
            btnClear.Click += new EventHandler(OnClearClick);
            grpObject.Controls.Add(btnClear);

            // === PANEL KIRI: OPERASI TRANSFORMASI ===
            GroupBox grpOps = new GroupBox();
            grpOps.Text = "Operasi Transformasi";
            grpOps.SetBounds(14, 138, 260, 316);
            this.Controls.Add(grpOps);

            this.tabOps = new TabControl();
            this.tabOps.SetBounds(10, 22, 240, 244);
            grpOps.Controls.Add(this.tabOps);

            BuildTranslationTab();
            BuildRotationTab();
            BuildReflectionTab();
            BuildScalingTab();

            Button btnTransform = new Button();
            btnTransform.Text = "Terapkan Transformasi";
            btnTransform.SetBounds(10, 274, 240, 30);
            btnTransform.Click += new EventHandler(OnTransformClick);
            grpOps.Controls.Add(btnTransform);

            // === KANVAS TENGAH: OBJEK ASAL ===
            Label lblSrc = new Label();
            lblSrc.Text = "Objek Asal Sebelum Transformasi";
            lblSrc.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblSrc.TextAlign = ContentAlignment.MiddleCenter;
            lblSrc.SetBounds(288, 12, 316, 20);
            this.Controls.Add(lblSrc);

            this.sourceCanvas = new CartesianCanvas();
            this.sourceCanvas.SetBounds(288, 36, 316, 392);
            this.sourceCanvas.StrokeColor = Color.RoyalBlue;
            this.sourceCanvas.FillColor = Color.FromArgb(45, 65, 105, 225);
            this.sourceCanvas.MouseClick += new MouseEventHandler(OnSourceCanvasClick);
            this.sourceCanvas.MouseMove += new MouseEventHandler(OnSourceCanvasMove);
            this.Controls.Add(this.sourceCanvas);

            this.lblSourceCoord = new Label();
            this.lblSourceCoord.Text = "Koordinat Kursor: (0, 0)";
            this.lblSourceCoord.SetBounds(288, 434, 316, 20);
            this.Controls.Add(this.lblSourceCoord);

            // === KANVAS KANAN: OBJEK HASIL ===
            Label lblRes = new Label();
            lblRes.Text = "Objek Hasil Setelah Transformasi";
            lblRes.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblRes.TextAlign = ContentAlignment.MiddleCenter;
            lblRes.SetBounds(618, 12, 316, 20);
            this.Controls.Add(lblRes);

            this.resultCanvas = new CartesianCanvas();
            this.resultCanvas.SetBounds(618, 36, 316, 392);
            this.resultCanvas.StrokeColor = Color.Crimson;
            this.resultCanvas.FillColor = Color.FromArgb(45, 220, 20, 60);
            this.Controls.Add(this.resultCanvas);
        }

        private void BuildTranslationTab()
        {
            TabPage tab = new TabPage("Translasi");
            this.txtTx = AddLabeledTextBox(tab, "Tx:", "3", 16, 24);
            this.txtTy = AddLabeledTextBox(tab, "Ty:", "2", 16, 58);
            this.tabOps.TabPages.Add(tab);
        }

        private void BuildRotationTab()
        {
            TabPage tab = new TabPage("Rotasi");
            this.txtTheta = AddLabeledTextBox(tab, "Theta (°):", "90", 16, 18);

            this.rbCw = new RadioButton();
            this.rbCw.Text = "CW";
            this.rbCw.AutoSize = true;
            this.rbCw.Checked = true;
            this.rbCw.Location = new Point(16, 52);
            tab.Controls.Add(this.rbCw);

            this.rbCcw = new RadioButton();
            this.rbCcw.Text = "CCW";
            this.rbCcw.AutoSize = true;
            this.rbCcw.Location = new Point(92, 52);
            tab.Controls.Add(this.rbCcw);

            this.txtCenterX = AddLabeledTextBox(tab, "Pusat X (m):", "0", 16, 84);
            this.txtCenterY = AddLabeledTextBox(tab, "Pusat Y (n):", "0", 16, 116);

            this.chkPickCenter = new CheckBox();
            this.chkPickCenter.Text = "Klik kanvas asal untuk pilih pusat";
            this.chkPickCenter.AutoSize = true;
            this.chkPickCenter.Location = new Point(16, 152);
            this.chkPickCenter.CheckedChanged += new EventHandler(OnPickCenterChanged);
            tab.Controls.Add(this.chkPickCenter);

            this.tabOps.TabPages.Add(tab);
        }

        private void BuildReflectionTab()
        {
            TabPage tab = new TabPage("Refleksi");

            this.rbRefX = AddRadio(tab, "Sumbu X (y = 0)", 14, 12, true);
            this.rbRefY = AddRadio(tab, "Sumbu Y (x = 0)", 14, 34, false);
            this.rbRefYX = AddRadio(tab, "Diagonal y = x", 14, 56, false);
            this.rbRefYNegX = AddRadio(tab, "Diagonal y = -x", 14, 78, false);
            this.rbRefLine = AddRadio(tab, "Garis y = mx + c", 14, 100, false);

            Label lblM = new Label();
            lblM.Text = "m:";
            lblM.AutoSize = true;
            lblM.Location = new Point(30, 126);
            tab.Controls.Add(lblM);

            this.txtLineM = new TextBox();
            this.txtLineM.Text = "1";
            this.txtLineM.SetBounds(52, 122, 54, 22);
            tab.Controls.Add(this.txtLineM);

            Label lblC = new Label();
            lblC.Text = "c:";
            lblC.AutoSize = true;
            lblC.Location = new Point(116, 126);
            tab.Controls.Add(lblC);

            this.txtLineC = new TextBox();
            this.txtLineC.Text = "1";
            this.txtLineC.SetBounds(134, 122, 54, 22);
            tab.Controls.Add(this.txtLineC);

            this.rbRefVert = AddRadio(tab, "Garis vertikal x = k", 14, 152, false);

            Label lblK = new Label();
            lblK.Text = "k:";
            lblK.AutoSize = true;
            lblK.Location = new Point(30, 178);
            tab.Controls.Add(lblK);

            this.txtLineK = new TextBox();
            this.txtLineK.Text = "2";
            this.txtLineK.SetBounds(52, 174, 54, 22);
            tab.Controls.Add(this.txtLineK);

            this.tabOps.TabPages.Add(tab);
        }

        private void BuildScalingTab()
        {
            TabPage tab = new TabPage("Dilatasi");
            this.txtSx = AddLabeledTextBox(tab, "Sx:", "2", 16, 24);
            this.txtSy = AddLabeledTextBox(tab, "Sy:", "2", 16, 58);
            this.tabOps.TabPages.Add(tab);
        }

        private static TextBox AddLabeledTextBox(Control parent, string labelText, string defaultVal, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y + 4);
            parent.Controls.Add(lbl);

            TextBox txt = new TextBox();
            txt.Text = defaultVal;
            txt.SetBounds(x + 90, y, 100, 22);
            parent.Controls.Add(txt);
            return txt;
        }

        private static RadioButton AddRadio(Control parent, string text, int x, int y, bool isChecked)
        {
            RadioButton rb = new RadioButton();
            rb.Text = text;
            rb.AutoSize = true;
            rb.Checked = isChecked;
            rb.Location = new Point(x, y);
            parent.Controls.Add(rb);
            return rb;
        }

        private void OnMouseDrawChanged(object sender, EventArgs e)
        {
            if (this.chkMouseDraw.Checked)
            {
                this.chkPickCenter.Checked = false;
            }
        }

        private void OnPickCenterChanged(object sender, EventArgs e)
        {
            if (this.chkPickCenter.Checked)
            {
                this.chkMouseDraw.Checked = false;
            }
        }

        private void OnDrawClick(object sender, EventArgs e)
        {
            this.chkMouseDraw.Checked = false;
            LoadPresetShape();
        }

        private void LoadPresetShape()
        {
            List<Point2D> pts = new List<Point2D>();
            string shape = this.cmbShape.SelectedItem != null ? this.cmbShape.SelectedItem.ToString() : "Segitiga";

            if (shape == "Segitiga")
            {
                pts.Add(new Point2D(1, 1));
                pts.Add(new Point2D(5, 1));
                pts.Add(new Point2D(3, 5));
            }
            else if (shape == "Persegi")
            {
                pts.Add(new Point2D(1, 1));
                pts.Add(new Point2D(5, 1));
                pts.Add(new Point2D(5, 5));
                pts.Add(new Point2D(1, 5));
            }
            else if (shape == "Persegi Panjang")
            {
                pts.Add(new Point2D(1, 1));
                pts.Add(new Point2D(6, 1));
                pts.Add(new Point2D(6, 4));
                pts.Add(new Point2D(1, 4));
            }
            else
            {
                // Segilima
                pts.Add(new Point2D(3, 5));
                pts.Add(new Point2D(6, 3));
                pts.Add(new Point2D(5, 0));
                pts.Add(new Point2D(1, 0));
                pts.Add(new Point2D(0, 3));
            }

            this.sourceCanvas.PolygonPoints = pts;
            this.resultCanvas.PolygonPoints = new List<Point2D>();
            ClearOverlays();
            this.sourceCanvas.Invalidate();
            this.resultCanvas.Invalidate();
        }

        private void OnClearClick(object sender, EventArgs e)
        {
            this.sourceCanvas.PolygonPoints = new List<Point2D>();
            this.resultCanvas.PolygonPoints = new List<Point2D>();
            ClearOverlays();
            this.sourceCanvas.Invalidate();
            this.resultCanvas.Invalidate();
        }

        private void ClearOverlays()
        {
            this.sourceCanvas.ShowRotationCenter = false;
            this.resultCanvas.ShowRotationCenter = false;
            this.sourceCanvas.ShowReflectionLine = false;
            this.resultCanvas.ShowReflectionLine = false;
        }

        private void OnSourceCanvasMove(object sender, MouseEventArgs e)
        {
            Point2D c = this.sourceCanvas.ToCartesian(e.Location);
            this.lblSourceCoord.Text = string.Format("Koordinat Kursor: ({0:0}, {1:0})", c.X, c.Y);
        }

        private void OnSourceCanvasClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            Point2D pt = this.sourceCanvas.ToCartesian(e.Location);

            if (this.chkPickCenter.Checked)
            {
                this.txtCenterX.Text = pt.X.ToString("0", CultureInfo.InvariantCulture);
                this.txtCenterY.Text = pt.Y.ToString("0", CultureInfo.InvariantCulture);
                this.sourceCanvas.ShowRotationCenter = true;
                this.sourceCanvas.RotationCenter = pt;
                this.resultCanvas.ShowRotationCenter = true;
                this.resultCanvas.RotationCenter = pt;
                this.sourceCanvas.Invalidate();
                this.resultCanvas.Invalidate();
            }
            else if (this.chkMouseDraw.Checked)
            {
                this.sourceCanvas.PolygonPoints.Add(pt);
                this.sourceCanvas.Invalidate();
            }
        }

        private static bool TryParseDouble(string text, out double value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private void OnTransformClick(object sender, EventArgs e)
        {
            if (this.sourceCanvas.PolygonPoints.Count == 0)
            {
                MessageBox.Show("Gambar objek asal terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ClearOverlays();
            int tabIndex = this.tabOps.SelectedIndex;
            double[,] mtu = null;

            if (tabIndex == 0)
            {
                // Translasi
                double tx;
                double ty;
                if (!TryParseDouble(this.txtTx.Text, out tx) || !TryParseDouble(this.txtTy.Text, out ty))
                {
                    ShowInvalidInput("Masukkan angka yang valid untuk Tx dan Ty.");
                    return;
                }
                mtu = Transform2D.TranslationMatrix(tx, ty);
            }
            else if (tabIndex == 1)
            {
                // Rotasi (pusat (0,0) maupun titik sembarang (m, n))
                double theta;
                double cx;
                double cy;
                if (!TryParseDouble(this.txtTheta.Text, out theta) ||
                    !TryParseDouble(this.txtCenterX.Text, out cx) ||
                    !TryParseDouble(this.txtCenterY.Text, out cy))
                {
                    ShowInvalidInput("Masukkan angka yang valid untuk Theta, Pusat X, dan Pusat Y.");
                    return;
                }

                bool cw = this.rbCw.Checked;
                mtu = Transform2D.RotationAroundPointMatrix(theta, cw, cx, cy);

                Point2D center = new Point2D(cx, cy);
                this.sourceCanvas.ShowRotationCenter = true;
                this.sourceCanvas.RotationCenter = center;
                this.resultCanvas.ShowRotationCenter = true;
                this.resultCanvas.RotationCenter = center;
            }
            else if (tabIndex == 2)
            {
                // Refleksi (sumbu utama maupun garis sembarang y = mx + c / x = k)
                if (this.rbRefX.Checked)
                {
                    mtu = Transform2D.ReflectionXMatrix();
                    SetReflectionOverlay(false, 0.0, 0.0, 0.0);
                }
                else if (this.rbRefY.Checked)
                {
                    mtu = Transform2D.ReflectionYMatrix();
                    SetReflectionOverlay(true, 0.0, 0.0, 0.0);
                }
                else if (this.rbRefYX.Checked)
                {
                    mtu = Transform2D.ReflectionDiagYEqXMatrix();
                    SetReflectionOverlay(false, 1.0, 0.0, 0.0);
                }
                else if (this.rbRefYNegX.Checked)
                {
                    mtu = Transform2D.ReflectionDiagYEqNegXMatrix();
                    SetReflectionOverlay(false, -1.0, 0.0, 0.0);
                }
                else if (this.rbRefLine.Checked)
                {
                    double m;
                    double c;
                    if (!TryParseDouble(this.txtLineM.Text, out m) || !TryParseDouble(this.txtLineC.Text, out c))
                    {
                        ShowInvalidInput("Masukkan angka yang valid untuk m dan c.");
                        return;
                    }
                    mtu = Transform2D.ReflectionAcrossLineMatrix(m, c);
                    SetReflectionOverlay(false, m, c, 0.0);
                }
                else
                {
                    double k;
                    if (!TryParseDouble(this.txtLineK.Text, out k))
                    {
                        ShowInvalidInput("Masukkan angka yang valid untuk k.");
                        return;
                    }
                    mtu = Transform2D.ReflectionAcrossVerticalLineMatrix(k);
                    SetReflectionOverlay(true, 0.0, 0.0, k);
                }
            }
            else
            {
                // Dilatasi / Scaling
                double sx;
                double sy;
                if (!TryParseDouble(this.txtSx.Text, out sx) || !TryParseDouble(this.txtSy.Text, out sy))
                {
                    ShowInvalidInput("Masukkan angka yang valid untuk Sx dan Sy.");
                    return;
                }
                mtu = Transform2D.ScalingMatrix(sx, sy);
            }

            this.resultCanvas.PolygonPoints = Transform2D.ApplyHomogeneous(this.sourceCanvas.PolygonPoints, mtu);
            this.sourceCanvas.Invalidate();
            this.resultCanvas.Invalidate();
        }

        private void SetReflectionOverlay(bool isVertical, double m, double c, double k)
        {
            this.sourceCanvas.ShowReflectionLine = true;
            this.sourceCanvas.IsVerticalLine = isVertical;
            this.sourceCanvas.LineM = m;
            this.sourceCanvas.LineC = c;
            this.sourceCanvas.LineK = k;

            this.resultCanvas.ShowReflectionLine = true;
            this.resultCanvas.IsVerticalLine = isVertical;
            this.resultCanvas.LineM = m;
            this.resultCanvas.LineC = c;
            this.resultCanvas.LineK = k;
        }

        private static void ShowInvalidInput(string message)
        {
            MessageBox.Show(message, "Input Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
