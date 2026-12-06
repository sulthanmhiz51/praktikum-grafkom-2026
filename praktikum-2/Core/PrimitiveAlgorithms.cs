using System;
using System.Collections.Generic;

namespace Praktikum2.Core
{
    /// <summary>
    /// Representasi koordinat piksel integer 2D (pengganti ValueTuple untuk C# 5.0 / .NET 4.5).
    /// </summary>
    public struct PixelPoint : IEquatable<PixelPoint>
    {
        public int X;
        public int Y;

        public PixelPoint(int x, int y)
        {
            this.X = x;
            this.Y = y;
        }

        public bool Equals(PixelPoint other)
        {
            return this.X == other.X && this.Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            if (obj is PixelPoint)
            {
                return Equals((PixelPoint)obj);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (this.X * 397) ^ this.Y;
        }

        public static bool operator ==(PixelPoint left, PixelPoint right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(PixelPoint left, PixelPoint right)
        {
            return !left.Equals(right);
        }

        public override string ToString()
        {
            return string.Format("({0}, {1})", this.X, this.Y);
        }
    }

    /// <summary>
    /// Implementasi 6 algoritma rasterisasi objek primitif 2D (Garis &amp; Lingkaran)
    /// sesuai Modul Praktikum Grafika Komputer 2026 (Algoritma 2.1 s.d. 2.7).
    /// </summary>
    public static class PrimitiveAlgorithms
    {
        private static int RoundToInt(double value)
        {
            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Algoritma 2.1 — Garis Dasar (persamaan garis y = y1 + m*(x - x1)).
        /// Menangani garis vertikal (x1 == x2) secara aman agar tidak terjadi pembagian nol.
        /// </summary>
        public static List<PixelPoint> LineBasic(int x1, int y1, int x2, int y2)
        {
            List<PixelPoint> pixels = new List<PixelPoint>();

            // Kasus khusus garis vertikal (atau titik tunggal)
            if (x1 == x2)
            {
                int stepY = y2 >= y1 ? 1 : -1;
                int y = y1;
                while (true)
                {
                    pixels.Add(new PixelPoint(x1, y));
                    if (y == y2)
                    {
                        break;
                    }
                    y += stepY;
                }
                return pixels;
            }

            double m = (double)(y2 - y1) / (double)(x2 - x1);
            int stepX = x2 >= x1 ? 1 : -1;
            int x = x1;

            while (true)
            {
                double y = y1 + m * (x - x1);
                pixels.Add(new PixelPoint(x, RoundToInt(y)));
                if (x == x2)
                {
                    break;
                }
                x += stepX;
            }

            return pixels;
        }

        /// <summary>
        /// Algoritma 2.2 — Garis DDA (Digital Differential Analyzer).
        /// </summary>
        public static List<PixelPoint> LineDda(int x1, int y1, int x2, int y2)
        {
            List<PixelPoint> pixels = new List<PixelPoint>();

            int dx = x2 - x1;
            int dy = y2 - y1;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));

            if (steps == 0)
            {
                pixels.Add(new PixelPoint(x1, y1));
                return pixels;
            }

            double incX = (double)dx / (double)steps;
            double incY = (double)dy / (double)steps;

            double x = x1;
            double y = y1;
            for (int i = 0; i <= steps; i++)
            {
                pixels.Add(new PixelPoint(RoundToInt(x), RoundToInt(y)));
                x += incX;
                y += incY;
            }

            return pixels;
        }

        /// <summary>
        /// Algoritma 2.3 — Garis Bresenham (aritmetika integer penuh untuk seluruh 8 oktan).
        /// </summary>
        public static List<PixelPoint> LineBresenham(int x1, int y1, int x2, int y2)
        {
            List<PixelPoint> pixels = new List<PixelPoint>();

            int dx = x2 - x1;
            int dy = y2 - y1;
            int absDx = Math.Abs(dx);
            int absDy = Math.Abs(dy);

            if (absDx == 0 && absDy == 0)
            {
                pixels.Add(new PixelPoint(x1, y1));
                return pixels;
            }

            int da;
            int db;
            int m1x;
            int m1y;

            // Tentukan sumbu dominan dan vektor langkah aksial (m1)
            if (absDx >= absDy)
            {
                da = absDx;
                db = absDy;
                m1x = dx >= 0 ? 1 : -1;
                m1y = 0;
            }
            else
            {
                da = absDy;
                db = absDx;
                m1x = 0;
                m1y = dy >= 0 ? 1 : -1;
            }

            // Vektor langkah diagonal (m2), dengan sign(0) = +1
            int m2x = dx >= 0 ? 1 : -1;
            int m2y = dy >= 0 ? 1 : -1;

            // Parameter keputusan awal: nabla = 2*db - da
            int decision = (2 * db) - da;
            int x = x1;
            int y = y1;

            for (int i = 0; i <= da; i++)
            {
                pixels.Add(new PixelPoint(x, y));
                if (i == da)
                {
                    break;
                }

                if (decision >= 0)
                {
                    x += m2x;
                    y += m2y;
                    decision += (2 * db) - (2 * da);
                }
                else
                {
                    x += m1x;
                    y += m1y;
                    decision += 2 * db;
                }
            }

            return pixels;
        }

        /// <summary>
        /// Algoritma 2.4 — Lingkaran Dasar (persamaan dy = sqrt(r^2 - dx^2)).
        /// </summary>
        public static List<PixelPoint> CircleBasic(int xc, int yc, int radius)
        {
            if (radius < 0)
            {
                throw new ArgumentOutOfRangeException("radius", "Radius tidak boleh negatif.");
            }

            List<PixelPoint> pixels = new List<PixelPoint>();
            if (radius == 0)
            {
                pixels.Add(new PixelPoint(xc, yc));
                return pixels;
            }

            double rSq = (double)radius * (double)radius;
            for (int dx = -radius; dx <= radius; dx++)
            {
                int x = xc + dx;
                double dy = Math.Sqrt(Math.Max(0.0, rSq - ((double)dx * (double)dx)));
                int yPlus = RoundToInt(yc + dy);
                int yMinus = RoundToInt(yc - dy);

                pixels.Add(new PixelPoint(x, yPlus));
                if (yMinus != yPlus)
                {
                    pixels.Add(new PixelPoint(x, yMinus));
                }
            }

            return pixels;
        }

        /// <summary>
        /// Algoritma 2.5 — Lingkaran Polar (x = xc + r*cos(theta), y = yc + r*sin(theta)).
        /// </summary>
        public static List<PixelPoint> CirclePolar(int xc, int yc, int radius)
        {
            if (radius < 0)
            {
                throw new ArgumentOutOfRangeException("radius", "Radius tidak boleh negatif.");
            }

            List<PixelPoint> pixels = new List<PixelPoint>();
            if (radius == 0)
            {
                pixels.Add(new PixelPoint(xc, yc));
                return pixels;
            }

            // Minimal 360 langkah (1 derajat) dan kelipatan 8 agar simetri 8 arah terjaga
            int steps = Math.Max(360, (int)Math.Ceiling(2.0 * Math.PI * radius));
            int rem = steps % 8;
            if (rem != 0)
            {
                steps += 8 - rem;
            }

            for (int i = 0; i < steps; i++)
            {
                double theta = (2.0 * Math.PI * i) / (double)steps;
                int x = RoundToInt(xc + (radius * Math.Cos(theta)));
                int y = RoundToInt(yc + (radius * Math.Sin(theta)));
                pixels.Add(new PixelPoint(x, y));
            }

            return pixels;
        }

        /// <summary>
        /// Algoritma 2.6 &amp; 2.7 — Lingkaran Bresenham dengan simetri 8 oktan.
        /// </summary>
        public static List<PixelPoint> CircleBresenham(int xc, int yc, int radius)
        {
            if (radius < 0)
            {
                throw new ArgumentOutOfRangeException("radius", "Radius tidak boleh negatif.");
            }

            List<PixelPoint> pixels = new List<PixelPoint>();
            if (radius == 0)
            {
                pixels.Add(new PixelPoint(xc, yc));
                return pixels;
            }

            int x = 0;
            int y = radius;
            int d = 3 - (2 * radius);

            while (x <= y)
            {
                Plot8Symmetry(pixels, xc, yc, x, y);
                if (d < 0)
                {
                    d = d + (4 * x) + 6;
                }
                else
                {
                    d = d + 4 * (x - y) + 10;
                    y--;
                }
                x++;
            }

            return pixels;
        }

        private static void Plot8Symmetry(List<PixelPoint> pixels, int xc, int yc, int x, int y)
        {
            pixels.Add(new PixelPoint(xc + x, yc + y));
            pixels.Add(new PixelPoint(xc - x, yc + y));
            pixels.Add(new PixelPoint(xc + x, yc - y));
            pixels.Add(new PixelPoint(xc - x, yc - y));
            pixels.Add(new PixelPoint(xc + y, yc + x));
            pixels.Add(new PixelPoint(xc - y, yc + x));
            pixels.Add(new PixelPoint(xc + y, yc - x));
            pixels.Add(new PixelPoint(xc - y, yc - x));
        }
    }
}
