using System.Globalization;

namespace MatrixClass;

public class Matrix
{
    private const int Size = 2;
    private const double Epsilon = 1e-9;

    private readonly double[,] _elements = new double[Size, Size];

    public Matrix() { }

    public Matrix(double[,] data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        if (data.GetLength(0) != Size || data.GetLength(1) != Size)
            throw new ArgumentException($"Матриця має бути розміру {Size}x{Size}.", nameof(data));

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                _elements[row, col] = data[row, col];
            }
        }
    }

    public double this[int row, int col]
    {
        get
        {
            CheckIndex(row, col);
            return _elements[row, col];
        }
        set
        {
            CheckIndex(row, col);
            _elements[row, col] = value;
        }
    }

    private static void CheckIndex(int row, int col)
    {
        if (row < 0 || row >= Size || col < 0 || col >= Size)
            throw new IndexOutOfRangeException($"Індекс [{row}, {col}] виходить за межі матриці {Size}x{Size}.");
    }

    public static Matrix operator +(Matrix a, Matrix b)
    {
        CheckNotNull(a, b);
        Matrix result = new Matrix();
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                result[i, j] = a[i, j] + b[i, j];
            }
        }
        return result;
    }

    public static Matrix operator -(Matrix a, Matrix b)
    {
        CheckNotNull(a, b);
        Matrix result = new Matrix();
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                result[i, j] = a[i, j] - b[i, j];
            }
        }
        return result;
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        CheckNotNull(a, b);
        Matrix result = new Matrix();
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                for (int k = 0; k < Size; k++)
                {
                    result[i, j] += a[i, k] * b[k, j];
                }
            }
        }
        return result;
    }

    public static double Determinant(Matrix matrix)
    {
        if (matrix == null)
            throw new ArgumentNullException(nameof(matrix));

        return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
    } 

    public static Matrix Inverse(Matrix matrix)
    {
        double det = Determinant(matrix);
        if (Math.Abs(det) < Epsilon)
        {
            throw new InvalidOperationException("Визначник дорівнює 0, обернена матриця не існує.");
        }

        Matrix inverse = new Matrix();
        inverse[0, 0] = matrix[1, 1] / det;
        inverse[0, 1] = -matrix[0, 1] / det;
        inverse[1, 0] = -matrix[1, 0] / det;
        inverse[1, 1] = matrix[0, 0] / det;

        return inverse;
    }

    public static Matrix operator /(Matrix a, Matrix b)
    {
        CheckNotNull(a, b);
        return a * Inverse(b);
    }

    private static void CheckNotNull(Matrix a, Matrix b)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));
        if (b == null) throw new ArgumentNullException(nameof(b));
    }

    public static string FormatNumber(double value)
    {
        // Round + 0.0 прибирає "-0"
        double rounded = Math.Round(value, 2) + 0.0;
        return rounded.ToString("0.##", CultureInfo.InvariantCulture);
    }

    public string RowToString(int row)
    {
        return $"{FormatNumber(this[row, 0])} {FormatNumber(this[row, 1])}";
    }

    public override string ToString()
    {
        return RowToString(0) + Environment.NewLine + RowToString(1);
    }
}