using System;

namespace MatrixCalculator
{
    public static class MatrixOperations
    {
        public static double[,] add(double[,] firstMatrix, double[,] secondMatrix)
        {
            if (firstMatrix.GetLength(0) != secondMatrix.GetLength(0) ||
                firstMatrix.GetLength(1) != secondMatrix.GetLength(1))
            {
                throw new ArgumentException("Matrices have different sizes, addition is not possible.");
            }

            int rows = firstMatrix.GetLength(0);
            int cols = firstMatrix.GetLength(1);
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = firstMatrix[i, j] + secondMatrix[i, j];

            return result;
        }

        public static double[,] subtract(double[,] firstMatrix, double[,] secondMatrix)
        {
            if (firstMatrix.GetLength(0) != secondMatrix.GetLength(0) ||
                firstMatrix.GetLength(1) != secondMatrix.GetLength(1))
            {
                throw new ArgumentException("Matrices have different sizes, subtraction is not possible.");
            }

            int rows = firstMatrix.GetLength(0);
            int cols = firstMatrix.GetLength(1);
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = firstMatrix[i, j] - secondMatrix[i, j];

            return result;
        }

        public static double[,] multiply(double[,] firstMatrix, double[,] secondMatrix)
        {
            if (firstMatrix.GetLength(1) != secondMatrix.GetLength(0))
                throw new ArgumentException("The number of columns in the first matrix must equal the number of rows in the second.");

            int rowsA = firstMatrix.GetLength(0);
            int colsA = firstMatrix.GetLength(1);
            int colsB = secondMatrix.GetLength(1);

            double[,] result = new double[rowsA, colsB];

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < colsA; k++)
                        sum += firstMatrix[i, k] * secondMatrix[k, j];
                    result[i, j] = sum;
                }
            }

            return result;
        }

        public static double[,] divide(double[,] firstMatrix, double[,] secondMatrix)
        {
            return multiply(firstMatrix, invert(secondMatrix));
        }

        public static double[,] invert(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                throw new ArgumentException("The inverse matrix can only be found for a square matrix.");

            double det = determinant(matrix);
            if (Math.Abs(det) < 1e-9)
                throw new DivideByZeroException("Matrix is singular (determinant = 0). Division is not possible.");

            double[,] result = new double[n, n];

            if (n == 1)
            {
                result[0, 0] = 1.0 / matrix[0, 0];
                return result;
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double cofactor = Math.Pow(-1, i + j) * determinant(getMinor(matrix, i, j));
                    result[j, i] = cofactor / det; 
                }
            }

            return result;
        }

        public static double determinant(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                throw new ArgumentException("Determinant exists only for square matrices.");

            if (n == 1) return matrix[0, 0];
            if (n == 2) return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];

            double det = 0;
            for (int j = 0; j < n; j++)
                det += Math.Pow(-1, j) * matrix[0, j] * determinant(getMinor(matrix, 0, j));

            return det;
        }

        private static double[,] getMinor(double[,] matrix, int rowToRemove, int colToRemove)
        {
            int n = matrix.GetLength(0);
            double[,] minor = new double[n - 1, n - 1];
            int r = 0;

            for (int i = 0; i < n; i++)
            {
                if (i == rowToRemove) continue;
                int c = 0;
                for (int j = 0; j < n; j++)
                {
                    if (j == colToRemove) continue;
                    minor[r, c] = matrix[i, j];
                    c++;
                }
                r++;
            }

            return minor;
        }

        public static string format(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var sb = new System.Text.StringBuilder();
            sb.Append("[");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(matrix[i, j]);
                    if (j < cols - 1) sb.Append(", ");
                }
                if (i < rows - 1) sb.Append("; ");
            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}