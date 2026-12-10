

namespace Fibonacci
{
    class Program
    {
        static void Main() {
            List<int> fibonacciNumbers;
            int steps;

            
            string initialNumbersString = File.ReadAllText("input.txt");
            List<string> initialNumbersStringList = initialNumbersString.Split(',').ToList();
            try {
                fibonacciNumbers = initialNumbersStringList.Select(int.Parse).ToList();
            }
            catch (Exception e) {
                Console.WriteLine("input.txt problem:" + e.Message);
                return;
            }

            
            string stepsString = File.ReadAllText("steps.txt");
            try {
                steps = int.Parse(stepsString);
            }
            catch (Exception e)
            {
                Console.WriteLine("steps.txt problem: " + e.Message);
                return;
            }

            
            fibonacciNumbers = Fibonacci.fibonacciWithCount(fibonacciNumbers, steps);
            
            string outputText = string.Join(", ", fibonacciNumbers);
            File.WriteAllText("output.txt", outputText);
            
            
            int limit;

            
            initialNumbersString = File.ReadAllText("input.txt");
            initialNumbersStringList = initialNumbersString.Split(',').ToList();
            try
            {
                fibonacciNumbers = initialNumbersStringList.Select(int.Parse).ToList();
            }
            catch (Exception e)
            {
                Console.WriteLine("input.txt problem:" + e.Message);
                return;
            }

            
            string limitString = File.ReadAllText("limit.txt");
            try
            {
                limit = int.Parse(limitString);
            }
            catch (Exception e)
            {
                Console.WriteLine("limit.txt problem: " + e.Message);
                return;
            }

            
            fibonacciNumbers = Fibonacci.fibonacciWithLimit(fibonacciNumbers, limit);
            outputText= string.Join(", ", fibonacciNumbers);
            File.WriteAllText("limitresult.txt", outputText);
            
        }
    }
}
