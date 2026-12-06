using System;

namespace TacticsBoard.Core
{
    /// <summary>
    /// Exact Window-to-Viewport linear coordinate projection:
    ///   xv = xvmin + (xw - xwmin) * (xvmax - xvmin) / (xwmax - xwmin)
    ///   yv = yvmin + (yw - ywmin) * (yvmax - yvmin) / (ywmax - ywmin)
    /// </summary>
    public static class ViewportMapper
    {
        public static Point2D MapPoint(Point2D worldPoint, RectBounds window, RectBounds viewport)
        {
            double winW = window.XMax - window.XMin;
            double winH = window.YMax - window.YMin;

            if (Math.Abs(winW) < 1e-12 || Math.Abs(winH) < 1e-12)
            {
                throw new ArgumentException("Window width and height must be non-zero.");
            }

            double scaleX = (viewport.XMax - viewport.XMin) / winW;
            double scaleY = (viewport.YMax - viewport.YMin) / winH;

            double xv = viewport.XMin + ((worldPoint.X - window.XMin) * scaleX);
            double yv = viewport.YMin + ((worldPoint.Y - window.YMin) * scaleY);
            return new Point2D(xv, yv);
        }

        public static Segment2D MapSegment(Segment2D worldSegment, RectBounds window, RectBounds viewport)
        {
            Point2D mappedStart = MapPoint(worldSegment.Start, window, viewport);
            Point2D mappedEnd = MapPoint(worldSegment.End, window, viewport);
            return new Segment2D(mappedStart, mappedEnd);
        }
    }
}
