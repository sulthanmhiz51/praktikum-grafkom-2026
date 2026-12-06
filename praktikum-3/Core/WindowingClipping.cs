using System;

namespace Praktikum3.Core
{
    /// <summary>
    /// Titik 2D presisi ganda (pengganti ValueTuple untuk C# 5.0 / .NET 4.5).
    /// </summary>
    public struct Point2D
    {
        public double X;
        public double Y;

        public Point2D(double x, double y)
        {
            this.X = x;
            this.Y = y;
        }

        public override string ToString()
        {
            return string.Format("({0:F0}, {1:F0})", this.X, this.Y);
        }
    }

    /// <summary>
    /// Batas persegi panjang (Window atau Viewport) dengan XMin &lt;= XMax dan YMin &lt;= YMax.
    /// </summary>
    public struct RectBounds
    {
        public double XMin;
        public double YMin;
        public double XMax;
        public double YMax;

        public RectBounds(double x1, double y1, double x2, double y2)
        {
            this.XMin = Math.Min(x1, x2);
            this.YMin = Math.Min(y1, y2);
            this.XMax = Math.Max(x1, x2);
            this.YMax = Math.Max(y1, y2);
        }

        public double Width
        {
            get { return this.XMax - this.XMin; }
        }

        public double Height
        {
            get { return this.YMax - this.YMin; }
        }
    }

    /// <summary>
    /// Segmen garis dari titik awal (Start) ke titik akhir (End).
    /// </summary>
    public struct LineSegment
    {
        public Point2D Start;
        public Point2D End;

        public LineSegment(Point2D start, Point2D end)
        {
            this.Start = start;
            this.End = end;
        }
    }

    /// <summary>
    /// Hasil clipping Cohen-Sutherland: IsVisible = true jika ada bagian garis di dalam Window.
    /// </summary>
    public struct ClippedLine
    {
        public bool IsVisible;
        public Point2D Start;
        public Point2D End;

        public ClippedLine(bool isVisible, Point2D start, Point2D end)
        {
            this.IsVisible = isVisible;
            this.Start = start;
            this.End = end;
        }
    }

    /// <summary>
    /// Pemetaan koordinat Window-to-Viewport sesuai rumus modul:
    /// xv = xvmin + (xw - xwmin) * (xvmax - xvmin) / (xwmax - xwmin)
    /// yv = yvmin + (yw - ywmin) * (yvmax - yvmin) / (ywmax - ywmin)
    /// </summary>
    public static class ViewportMapper
    {
        public static Point2D MapPoint(Point2D worldPoint, RectBounds window, RectBounds viewport)
        {
            double winW = window.XMax - window.XMin;
            double winH = window.YMax - window.YMin;

            if (Math.Abs(winW) < 1e-12 || Math.Abs(winH) < 1e-12)
            {
                throw new ArgumentException("Lebar dan tinggi Window tidak boleh nol.");
            }

            double scaleX = (viewport.XMax - viewport.XMin) / winW;
            double scaleY = (viewport.YMax - viewport.YMin) / winH;

            double xv = viewport.XMin + ((worldPoint.X - window.XMin) * scaleX);
            double yv = viewport.YMin + ((worldPoint.Y - window.YMin) * scaleY);
            return new Point2D(xv, yv);
        }
    }

    /// <summary>
    /// Algoritma Cohen-Sutherland Line Clipping menggunakan 4-bit region outcode.
    /// Konvensi koordinat layar GDI+ (sumbu Y mengarah ke bawah):
    ///   TOP    = 8 (0x8): y &lt; YMin
    ///   BOTTOM = 4 (0x4): y &gt; YMax
    ///   RIGHT  = 2 (0x2): x &gt; XMax
    ///   LEFT   = 1 (0x1): x &lt; XMin
    ///   INSIDE = 0 (0x0): di dalam Window
    /// </summary>
    public static class CohenSutherlandClipper
    {
        public const int INSIDE = 0; // 0x0 (0000)
        public const int LEFT = 1;   // 0x1 (0001)
        public const int RIGHT = 2;  // 0x2 (0010)
        public const int BOTTOM = 4; // 0x4 (0100)
        public const int TOP = 8;    // 0x8 (1000)

        public static int ComputeOutCode(double x, double y, RectBounds window)
        {
            int code = INSIDE;

            if (x < window.XMin)
            {
                code |= LEFT;
            }
            else if (x > window.XMax)
            {
                code |= RIGHT;
            }

            // Pada koordinat layar GDI+ (Y ke bawah): atas adalah y < YMin, bawah adalah y > YMax
            if (y < window.YMin)
            {
                code |= TOP;
            }
            else if (y > window.YMax)
            {
                code |= BOTTOM;
            }

            return code;
        }

        public static ClippedLine Clip(LineSegment line, RectBounds window)
        {
            double x1 = line.Start.X;
            double y1 = line.Start.Y;
            double x2 = line.End.X;
            double y2 = line.End.Y;

            int code1 = ComputeOutCode(x1, y1, window);
            int code2 = ComputeOutCode(x2, y2, window);

            while (true)
            {
                // 1. Trivial accept: kedua ujung berada di dalam Window
                if ((code1 | code2) == 0)
                {
                    return new ClippedLine(true, new Point2D(x1, y1), new Point2D(x2, y2));
                }

                // 2. Trivial reject: kedua ujung berada di sisi luar yang sama
                if ((code1 & code2) != 0)
                {
                    return new ClippedLine(false, new Point2D(0, 0), new Point2D(0, 0));
                }

                // 3. Pilih salah satu titik ujung yang berada di luar Window
                int codeOut = code1 != 0 ? code1 : code2;
                double x = 0.0;
                double y = 0.0;

                if ((codeOut & TOP) != 0)
                {
                    // Potong terhadap batas atas (y = YMin)
                    x = x1 + ((x2 - x1) * (window.YMin - y1) / (y2 - y1));
                    y = window.YMin;
                }
                else if ((codeOut & BOTTOM) != 0)
                {
                    // Potong terhadap batas bawah (y = YMax)
                    x = x1 + ((x2 - x1) * (window.YMax - y1) / (y2 - y1));
                    y = window.YMax;
                }
                else if ((codeOut & RIGHT) != 0)
                {
                    // Potong terhadap batas kanan (x = XMax)
                    y = y1 + ((y2 - y1) * (window.XMax - x1) / (x2 - x1));
                    x = window.XMax;
                }
                else if ((codeOut & LEFT) != 0)
                {
                    // Potong terhadap batas kiri (x = XMin)
                    y = y1 + ((y2 - y1) * (window.XMin - x1) / (x2 - x1));
                    x = window.XMin;
                }

                // 4. Perbarui titik ujung yang dipotong dan hitung ulang outcode-nya
                if (codeOut == code1)
                {
                    x1 = x;
                    y1 = y;
                    code1 = ComputeOutCode(x1, y1, window);
                }
                else
                {
                    x2 = x;
                    y2 = y;
                    code2 = ComputeOutCode(x2, y2, window);
                }
            }
        }
    }
}
