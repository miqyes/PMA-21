namespace task5;

public static class MatrixCalculator
{
    public static Matrix Add(Matrix a, Matrix b)
    {
        CheckDimensions(a, b);
        return Calculate(a, b, '+');
    }

    public static Matrix Subtract(Matrix a, Matrix b)
    {
        CheckDimensions(a, b);
        return Calculate(a, b, '-');
    }

    public static Matrix Multiply(Matrix a, Matrix b)
    {
        if (a.Columns != b.Rows)
            throw new InvalidOperationException(
                "Can't multiply them😔.");

        return Calculate(a, b, '*');
    }

    public static Matrix Divide(Matrix a, Matrix b)
    {
        return Multiply(a, Inverse(b));
    }

    private static void CheckDimensions(Matrix a, Matrix b)
    {
        if (a.Rows != b.Rows || a.Columns != b.Columns)
            throw new InvalidOperationException(
                "Matrix dimensions do not match.");
    }

    private static Matrix Calculate(Matrix a, Matrix b, char operation)
    {
        Matrix result = new Matrix(a.Rows, b.Columns);

        for (int i = 0; i < result.Rows; i++)
        {
            for (int j = 0; j < result.Columns; j++)
            {
                switch (operation)
                {
                    case '+':
                        result.Values[i, j] =
                            a.Values[i, j] + b.Values[i, j];
                        break;

                    case '-':
                        result.Values[i, j] =
                            a.Values[i, j] - b.Values[i, j];
                        break;

                    case '*':
                        result.Values[i, j] =
                            MultiplyElement(a, b, i, j);
                        break;
                }
            }
        }

        return result;
    }

    private static double MultiplyElement(
        Matrix a, Matrix b, int i, int j)
    {
        double sum = 0;

        for (int k = 0; k < a.Columns; k++)
        {
            sum += a.Values[i, k] * b.Values[k, j];
        }

        return sum;
    }

    private static Matrix Inverse(Matrix matrix)
    {
        if (matrix.Rows != matrix.Columns)
            throw new InvalidOperationException(
                "Matrix dimensions do not match.");

        int n = matrix.Rows;

        double[,] temp = (double[,])matrix.Values.Clone();

        Matrix result = new Matrix(n, n);

        for (int i = 0; i < n; i++)
        {
            result.Values[i, i] = 1;
        }

        for (int i = 0; i < n; i++)
        {
            int row = i;

            for (int j = i + 1; j < n; j++)
            {
                if (Math.Abs(temp[j, i]) > Math.Abs(temp[row, i]))
                    row = j;
            }

            if (temp[row, i] == 0)
                throw new InvalidOperationException(
                    "Inverted matrix contains zero elements.");

            if (row != i)
                SwapRows(temp, result.Values, i, row);

            double divisor = temp[i, i];

            for (int j = 0; j < n; j++)
            {
                temp[i, j] /= divisor;
                result.Values[i, j] /= divisor;
            }

            for (int j = 0; j < n; j++)
            {
                if (j == i)
                    continue;

                double factor = temp[j, i];

                for (int k = 0; k < n; k++)
                {
                    temp[j, k] -= factor * temp[i, k];

                    result.Values[j, k] -=
                        factor * result.Values[i, k];
                }
            }
        }

        return result;
    }

    private static void SwapRows(
        double[,] a, double[,] b, int first, int second)
    {
        for (int j = 0; j < a.GetLength(1); j++)
        {
            double temp = a[first, j];
            a[first, j] = a[second, j];
            a[second, j] = temp;

            temp = b[first, j];
            b[first, j] = b[second, j];
            b[second, j] = temp;
        }
    }
}