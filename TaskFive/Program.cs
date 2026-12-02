using System;
using System.IO;
namespace TaskFive;
class Program {
    static void Main() {
        try {
            Matrix matrixA = Matrix.FromFile("MatrixOne.txt");
            Matrix matrixB = Matrix.FromFile("MatrixTwo.txt");
            Matrix addResult = matrixA + matrixB;
            Matrix subResult = matrixA - matrixB;
            Matrix multResult = matrixA * matrixB;
            Matrix divResult = matrixA / matrixB;

            using (StreamWriter sw = new StreamWriter("Results.txt")) {
                sw.WriteLine("Addition:");
                matrixA.WriteOperation(sw, "+", matrixB, addResult);
                    
                sw.WriteLine("\nSubtraction:");
                matrixA.WriteOperation(sw, "-", matrixB, subResult);
                    
                sw.WriteLine("\nMultiplication:");
                matrixA.WriteOperation(sw, "*", matrixB, multResult);
                    
                sw.WriteLine("\nDivision:");
                matrixA.WriteOperation(sw, "/", matrixB, divResult);
            }
                
            Console.WriteLine("Calculation is completed. Results saved to 'Results.txt'."); 
        }
        catch (FileNotFoundException) {
            Console.WriteLine("Error: cannot open file");
        }
        catch (Exception ex) {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
