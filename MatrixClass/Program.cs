using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace ClassMatrixCalculator
{
    class Program
    {
        static string MatrixToString(Matrix m)
        {
            string result = "";

            foreach (List<float> row in m.getMatrix())
            {
                foreach (float value in row)
                {
                    result += value + " ";
                }

                result += "\n";
            }

            return result;
        }

        static List<List<float>> ReadMatrixFromFile(string fileName)
        {
            if (!File.Exists(fileName))
            {
                throw new Exception("File does not exist!");
            }

            string[] matrixRows = File.ReadAllLines(fileName);

            if (matrixRows.Length == 0)
            {
                throw new Exception("File is empty!");
            }

            List<List<float>> matrix = new List<List<float>>();

            int columnsCount = -1;

            foreach (string row in matrixRows)
            {
                if (string.IsNullOrWhiteSpace(row))
                {
                    continue;
                }

                List<float> rowElements;

                try
                {
                    rowElements = row
                        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        .Select(float.Parse)
                        .ToList();
                }
                catch
                {
                    throw new Exception("File contains incorrect values!");
                }

                if (columnsCount == -1)
                {
                    columnsCount = rowElements.Count;
                }
                else if (rowElements.Count != columnsCount)
                {
                    throw new Exception("Rows have different number of elements!");
                }

                matrix.Add(rowElements);
            }

            if (matrix.Count == 0)
            {
                throw new Exception("Matrix is empty!");
            }

            return matrix;
        }

        static void Main()
        {
            const string RESULT_FILE = "resultMatrix.txt";

            List<List<float>> firstMatrix = new List<List<float>>();
            List<List<float>> secondMatrix = new List<List<float>>();
            List<List<float>> thirdMatrix = new List<List<float>>();

            try
            {
                firstMatrix = ReadMatrixFromFile("firstMatrix.txt");
                secondMatrix = ReadMatrixFromFile("secondMatrix.txt");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            Matrix first = new Matrix(firstMatrix);
            Matrix second = new Matrix(secondMatrix);
            Matrix matrix = first;
            Matrix resultMatrix;
            
            

            try
            {
                resultMatrix = first.SumMatrix(second);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            File.WriteAllText(RESULT_FILE, "Sum matrix: \n" + MatrixToString(resultMatrix) + "\n");

            try
            {
                resultMatrix = first.ProductMatrix(second);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            File.AppendAllText(RESULT_FILE, "Product matrix: \n" + MatrixToString(resultMatrix) + "\n");

            try
            {
                resultMatrix = first.DifferenceMatrix(second);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            File.AppendAllText(RESULT_FILE, "Difference matrix: \n" + MatrixToString(resultMatrix) + "\n");

            try
            {
                resultMatrix = matrix.InverseMatrix();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            File.AppendAllText(RESULT_FILE, "Inverse matrix:\n" + MatrixToString(resultMatrix) + "\n");

            try
            {
                resultMatrix = first.DivisionMatrix(second);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            File.AppendAllText(RESULT_FILE, "Division matrix: \n" + MatrixToString(resultMatrix) + "\n");
        }
    }
}
