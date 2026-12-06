using System;
using System.Collections.Generic;

namespace Praktikum4.Core
{
    /// <summary>
    /// Titik 2D pada koordinat Kartesius (pengganti ValueTuple untuk C# 5.0 / .NET 4.5).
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
    /// Algoritma 4.1 — Perkalian matriks umum C = A x B untuk ukuran (n x m) * (m x p) -> (n x p).
    /// Mendukung perkalian 2x2 (Transformasi Dasar) maupun homogen (n x 3) * (3 x 3).
    /// </summary>
    public static class MatrixMath
    {
        public static double[,] Multiply(double[,] a, double[,] b)
        {
            if (a == null || b == null)
            {
                throw new ArgumentNullException("Matriks input tidak boleh null.");
            }

            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);
            int colsB = b.GetLength(1);

            if (colsA != rowsB)
            {
                throw new ArgumentException(
                    string.Format("Dimensi matriks tidak cocok: ({0}x{1}) * ({2}x{3}).", rowsA, colsA, rowsB, colsB));
            }

            double[,] result = new double[rowsA, colsB];
            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    double sum = 0.0;
                    for (int k = 0; k < colsA; k++)
                    {
                        sum += a[i, k] * b[k, j];
                    }
                    result[i, j] = sum;
                }
            }

            return result;
        }
    }

    /// <summary>
    /// Pembentuk matriks dan pelaksana Transformasi 2D Dasar (4.1) &amp; Homogen 3x3 MTU (4.2).
    /// Menggunakan konvensi vektor baris dari modul: A* = A x T.
    /// </summary>
    public static class Transform2D
    {
        // ============================================================
        // 4.1 TRANSFORMASI DUA DIMENSI DASAR (Matriks 2x2 + Translasi)
        // ============================================================

        public static double[,] BasicRotationMatrix(double angleDegrees, bool clockwise)
        {
            double rad = angleDegrees * Math.PI / 180.0;
            double cos = Math.Cos(rad);
            double sin = Math.Sin(rad);

            if (clockwise)
            {
                return new double[,]
                {
                    { cos, -sin },
                    { sin,  cos }
                };
            }

            return new double[,]
            {
                {  cos, sin },
                { -sin, cos }
            };
        }

        public static double[,] BasicReflectionXMatrix()
        {
            return new double[,]
            {
                { 1.0,  0.0 },
                { 0.0, -1.0 }
            };
        }

        public static double[,] BasicReflectionYMatrix()
        {
            return new double[,]
            {
                { -1.0, 0.0 },
                {  0.0, 1.0 }
            };
        }

        public static double[,] BasicReflectionDiagYEqXMatrix()
        {
            return new double[,]
            {
                { 0.0, 1.0 },
                { 1.0, 0.0 }
            };
        }

        public static double[,] BasicReflectionDiagYEqNegXMatrix()
        {
            return new double[,]
            {
                {  0.0, -1.0 },
                { -1.0,  0.0 }
            };
        }

        public static double[,] BasicScalingMatrix(double sx, double sy)
        {
            return new double[,]
            {
                { sx,  0.0 },
                { 0.0, sy  }
            };
        }

        public static List<Point2D> ApplyBasicMatrix2x2(List<Point2D> points, double[,] matrix2x2)
        {
            List<Point2D> output = new List<Point2D>();
            if (points == null || points.Count == 0)
            {
                return output;
            }

            double[,] ptsMatrix = new double[points.Count, 2];
            for (int i = 0; i < points.Count; i++)
            {
                ptsMatrix[i, 0] = points[i].X;
                ptsMatrix[i, 1] = points[i].Y;
            }

            double[,] transformed = MatrixMath.Multiply(ptsMatrix, matrix2x2);
            for (int i = 0; i < points.Count; i++)
            {
                output.Add(new Point2D(CleanZero(transformed[i, 0]), CleanZero(transformed[i, 1])));
            }
            return output;
        }

        // ============================================================
        // 4.2 TRANSFORMASI HOMOGEN 3x3 (Matriks Transformasi Umum / MTU)
        // ============================================================

        public static double[,] TranslationMatrix(double tx, double ty)
        {
            return new double[,]
            {
                { 1.0, 0.0, 0.0 },
                { 0.0, 1.0, 0.0 },
                { tx,  ty,  1.0 }
            };
        }

        public static double[,] RotationMatrix(double angleDegrees, bool clockwise)
        {
            double rad = angleDegrees * Math.PI / 180.0;
            return RotationMatrixRadians(rad, clockwise);
        }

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
        /// Rotasi terhadap titik pusat sembarang (cx, cy):
        /// T_total = T_trans(-cx, -cy) * T_rot(theta) * T_trans(+cx, +cy)
        /// </summary>
        public static double[,] RotationAroundPointMatrix(double angleDegrees, bool clockwise, double cx, double cy)
        {
            double[,] t1 = TranslationMatrix(-cx, -cy);
            double[,] rot = RotationMatrix(angleDegrees, clockwise);
            double[,] t2 = TranslationMatrix(cx, cy);
            return MatrixMath.Multiply(MatrixMath.Multiply(t1, rot), t2);
        }

        public static double[,] ReflectionXMatrix()
        {
            return new double[,]
            {
                { 1.0,  0.0, 0.0 },
                { 0.0, -1.0, 0.0 },
                { 0.0,  0.0, 1.0 }
            };
        }

        public static double[,] ReflectionYMatrix()
        {
            return new double[,]
            {
                { -1.0, 0.0, 0.0 },
                {  0.0, 1.0, 0.0 },
                {  0.0, 0.0, 1.0 }
            };
        }

        public static double[,] ReflectionDiagYEqXMatrix()
        {
            return new double[,]
            {
                { 0.0, 1.0, 0.0 },
                { 1.0, 0.0, 0.0 },
                { 0.0, 0.0, 1.0 }
            };
        }

        public static double[,] ReflectionDiagYEqNegXMatrix()
        {
            return new double[,]
            {
                {  0.0, -1.0, 0.0 },
                { -1.0,  0.0, 0.0 },
                {  0.0,  0.0, 1.0 }
            };
        }

        /// <summary>
        /// Refleksi terhadap garis sembarang y = m*x + c (5 langkah transformasi homogen):
        /// T = Trans(0,-c) * Rot(-alpha) * ReflectX * Rot(+alpha) * Trans(0,+c), dengan alpha = atan(m).
        /// </summary>
        public static double[,] ReflectionAcrossLineMatrix(double m, double c)
        {
            double alpha = Math.Atan(m);

            double[,] t1 = TranslationMatrix(0.0, -c);
            double[,] r1 = RotationMatrixRadians(-alpha, false);
            double[,] refX = ReflectionXMatrix();
            double[,] r2 = RotationMatrixRadians(alpha, false);
            double[,] t2 = TranslationMatrix(0.0, c);

            double[,] step12 = MatrixMath.Multiply(t1, r1);
            double[,] step123 = MatrixMath.Multiply(step12, refX);
            double[,] step1234 = MatrixMath.Multiply(step123, r2);
            return MatrixMath.Multiply(step1234, t2);
        }

        /// <summary>
        /// Refleksi terhadap garis vertikal x = k:
        /// T = Trans(-k, 0) * ReflectY * Trans(+k, 0).
        /// </summary>
        public static double[,] ReflectionAcrossVerticalLineMatrix(double k)
        {
            double[,] t1 = TranslationMatrix(-k, 0.0);
            double[,] refY = ReflectionYMatrix();
            double[,] t2 = TranslationMatrix(k, 0.0);
            return MatrixMath.Multiply(MatrixMath.Multiply(t1, refY), t2);
        }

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
        /// Menerapkan matriks transformasi homogen 3x3 (MTU) ke daftar titik 2D menggunakan A* = A x T.
        /// </summary>
        public static List<Point2D> ApplyHomogeneous(List<Point2D> points, double[,] mtu3x3)
        {
            List<Point2D> output = new List<Point2D>();
            if (points == null || points.Count == 0)
            {
                return output;
            }

            double[,] homogeneousPts = new double[points.Count, 3];
            for (int i = 0; i < points.Count; i++)
            {
                homogeneousPts[i, 0] = points[i].X;
                homogeneousPts[i, 1] = points[i].Y;
                homogeneousPts[i, 2] = 1.0;
            }

            double[,] transformed = MatrixMath.Multiply(homogeneousPts, mtu3x3);
            for (int i = 0; i < points.Count; i++)
            {
                double w = transformed[i, 2];
                if (Math.Abs(w) < 1e-12)
                {
                    w = 1.0;
                }
                double x = CleanZero(transformed[i, 0] / w);
                double y = CleanZero(transformed[i, 1] / w);
                output.Add(new Point2D(x, y));
            }

            return output;
        }

        private static double CleanZero(double value)
        {
            return Math.Abs(value) < 1e-9 ? 0.0 : value;
        }
    }
}
