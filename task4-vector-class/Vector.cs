using System.Globalization;

namespace Task4VectorClass;

public class Vector
{
    private readonly double[] coordinates;

    public Vector(double[] coordinates)
    {
        if (coordinates == null || coordinates.Length == 0)
            throw new ArgumentException("vector must have at least one coordinate");

        this.coordinates = new double[coordinates.Length];
        for (int i = 0; i < coordinates.Length; i++)
            this.coordinates[i] = coordinates[i];
    }

    public int Size
    {
        get { return coordinates.Length; }
    }

    public double this[int index]
    {
        get { return coordinates[index]; }
    }

    public static Vector operator +(Vector a, Vector b)
    {
        CheckSameSize(a, b);
        double[] result = new double[a.Size];
        for (int i = 0; i < a.Size; i++)
            result[i] = a[i] + b[i];
        return new Vector(result);
    }

    public static Vector operator -(Vector a, Vector b)
    {
        CheckSameSize(a, b);
        double[] result = new double[a.Size];
        for (int i = 0; i < a.Size; i++)
            result[i] = a[i] - b[i];
        return new Vector(result);
    }

    public static Vector operator *(Vector a, Vector b)
    {
        CheckSameSize(a, b);
        double[] result = new double[a.Size];
        for (int i = 0; i < a.Size; i++)
            result[i] = a[i] * b[i];
        return new Vector(result);
    }

    public static Vector operator /(Vector a, Vector b)
    {
        CheckSameSize(a, b);
        double[] result = new double[a.Size];
        for (int i = 0; i < a.Size; i++)
        {
            if (b[i] == 0)
                throw new DivideByZeroException($"coordinate {i + 1} of the second vector is 0");
            result[i] = a[i] / b[i];
        }
        return new Vector(result);
    }

    public static Vector Parse(string line)
    {
        string[] parts = line.Trim().Trim('(', ')').Split(',');
        double[] values = new double[parts.Length];

        for (int i = 0; i < parts.Length; i++)
        {
            string part = parts[i].Trim();
            if (!double.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]))
                throw new FormatException($"'{part}' is not a number");
        }

        return new Vector(values);
    }

    public override string ToString()
    {
        string[] parts = new string[Size];
        for (int i = 0; i < Size; i++)
        {
            double value = Math.Round(coordinates[i], 2);
            if (value == 0)
                value = 0;
            parts[i] = value.ToString(CultureInfo.InvariantCulture);
        }
        return "(" + string.Join(", ", parts) + ")";
    }

    private static void CheckSameSize(Vector a, Vector b)
    {
        if (a.Size != b.Size)
            throw new ArgumentException($"vectors have different sizes ({a.Size} and {b.Size})");
    }
}
