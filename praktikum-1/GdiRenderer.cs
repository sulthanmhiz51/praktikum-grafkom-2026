using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Praktikum1
{
    /// <summary>
    /// Modul penggambaran GDI+ untuk Praktikum 1 (Latihan 1, Latihan 2, Tugas 1, dan Tugas 2).
    /// Seluruh method menerima objek Graphics sehingga dapat dipanggil dari event Paint
    /// maupun dirender ke off-screen Bitmap.
    /// </summary>
    public static class GdiRenderer
    {
        /// <summary>
        /// Tab 1 — Latihan 1: Garis diagonal dasar dari (0, 0) ke (200, 200)
        /// disertai petunjuk sistem koordinat layar GDI+ dengan titik asal (0, 0) di kiri-atas.
        /// </summary>
        public static void DrawBasicLine(Graphics g, Size canvasSize)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int width = canvasSize.Width;
            int height = canvasSize.Height;

            // 1. Gambar grid bantu tiap 50 piksel untuk memperjelas koordinat GDI+
            using (Pen gridPen = new Pen(Color.FromArgb(235, 238, 242), 1f))
            {
                for (int x = 50; x < width; x += 50)
                {
                    g.DrawLine(gridPen, x, 0, x, height);
                }
                for (int y = 50; y < height; y += 50)
                {
                    g.DrawLine(gridPen, 0, y, width, y);
                }
            }

            // 2. Gambar penanda sumbu X (ke kanan) dan sumbu Y (ke bawah) dari titik asal (0, 0)
            using (Pen axisPen = new Pen(Color.SteelBlue, 2f))
            {
                axisPen.EndCap = LineCap.ArrowAnchor;
                g.DrawLine(axisPen, 1, 1, Math.Min(320, width - 20), 1);
                g.DrawLine(axisPen, 1, 1, 1, Math.Min(300, height - 20));
            }

            // 3. Implementasi contoh dasar modul: garis hitam dari (0, 0) ke (200, 200)
            using (Pen p = new Pen(Color.Black, 2f))
            {
                g.DrawLine(p, 0, 0, 200, 200);
            }

            // 4. Tandai titik ujung garis (0, 0) dan (200, 200)
            using (SolidBrush pointBrush = new SolidBrush(Color.Crimson))
            {
                g.FillEllipse(pointBrush, -4, -4, 9, 9);
                g.FillEllipse(pointBrush, 196, 196, 9, 9);
            }

            // 5. Tampilkan label koordinat keempat sudut kanvas dan ujung garis
            using (Font labelFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (SolidBrush accentBrush = new SolidBrush(Color.Crimson))
            using (SolidBrush axisBrush = new SolidBrush(Color.SteelBlue))
            using (StringFormat rightAlign = new StringFormat())
            {
                rightAlign.Alignment = StringAlignment.Far;

                // Label origin kiri-atas & titik ujung (200, 200)
                g.DrawString("(0, 0) — Origin (Kiri-Atas)", labelFont, accentBrush, 10f, 8f);
                g.DrawString("(200, 200)", labelFont, accentBrush, 208f, 192f);

                // Label arah sumbu
                g.DrawString("X+ (ke kanan)", subFont, axisBrush, 235f, 8f);
                g.DrawString("Y+ (ke bawah)", subFont, axisBrush, 8f, 265f);

                // Label tiga sudut lainnya sesuai sistem koordinat GDI+
                string topRightText = string.Format("({0}, 0) — Kanan-Atas", width);
                string bottomLeftText = string.Format("(0, {0}) — Kiri-Bawah", height);
                string bottomRightText = string.Format("({0}, {1}) — Kanan-Bawah", width, height);

                g.DrawString(topRightText, labelFont, textBrush, width - 10f, 8f, rightAlign);
                g.DrawString(bottomLeftText, labelFont, textBrush, 10f, height - 24f);
                g.DrawString(bottomRightText, labelFont, textBrush, width - 10f, height - 24f, rightAlign);

                // Kotak keterangan singkat contoh dasar modul
                Rectangle infoRect = new Rectangle(Math.Max(260, width - 350), 60, 320, 125);
                if (width >= 600 && height >= 240)
                {
                    using (SolidBrush boxBg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                    using (Pen boxBorder = new Pen(Color.FromArgb(203, 213, 225), 1f))
                    using (Font codeFont = new Font("Consolas", 8.5f, FontStyle.Regular))
                    {
                        g.FillRectangle(boxBg, infoRect);
                        g.DrawRectangle(boxBorder, infoRect);

                        g.DrawString("Latihan 1 — Contoh Dasar GDI+", labelFont, textBrush, infoRect.X + 12f, infoRect.Y + 10f);
                        g.DrawString(
                            "Pen p = new Pen(Color.Black, 2f);\n" +
                            "g.DrawLine(p, 0, 0, 200, 200);\n\n" +
                            "Digambar pada event Paint (e.Graphics)\n" +
                            "agar tetap persisten saat repaint/resize.",
                            codeFont,
                            textBrush,
                            infoRect.X + 12f,
                            infoRect.Y + 34f);
                    }
                }
            }
        }

        /// <summary>
        /// Membuat gambar Bitmap sederhana di memori untuk demonstrasi Graphics.DrawImage
        /// tanpa memerlukan file gambar eksternal.
        /// </summary>
        public static Bitmap CreateSampleBitmap(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics bg = Graphics.FromImage(bmp))
            {
                bg.SmoothingMode = SmoothingMode.AntiAlias;

                // Latar langit gradasi
                using (LinearGradientBrush sky = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.SkyBlue,
                    Color.LightYellow,
                    LinearGradientMode.Vertical))
                {
                    bg.FillRectangle(sky, 0, 0, width, height);
                }

                // Matahari kecil
                using (SolidBrush sun = new SolidBrush(Color.Gold))
                {
                    bg.FillEllipse(sun, width - 22, 6, 14, 14);
                }

                // Dua bukit hijau
                using (SolidBrush hill1 = new SolidBrush(Color.SeaGreen))
                using (SolidBrush hill2 = new SolidBrush(Color.ForestGreen))
                {
                    bg.FillEllipse(hill1, -10, height - 24, width - 10, 34);
                    bg.FillEllipse(hill2, width / 3, height - 20, width, 32);
                }

                // Bingkai tipis
                using (Pen border = new Pen(Color.DarkSlateGray, 1f))
                {
                    bg.DrawRectangle(border, 0, 0, width - 1, height - 1);
                }
            }
            return bmp;
        }

        /// <summary>
        /// Tab 2 — Latihan 2: Galeri lengkap seluruh 20 method GDI+ (13 Draw* dan 7 Fill*)
        /// dalam grid 5 kolom x 4 baris yang rapi dengan label nama method menggunakan DrawString.
        /// </summary>
        public static void DrawMethodsGallery(Graphics g, Size canvasSize)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(245, 247, 250));

            const int cols = 5;
            const int rows = 4;
            const int outerPad = 14;
            const int gap = 10;

            int availW = Math.Max(700, canvasSize.Width) - (outerPad * 2) - (gap * (cols - 1));
            int availH = Math.Max(460, canvasSize.Height) - (outerPad * 2) - (gap * (rows - 1));
            int cellW = availW / cols;
            int cellH = availH / rows;

            string[] methodNames = new string[]
            {
                "1. DrawArc",
                "2. DrawBezier",
                "3. DrawBeziers",
                "4. DrawClosedCurve",
                "5. DrawCurve",
                "6. DrawEllipse",
                "7. DrawImage",
                "8. DrawLine",
                "9. DrawPath",
                "10. DrawPie",
                "11. DrawPolygon",
                "12. DrawRectangle",
                "13. DrawString",
                "14. FillEllipse",
                "15. FillPath",
                "16. FillPie",
                "17. FillPolygon",
                "18. FillRectangle",
                "19. FillRectangles",
                "20. FillRegion"
            };

            using (SolidBrush cardBg = new SolidBrush(Color.White))
            using (Pen cardBorder = new Pen(Color.FromArgb(209, 217, 226), 1f))
            using (Pen drawPen = new Pen(Color.FromArgb(37, 99, 235), 2.2f))
            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(16, 185, 129)))
            using (SolidBrush altFillBrush = new SolidBrush(Color.FromArgb(245, 158, 11)))
            using (SolidBrush labelBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (Font labelFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (Font sampleFont = new Font("Georgia", 13f, FontStyle.Bold | FontStyle.Italic))
            using (StringFormat centerFormat = new StringFormat())
            {
                centerFormat.Alignment = StringAlignment.Center;
                centerFormat.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < 20; i++)
                {
                    int row = i / cols;
                    int col = i % cols;

                    int cx = outerPad + col * (cellW + gap);
                    int cy = outerPad + row * (cellH + gap);
                    Rectangle cardRect = new Rectangle(cx, cy, cellW, cellH);

                    // Kartu latar belakang sel
                    g.FillRectangle(cardBg, cardRect);
                    g.DrawRectangle(cardBorder, cardRect);

                    // Area gambar di dalam kartu (sisakan 24px di bawah untuk label)
                    int padX = 16;
                    int padTop = 12;
                    int labelH = 24;
                    Rectangle drawArea = new Rectangle(
                        cx + padX,
                        cy + padTop,
                        Math.Max(40, cellW - (padX * 2)),
                        Math.Max(36, cellH - padTop - labelH - 4));

                    int x = drawArea.X;
                    int y = drawArea.Y;
                    int w = drawArea.Width;
                    int h = drawArea.Height;

                    switch (i)
                    {
                        case 0: // DrawArc
                            g.DrawArc(drawPen, x + 6, y + 6, w - 12, h - 4, 195f, 150f);
                            break;

                        case 1: // DrawBezier
                            g.DrawBezier(
                                drawPen,
                                new Point(x + 4, y + h - 8),
                                new Point(x + w / 3, y - 4),
                                new Point(x + (2 * w) / 3, y + h + 4),
                                new Point(x + w - 4, y + 8));
                            break;

                        case 2: // DrawBeziers (7 titik = 2 segmen kubik Bezier)
                            Point[] beziers = new Point[]
                            {
                                new Point(x + 4, y + h / 2),
                                new Point(x + w / 6, y + 2),
                                new Point(x + w / 3, y + 2),
                                new Point(x + w / 2, y + h / 2),
                                new Point(x + (2 * w) / 3, y + h - 2),
                                new Point(x + (5 * w) / 6, y + h - 2),
                                new Point(x + w - 4, y + h / 2)
                            };
                            g.DrawBeziers(drawPen, beziers);
                            break;

                        case 3: // DrawClosedCurve
                            Point[] closedPts = new Point[]
                            {
                                new Point(x + w / 2, y + 4),
                                new Point(x + w - 10, y + h / 3),
                                new Point(x + (3 * w) / 4, y + h - 6),
                                new Point(x + w / 4, y + h - 6),
                                new Point(x + 10, y + h / 3)
                            };
                            g.DrawClosedCurve(drawPen, closedPts);
                            break;

                        case 4: // DrawCurve
                            Point[] curvePts = new Point[]
                            {
                                new Point(x + 4, y + (3 * h) / 4),
                                new Point(x + w / 4, y + 8),
                                new Point(x + w / 2, y + h - 8),
                                new Point(x + (3 * w) / 4, y + 10),
                                new Point(x + w - 4, y + h / 2)
                            };
                            g.DrawCurve(drawPen, curvePts);
                            break;

                        case 5: // DrawEllipse
                            g.DrawEllipse(drawPen, x + 8, y + 6, w - 16, h - 12);
                            break;

                        case 6: // DrawImage (menggunakan Bitmap in-memory)
                            using (Bitmap sampleBmp = CreateSampleBitmap(Math.Max(48, w - 16), Math.Max(36, h - 10)))
                            {
                                g.DrawImage(sampleBmp, new Rectangle(x + 8, y + 5, w - 16, h - 10));
                            }
                            break;

                        case 7: // DrawLine
                            g.DrawLine(drawPen, x + 8, y + h - 8, x + w - 8, y + 8);
                            break;

                        case 8: // DrawPath
                            using (GraphicsPath path = new GraphicsPath())
                            {
                                path.AddLine(x + 10, y + h - 8, x + 10, y + 14);
                                path.AddArc(x + 10, y + 4, w - 20, 24, 180f, 180f);
                                path.AddLine(x + w - 10, y + 14, x + w - 10, y + h - 8);
                                path.CloseFigure();
                                g.DrawPath(drawPen, path);
                            }
                            break;

                        case 9: // DrawPie
                            g.DrawPie(drawPen, x + 12, y + 4, w - 24, h - 8, 35f, 290f);
                            break;

                        case 10: // DrawPolygon (segilima)
                            Point[] polyPts = new Point[]
                            {
                                new Point(x + w / 2, y + 4),
                                new Point(x + w - 10, y + (2 * h) / 5),
                                new Point(x + (3 * w) / 4, y + h - 6),
                                new Point(x + w / 4, y + h - 6),
                                new Point(x + 10, y + (2 * h) / 5)
                            };
                            g.DrawPolygon(drawPen, polyPts);
                            break;

                        case 11: // DrawRectangle
                            g.DrawRectangle(drawPen, x + 10, y + 8, w - 20, h - 16);
                            break;

                        case 12: // DrawString
                            using (SolidBrush purpleBrush = new SolidBrush(Color.Indigo))
                            {
                                g.DrawString("GDI+ C#", sampleFont, purpleBrush, drawArea, centerFormat);
                            }
                            break;

                        case 13: // FillEllipse
                            g.FillEllipse(fillBrush, x + 8, y + 6, w - 16, h - 12);
                            break;

                        case 14: // FillPath (bentuk perisai / kubah)
                            using (GraphicsPath fillPath = new GraphicsPath())
                            {
                                fillPath.AddArc(x + 12, y + 4, w - 24, h / 2, 180f, 180f);
                                fillPath.AddLine(x + w - 12, y + h / 4 + 4, x + w / 2, y + h - 4);
                                fillPath.AddLine(x + w / 2, y + h - 4, x + 12, y + h / 4 + 4);
                                fillPath.CloseFigure();
                                g.FillPath(fillBrush, fillPath);
                            }
                            break;

                        case 15: // FillPie
                            g.FillPie(altFillBrush, x + 12, y + 4, w - 24, h - 8, -45f, 270f);
                            break;

                        case 16: // FillPolygon (segi enam / heksagon)
                            Point[] hexPts = new Point[]
                            {
                                new Point(x + w / 4, y + 6),
                                new Point(x + (3 * w) / 4, y + 6),
                                new Point(x + w - 8, y + h / 2),
                                new Point(x + (3 * w) / 4, y + h - 6),
                                new Point(x + w / 4, y + h - 6),
                                new Point(x + 8, y + h / 2)
                            };
                            g.FillPolygon(fillBrush, hexPts);
                            break;

                        case 17: // FillRectangle
                            g.FillRectangle(fillBrush, x + 10, y + 8, w - 20, h - 16);
                            break;

                        case 18: // FillRectangles (3 batang grafik)
                            int barW = Math.Max(12, (w - 32) / 3);
                            Rectangle[] rects = new Rectangle[]
                            {
                                new Rectangle(x + 10, y + h / 2, barW, h / 2 - 4),
                                new Rectangle(x + 16 + barW, y + h / 4, barW, (3 * h) / 4 - 4),
                                new Rectangle(x + 22 + (barW * 2), y + 6, barW, h - 10)
                            };
                            g.FillRectangles(altFillBrush, rects);
                            break;

                        case 19: // FillRegion (persegi panjang luar dikurangi bagian tengah)
                            using (Region rgn = new Region(new Rectangle(x + 10, y + 6, w - 20, h - 12)))
                            {
                                rgn.Exclude(new Rectangle(x + 26, y + 18, Math.Max(10, w - 52), Math.Max(8, h - 36)));
                                g.FillRegion(fillBrush, rgn);
                            }
                            break;
                    }

                    // Label nama method di bagian bawah sel menggunakan DrawString
                    Rectangle labelRect = new Rectangle(cx + 4, cy + cellH - labelH - 2, cellW - 8, labelH);
                    g.DrawString(methodNames[i], labelFont, labelBrush, labelRect, centerFormat);
                }
            }
        }

        /// <summary>
        /// Tab 3 — Tugas 1: Objek Bermakna Sederhana ("Rumah Minimalis").
        /// BATASAN KETAT: Menggunakan tepat 5 perintah gambar GDI+ (rentang wajib 3 s.d. 5 perintah).
        /// Dirancang dalam ruang koordinat 640x420 agar dapat dirender ke kanvas maupun off-screen Bitmap.
        /// </summary>
        public static void DrawSimpleObject(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // [Perintah GDI+ #1] FillPolygon: Atap rumah berbentuk segitiga
            Point[] roofPoints = new Point[]
            {
                new Point(160, 180),
                new Point(320, 60),
                new Point(480, 180)
            };
            using (SolidBrush roofBrush = new SolidBrush(Color.IndianRed))
            {
                g.FillPolygon(roofBrush, roofPoints);
            }

            // [Perintah GDI+ #2] FillRectangle: Badan/dinding utama rumah
            Rectangle wallRect = new Rectangle(200, 180, 240, 190);
            using (SolidBrush wallBrush = new SolidBrush(Color.Wheat))
            {
                g.FillRectangle(wallBrush, wallRect);
            }

            // [Perintah GDI+ #3] DrawRectangle: Garis tepi dinding rumah
            using (Pen wallBorderPen = new Pen(Color.SaddleBrown, 3f))
            {
                g.DrawRectangle(wallBorderPen, wallRect);
            }

            // [Perintah GDI+ #4] FillRectangle: Pintu depan rumah
            Rectangle doorRect = new Rectangle(290, 260, 60, 110);
            using (SolidBrush doorBrush = new SolidBrush(Color.Sienna))
            {
                g.FillRectangle(doorBrush, doorRect);
            }

            // [Perintah GDI+ #5] FillEllipse: Jendela bundar di loteng atap
            Rectangle atticWindowRect = new Rectangle(298, 112, 44, 44);
            using (SolidBrush windowBrush = new SolidBrush(Color.SkyBlue))
            {
                g.FillEllipse(windowBrush, atticWindowRect);
            }

            // Total perintah GDI+ pada DrawSimpleObject: 5 (memenuhi syarat 3..5 perintah).
        }

        /// <summary>
        /// Tab 4 — Tugas 2: Objek/Adegan Bermakna Kompleks ("Pemandangan Desa & Sungai").
        /// BATASAN KETAT: Menggunakan 16 perintah gambar GDI+ yang berbeda (minimal 10 perintah unik),
        /// diberi nomor dan komentar berurutan. Dirancang dalam ruang koordinat 800x480.
        /// </summary>
        public static void DrawComplexObject(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // [Perintah #1 — FillRectangle] Latar langit gradasi dan hamparan padang rumput
            using (LinearGradientBrush skyBrush = new LinearGradientBrush(
                new Rectangle(0, 0, 800, 270),
                Color.FromArgb(56, 152, 236),
                Color.FromArgb(196, 232, 255),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(skyBrush, 0, 0, 800, 270);
            }
            using (LinearGradientBrush grassBrush = new LinearGradientBrush(
                new Rectangle(0, 270, 800, 210),
                Color.FromArgb(98, 184, 78),
                Color.FromArgb(46, 125, 50),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(grassBrush, 0, 270, 800, 210);
            }

            // [Perintah #2 — FillPie] Matahari pagi setengah lingkaran terbit di cakrawala
            using (SolidBrush sunBrush = new SolidBrush(Color.FromArgb(255, 214, 70)))
            {
                g.FillPie(sunBrush, 560, 210, 120, 120, 180f, 180f);
            }

            // [Perintah #3 — DrawLine] Sinar matahari yang memancar dari pusat matahari (620, 270)
            using (Pen rayPen = new Pen(Color.FromArgb(255, 224, 102), 2.5f))
            {
                g.DrawLine(rayPen, 620, 195, 620, 168);
                g.DrawLine(rayPen, 575, 208, 555, 186);
                g.DrawLine(rayPen, 665, 208, 685, 186);
                g.DrawLine(rayPen, 548, 240, 520, 232);
                g.DrawLine(rayPen, 692, 240, 720, 232);
            }

            // [Perintah #4 — FillPolygon] Pegunungan kembar beserta puncak bersalju
            Point[] mountainBack = new Point[]
            {
                new Point(0, 270),
                new Point(155, 110),
                new Point(320, 270)
            };
            Point[] mountainFront = new Point[]
            {
                new Point(220, 270),
                new Point(415, 90),
                new Point(605, 270)
            };
            Point[] snowCap = new Point[]
            {
                new Point(415, 90),
                new Point(372, 130),
                new Point(398, 124),
                new Point(415, 138),
                new Point(432, 124),
                new Point(458, 130)
            };
            using (SolidBrush mtnBackBrush = new SolidBrush(Color.FromArgb(78, 108, 138)))
            using (SolidBrush mtnFrontBrush = new SolidBrush(Color.FromArgb(62, 92, 122)))
            using (SolidBrush snowBrush = new SolidBrush(Color.FromArgb(245, 250, 255)))
            {
                g.FillPolygon(mtnBackBrush, mountainBack);
                g.FillPolygon(mtnFrontBrush, mountainFront);
                g.FillPolygon(snowBrush, snowCap);
            }

            // [Perintah #5 — DrawPolygon] Garis kontur lereng pegunungan
            using (Pen mtnOutline = new Pen(Color.FromArgb(44, 68, 92), 2f))
            {
                g.DrawPolygon(mtnOutline, mountainBack);
                g.DrawPolygon(mtnOutline, mountainFront);
            }

            // [Perintah #6 — FillEllipse] Awan putih berlapis di langit & tajuk pepohonan
            using (SolidBrush cloudBrush = new SolidBrush(Color.FromArgb(240, 255, 255, 255)))
            {
                // Awan kiri
                g.FillEllipse(cloudBrush, 55, 42, 65, 34);
                g.FillEllipse(cloudBrush, 82, 28, 72, 42);
                g.FillEllipse(cloudBrush, 122, 42, 60, 32);

                // Awan kanan
                g.FillEllipse(cloudBrush, 520, 52, 58, 30);
                g.FillEllipse(cloudBrush, 545, 38, 66, 38);
                g.FillEllipse(cloudBrush, 584, 52, 54, 28);
            }

            // [Perintah #7 — FillPath] Sungai berkelok menggunakan GraphicsPath (kurva Bezier)
            using (GraphicsPath riverPath = new GraphicsPath())
            {
                riverPath.AddBezier(
                    new Point(350, 270),
                    new Point(330, 325),
                    new Point(455, 365),
                    new Point(375, 480));
                riverPath.AddLine(375, 480, 545, 480);
                riverPath.AddBezier(
                    new Point(545, 480),
                    new Point(560, 365),
                    new Point(425, 320),
                    new Point(395, 270));
                riverPath.CloseFigure();

                using (LinearGradientBrush riverBrush = new LinearGradientBrush(
                    new Rectangle(320, 270, 250, 210),
                    Color.FromArgb(72, 169, 230),
                    Color.FromArgb(29, 108, 178),
                    LinearGradientMode.Vertical))
                {
                    g.FillPath(riverBrush, riverPath);
                }
            }

            // [Perintah #8 — DrawBezier] Riak aliran air pada permukaan sungai
            using (Pen ripplePen = new Pen(Color.FromArgb(190, 232, 255), 2f))
            {
                g.DrawBezier(ripplePen, 368, 295, 385, 305, 395, 325, 412, 338);
                g.DrawBezier(ripplePen, 425, 365, 455, 382, 468, 405, 445, 432);
                g.DrawBezier(ripplePen, 465, 415, 488, 432, 495, 452, 478, 468);
            }

            // [Perintah #9 — DrawArc] Burung-burung terbang di langit (pasangan sayap lengkung)
            using (Pen birdPen = new Pen(Color.FromArgb(45, 55, 72), 2f))
            {
                // Burung 1
                g.DrawArc(birdPen, 250, 62, 18, 12, 180f, 180f);
                g.DrawArc(birdPen, 268, 62, 18, 12, 180f, 180f);
                // Burung 2
                g.DrawArc(birdPen, 302, 48, 16, 10, 180f, 180f);
                g.DrawArc(birdPen, 318, 48, 16, 10, 180f, 180f);
                // Burung 3
                g.DrawArc(birdPen, 470, 82, 18, 12, 180f, 180f);
                g.DrawArc(birdPen, 488, 82, 18, 12, 180f, 180f);
            }

            // [Perintah #10 — FillRegion] Badan rumah desa + cerobong menggunakan operasi gabungan Region
            using (Region cottageRegion = new Region(new Rectangle(85, 295, 165, 115)))
            {
                // Gabungkan cerobong asap ke dalam Region rumah
                cottageRegion.Union(new Rectangle(205, 228, 24, 67));
                using (SolidBrush cottageBrush = new SolidBrush(Color.FromArgb(250, 240, 215)))
                {
                    g.FillRegion(cottageBrush, cottageRegion);
                }
            }

            // [Perintah #11 — DrawPath] Atap rumah berbentuk trapesium/pelana dengan GraphicsPath
            using (GraphicsPath roofPath = new GraphicsPath())
            {
                roofPath.AddLine(68, 298, 168, 224);
                roofPath.AddLine(168, 224, 268, 298);
                roofPath.CloseFigure();

                using (SolidBrush roofFill = new SolidBrush(Color.FromArgb(184, 64, 52)))
                using (Pen roofOutline = new Pen(Color.FromArgb(120, 36, 28), 2.5f))
                {
                    g.FillPath(roofFill, roofPath);
                    g.DrawPath(roofOutline, roofPath);
                }
            }

            // [Perintah #12 — FillRectangles] Tiang pagar kayu dan batang pohon digambar serentak
            Rectangle[] woodRects = new Rectangle[]
            {
                // Batang 2 pohon di sisi kanan sungai
                new Rectangle(640, 320, 20, 75),
                new Rectangle(720, 305, 22, 85),
                // Deretan tiang pagar kayu di sebelah rumah
                new Rectangle(256, 362, 10, 46),
                new Rectangle(274, 362, 10, 46),
                new Rectangle(292, 362, 10, 46),
                new Rectangle(310, 362, 10, 46),
                // Palang horizontal pagar
                new Rectangle(252, 374, 72, 6),
                new Rectangle(252, 392, 72, 6),
                // Pintu rumah
                new Rectangle(148, 344, 38, 66)
            };
            using (SolidBrush woodBrush = new SolidBrush(Color.SaddleBrown))
            {
                g.FillRectangles(woodBrush, woodRects);
            }

            // [Perintah #13 — DrawRectangle] Bingkai dinding rumah, pintu, dan jendela
            using (SolidBrush glassBrush = new SolidBrush(Color.LightSkyBlue))
            using (Pen framePen = new Pen(Color.FromArgb(92, 54, 24), 2f))
            {
                Rectangle leftWin = new Rectangle(102, 326, 32, 32);
                Rectangle rightWin = new Rectangle(200, 326, 32, 32);
                g.FillRectangle(glassBrush, leftWin);
                g.FillRectangle(glassBrush, rightWin);

                g.DrawRectangle(framePen, 85, 295, 165, 115);
                g.DrawRectangle(framePen, 148, 344, 38, 66);
                g.DrawRectangle(framePen, leftWin);
                g.DrawRectangle(framePen, rightWin);
            }

            // Tajuk daun dua pohon di kanan (menggunakan FillEllipse + DrawEllipse)
            using (SolidBrush leafDark = new SolidBrush(Color.FromArgb(34, 120, 52)))
            using (SolidBrush leafLight = new SolidBrush(Color.FromArgb(56, 161, 74)))
            using (Pen leafOutline = new Pen(Color.FromArgb(24, 88, 38), 1.8f))
            {
                // Pohon 1
                g.FillEllipse(leafDark, 610, 268, 80, 68);
                g.FillEllipse(leafLight, 622, 250, 56, 52);

                // Pohon 2
                g.FillEllipse(leafDark, 690, 248, 84, 74);
                g.FillEllipse(leafLight, 704, 232, 58, 54);

                // [Perintah #14 — DrawEllipse] Garis kontur tajuk pohon & jendela loteng bundar
                g.DrawEllipse(leafOutline, 610, 268, 80, 68);
                g.DrawEllipse(leafOutline, 690, 248, 84, 74);
                using (SolidBrush atticGlass = new SolidBrush(Color.LightGoldenrodYellow))
                using (Pen atticPen = new Pen(Color.FromArgb(120, 36, 28), 2f))
                {
                    g.FillEllipse(atticGlass, 155, 252, 26, 26);
                    g.DrawEllipse(atticPen, 155, 252, 26, 26);
                }
            }

            // [Perintah #15 — DrawCurve] Kontur perbukitan rumput dan jalan setapak melengkung
            using (Pen hillContourPen = new Pen(Color.FromArgb(40, 110, 44), 2.5f))
            using (Pen pathBorderPen = new Pen(Color.FromArgb(180, 148, 102), 3f))
            {
                Point[] hillPts = new Point[]
                {
                    new Point(0, 282),
                    new Point(110, 272),
                    new Point(240, 286),
                    new Point(350, 272)
                };
                g.DrawCurve(hillContourPen, hillPts);

                Point[] footPathPts = new Point[]
                {
                    new Point(167, 412),
                    new Point(185, 434),
                    new Point(235, 452),
                    new Point(310, 466)
                };
                g.DrawCurve(pathBorderPen, footPathPts);
            }

            // [Perintah #16 — DrawString] Judul adegan di sudut kiri-bawah
            using (SolidBrush bannerBg = new SolidBrush(Color.FromArgb(170, 20, 32, 46)))
            using (Font titleFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.White))
            {
                g.FillRectangle(bannerBg, 14, 436, 336, 30);
                g.DrawString("Pemandangan Desa — 16 Perintah GDI+ Unik", titleFont, titleBrush, 24f, 442f);
            }
        }
    }
}
