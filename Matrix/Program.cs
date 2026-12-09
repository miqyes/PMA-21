using System;
using System.IO;
using MatrixCalculator;

namespace MatrixCalculatorOperations
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.txt";
            string outputPath = "output.txt";

            if (!File.Exists(inputPath)) return;

            string[] lines = File.ReadAllLines(inputPath);

            int separatorIndex = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    separatorIndex = i;
                    break;
                }
            }

            if (separatorIndex == -1)
            {
                File.WriteAllText(outputPath,
                    "Error: separator (empty line) between matrices not found.");
                return;
            }

            string[] firstMatrixLines = new string[separatorIndex];
            Array.Copy(lines, 0, firstMatrixLines, 0, separatorIndex);

            string[] secondMatrixLines = new string[lines.Length - separatorIndex - 1];
            Array.Copy(lines, separatorIndex + 1, secondMatrixLines, 0, secondMatrixLines.Length);

            double[,] m1, m2;
            try
            {
                m1 = ParseMatrix(firstMatrixLines);
                m2 = ParseMatrix(secondMatrixLines);
            }
            catch (Exception ex)
            {
                File.WriteAllText(outputPath, $"Error: {ex.Message}");
                return;
            }

            string sumResult, diffResult, prodResult, quotResult;

            try { sumResult = MatrixOperations.format(MatrixOperations.add(m1, m2)); }
            catch (Exception ex) { sumResult = $"Error: {ex.Message}"; }

            try { diffResult = MatrixOperations.format(MatrixOperations.subtract(m1, m2)); }
            catch (Exception ex) { diffResult = $"Error: {ex.Message}"; }

            try { prodResult = MatrixOperations.format(MatrixOperations.multiply(m1, m2)); }
            catch (Exception ex) { prodResult = $"Error: {ex.Message}"; }

            try
            {
                
                if (m1.GetLength(1) != m2.GetLength(0) ||
                    m2.GetLength(0) != m2.GetLength(1))
                {
                    throw new ArgumentException(
                        "Matrices have different sizes, division is not possible.");
                }
                quotResult = MatrixOperations.format(MatrixOperations.divide(m1, m2));
            }
            catch (Exception ex) { quotResult = $"Error: {ex.Message}"; }

            string m1Str = MatrixOperations.format(m1);
            string m2Str = MatrixOperations.format(m2);

            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"{m1Str}+{m2Str}={sumResult}");
                writer.WriteLine($"{m1Str}-{m2Str}={diffResult}");
                writer.WriteLine($"{m1Str}*{m2Str}={prodResult}");
                writer.WriteLine($"{m1Str}/{m2Str}={quotResult}");
            }
        }

        static double[,] ParseMatrix(string[] matrixLines)
        {
            
            var nonEmpty = new System.Collections.Generic.List<string>();
            foreach (var line in matrixLines)
                if (!string.IsNullOrWhiteSpace(line))
                    nonEmpty.Add(line);

            if (nonEmpty.Count == 0)
                throw new ArgumentException("Matrix is empty.");

            int rows = nonEmpty.Count;
            string[] firstRow = nonEmpty[0].Trim()
                .Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int cols = firstRow.Length;

            if (cols == 0)
                throw new ArgumentException("Matrix row is empty.");

            double[,] data = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] numbers = nonEmpty[i].Trim()
                    .Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (numbers.Length != cols)
                    throw new ArgumentException(
                        $"Matrix rows have different lengths: row {i + 1} has {numbers.Length} " +
                        $"value(s), but row 1 has {cols}. Each row of a matrix must have " +
                        $"the same number of values.");

                for (int j = 0; j < cols; j++)
                    data[i, j] = double.Parse(numbers[j],
                        System.Globalization.CultureInfo.InvariantCulture);
            }

            return data;
        }
    }
}