namespace task4
{
    public class VectorCalculator
    {
        public Vector Add(Vector first, Vector second)
        {
            ValidateDimensions(first, second);

            double[] result = new double[first.Dimension];
            for (int i = 0; i < first.Dimension; i++)
            {
                result[i] = first[i] + second[i];
            }

            return new Vector(result);
        }

        public Vector Subtract(Vector first, Vector second)
        {
            ValidateDimensions(first, second);

            double[] result = new double[first.Dimension];
            for (int i = 0; i < first.Dimension; i++)
            {
                result[i] = first[i] - second[i];
            }

            return new Vector(result);
        }

        public Vector Multiply(Vector first, Vector second)
        {
            ValidateDimensions(first, second);

            double[] result = new double[first.Dimension];
            for (int i = 0; i < first.Dimension; i++)
            {
                result[i] = first[i] * second[i];
            }

            return new Vector(result);
        }

        public Vector Divide(Vector first, Vector second)
        {
            ValidateDimensions(first, second);

            double[] result = new double[first.Dimension];
            for (int i = 0; i < first.Dimension; i++)
            {
                if (Math.Abs(second[i]) < 1e-12)
                {
                    throw new DivideByZeroException($"division on 0 in coordinate {i}");
                }

                result[i] = Math.Round(first[i] / second[i], 4);
            }

            return new Vector(result);
        }

        private static void ValidateDimensions(Vector first, Vector second)
        {
            if (first == null)
            {
                throw new ArgumentNullException(nameof(first), "First vector cannot be 0.");
            }

            if (second == null)
            {
                throw new ArgumentNullException(nameof(second), "Second vector cannot be 0.");
            }

            if (first.Dimension != second.Dimension)
            {
                throw new ArgumentException(
                    $"Vector dimensions aint matching: {first.Dimension} та {second.Dimension}."
                );
            }
        }
    }
}