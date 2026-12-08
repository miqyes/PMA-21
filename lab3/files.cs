using System;
using System.IO;
using System.Linq;
using System.Text;

namespace MatrixCalculatorApp
{
    public class FileManager
    {
        public void InitFiles(string pathA, string pathB)
        {
            if (!File.Exists(pathA))
                File.WriteAllText(pathA, "1 2\n3 4\n");

            if (!File.Exists(pathB))
                File.WriteAllText(pathB, "5 6\n7 8\n");
        }
        
        public void Clear(string path)
        {
            File.WriteAllText(path, string.Empty);
        }
        
        public Matrix Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"File not found: {path}");

            string[] lines = File.ReadAllLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            if (lines.Length == 0)
                throw new InvalidDataException($"File '{path}' is empty.");

            int rows = lines.Length;
            double[][] parsedRows = new double[rows][];

            for (int i = 0; i < rows; i++)
            {
                string[] tokens = lines[i].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                parsedRows[i] = tokens.Select(double.Parse).ToArray();

                if (i > 0 && parsedRows[i].Length != parsedRows[0].Length)
                    throw new InvalidDataException($"Row {i + 1} in '{path}' has inconsistent column count.");
            }

            int cols = parsedRows[0].Length;
            double[,] data = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    data[i, j] = parsedRows[i][j];

            return new Matrix(data);
        }
        
        public void Save(string path, string op, Matrix result)
        {
            StringBuilder log = new StringBuilder();
            log.AppendLine($"A {op} B:");
            log.AppendLine(result.ToString());
            log.AppendLine();

            File.AppendAllText(path, log.ToString());
        }
        public void Save(string path, string op, string error)
        {
            StringBuilder log = new StringBuilder();
            log.AppendLine($"A {op} B:");
            log.AppendLine($"Error: {error}");
            log.AppendLine();

            File.AppendAllText(path, log.ToString());
        }
    }
}
