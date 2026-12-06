using System;
using System.Drawing;
using System.Windows.Forms;

namespace Praktikum1
{
    /// <summary>
    /// Form sederhana Praktikum 1 berisi 2 tab: Tugas 1 (Objek Sederhana) dan Tugas 2 (Objek Kompleks).
    /// </summary>
    public class MainForm : Form
    {
        private class CanvasPanel : Panel
        {
            public CanvasPanel()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
            }
        }

        public MainForm()
        {
            this.Text = "Praktikum 1 — Tugas GDI+";
            this.ClientSize = new Size(720, 460);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            // Tab Tugas 1: Objek Sederhana (5 perintah GDI+)
            TabPage tabTugas1 = new TabPage("Tugas 1: Objek Sederhana");
            CanvasPanel panel1 = new CanvasPanel();
            panel1.Dock = DockStyle.Fill;
            panel1.BackColor = Color.White;
            panel1.Paint += new PaintEventHandler(OnTugas1Paint);
            tabTugas1.Controls.Add(panel1);

            // Tab Tugas 2: Objek Kompleks (11 perintah GDI+ unik)
            TabPage tabTugas2 = new TabPage("Tugas 2: Objek Kompleks");
            CanvasPanel panel2 = new CanvasPanel();
            panel2.Dock = DockStyle.Fill;
            panel2.BackColor = Color.White;
            panel2.Paint += new PaintEventHandler(OnTugas2Paint);
            tabTugas2.Controls.Add(panel2);

            tabs.TabPages.Add(tabTugas1);
            tabs.TabPages.Add(tabTugas2);
            this.Controls.Add(tabs);
        }

        private void OnTugas1Paint(object sender, PaintEventArgs e)
        {
            GdiRenderer.DrawSimpleObject(e.Graphics);
        }

        private void OnTugas2Paint(object sender, PaintEventArgs e)
        {
            GdiRenderer.DrawComplexObject(e.Graphics);
        }
    }
}
