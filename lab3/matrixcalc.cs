using System;
using System.Text;

namespace MatrixCalculatorApp
{
    public class Matrix
    {
        private readonly double[,] _data;

        public int Rows { get; }
        public int Cols { get; }

        public Matrix(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
                throw new ArgumentException("Matrix dimensions must be positive.");

            Rows = rows;
            Cols = cols;
            _data = new double[rows, cols];
        }

        public Matrix(double[,] data)
        {
            Rows = data.GetLength(0);
            Cols = data.GetLength(1);
            _data = (double[,])data.Clone();
        }
        
        public static Matrix operator +(Matrix a, Matrix b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols)
                throw new InvalidOperationException("Addition requires matrices of the same dimensions.");

            Matrix result = new Matrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    result._data[i, j] = a._data[i, j] + b._data[i, j];

            return result;
        }
        
        public static Matrix operator -(Matrix a, Matrix b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols)
                throw new InvalidOperationException("Subtraction requires matrices of the same dimensions.");

            Matrix result = new Matrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    result._data[i, j] = a._data[i, j] - b._data[i, j];

            return result;
        }
        
        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a.Cols != b.Rows)
                throw new InvalidOperationException("Columns of the first matrix must match rows of the second matrix.");

            Matrix result = new Matrix(a.Rows, b.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < b.Cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.Cols; k++)
                        sum += a._data[i, k] * b._data[k, j];

                    result._data[i, j] = sum;
                }
            }

            return result;
        }
        
        public Matrix Inverse()
        {
            if (Rows != Cols)
                throw new InvalidOperationException("Only square matrices can be inverted.");

            int n = Rows;
            double[,] aug = new double[n, 2 * n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    aug[i, j] = _data[i, j];
                aug[i, n + i] = 1.0;
            }

            for (int i = 0; i < n; i++)
            {
                int pivotRow = i;
                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(aug[k, i]) > Math.Abs(aug[pivotRow, i]))
                        pivotRow = k;
                }

                if (Math.Abs(aug[pivotRow, i]) < 1e-10)
                    throw new InvalidOperationException("Matrix is singular (det = 0) and cannot be inverted.");

                if (pivotRow != i)
                {
                    for (int j = 0; j < 2 * n; j++)
                        (aug[i, j], aug[pivotRow, j]) = (aug[pivotRow, j], aug[i, j]);
                }

                double pivot = aug[i, i];
                for (int j = 0; j < 2 * n; j++)
                    aug[i, j] /= pivot;

                for (int k = 0; k < n; k++)
                {
                    if (k == i) continue;
                    double factor = aug[k, i];
                    for (int j = 0; j < 2 * n; j++)
                        aug[k, j] -= factor * aug[i, j];
                }
            }

            double[,] invData = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    invData[i, j] = Math.Round(aug[i, n + j], 6);

            return new Matrix(invData);
        }
        
        public static Matrix operator /(Matrix a, Matrix b)
        {
            return a * b.Inverse();
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    double val = Math.Abs(_data[i, j]) < 1e-10 ? 0 : _data[i, j];
                    sb.Append(val.ToString("0.###").PadLeft(8));
                }
                sb.AppendLine();
            }
            return sb.ToString().TrimEnd();
        }
    }

    public class Calculator
    {
        public Matrix Add(Matrix a, Matrix b) => a + b;
        public Matrix Sub(Matrix a, Matrix b) => a - b;
        public Matrix Mul(Matrix a, Matrix b) => a * b;
        public Matrix Div(Matrix a, Matrix b) => a / b;

        public Matrix Calculate(Matrix a, Matrix b, string op)
        {
            return op switch
            {
                "+" => Add(a, b),
                "-" => Sub(a, b),
                "*" => Mul(a, b),
                "/" => Div(a, b),
                _ => throw new ArgumentException($"Unsupported operation: {op}")
            };
        }
    }
}
