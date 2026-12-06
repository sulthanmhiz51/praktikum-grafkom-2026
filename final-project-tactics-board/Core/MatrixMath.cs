using System;

namespace TacticsBoard.Core
{
    /// <summary>
    /// General matrix multiplication C = A x B for (n x m) * (m x p) -> (n x p)
    /// using the classic 3-nested loop algorithm (Algoritma 4.1).
    /// </summary>
    public static class MatrixMath
    {
        public static double[,] Multiply(double[,] a, double[,] b)
        {
            if (a == null)
            {
                throw new ArgumentNullException("a", "Left matrix cannot be null.");
            }
            if (b == null)
            {
                throw new ArgumentNullException("b", "Right matrix cannot be null.");
            }

            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);
            int colsB = b.GetLength(1);

            if (colsA != rowsB)
            {
                throw new ArgumentException(
                    string.Format("Incompatible matrix dimensions: ({0}x{1}) * ({2}x{3}).", rowsA, colsA, rowsB, colsB));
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
}
