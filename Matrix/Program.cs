using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace MatrixCalculator
{
    class Program
    {


        static List<List<float>> ReadMatrixFromFile(string fileName)
        {
            string matrixString = File.ReadAllText(fileName);
            List<string> matrixRows = matrixString.Split("\r\n").ToList();

            List<List<float>> matrix = new List<List<float>>();
            if ()
            {
                
            }

            foreach (string row in matrixRows)
            {
                List<string> rowElementStrings = row.Split(' ').ToList();
                
                matrix.Add(rowElementStrings.Select(float.Parse).ToList());
            }

            return matrix;

        }
        
        static string MatrixToString(List<List<float>> matrix)
        {
            string result = "";

            foreach (List<float> row in matrix)
            {
                foreach (float value in row)
                {
                    result += value + " ";
                }

                result += "\n";
            }

            return result;
        }
        
        
        static void Main()
        {
            
            List<List<float>> firstMatrix;
            List<List<float>> secondMatrix;
            List<List<float>> resultMatrix;
            const string RESULT_FILE = "resultMatrix.txt";
            
            firstMatrix = ReadMatrixFromFile("firstMatrix.txt");
            
            secondMatrix = ReadMatrixFromFile("secondMatrix.txt");
            
            resultMatrix=Calculator.SumMatrix(firstMatrix, secondMatrix);
            File.WriteAllText(RESULT_FILE, "Sum vector: \n"+MatrixToString(resultMatrix)+"\n");
            
            resultMatrix=Calculator.DifferentMatrix(firstMatrix, secondMatrix);
            File.AppendAllText(RESULT_FILE, "Difference matrix: \n"+MatrixToString(resultMatrix)+"\n");
            
            resultMatrix=Calculator.ProductMatrix(firstMatrix, secondMatrix);
            File.AppendAllText(RESULT_FILE, "Product matrix: \n"+MatrixToString(resultMatrix)+"\n");



            try
            {
                resultMatrix = Calculator.DivisionMatrix(firstMatrix, secondMatrix);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return;
            }

            File.AppendAllText(RESULT_FILE, "Division matrix: \n"+MatrixToString(resultMatrix)+"\n");


        }
    }
}
