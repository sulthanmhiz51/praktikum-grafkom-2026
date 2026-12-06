using System;

namespace TacticsBoard.Core
{
    /// <summary>
    /// Integer 2D pixel coordinate (explicit C# 5.0 value type replacing ValueTuple).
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
    /// Double-precision 2D coordinate used across pitch geometry, transforms, and viewport mapping.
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
            return string.Format("({0:0.##}, {1:0.##})", this.X, this.Y);
        }
    }

    /// <summary>
    /// Directed 2D line segment from Start to End.
    /// </summary>
    public struct Segment2D
    {
        public Point2D Start;
        public Point2D End;

        public Segment2D(Point2D start, Point2D end)
        {
            this.Start = start;
            this.End = end;
        }

        public Segment2D(double x1, double y1, double x2, double y2)
        {
            this.Start = new Point2D(x1, y1);
            this.End = new Point2D(x2, y2);
        }
    }

    /// <summary>
    /// Axis-aligned rectangular bounds normalized so that XMin &lt;= XMax and YMin &lt;= YMax.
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
    /// Output of Cohen-Sutherland line clipping: IsVisible is true when any part lies within the window.
    /// </summary>
    public struct ClippedSegment
    {
        public bool IsVisible;
        public Point2D Start;
        public Point2D End;

        public ClippedSegment(bool isVisible, Point2D start, Point2D end)
        {
            this.IsVisible = isVisible;
            this.Start = start;
            this.End = end;
        }

        public Segment2D ToSegment()
        {
            return new Segment2D(this.Start, this.End);
        }
    }
}
