using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Praktikum2.Core;

namespace Praktikum2
{
    /// <summary>
    /// Form utama Praktikum 2 — Algoritma Penggambaran Objek Primitif (Garis &amp; Lingkaran).
    /// Seluruh output piksel digambar per piksel menggunakan FillRectangle(1x1), bukan DrawLine/DrawEllipse.
    /// </summary>
    public class MainForm : Form
    {
        /// <summary>
        /// Kanvas double-buffered yang menyimpan daftar piksel agar gambar tetap persisten saat repaint.
        /// </summary>
        private class PixelCanvas : Panel
        {
            private List<PixelPoint> pixels;

            public PixelCanvas()
            {
                this.pixels = new List<PixelPoint>();
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
                this.BackColor = Color.White;
                this.BorderStyle = BorderStyle.FixedSingle;
            }

            public void SetPixels(List<PixelPoint> newPixels)
            {
                this.pixels = newPixels != null ? newPixels : new List<PixelPoint>();
                this.Invalidate();
            }

            public void Clear()
            {
                this.pixels = new List<PixelPoint>();
                this.Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                for (int i = 0; i < this.pixels.Count; i++)
                {
                    PixelPoint p = this.pixels[i];
                    e.Graphics.FillRectangle(Brushes.Black, p.X, p.Y, 1, 1);
                }
            }
        }

        // Input Garis
        private TextBox txtX1;
        private TextBox txtY1;
        private TextBox txtX2;
        private TextBox txtY2;
        private PixelCanvas canvasLineBasic;
        private PixelCanvas canvasLineDda;
        private PixelCanvas canvasLineBresenham;

        // Input Lingkaran
        private TextBox txtXc;
        private TextBox txtYc;
        private TextBox txtRadius;
        private PixelCanvas canvasCircleBasic;
        private PixelCanvas canvasCirclePolar;
        private PixelCanvas canvasCircleBresenham;

        public MainForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Praktikum 2 — Algoritma Penggambaran Objek Primitif";
            this.ClientSize = new Size(880, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // === BAGIAN 1: PENGGAMBARAN GARIS ===
            Label lblLineHeader = CreateHeaderLabel("PENGGAMBARAN GARIS", 16, 12);
            this.Controls.Add(lblLineHeader);

            this.txtX1 = CreateInputRow("X1", "20", 16, 44);
            this.txtY1 = CreateInputRow("Y1", "20", 104, 44);
            this.txtX2 = CreateInputRow("X2", "180", 16, 76);
            this.txtY2 = CreateInputRow("Y2", "150", 104, 76);

            Button btnDrawLine = new Button();
            btnDrawLine.Text = "Gambar";
            btnDrawLine.SetBounds(16, 114, 168, 28);
            btnDrawLine.Click += new EventHandler(OnDrawLineClick);
            this.Controls.Add(btnDrawLine);

            Button btnClearLine = new Button();
            btnClearLine.Text = "Bersihkan";
            btnClearLine.SetBounds(16, 148, 168, 28);
            btnClearLine.Click += new EventHandler(OnClearLineClick);
            this.Controls.Add(btnClearLine);

            this.canvasLineBasic = AddLabeledCanvas("DASAR", 206, 36, 208, 190);
            this.canvasLineDda = AddLabeledCanvas("DDA", 428, 36, 208, 190);
            this.canvasLineBresenham = AddLabeledCanvas("Bresenham", 650, 36, 208, 190);

            // === BAGIAN 2: PENGGAMBARAN LINGKARAN ===
            Label lblCircleHeader = CreateHeaderLabel("PENGGAMBARAN LINGKARAN", 16, 256);
            this.Controls.Add(lblCircleHeader);

            this.txtXc = CreateInputRow("Xc", "104", 16, 288);
            this.txtYc = CreateInputRow("Yc", "95", 104, 288);
            this.txtRadius = CreateInputRow("Radius", "65", 16, 320);

            Button btnDrawCircle = new Button();
            btnDrawCircle.Text = "Gambar";
            btnDrawCircle.SetBounds(16, 358, 168, 28);
            btnDrawCircle.Click += new EventHandler(OnDrawCircleClick);
            this.Controls.Add(btnDrawCircle);

            Button btnClearCircle = new Button();
            btnClearCircle.Text = "Bersihkan";
            btnClearCircle.SetBounds(16, 392, 168, 28);
            btnClearCircle.Click += new EventHandler(OnClearCircleClick);
            this.Controls.Add(btnClearCircle);

            this.canvasCircleBasic = AddLabeledCanvas("DASAR", 206, 280, 208, 190);
            this.canvasCirclePolar = AddLabeledCanvas("Polar", 428, 280, 208, 190);
            this.canvasCircleBresenham = AddLabeledCanvas("Bresenham", 650, 280, 208, 190);
        }

        private static Label CreateHeaderLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            return lbl;
        }

        private TextBox CreateInputRow(string labelText, string defaultValue, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y + 4);
            this.Controls.Add(lbl);

            int textOffset = labelText.Length > 3 ? 52 : 28;
            TextBox txt = new TextBox();
            txt.Text = defaultValue;
            txt.SetBounds(x + textOffset, y, 52, 22);
            this.Controls.Add(txt);
            return txt;
        }

        private PixelCanvas AddLabeledCanvas(string title, int x, int y, int width, int height)
        {
            Label lbl = new Label();
            lbl.Text = title;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.SetBounds(x, y, width, 18);
            this.Controls.Add(lbl);

            PixelCanvas canvas = new PixelCanvas();
            canvas.SetBounds(x, y + 20, width, height);
            this.Controls.Add(canvas);
            return canvas;
        }

        private void OnDrawLineClick(object sender, EventArgs e)
        {
            int x1;
            int y1;
            int x2;
            int y2;
            if (!int.TryParse(this.txtX1.Text.Trim(), out x1) ||
                !int.TryParse(this.txtY1.Text.Trim(), out y1) ||
                !int.TryParse(this.txtX2.Text.Trim(), out x2) ||
                !int.TryParse(this.txtY2.Text.Trim(), out y2))
            {
                MessageBox.Show(
                    "Masukkan nilai bilangan bulat yang valid untuk X1, Y1, X2, dan Y2.",
                    "Input Tidak Valid",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            this.canvasLineBasic.SetPixels(PrimitiveAlgorithms.LineBasic(x1, y1, x2, y2));
            this.canvasLineDda.SetPixels(PrimitiveAlgorithms.LineDda(x1, y1, x2, y2));
            this.canvasLineBresenham.SetPixels(PrimitiveAlgorithms.LineBresenham(x1, y1, x2, y2));
        }

        private void OnClearLineClick(object sender, EventArgs e)
        {
            this.canvasLineBasic.Clear();
            this.canvasLineDda.Clear();
            this.canvasLineBresenham.Clear();
        }

        private void OnDrawCircleClick(object sender, EventArgs e)
        {
            int xc;
            int yc;
            int radius;
            if (!int.TryParse(this.txtXc.Text.Trim(), out xc) ||
                !int.TryParse(this.txtYc.Text.Trim(), out yc) ||
                !int.TryParse(this.txtRadius.Text.Trim(), out radius) ||
                radius < 0)
            {
                MessageBox.Show(
                    "Masukkan nilai bilangan bulat yang valid untuk Xc, Yc, dan Radius (>= 0).",
                    "Input Tidak Valid",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            this.canvasCircleBasic.SetPixels(PrimitiveAlgorithms.CircleBasic(xc, yc, radius));
            this.canvasCirclePolar.SetPixels(PrimitiveAlgorithms.CirclePolar(xc, yc, radius));
            this.canvasCircleBresenham.SetPixels(PrimitiveAlgorithms.CircleBresenham(xc, yc, radius));
        }

        private void OnClearCircleClick(object sender, EventArgs e)
        {
            this.canvasCircleBasic.Clear();
            this.canvasCirclePolar.Clear();
            this.canvasCircleBresenham.Clear();
        }
    }
}
