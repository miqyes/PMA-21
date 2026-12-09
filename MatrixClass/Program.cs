using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace MatrixApp
{
    class Program
    {
        const string FILE_A = "matrixA.txt";
        const string FILE_B = "matrixB.txt";
        const string OUT = "output.txt";

        static void Main()
        {
            try
            {
                var boxA = LoadBox(FILE_A);
                var boxB = LoadBox(FILE_B);

                var parts = new List<string>();

                
                if (ArrayBox.ShapesMatch(boxA, boxB))
                {
                    parts.Add($"{boxA}+{boxB}={boxA + boxB}");
                }
                else
                {
                    parts.Add($"{boxA}+{boxB}=Error: Matrix dimensions do not match.");
                }

                
                if (ArrayBox.ShapesMatch(boxA, boxB))
                {
                    parts.Add($"{boxA}-{boxB}={boxA - boxB}");
                }
                else
                {
                    parts.Add($"{boxA}-{boxB}=Error: Matrix dimensions do not match.");
                }

                
                if (ArrayBox.ShapesChain(boxA, boxB))
                {
                    parts.Add($"{boxA}*{boxB}={boxA * boxB}");
                }
                else
                {
                    parts.Add($"{boxA}*{boxB}=Error: Number of columns of A does not equal number of rows of B.");
                }

                
                parts.AddRange(Divide(boxA, boxB));

                string report = string.Join(Environment.NewLine, parts);

                SaveResult(OUT, report);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("Input file not found: " + ex.FileName);
            }
            catch (FormatException)
            {
                Console.WriteLine("Input file contains an invalid number.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Invalid matrix format: " + ex.Message);
            }
        }

        static void SaveResult(string path, string content)
        {
            File.WriteAllText(path, content);
            Console.WriteLine("Result saved to " + path);
        }

        static IEnumerable<string> Divide(ArrayBox a, ArrayBox b)
        {
            string expr = $"{a}/{b}=";

            if (!b.IsQuadratic() || b.Height != 2)
            {
                yield return expr + "Error: Matrix B must be a square matrix of order 2x2. Division is not possible.";
                yield break;
            }

            if (!ArrayBox.ShapesChain(a, b))
            {
                yield return expr + "Error: Matrix dimensions are incompatible. Division is not possible.";
                yield break;
            }

            if (b.GetDet2x2() == 0)
            {
                yield return expr + "Error: Matrix is singular (determinant = 0). Division is not possible.";
                yield break;
            }

            yield return expr + (a / b);
        }

        static ArrayBox LoadBox(string path)
        {
            string[] raw = File.ReadAllLines(path);

            
            var nonEmpty = new List<string>();
            foreach (string line in raw)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    nonEmpty.Add(line);
            }

            if (nonEmpty.Count == 0)
                throw new FormatException($"File '{path}' is empty or contains no matrix data.");

            int rows = nonEmpty.Count;

            
            string[] firstRow = nonEmpty[0].Trim()
                .Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int cols = firstRow.Length;

            if (cols == 0)
                throw new FormatException($"File '{path}' has no values in the first row.");

            var box = new ArrayBox(rows, cols);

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
                {
                    string cleaned = numbers[j].Replace(',', '.');
                    box[i, j] = double.Parse(cleaned, CultureInfo.InvariantCulture);
                }
            }

            return box;
        }
    }
}