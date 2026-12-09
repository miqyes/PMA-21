using System.Globalization;
using System.Text;

namespace MatrixClass;

class Program
{
    private const string InputFilePath = "matrix.txt";
    private const string OutputFileName = "result.txt";

    public static Matrix[] ReadMatrices(string filePath, out string? warning)
    {
        warning = null;

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл \"{filePath}\" не знайдено.");

        var values = new List<double>();
        string content = File.ReadAllText(filePath);

        foreach (string token in content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                throw new FormatException(
                    $"Некоректне число у файлі: \"{token}\". Використовуйте крапку як роздільник (наприклад, 1.5).");

            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new FormatException($"Недопустиме значення у файлі: \"{token}\".");

            values.Add(value);
        }

        if (values.Count < 4)
            throw new InvalidDataException("У файлі менше 4 чисел: немає жодної матриці 2x2.");

        if (values.Count % 4 != 0)
        {
            warning = $"Кількість чисел ({values.Count}) не кратна 4, останні {values.Count % 4} " +
                      "число(а) проігноровано.";
        }

        int matrixCount = values.Count / 4;
        Matrix[] matrices = new Matrix[matrixCount];

        for (int m = 0; m < matrixCount; m++)
        {
            double[,] data = new double[2, 2];
            for (int i = 0; i < 4; i++)
            {
                data[i / 2, i % 2] = values[m * 4 + i];
            }
            matrices[m] = new Matrix(data);
        }

        return matrices;
    }

    public static void LogOperation(StreamWriter writer, string title, Matrix left, Matrix right, Matrix result, char sign)
    {
        writer.WriteLine($"--- {title} ---");
        for (int row = 0; row < 2; row++)
        {
            string opSymbol = (row == 0) ? sign.ToString() : " ";
            string eqSymbol = (row == 0) ? "=" : " ";

            writer.WriteLine($"{left.RowToString(row)}\t{opSymbol}\t{right.RowToString(row)}\t{eqSymbol}\t{result.RowToString(row)}");
        }
        writer.WriteLine();
    }

    private static void LogPair(StreamWriter writer, int pairNumber, Matrix a, Matrix b, int indexA, int indexB)
    {
        writer.WriteLine($"Пара {pairNumber}: M{indexA} і M{indexB}");
        writer.WriteLine();

        LogOperation(writer, $"Додавання: M{indexA} + M{indexB}", a, b, a + b, '+');
        LogOperation(writer, $"Віднімання: M{indexA} - M{indexB}", a, b, a - b, '-');
        LogOperation(writer, $"Множення: M{indexA} * M{indexB}", a, b, a * b, '*');

        try
        {
            LogOperation(writer, $"Ділення: M{indexA} / M{indexB}", a, b, a / b, '/');
        }
        catch (InvalidOperationException ex)
        {
            writer.WriteLine($"--- Ділення: M{indexA} / M{indexB} ---");
            writer.WriteLine($"Помилка обчислення: {ex.Message}");
            writer.WriteLine();
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            Matrix[] matrices = ReadMatrices(InputFilePath, out string? warning);

            string fullInputPath = Path.GetFullPath(InputFilePath);
            string outputDir = Path.GetDirectoryName(fullInputPath) ?? AppContext.BaseDirectory;
            string outputPath = Path.Combine(outputDir, OutputFileName);

            if (warning != null)
                Console.WriteLine($"Увага: {warning}");

            using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
            {
                if (warning != null)
                {
                    writer.WriteLine($"Увага: {warning}");
                    writer.WriteLine();
                }

                writer.WriteLine("СПИСОК ЗЧИТАНИХ МАТРИЦЬ");
                for (int i = 0; i < matrices.Length; i++)
                {
                    writer.WriteLine($"Матриця M{i + 1}:");
                    writer.WriteLine(matrices[i]);
                    writer.WriteLine();
                }

                writer.WriteLine("ОБЧИСЛЕННЯ");
                writer.WriteLine();

                int pairCount = matrices.Length / 2;
                if (pairCount == 0)
                {
                    writer.WriteLine("Недостатньо матриць для виконання дій (потрібно щонайменше 2).");
                }

                for (int p = 0; p < pairCount; p++)
                {
                    int indexA = 2 * p;
                    int indexB = 2 * p + 1;
                    LogPair(writer, p + 1, matrices[indexA], matrices[indexB], indexA + 1, indexB + 1);
                }

                if (matrices.Length % 2 != 0)
                {
                    writer.WriteLine($"Матриця M{matrices.Length} не має пари, дії для неї не виконувалися.");
                }
            }

            Console.WriteLine($"Обчислення завершено. Результати записано у \"{outputPath}\"");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message} Створіть файл із числами для матриць.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Помилка формату: {ex.Message}");
        }
        catch (InvalidDataException ex)
        {
            Console.WriteLine($"Помилка даних: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Помилка читання/запису файлу: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Немає доступу до файлу: {ex.Message}");
        }
    }
}