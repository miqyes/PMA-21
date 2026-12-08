using System.Globalization;

namespace task4
{
    public class Vector
    {
        private readonly double[] _coordinates;

        public int Dimension => _coordinates.Length;

        public double this[int index] => _coordinates[index];

        public Vector(params double[] coordinates)
        {
            if (coordinates == null || coordinates.Length == 0)
            {
                throw new ArgumentException("Must have at least one coordinate.", nameof(coordinates));
            }

            _coordinates = (double[])coordinates.Clone();
        }

        public double[] ToArray() => (double[])_coordinates.Clone();

        public override string ToString()
        {
            string formatted = string.Join(",", _coordinates.Select(c => c.ToString(CultureInfo.InvariantCulture)));
            return $"({formatted})";
        }
    }
}