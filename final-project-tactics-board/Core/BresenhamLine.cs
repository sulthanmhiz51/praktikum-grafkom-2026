using System;
using System.Collections.Generic;

namespace TacticsBoard.Core
{
    /// <summary>
    /// Full 8-octant integer Bresenham Line rasterizer (solid and dashed variants).
    /// </summary>
    public static class BresenhamLine
    {
        /// <summary>
        /// Rasterizes a solid 8-octant line from (x1, y1) to (x2, y2) into a List of PixelPoints.
        /// </summary>
        public static List<PixelPoint> Rasterize(int x1, int y1, int x2, int y2)
        {
            List<PixelPoint> pixels = new List<PixelPoint>();
            Rasterize(x1, y1, x2, y2, delegate(int x, int y)
            {
                pixels.Add(new PixelPoint(x, y));
            });
            return pixels;
        }

        /// <summary>
        /// Streams every pixel of an 8-octant Bresenham line to a callback (zero intermediate allocation).
        /// </summary>
        public static void Rasterize(int x1, int y1, int x2, int y2, Action<int, int> plot)
        {
            if (plot == null)
            {
                throw new ArgumentNullException("plot");
            }

            int dx = x2 - x1;
            int dy = y2 - y1;
            int absDx = Math.Abs(dx);
            int absDy = Math.Abs(dy);

            if (absDx == 0 && absDy == 0)
            {
                plot(x1, y1);
                return;
            }

            int da;
            int db;
            int m1x;
            int m1y;

            // Dominant axis and axial step vector m1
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

            // Diagonal step vector m2
            int m2x = dx >= 0 ? 1 : -1;
            int m2y = dy >= 0 ? 1 : -1;

            // Initial decision parameter: nabla = 2*db - da
            int decision = (2 * db) - da;
            int x = x1;
            int y = y1;

            for (int i = 0; i <= da; i++)
            {
                plot(x, y);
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
        }

        /// <summary>
        /// Rasterizes a dashed 8-octant Bresenham line (used for off-the-ball tactical run arrows).
        /// </summary>
        public static List<PixelPoint> RasterizeDashed(int x1, int y1, int x2, int y2, int dashLength, int gapLength)
        {
            List<PixelPoint> pixels = new List<PixelPoint>();
            RasterizeDashed(x1, y1, x2, y2, dashLength, gapLength, delegate(int x, int y)
            {
                pixels.Add(new PixelPoint(x, y));
            });
            return pixels;
        }

        /// <summary>
        /// Streams pixels of a dashed 8-octant Bresenham line to a callback.
        /// </summary>
        public static void RasterizeDashed(int x1, int y1, int x2, int y2, int dashLength, int gapLength, Action<int, int> plot)
        {
            if (plot == null)
            {
                throw new ArgumentNullException("plot");
            }
            if (dashLength <= 0)
            {
                throw new ArgumentOutOfRangeException("dashLength", "Dash length must be positive.");
            }
            if (gapLength < 0)
            {
                throw new ArgumentOutOfRangeException("gapLength", "Gap length cannot be negative.");
            }

            int patternLength = dashLength + gapLength;
            int stepIndex = 0;

            Rasterize(x1, y1, x2, y2, delegate(int x, int y)
            {
                if ((stepIndex % patternLength) < dashLength)
                {
                    plot(x, y);
                }
                stepIndex++;
            });
        }
    }
}
