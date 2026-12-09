using System;
using System.IO;

namespace VectorApp
{
    class Program
    {
        const string InputPath = "input.txt";
        const string OutputPath = "result.txt";

        private static void Main()
        {
            try
            {
                double[] first = LoadVector(InputPath, 0);
                double[] second = LoadVector(InputPath, 1);

                string report = string.Join(Environment.NewLine, new[]
                {
                    Format("+", first, second, VectorCalculator.Add),
                    Format("-", first, second, VectorCalculator.Subtract),
                    Format("*", first, second, VectorCalculator.Multiply),
                    Format("/", first, second, VectorCalculator.Divide),
                });

                SaveResult(OutputPath, report);
            }
            catch (Exception ex)
            {
                SaveResult(OutputPath, $"Error: {ex.Message}");
            }
        }

        private static double[] LoadVector(string path, int lineIndex)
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

            return numbers;
        }

        private static void SaveResult(string path, string content)
            => File.WriteAllText(path, content);

        private delegate double[] VectorOperation(double[] a, double[] b);

        private static string Format(string symbol, double[] a, double[] b, VectorOperation operation)
        {
            string left = VectorCalculator.ToString(a);
            string right = VectorCalculator.ToString(b);

            try
            {
                double[] result = operation(a, b);
                return $"{left}{symbol}{right}={VectorCalculator.ToString(result)}";
            }
            catch (Exception ex)
            {
                return $"{left}{symbol}{right}=Not possible ({ex.Message})";
            }
        }
    }
}