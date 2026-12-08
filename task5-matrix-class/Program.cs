namespace Task5MatrixClass;

class Program
{
    private const string InputFilePath = "matrices.txt";
    private const string OutputFilePath = "result.txt";

    static void Main()
    {
        List<Matrix> matrices;

        try
        {
            matrices = ReadMatrices(InputFilePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"File {InputFilePath} not found");
            return;
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Wrong data in {InputFilePath}: {ex.Message}");
            return;
        }

        if (matrices.Count < 2)
        {
            Console.WriteLine("Need at least two matrices in the file");
            return;
        }

        List<string> lines = new List<string>();

        for (int i = 0; i < matrices.Count - 1; i++)
        {
            Matrix a = matrices[i];
            Matrix b = matrices[i + 1];

            lines.Add($"===== Matrices #{i + 1} and #{i + 2} =====");
            lines.Add($"A ({a.Size}) =");
            lines.Add(a.ToString());
            lines.Add($"B ({b.Size}) =");
            lines.Add(b.ToString());
            lines.Add("");

            lines.Add(Calculate(a, b, '+'));
            lines.Add(Calculate(a, b, '-'));
            lines.Add(Calculate(a, b, '*'));
            lines.Add(Calculate(a, b, '/'));
        }

        File.WriteAllLines(OutputFilePath, lines);

        foreach (string line in lines)
            Console.WriteLine(line);
        Console.WriteLine($"Saved in {OutputFilePath}");
    }

    private static string Calculate(Matrix a, Matrix b, char operation)
    {
        try
        {
            Matrix result;
            switch (operation)
            {
                case '+':
                    result = a + b;
                    break;
                case '-':
                    result = a - b;
                    break;
                case '*':
                    result = a * b;
                    break;
                default:
                    result = a / b;
                    break;
            }
            return $"A {operation} B =" + Environment.NewLine + result + Environment.NewLine;
        }
        catch (ArgumentException ex)
        {
            return $"A {operation} B: impossible, {ex.Message}" + Environment.NewLine;
        }
    }

    private static List<Matrix> ReadMatrices(string path)
    {
        List<Matrix> matrices = new List<Matrix>();
        List<string> block = new List<string>();
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i <= lines.Length; i++)
        {
            bool endOfBlock = i == lines.Length || string.IsNullOrWhiteSpace(lines[i]);

            if (!endOfBlock)
            {
                block.Add(lines[i]);
                continue;
            }

            if (block.Count > 0)
            {
                try
                {
                    matrices.Add(Matrix.Parse(block));
                }
                catch (FormatException ex)
                {
                    throw new FormatException($"matrix #{matrices.Count + 1}: {ex.Message}");
                }
                block.Clear();
            }
        }

        return matrices;
    }
}
