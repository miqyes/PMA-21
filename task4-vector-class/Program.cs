namespace Task4VectorClass;

class Program
{
    private const string InputFilePath = "vectors.txt";
    private const string OutputFilePath = "result.txt";

    static void Main()
    {
        List<Vector> vectors;

        try
        {
            vectors = ReadVectors(InputFilePath);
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

        if (vectors.Count < 2)
        {
            Console.WriteLine("Need at least two vectors in the file");
            return;
        }

        List<string> lines = new List<string>();

        for (int i = 0; i < vectors.Count - 1; i++)
        {
            Vector a = vectors[i];
            Vector b = vectors[i + 1];

            lines.Add($"Vectors #{i + 1} and #{i + 2}:");
            lines.Add(Calculate(a, b, '+'));
            lines.Add(Calculate(a, b, '-'));
            lines.Add(Calculate(a, b, '*'));
            lines.Add(Calculate(a, b, '/'));
            lines.Add("");
        }

        File.WriteAllLines(OutputFilePath, lines);

        foreach (string line in lines)
            Console.WriteLine(line);
        Console.WriteLine($"Saved in {OutputFilePath}");
    }

    private static string Calculate(Vector a, Vector b, char operation)
    {
        try
        {
            Vector result;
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
            return $"  {a} {operation} {b} = {result}";
        }
        catch (ArgumentException ex)
        {
            return $"  {a} {operation} {b}: impossible, {ex.Message}";
        }
        catch (DivideByZeroException ex)
        {
            return $"  {a} {operation} {b}: impossible, {ex.Message}";
        }
    }

    private static List<Vector> ReadVectors(string path)
    {
        List<Vector> vectors = new List<Vector>();
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            try
            {
                vectors.Add(Vector.Parse(lines[i]));
            }
            catch (FormatException ex)
            {
                throw new FormatException($"line {i + 1}: {ex.Message}");
            }
        }

        return vectors;
    }
}
