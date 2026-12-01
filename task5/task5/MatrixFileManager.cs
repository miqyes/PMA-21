namespace task5;
using System.Globalization;

public static class MatrixFileManager
{
    private const string FirstFile = "matrixA.txt";
    private const string SecondFile = "matrixB.txt";
    private const string ResultFile = "results.txt";

    public static Matrix ReadFirstMatrix()
    {
        return ReadMatrix(FirstFile);
    }

    public static Matrix ReadSecondMatrix()
    {
        return ReadMatrix(SecondFile);
    }

    private static Matrix ReadMatrix(string path)
    {
        string[] lines = File.ReadAllLines(path);

        if (lines.Length == 0)
            throw new FormatException("File is empty.");

        char[] separators = { ' ', '\t' };

        int rows = lines.Length;

        int columns = lines[0].Split(
            separators,
            StringSplitOptions.RemoveEmptyEntries).Length;

        if (columns == 0)
            throw new FormatException("Empty matrix file.");

        Matrix matrix = new Matrix(rows, columns);

        for (int i = 0; i < rows; i++)
        {
            string[] numbers = lines[i].Split(
                separators,
                StringSplitOptions.RemoveEmptyEntries);

            if (numbers.Length != columns)
                throw new FormatException(
                    "Matrix file contains different number of columns and rows.");

            for (int j = 0; j < columns; j++)
                matrix.Values[i, j] = double.Parse(
                    numbers[j], CultureInfo.InvariantCulture);
        }

        return matrix;
    }

    public static void SaveResult(
        Matrix a, Matrix b, string operation, Matrix result)
    {
        string text = "A:\n" + a + operation +
                      "\nB:\n" + b + "=\n" + result +
                      "--------------------\n";

        File.AppendAllText(ResultFile, text);
    }
}