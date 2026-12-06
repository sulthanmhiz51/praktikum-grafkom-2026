using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Praktikum1
{
    /// <summary>
    /// Method penggambaran GDI+ untuk Tugas 1 dan Tugas 2 Praktikum 1.
    /// </summary>
    public static class GdiRenderer
    {
        /// <summary>
        /// Tugas 1: Objek sederhana (Rumah Minimalis) — tepat 5 perintah GDI+ (syarat: 3..5).
        /// </summary>
        public static void DrawSimpleObject(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. FillPolygon — atap segitiga
            Point[] roof = new Point[]
            {
                new Point(180, 170),
                new Point(320, 70),
                new Point(460, 170)
            };
            using (SolidBrush roofBrush = new SolidBrush(Color.IndianRed))
            {
                g.FillPolygon(roofBrush, roof);
            }

            // 2. FillRectangle — dinding rumah
            Rectangle wall = new Rectangle(210, 170, 220, 170);
            using (SolidBrush wallBrush = new SolidBrush(Color.Wheat))
            {
                g.FillRectangle(wallBrush, wall);
            }

            // 3. DrawRectangle — garis tepi dinding
            using (Pen wallPen = new Pen(Color.SaddleBrown, 2f))
            {
                g.DrawRectangle(wallPen, wall);
            }

            // 4. FillRectangle — pintu rumah
            using (SolidBrush doorBrush = new SolidBrush(Color.Sienna))
            {
                g.FillRectangle(doorBrush, 292, 250, 56, 90);
            }

            // 5. FillEllipse — jendela bundar
            using (SolidBrush winBrush = new SolidBrush(Color.SkyBlue))
            {
                g.FillEllipse(winBrush, 298, 112, 44, 44);
            }
        }

        /// <summary>
        /// Tugas 2: Objek kompleks (Pemandangan Desa) — 11 perintah GDI+ berbeda (syarat: minimal 10).
        /// </summary>
        public static void DrawComplexObject(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. FillRectangle — langit, rumput, badan rumah, pintu, dan batang pohon
            using (SolidBrush sky = new SolidBrush(Color.LightSkyBlue))
            using (SolidBrush grass = new SolidBrush(Color.MediumSeaGreen))
            using (SolidBrush wall = new SolidBrush(Color.Wheat))
            using (SolidBrush wood = new SolidBrush(Color.SaddleBrown))
            {
                g.FillRectangle(sky, 0, 0, 700, 230);
                g.FillRectangle(grass, 0, 230, 700, 190);
                g.FillRectangle(wall, 90, 240, 140, 100);
                g.FillRectangle(wood, 142, 285, 36, 55);
                g.FillRectangle(wood, 575, 265, 18, 70);
            }

            // 2. FillPie — matahari terbit di cakrawala
            using (SolidBrush sun = new SolidBrush(Color.Gold))
            {
                g.FillPie(sun, 520, 180, 100, 100, 180f, 180f);
            }

            // 3. DrawLine — sinar matahari
            using (Pen ray = new Pen(Color.Orange, 2f))
            {
                g.DrawLine(ray, 570, 170, 570, 145);
                g.DrawLine(ray, 530, 185, 512, 168);
                g.DrawLine(ray, 610, 185, 628, 168);
            }

            // 4. FillPolygon — gunung dan atap rumah
            Point[] mountain = new Point[]
            {
                new Point(160, 230),
                new Point(340, 85),
                new Point(520, 230)
            };
            Point[] roof = new Point[]
            {
                new Point(75, 240),
                new Point(160, 175),
                new Point(245, 240)
            };
            using (SolidBrush mtnBrush = new SolidBrush(Color.SlateGray))
            using (SolidBrush roofBrush = new SolidBrush(Color.IndianRed))
            {
                g.FillPolygon(mtnBrush, mountain);
                g.FillPolygon(roofBrush, roof);
            }

            // 5. DrawPolygon — garis tepi gunung
            using (Pen mtnPen = new Pen(Color.DarkSlateGray, 2f))
            {
                g.DrawPolygon(mtnPen, mountain);
            }

            // 6. FillEllipse — awan di langit dan daun pohon
            using (SolidBrush cloud = new SolidBrush(Color.White))
            using (SolidBrush leaf = new SolidBrush(Color.ForestGreen))
            {
                g.FillEllipse(cloud, 60, 45, 70, 32);
                g.FillEllipse(cloud, 90, 32, 75, 38);
                g.FillEllipse(leaf, 545, 215, 78, 64);
            }

            // 7. FillPath — sungai berkelok menggunakan GraphicsPath
            using (GraphicsPath river = new GraphicsPath())
            {
                river.AddBezier(325, 230, 305, 290, 415, 325, 345, 420);
                river.AddLine(345, 420, 465, 420);
                river.AddBezier(465, 420, 480, 325, 385, 285, 365, 230);
                river.CloseFigure();
                using (SolidBrush water = new SolidBrush(Color.DodgerBlue))
                {
                    g.FillPath(water, river);
                }
            }

            // 8. DrawBezier — riak air sungai
            using (Pen ripple = new Pen(Color.LightCyan, 2f))
            {
                g.DrawBezier(ripple, 355, 270, 375, 285, 385, 310, 405, 325);
                g.DrawBezier(ripple, 395, 350, 420, 365, 425, 385, 410, 402);
            }

            // 9. DrawArc — burung terbang di langit
            using (Pen bird = new Pen(Color.Black, 1.8f))
            {
                g.DrawArc(bird, 230, 60, 16, 10, 180f, 180f);
                g.DrawArc(bird, 246, 60, 16, 10, 180f, 180f);
                g.DrawArc(bird, 430, 75, 16, 10, 180f, 180f);
                g.DrawArc(bird, 446, 75, 16, 10, 180f, 180f);
            }

            // 10. DrawRectangle — bingkai rumah dan jendela
            using (SolidBrush glass = new SolidBrush(Color.LightBlue))
            using (Pen frame = new Pen(Color.SaddleBrown, 2f))
            {
                g.FillRectangle(glass, 105, 265, 26, 26);
                g.FillRectangle(glass, 189, 265, 26, 26);
                g.DrawRectangle(frame, 90, 240, 140, 100);
                g.DrawRectangle(frame, 105, 265, 26, 26);
                g.DrawRectangle(frame, 189, 265, 26, 26);
            }

            // 11. DrawString — judul gambar
            using (Font font = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                g.DrawString("Pemandangan Desa (Tugas 2)", font, textBrush, 16f, 390f);
            }
        }
    }
}
