using System;
using System.Collections.Generic;

namespace TacticsBoard.Core
{
    /// <summary>
    /// 8-way symmetry integer Bresenham Circle rasterizer (d = 3 - 2*r),
    /// including angle-filtered arc rasterization for penalty arcs, corner arcs, and vision cones.
    /// </summary>
    public static class BresenhamCircle
    {
        /// <summary>
        /// Rasterizes a full integer circle centered at (xc, yc) with given radius into a List of PixelPoints.
        /// </summary>
        public static List<PixelPoint> Rasterize(int xc, int yc, int radius)
        {
            List<PixelPoint> pixels = new List<PixelPoint>();
            Rasterize(xc, yc, radius, delegate(int x, int y)
            {
                pixels.Add(new PixelPoint(x, y));
            });
            return pixels;
        }

        /// <summary>
        /// Streams every pixel of an 8-way Bresenham circle to a callback (zero intermediate allocation).
        /// </summary>
        public static void Rasterize(int xc, int yc, int radius, Action<int, int> plot)
        {
            if (plot == null)
            {
                throw new ArgumentNullException("plot");
            }
            if (radius < 0)
            {
                throw new ArgumentOutOfRangeException("radius", "Radius cannot be negative.");
            }
            if (radius == 0)
            {
                plot(xc, yc);
                return;
            }

            int x = 0;
            int y = radius;
            int d = 3 - (2 * radius);

            while (x <= y)
            {
                Plot8Symmetry(xc, yc, x, y, plot);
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
        }

        /// <summary>
        /// Rasterizes a circular arc by filtering Bresenham circle pixels within [startAngleDeg, startAngleDeg + sweepAngleDeg].
        /// Angles follow standard atan2(y - yc, x - xc) in degrees (0 deg = +X, 90 deg = +Y).
        /// </summary>
        public static List<PixelPoint> RasterizeArc(int xc, int yc, int radius, double startAngleDeg, double sweepAngleDeg)
        {
            List<PixelPoint> pixels = new List<PixelPoint>();
            RasterizeArc(xc, yc, radius, startAngleDeg, sweepAngleDeg, delegate(int x, int y)
            {
                pixels.Add(new PixelPoint(x, y));
            });
            return pixels;
        }

        /// <summary>
        /// Streams angle-filtered Bresenham circle arc pixels to a callback.
        /// </summary>
        public static void RasterizeArc(int xc, int yc, int radius, double startAngleDeg, double sweepAngleDeg, Action<int, int> plot)
        {
            if (plot == null)
            {
                throw new ArgumentNullException("plot");
            }
            if (radius < 0)
            {
                throw new ArgumentOutOfRangeException("radius", "Radius cannot be negative.");
            }
            if (Math.Abs(sweepAngleDeg) < 1e-9)
            {
                return;
            }
            if (radius == 0)
            {
                plot(xc, yc);
                return;
            }
            if (Math.Abs(sweepAngleDeg) >= 360.0)
            {
                Rasterize(xc, yc, radius, plot);
                return;
            }

            double normalizedStart;
            double positiveSweep;
            if (sweepAngleDeg < 0.0)
            {
                normalizedStart = NormalizeAngleDeg(startAngleDeg + sweepAngleDeg);
                positiveSweep = -sweepAngleDeg;
            }
            else
            {
                normalizedStart = NormalizeAngleDeg(startAngleDeg);
                positiveSweep = sweepAngleDeg;
            }

            Rasterize(xc, yc, radius, delegate(int px, int py)
            {
                double angleDeg = NormalizeAngleDeg(Math.Atan2(py - yc, px - xc) * 180.0 / Math.PI);
                double delta = NormalizeAngleDeg(angleDeg - normalizedStart);
                if (delta <= positiveSweep + 1e-6)
                {
                    plot(px, py);
                }
            });
        }

        private static void Plot8Symmetry(int xc, int yc, int x, int y, Action<int, int> plot)
        {
            plot(xc + x, yc + y);
            plot(xc - x, yc + y);
            plot(xc + x, yc - y);
            plot(xc - x, yc - y);
            plot(xc + y, yc + x);
            plot(xc - y, yc + x);
            plot(xc + y, yc - x);
            plot(xc - y, yc - x);
        }

        private static double NormalizeAngleDeg(double angleDeg)
        {
            double a = angleDeg % 360.0;
            if (a < 0.0)
            {
                a += 360.0;
            }
            return a;
        }
    }
}
