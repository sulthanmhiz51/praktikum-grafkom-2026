using System;
using System.Drawing;
using System.Windows.Forms;

namespace Praktikum1
{
    /// <summary>
    /// Form utama Praktikum 1 (GDI+) dengan 4 tab:
    /// 1. Latihan 1 — Basic Line (0,0) -> (200,200)
    /// 2. Latihan 2 — Galeri 20 Method GDI+
    /// 3. Tugas 1 — Objek Sederhana (Tepat 5 Perintah GDI+)
    /// 4. Tugas 2 — Objek Kompleks (16 Perintah GDI+ Unik)
    /// </summary>
    public class MainForm : Form
    {
        private TabControl tabControl;
        private DoubleBufferedPanel basicLinePanel;
        private DoubleBufferedPanel galleryPanel;
        private DoubleBufferedPanel simpleObjectPanel;
        private DoubleBufferedPanel complexObjectPanel;

        public MainForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Praktikum 1 — Pemrograman Dasar Grafis C# (GDI+)";
            this.Size = new Size(960, 680);
            this.MinimumSize = new Size(860, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            this.tabControl = new TabControl();
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // Tab 1 — Latihan 1 (Basic Line)
            TabPage tabBasicLine = new TabPage("Latihan 1: Basic Line");
            this.basicLinePanel = new DoubleBufferedPanel();
            this.basicLinePanel.Dock = DockStyle.Fill;
            this.basicLinePanel.BackColor = Color.White;
            this.basicLinePanel.Paint += new PaintEventHandler(OnBasicLinePaint);
            tabBasicLine.Controls.Add(this.basicLinePanel);

            // Tab 2 — Latihan 2 (GDI+ Methods Gallery)
            TabPage tabGallery = new TabPage("Latihan 2: 20 Method GDI+");
            this.galleryPanel = new DoubleBufferedPanel();
            this.galleryPanel.Dock = DockStyle.Fill;
            this.galleryPanel.BackColor = Color.FromArgb(245, 247, 250);
            this.galleryPanel.Paint += new PaintEventHandler(OnGalleryPaint);
            tabGallery.Controls.Add(this.galleryPanel);

            // Tab 3 — Tugas 1 (Simple Meaningful Object — 3 to 5 GDI+ Commands)
            TabPage tabSimple = new TabPage("Tugas 1: Objek Sederhana (5 Perintah)");
            Label simpleInfoLabel = CreateHeaderLabel(
                "Tugas 1 — Rumah Minimalis (Tepat 5 perintah GDI+: FillPolygon, FillRectangle, DrawRectangle, FillRectangle, FillEllipse)");
            this.simpleObjectPanel = new DoubleBufferedPanel();
            this.simpleObjectPanel.Dock = DockStyle.Fill;
            this.simpleObjectPanel.BackColor = Color.White;
            this.simpleObjectPanel.Paint += new PaintEventHandler(OnSimpleObjectPaint);
            tabSimple.Controls.Add(this.simpleObjectPanel);
            tabSimple.Controls.Add(simpleInfoLabel);

            // Tab 4 — Tugas 2 (Complex Meaningful Object — >= 10 Distinct GDI+ Commands)
            TabPage tabComplex = new TabPage("Tugas 2: Objek Kompleks (16 Perintah)");
            Label complexInfoLabel = CreateHeaderLabel(
                "Tugas 2 — Pemandangan Desa & Sungai (16 perintah GDI+ unik: FillRectangle, FillPie, DrawLine, FillPolygon, DrawPolygon, FillEllipse, FillPath, DrawBezier, DrawArc, FillRegion, DrawPath, FillRectangles, DrawRectangle, DrawEllipse, DrawCurve, DrawString)");
            this.complexObjectPanel = new DoubleBufferedPanel();
            this.complexObjectPanel.Dock = DockStyle.Fill;
            this.complexObjectPanel.BackColor = Color.FromArgb(238, 242, 247);
            this.complexObjectPanel.Paint += new PaintEventHandler(OnComplexObjectPaint);
            tabComplex.Controls.Add(this.complexObjectPanel);
            tabComplex.Controls.Add(complexInfoLabel);

            this.tabControl.TabPages.Add(tabBasicLine);
            this.tabControl.TabPages.Add(tabGallery);
            this.tabControl.TabPages.Add(tabSimple);
            this.tabControl.TabPages.Add(tabComplex);

            this.Controls.Add(this.tabControl);
        }

        private static Label CreateHeaderLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Dock = DockStyle.Top;
            lbl.Height = 36;
            lbl.Padding = new Padding(12, 8, 12, 6);
            lbl.BackColor = Color.FromArgb(241, 245, 249);
            lbl.ForeColor = Color.FromArgb(30, 41, 59);
            lbl.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.BorderStyle = BorderStyle.FixedSingle;
            return lbl;
        }

        private void OnBasicLinePaint(object sender, PaintEventArgs e)
        {
            GdiRenderer.DrawBasicLine(e.Graphics, this.basicLinePanel.ClientSize);
        }

        private void OnGalleryPaint(object sender, PaintEventArgs e)
        {
            GdiRenderer.DrawMethodsGallery(e.Graphics, this.galleryPanel.ClientSize);
        }

        private void OnSimpleObjectPaint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            // Pusatkan kanvas virtual 640x420 di tengah panel
            int offsetX = Math.Max(0, (this.simpleObjectPanel.ClientSize.Width - 640) / 2);
            int offsetY = Math.Max(0, (this.simpleObjectPanel.ClientSize.Height - 420) / 2);
            e.Graphics.TranslateTransform(offsetX, offsetY);

            GdiRenderer.DrawSimpleObject(e.Graphics);
        }

        private void OnComplexObjectPaint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.FromArgb(238, 242, 247));

            // Pusatkan adegan virtual 800x480 di tengah panel
            int offsetX = Math.Max(0, (this.complexObjectPanel.ClientSize.Width - 800) / 2);
            int offsetY = Math.Max(0, (this.complexObjectPanel.ClientSize.Height - 480) / 2);
            e.Graphics.TranslateTransform(offsetX, offsetY);

            GdiRenderer.DrawComplexObject(e.Graphics);
        }
    }
}
