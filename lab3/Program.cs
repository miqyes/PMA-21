using System;

namespace MatrixCalculatorApp
{
    internal class Program
    {
        private const string FileA = "matrixA.txt";
        private const string FileB = "matrixB.txt";
        private const string ResultFile = "result.txt";

        private static void Main()
        {
            FileManager files = new FileManager();
            Calculator calc = new Calculator();

            files.InitFiles(FileA, FileB);

            try
            {
                Matrix a = files.Load(FileA);
                Matrix b = files.Load(FileB);

                Console.WriteLine("Matrix A:");
                Console.WriteLine(a);
                Console.WriteLine("\nMatrix B:");
                Console.WriteLine(b);

                files.Clear(ResultFile);

                string[] ops = { "+", "-", "*", "/" };

                foreach (string op in ops)
                {
                    try
                    {
                        Matrix res = calc.Calculate(a, b, op);
                        files.Save(ResultFile, op, res);

                        Console.WriteLine($"\nResult of A {op} B:");
                        Console.WriteLine(res);
                    }
                    catch (Exception ex)
                    {
                        files.Save(ResultFile, op, ex.Message);
                        Console.WriteLine($"\nOperation A {op} B failed: {ex.Message}");
                    }
                }

                Console.WriteLine($"\nAll operations have been saved to '{ResultFile}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}