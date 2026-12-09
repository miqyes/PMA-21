using System;

namespace VectorApp
{
    public static class VectorCalculator
    {
        public static double[] Add(double[] vectorOne, double[] vectorTwo)
        {
            if (vectorOne.Length != vectorTwo.Length)
                throw new ArgumentException("Vectors have different lengths");

            double[] result = new double[vectorOne.Length];
            for (int i = 0; i < vectorOne.Length; i++)
                result[i] = vectorOne[i] + vectorTwo[i];

            return result;
        }

        public static double[] Subtract(double[] vectorOne, double[] vectorTwo)
        {
            if (vectorOne.Length != vectorTwo.Length)
                throw new ArgumentException("Vectors have different lengths");

            double[] result = new double[vectorOne.Length];
            for (int i = 0; i < vectorOne.Length; i++)
                result[i] = vectorOne[i] - vectorTwo[i];

            return result;
        }

        public static double[] Multiply(double[] vectorOne, double[] vectorTwo)
        {
            if (vectorOne.Length != vectorOne.Length)
                throw new ArgumentException("Vectors have different lenght");

                int n = vectorOne.Length < vectorTwo.Length ? vectorOne.Length : vectorTwo.Length;
            double[] result = new double[n];

            for (int i = 0; i < n; i++)
                result[i] = vectorOne[i] * vectorTwo[i];

            return result;
        }

        public static double[] Divide(double[] vectorOne, double[] vectorTwo)
        {
            int n = vectorOne.Length < vectorTwo.Length ? vectorOne.Length : vectorTwo.Length;
            double[] result = new double[n];

            for (int i = 0; i < n; i++)
            {
                if (vectorTwo[i] == 0)
                    throw new DivideByZeroException("Division by zero is not allowed");

                result[i] = vectorOne[i] / vectorTwo[i];
            }

            return result;
        }

        public static double[] AddCyclicShifted(double[] vectorOne, double[] vectorTwo)
        {
            if (vectorOne.Length != vectorTwo.Length)
                throw new ArgumentException("Vectors have different lengths");

            int n = vectorOne.Length;
            if (n == 0)
                return new double[0];

            double[] result = new double[n];
            for (int i = 0; i < n; i++)
            {
                int j = (i + n - 1) % n;
                result[i] = vectorOne[i] + vectorTwo[j];
            }

            return result;
        }

        public static bool HasZero(double[] vector)
        {
            for (int i = 0; i < vector.Length; i++)
                if (vector[i] == 0)
                    return true;

            return false;
        }

        public static string ToString(double[] vector)
        {
            return "(" + string.Join(", ", vector) + ")";
        }
    }
}