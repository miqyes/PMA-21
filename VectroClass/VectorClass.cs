using System;
using System.Diagnostics;
using System.Xml.Serialization;

namespace VectorApp
{
    public class Vector
    {
        private readonly double[] elements;

        public Vector(double[] elements)
        {
            this.elements = elements ?? Array.Empty<double>();
        }

        public int Length => elements.Length;

        public double this[int index] => elements[index];

        public double[] Add(Vector other)
        {
            if (Length != other.Length)
                throw new ArgumentException("Vectors have different lengths");

            double[] result = new double[Length];
            for (int i = 0; i < Length; i++)
            {
                result[i] = elements[i] + other[i];
            }
            return result;
        }

        public double[] Subtract(Vector other)
        {
            if (Length != other.Length)
                throw new ArgumentException("Vectors have different lengths");

            double[] result = new double[Length];
            for (int i = 0; i < Length; i++)
            {
                result[i] = elements[i] - other[i];
            }
            return result;
        }

        public double[] Multiply(Vector other)
        {
            int n = Length < other.Length ? Length : other.Length;
            double[] result = new double[n];

            for (int i = 0; i < n; i++)
            {
                result[i] = elements[i] * other[i];
            }
            return result;
        }

        public double[] Divide(Vector other)
        {
            int n = Length < other.Length ? Length : other.Length;
            double[] result = new double[n];

            for (int i = 0; i < n; i++)
            {
                if (other[i] == 0)
                    throw new DivideByZeroException("Division by zero is not allowed");

                result[i] = elements[i] / other[i];
            }
            return result;
        }

        public double[] AddReversed(Vector other)
        {
            if (Length != other.Length)
            throw new ArgumentException("Vectors have different lengths");
            double[] result = new double[Length];
            for(int i=0;  i < Length; i++)
            {
                int j = (i + 1) % Length;
                result[i] = elements[i] + other[i + 1];

                
            }
        }

       

        public bool HasZero()
        {
            for (int i = 0; i < elements.Length; i++)
            {
                if (elements[i] == 0)
                {
                    return true;
                }
            }
            return false;
        }

        public override string ToString()
        {
            return "(" + string.Join(", ", elements) + ")";
        }
    }
}