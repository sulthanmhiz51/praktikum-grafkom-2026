using System;
using System.Collections.Generic;

namespace TacticsBoard.Core
{
    /// <summary>
    /// 2D Homogeneous 3x3 Transformation Matrix (MTU) builders and evaluators.
    /// Uses row-vector post-multiplication convention: A* = A x T where point is [x, y, 1].
    /// </summary>
    public static class Transform2D
    {
        /// <summary>
        /// Builds a 3x3 translation matrix shifting points by (tx, ty).
        /// </summary>
        public static double[,] TranslationMatrix(double tx, double ty)
        {
            return new double[,]
            {
                { 1.0, 0.0, 0.0 },
                { 0.0, 1.0, 0.0 },
                { tx,  ty,  1.0 }
            };
        }

        /// <summary>
        /// Builds a 3x3 scaling matrix scaling coordinates by (sx, sy) relative to the origin.
        /// </summary>
        public static double[,] ScalingMatrix(double sx, double sy)
        {
            return new double[,]
            {
                { sx,  0.0, 0.0 },
                { 0.0, sy,  0.0 },
                { 0.0, 0.0, 1.0 }
            };
        }

        /// <summary>
        /// Builds a 3x3 rotation matrix around the origin (0, 0) using an angle in degrees.
        /// </summary>
        public static double[,] RotationMatrix(double angleDegrees, bool clockwise)
        {
            double rad = angleDegrees * Math.PI / 180.0;
            return RotationMatrixRadians(rad, clockwise);
        }

        /// <summary>
        /// Builds a 3x3 rotation matrix around the origin (0, 0) using an angle in radians.
        /// Mathematical CCW uses [[cos, sin], [-sin, cos]]; mathematical CW uses [[cos, -sin], [sin, cos]].
        /// Note: on a Y-down screen canvas, increasing positive angle with clockwise=false rotates visually
        /// from +X toward +Y.
        /// </summary>
        public static double[,] RotationMatrixRadians(double angleRadians, bool clockwise)
        {
            double cos = Math.Cos(angleRadians);
            double sin = Math.Sin(angleRadians);

            if (clockwise)
            {
                return new double[,]
                {
                    { cos, -sin, 0.0 },
                    { sin,  cos, 0.0 },
                    { 0.0,  0.0, 1.0 }
                };
            }

            return new double[,]
            {
                {  cos, sin, 0.0 },
                { -sin, cos, 0.0 },
                {  0.0, 0.0, 1.0 }
            };
        }

        /// <summary>
        /// Composite 3x3 rotation around an arbitrary center (cx, cy):
        /// T_total = T_trans(-cx, -cy) * T_rot(theta) * T_trans(+cx, +cy).
        /// </summary>
        public static double[,] RotationAroundPointMatrix(double angleDegrees, bool clockwise, double cx, double cy)
        {
            double[,] tToOrigin = TranslationMatrix(-cx, -cy);
            double[,] rot = RotationMatrix(angleDegrees, clockwise);
            double[,] tBack = TranslationMatrix(cx, cy);
            return MatrixMath.Multiply(MatrixMath.Multiply(tToOrigin, rot), tBack);
        }

        /// <summary>
        /// Builds a 3x3 reflection matrix across the X-axis (y = 0): (x, y) -> (x, -y).
        /// </summary>
        public static double[,] ReflectionXMatrix()
        {
            return new double[,]
            {
                { 1.0,  0.0, 0.0 },
                { 0.0, -1.0, 0.0 },
                { 0.0,  0.0, 1.0 }
            };
        }

        /// <summary>
        /// Builds a 3x3 reflection matrix across the Y-axis (x = 0): (x, y) -> (-x, y).
        /// </summary>
        public static double[,] ReflectionYMatrix()
        {
            return new double[,]
            {
                { -1.0, 0.0, 0.0 },
                {  0.0, 1.0, 0.0 },
                {  0.0, 0.0, 1.0 }
            };
        }

        /// <summary>
        /// Composite 3x3 reflection across vertical line x = k (used by Mirror Tactic across halfway line):
        /// T_total = T_trans(-k, 0) * T_reflectY * T_trans(+k, 0).
        /// </summary>
        public static double[,] ReflectionAcrossVerticalLineMatrix(double k)
        {
            double[,] tToAxis = TranslationMatrix(-k, 0.0);
            double[,] refY = ReflectionYMatrix();
            double[,] tBack = TranslationMatrix(k, 0.0);
            return MatrixMath.Multiply(MatrixMath.Multiply(tToAxis, refY), tBack);
        }

        /// <summary>
        /// Composite 3x3 reflection across horizontal line y = k:
        /// T_total = T_trans(0, -k) * T_reflectX * T_trans(0, +k).
        /// </summary>
        public static double[,] ReflectionAcrossHorizontalLineMatrix(double k)
        {
            double[,] tToAxis = TranslationMatrix(0.0, -k);
            double[,] refX = ReflectionXMatrix();
            double[,] tBack = TranslationMatrix(0.0, k);
            return MatrixMath.Multiply(MatrixMath.Multiply(tToAxis, refX), tBack);
        }

        /// <summary>
        /// 5-step composite 3x3 reflection across an arbitrary line y = m*x + c:
        /// T = Trans(0, -c) * Rot_CCW(-alpha) * ReflectX * Rot_CCW(+alpha) * Trans(0, +c), alpha = atan(m).
        /// </summary>
        public static double[,] ReflectionAcrossLineMatrix(double m, double c)
        {
            double alpha = Math.Atan(m);

            double[,] t1 = TranslationMatrix(0.0, -c);
            double[,] r1 = RotationMatrixRadians(-alpha, false);
            double[,] refX = ReflectionXMatrix();
            double[,] r2 = RotationMatrixRadians(alpha, false);
            double[,] t2 = TranslationMatrix(0.0, c);

            double[,] m12 = MatrixMath.Multiply(t1, r1);
            double[,] m123 = MatrixMath.Multiply(m12, refX);
            double[,] m1234 = MatrixMath.Multiply(m123, r2);
            return MatrixMath.Multiply(m1234, t2);
        }

        /// <summary>
        /// Applies a 3x3 homogeneous transformation matrix to a single point using row-vector post-multiplication.
        /// </summary>
        public static Point2D ApplyPoint(Point2D point, double[,] mtu3x3)
        {
            ValidateMtu(mtu3x3);

            double[,] row = new double[,]
            {
                { point.X, point.Y, 1.0 }
            };
            double[,] res = MatrixMath.Multiply(row, mtu3x3);

            double w = res[0, 2];
            if (Math.Abs(w) < 1e-12)
            {
                w = 1.0;
            }

            return new Point2D(CleanZero(res[0, 0] / w), CleanZero(res[0, 1] / w));
        }

        /// <summary>
        /// Applies a 3x3 homogeneous transformation matrix to a list of points in a single batch multiply (n x 3) * (3 x 3).
        /// </summary>
        public static List<Point2D> ApplyPoints(List<Point2D> points, double[,] mtu3x3)
        {
            ValidateMtu(mtu3x3);

            List<Point2D> output = new List<Point2D>();
            if (points == null || points.Count == 0)
            {
                return output;
            }

            double[,] batch = new double[points.Count, 3];
            for (int i = 0; i < points.Count; i++)
            {
                batch[i, 0] = points[i].X;
                batch[i, 1] = points[i].Y;
                batch[i, 2] = 1.0;
            }

            double[,] res = MatrixMath.Multiply(batch, mtu3x3);
            for (int i = 0; i < points.Count; i++)
            {
                double w = res[i, 2];
                if (Math.Abs(w) < 1e-12)
                {
                    w = 1.0;
                }
                output.Add(new Point2D(CleanZero(res[i, 0] / w), CleanZero(res[i, 1] / w)));
            }

            return output;
        }

        /// <summary>
        /// Applies a 3x3 homogeneous transformation matrix to both endpoints of a Segment2D.
        /// </summary>
        public static Segment2D ApplySegment(Segment2D segment, double[,] mtu3x3)
        {
            Point2D newStart = ApplyPoint(segment.Start, mtu3x3);
            Point2D newEnd = ApplyPoint(segment.End, mtu3x3);
            return new Segment2D(newStart, newEnd);
        }

        private static void ValidateMtu(double[,] mtu3x3)
        {
            if (mtu3x3 == null)
            {
                throw new ArgumentNullException("mtu3x3", "Transformation matrix cannot be null.");
            }
            if (mtu3x3.GetLength(0) != 3 || mtu3x3.GetLength(1) != 3)
            {
                throw new ArgumentException("Homogeneous transformation matrix must be 3x3.");
            }
        }

        private static double CleanZero(double value)
        {
            return Math.Abs(value) < 1e-9 ? 0.0 : value;
        }
    }
}
