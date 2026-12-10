

namespace Fibonacci
{
    class Fibonacci
    {
        public static List<int> fibonacciWithCount(List<int> fibonacciNumbers, int steps)
        {
            if (steps < 1)
            {
                return fibonacciNumbers;
            }


            int nextFibonacciNumber = fibonacciNumbers[fibonacciNumbers.Count - 1] +
                                      fibonacciNumbers[fibonacciNumbers.Count - 2];

            fibonacciNumbers.Add(nextFibonacciNumber);
            return fibonacciWithCount(fibonacciNumbers, steps - 1);
        }

        public static List<int> fibonacciWithLimit(List<int> fibonacciNumbers, int limit)
        {
            
            

            int nextFibonacciNumber = fibonacciNumbers[fibonacciNumbers.Count - 1] +
                                      fibonacciNumbers[fibonacciNumbers.Count - 2];
            if (nextFibonacciNumber > limit)
            {
                return fibonacciNumbers;
            }

            fibonacciNumbers.Add(nextFibonacciNumber);
            return fibonacciWithLimit(fibonacciNumbers,  limit);

            
        }
    }
}
