using System.Globalization;

namespace task4
{
    public class VectorFileManager
    {
        public string ResolveFilePath(string fileName)
        {
            if (File.Exists(fileName))
            {
                return Path.GetFullPath(fileName);
            }

            string projectRootPath = Path.Combine("..", "..", "..", fileName);
            if (File.Exists(projectRootPath))
            {
                return Path.GetFullPath(projectRootPath);
            }

            return Path.GetFullPath(fileName);
        }

        public List<Vector> ReadVectors(string filePath)
        {
            string resolvedPath = ResolveFilePath(filePath);

            if (!File.Exists(resolvedPath))
            {
                throw new FileNotFoundException($"Input file isn't found: {resolvedPath}");
            }

            List<Vector> vectors = new List<Vector>();

            using (StreamReader reader = new StreamReader(resolvedPath))
            {
                string? line;
                int lineNumber = 0;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    string trimmed = line.Trim();

                    if (string.IsNullOrWhiteSpace(trimmed))
                    {
                        continue;
                    }

                    vectors.Add(ParseVector(trimmed, lineNumber));
                }
            }

            if (vectors.Count < 2)
            {
                throw new InvalidDataException("Must be 2 vectors.");
            }

            return vectors;
        }

        public void WriteResults(string filePath, IEnumerable<string> operationLogs)
        {
            using (StreamWriter writer = new StreamWriter(filePath, append: false))
            {
                foreach (string entry in operationLogs)
                {
                    writer.WriteLine(entry);
                }
            }
        }

        private static Vector ParseVector(string rawLine, int lineNumber)
        {
            string cleaned = rawLine.Trim().Trim('(', ')', '[', ']');
            string[] parts = cleaned.Split(new[] { ',', ';', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                throw new FormatException($"Line {lineNumber} doesnt have any elements.");
            }

            double[] coordinates = new double[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out coordinates[i]))
                {
                    throw new FormatException($"Incorrect number '{parts[i]}' in line {lineNumber}.");
                }
            }

            return new Vector(coordinates);
        }
    }
}