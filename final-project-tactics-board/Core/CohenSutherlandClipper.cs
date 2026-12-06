using System;

namespace TacticsBoard.Core
{
    /// <summary>
    /// 4-bit Cohen-Sutherland line clipping algorithm against an axis-aligned RectBounds window.
    /// Coordinate convention: screen / pitch Y-down coordinates where (0, 0) is top-left:
    ///   INSIDE = 0 (0x0): XMin &lt;= x &lt;= XMax and YMin &lt;= y &lt;= YMax
    ///   LEFT   = 1 (0x1): x &lt; XMin
    ///   RIGHT  = 2 (0x2): x &gt; XMax
    ///   BOTTOM = 4 (0x4): y &gt; YMax
    ///   TOP    = 8 (0x8): y &lt; YMin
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

            // Screen Y-down convention: TOP is above YMin (y < YMin), BOTTOM is below YMax (y > YMax)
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

        public static ClippedSegment Clip(Segment2D segment, RectBounds window)
        {
            double x1 = segment.Start.X;
            double y1 = segment.Start.Y;
            double x2 = segment.End.X;
            double y2 = segment.End.Y;

            int code1 = ComputeOutCode(x1, y1, window);
            int code2 = ComputeOutCode(x2, y2, window);

            // Guard iteration count against pathological NaN / floating-point inputs
            const int maxIterations = 16;
            for (int iter = 0; iter < maxIterations; iter++)
            {
                // 1. Trivial accept: both endpoints lie inside the clipping rectangle
                if ((code1 | code2) == 0)
                {
                    return new ClippedSegment(true, new Point2D(x1, y1), new Point2D(x2, y2));
                }

                // 2. Trivial reject: both endpoints share an outside half-plane
                if ((code1 & code2) != 0)
                {
                    return new ClippedSegment(false, new Point2D(0.0, 0.0), new Point2D(0.0, 0.0));
                }

                // 3. Pick an outside endpoint and intersect with one crossed clipping edge
                int codeOut = code1 != 0 ? code1 : code2;
                double x = 0.0;
                double y = 0.0;

                if ((codeOut & TOP) != 0)
                {
                    // Intersect top boundary y = YMin
                    x = x1 + ((x2 - x1) * (window.YMin - y1) / (y2 - y1));
                    y = window.YMin;
                }
                else if ((codeOut & BOTTOM) != 0)
                {
                    // Intersect bottom boundary y = YMax
                    x = x1 + ((x2 - x1) * (window.YMax - y1) / (y2 - y1));
                    y = window.YMax;
                }
                else if ((codeOut & RIGHT) != 0)
                {
                    // Intersect right boundary x = XMax
                    y = y1 + ((y2 - y1) * (window.XMax - x1) / (x2 - x1));
                    x = window.XMax;
                }
                else if ((codeOut & LEFT) != 0)
                {
                    // Intersect left boundary x = XMin
                    y = y1 + ((y2 - y1) * (window.XMin - x1) / (x2 - x1));
                    x = window.XMin;
                }

                // 4. Update the clipped endpoint and recompute its outcode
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

            return new ClippedSegment(false, new Point2D(0.0, 0.0), new Point2D(0.0, 0.0));
        }
    }
}
