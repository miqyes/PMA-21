using System;
using System.IO;

namespace VectorApp
{
    internal static class Program
    {
        const string InputPath = "input.txt";
        const string OutputPath = "result.txt";

        private static void Main()
        {
            try
            {
                Vector first = LoadVector(InputPath, 0);
                Vector second = LoadVector(InputPath, 1);

                string report = string.Join(Environment.NewLine, new[]
                {
                    Format("+", first, second, () => first.Add(second)),
                    Format("-", first, second, () => first.Subtract(second)),
                    Format("*", first, second, () => first.Multiply(second)),
                    Format("/", first, second, () => first.Divide(second)),
                });

                SaveResult(OutputPath, report);
            }
            catch (Exception ex)
            {
                SaveResult(OutputPath, $"Error: {ex.Message}");
            }
        }

        private static Vector LoadVector(string path, int lineIndex)
        {
            string[] lines = File.ReadAllLines(path);

            if (lineIndex < 0 || lineIndex >= lines.Length)
                throw new InvalidOperationException(
                    $"File {path} does not contain a line with index {lineIndex}");

            string[] rawTokens = lines[lineIndex]
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            double[] numbers = new double[rawTokens.Length];
            for (int i = 0; i < rawTokens.Length; i++)
                numbers[i] = double.Parse(rawTokens[i]);

            return new Vector(numbers);
        }

        private static void SaveResult(string path, string content)
            => File.WriteAllText(path, content);

        private static string Format(string symbol, Vector a, Vector b, Func<double[]> operation)
        {
            try
            {
                double[] result = operation();
                return $"{a}{symbol}{b}={new Vector(result)}";
            }
            catch (Exception ex)
            {
                return $"{a}{symbol}{b}=Not possible ({ex.Message})";
            }
        }
    }
}