using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using TacticsBoard.Core;

namespace TacticsBoard.UI
{
    /// <summary>
    /// Fast managed ARGB off-screen pixel buffer backed by a cached GDI+ Bitmap.
    /// All line, dashed-line, circle, and arc drawing delegates strictly to Core Bresenham rasterizers
    /// (zero Graphics.DrawLine / Graphics.DrawEllipse shortcuts).
    /// </summary>
    public class PixelBuffer : IDisposable
    {
        private int width;
        private int height;
        private int[] pixels;
        private Bitmap bitmap;

        public int Width
        {
            get { return this.width; }
        }

        public int Height
        {
            get { return this.height; }
        }

        public Bitmap Bitmap
        {
            get { return this.bitmap; }
        }

        public PixelBuffer(int width, int height)
        {
            Resize(width, height);
        }

        public void Resize(int newWidth, int newHeight)
        {
            int safeW = Math.Max(1, newWidth);
            int safeH = Math.Max(1, newHeight);

            if (this.bitmap != null && this.width == safeW && this.height == safeH)
            {
                return;
            }

            if (this.bitmap != null)
            {
                this.bitmap.Dispose();
                this.bitmap = null;
            }

            this.width = safeW;
            this.height = safeH;
            this.pixels = new int[safeW * safeH];
            this.bitmap = new Bitmap(safeW, safeH, PixelFormat.Format32bppArgb);
        }

        public void Clear(int argb)
        {
            int len = this.pixels.Length;
            for (int i = 0; i < len; i++)
            {
                this.pixels[i] = argb;
            }
        }

        public void SetPixel(int x, int y, int argb)
        {
            if (x >= 0 && x < this.width && y >= 0 && y < this.height)
            {
                this.pixels[(y * this.width) + x] = argb;
            }
        }

        public void SetThickPixel(int x, int y, int argb, int thickness)
        {
            if (thickness <= 1)
            {
                SetPixel(x, y, argb);
                return;
            }

            int halfMin = -(thickness / 2);
            int halfMax = halfMin + thickness - 1;
            for (int dy = halfMin; dy <= halfMax; dy++)
            {
                for (int dx = halfMin; dx <= halfMax; dx++)
                {
                    SetPixel(x + dx, y + dy, argb);
                }
            }
        }

        public void FillRect(int x, int y, int rectWidth, int rectHeight, int argb)
        {
            int x0 = Math.Max(0, x);
            int y0 = Math.Max(0, y);
            int x1 = Math.Min(this.width, x + rectWidth);
            int y1 = Math.Min(this.height, y + rectHeight);

            for (int py = y0; py < y1; py++)
            {
                int rowOffset = py * this.width;
                for (int px = x0; px < x1; px++)
                {
                    this.pixels[rowOffset + px] = argb;
                }
            }
        }

        /// <summary>
        /// Integer scanline circle fill (avoids Graphics.FillEllipse).
        /// </summary>
        public void FillCircle(int xc, int yc, int radius, int argb)
        {
            if (radius < 0)
            {
                return;
            }
            if (radius == 0)
            {
                SetPixel(xc, yc, argb);
                return;
            }

            int rSq = radius * radius;
            int minY = Math.Max(0, yc - radius);
            int maxY = Math.Min(this.height - 1, yc + radius);

            for (int py = minY; py <= maxY; py++)
            {
                int dy = py - yc;
                int dxMax = (int)Math.Floor(Math.Sqrt(Math.Max(0, rSq - (dy * dy))));
                int minX = Math.Max(0, xc - dxMax);
                int maxX = Math.Min(this.width - 1, xc + dxMax);
                int rowOffset = py * this.width;

                for (int px = minX; px <= maxX; px++)
                {
                    this.pixels[rowOffset + px] = argb;
                }
            }
        }

        /// <summary>
        /// Draws a solid line using Core.BresenhamLine.
        /// </summary>
        public void DrawLine(int x1, int y1, int x2, int y2, int argb, int thickness)
        {
            BresenhamLine.Rasterize(x1, y1, x2, y2, delegate(int x, int y)
            {
                SetThickPixel(x, y, argb, thickness);
            });
        }

        /// <summary>
        /// Draws a dashed line using Core.BresenhamLine.RasterizeDashed.
        /// </summary>
        public void DrawDashedLine(int x1, int y1, int x2, int y2, int dashLength, int gapLength, int argb, int thickness)
        {
            BresenhamLine.RasterizeDashed(x1, y1, x2, y2, dashLength, gapLength, delegate(int x, int y)
            {
                SetThickPixel(x, y, argb, thickness);
            });
        }

        /// <summary>
        /// Draws a circle outline using Core.BresenhamCircle.
        /// </summary>
        public void DrawCircle(int xc, int yc, int radius, int argb, int thickness)
        {
            BresenhamCircle.Rasterize(xc, yc, radius, delegate(int x, int y)
            {
                SetThickPixel(x, y, argb, thickness);
            });
        }

        /// <summary>
        /// Draws a circular arc using Core.BresenhamCircle.RasterizeArc.
        /// </summary>
        public void DrawArc(int xc, int yc, int radius, double startAngleDeg, double sweepAngleDeg, int argb, int thickness)
        {
            BresenhamCircle.RasterizeArc(xc, yc, radius, startAngleDeg, sweepAngleDeg, delegate(int x, int y)
            {
                SetThickPixel(x, y, argb, thickness);
            });
        }

        /// <summary>
        /// Copies the managed ARGB array into the cached GDI+ Bitmap in one LockBits pass.
        /// </summary>
        public void CommitToBitmap()
        {
            if (this.bitmap == null)
            {
                return;
            }

            Rectangle rect = new Rectangle(0, 0, this.width, this.height);
            BitmapData data = this.bitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                Marshal.Copy(this.pixels, 0, data.Scan0, this.pixels.Length);
            }
            finally
            {
                this.bitmap.UnlockBits(data);
            }
        }

        public void Dispose()
        {
            if (this.bitmap != null)
            {
                this.bitmap.Dispose();
                this.bitmap = null;
            }
        }
    }
}
