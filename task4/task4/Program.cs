namespace task4
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            string inputFileName = "vectors.txt";
            string outputFileName = "results.txt";

            VectorFileManager fileManager = new VectorFileManager();
            VectorCalculator calculator = new VectorCalculator();

            try
            {
                string inputPath = fileManager.ResolveFilePath(inputFileName);
                string outputDirectory = Path.GetDirectoryName(inputPath) ?? string.Empty;
                string outputPath = Path.Combine(outputDirectory, outputFileName);

                List<Vector> vectors = fileManager.ReadVectors(inputPath);
                List<string> results = PerformAllOperations(vectors, calculator);

                fileManager.WriteResults(outputPath, results);
                PrintResults(results, outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error: {ex.Message}");
            }
        }

        private static List<string> PerformAllOperations(List<Vector> vectors, VectorCalculator calculator)
        {
            List<string> logs = new List<string>();

            for (int i = 0; i + 1 < vectors.Count; i += 2)
            {
                Vector a = vectors[i];
                Vector b = vectors[i + 1];

                logs.Add($"{a}+{b}= {calculator.Add(a, b)}");
                logs.Add($"{a}-{b}= {calculator.Subtract(a, b)}");
                logs.Add($"{a}*{b}= {calculator.Multiply(a, b)}");

                try
                {
                    logs.Add($"{a}/{b}= {calculator.Divide(a, b)}");
                }
                catch (DivideByZeroException ex)
                {
                    logs.Add($"{a}/{b}= error ({ex.Message})");
                }
            }

            return logs;
        }

        private static void PrintResults(List<string> results, string savedPath)
        {
            Console.WriteLine("All done successfully🎉 :");
            foreach (string line in results)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine($"\nResults in file {savedPath}");
        }
    }
}