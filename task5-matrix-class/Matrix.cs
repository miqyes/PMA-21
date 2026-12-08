using System.Globalization;

namespace Task5MatrixClass;

public class Matrix
{
    private const double Epsilon = 1e-10;

    private readonly double[,] data;

    public Matrix(int rows, int cols)
    {
        if (rows <= 0 || cols <= 0)
            throw new ArgumentException("matrix size must be positive");

        data = new double[rows, cols];
    }

    public int Rows
    {
        get { return data.GetLength(0); }
    }

    public int Cols
    {
        get { return data.GetLength(1); }
    }

    public string Size
    {
        get { return $"{Rows}x{Cols}"; }
    }

    public double this[int row, int col]
    {
        get { return data[row, col]; }
        set { data[row, col] = value; }
    }

    public static Matrix operator +(Matrix a, Matrix b)
    {
        CheckSameSize(a, b);
        Matrix result = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] + b[i, j];
        return result;
    }

    public static Matrix operator -(Matrix a, Matrix b)
    {
        CheckSameSize(a, b);
        Matrix result = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] - b[i, j];
        return result;
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        if (a.Cols != b.Rows)
            throw new ArgumentException($"cannot multiply {a.Size} by {b.Size}, columns of A must equal rows of B");

        Matrix result = new Matrix(a.Rows, b.Cols);
        for (int i = 0; i < a.Rows; i++)
        {
            for (int j = 0; j < b.Cols; j++)
            {
                double sum = 0;
                for (int k = 0; k < a.Cols; k++)
                    sum += a[i, k] * b[k, j];
                result[i, j] = sum;
            }
        }
        return result;
    }

    public static Matrix operator /(Matrix a, Matrix b)
    {
        return a * b.Inverse();
    }

    public Matrix Inverse()
    {
        if (Rows != Cols)
            throw new ArgumentException($"matrix {Size} is not square, so it has no inverse");

        int n = Rows;
        double[,] a = new double[n, n];
        double[,] inverse = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                a[i, j] = data[i, j];
            inverse[i, i] = 1;
        }

        for (int col = 0; col < n; col++)
        {
            int pivot = col;
            while (pivot < n && Math.Abs(a[pivot, col]) < Epsilon)
                pivot++;

            if (pivot == n)
                throw new ArgumentException("determinant is 0, so the matrix has no inverse");

            if (pivot != col)
            {
                SwapRows(a, col, pivot);
                SwapRows(inverse, col, pivot);
            }

            double divisor = a[col, col];
            for (int j = 0; j < n; j++)
            {
                a[col, j] /= divisor;
                inverse[col, j] /= divisor;
            }

            for (int i = 0; i < n; i++)
            {
                if (i == col)
                    continue;

                double factor = a[i, col];
                for (int j = 0; j < n; j++)
                {
                    a[i, j] -= factor * a[col, j];
                    inverse[i, j] -= factor * inverse[col, j];
                }
            }
        }

        Matrix result = new Matrix(n, n);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                result[i, j] = inverse[i, j];
        return result;
    }

    public static Matrix Parse(List<string> lines)
    {
        List<double[]> rows = new List<double[]>();

        foreach (string line in lines)
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double[] row = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out row[i]))
                    throw new FormatException($"'{parts[i]}' is not a number");
            }

            rows.Add(row);
        }

        int cols = rows[0].Length;
        foreach (double[] row in rows)
        {
            if (row.Length != cols)
                throw new FormatException("all rows of a matrix must have the same number of elements");
        }

        Matrix matrix = new Matrix(rows.Count, cols);
        for (int i = 0; i < rows.Count; i++)
            for (int j = 0; j < cols; j++)
                matrix[i, j] = rows[i][j];
        return matrix;
    }

    public override string ToString()
    {
        List<string> lines = new List<string>();

        for (int i = 0; i < Rows; i++)
        {
            string[] parts = new string[Cols];
            for (int j = 0; j < Cols; j++)
            {
                double value = Math.Round(data[i, j], 2);
                if (value == 0)
                    value = 0;
                parts[j] = value.ToString(CultureInfo.InvariantCulture).PadLeft(8);
            }
            lines.Add(string.Join("", parts));
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static void CheckSameSize(Matrix a, Matrix b)
    {
        if (a.Rows != b.Rows || a.Cols != b.Cols)
            throw new ArgumentException($"sizes differ ({a.Size} and {b.Size})");
    }

    private static void SwapRows(double[,] m, int first, int second)
    {
        for (int j = 0; j < m.GetLength(1); j++)
        {
            double temp = m[first, j];
            m[first, j] = m[second, j];
            m[second, j] = temp;
        }
    }
}
