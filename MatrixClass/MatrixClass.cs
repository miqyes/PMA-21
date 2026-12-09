using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace MatrixApp
{
    public class ArrayBox
    {
        private readonly double[,] _grid;

        public int Height { get; }
        public int Width { get; }

        public ArrayBox(int height, int width)
        {
            Height = height;
            Width = width;
            _grid = new double[height, width];
        }

        public ArrayBox(double[,] source)
        {
            Height = source.GetLength(0);
            Width = source.GetLength(1);
            _grid = (double[,])source.Clone();
        }

        public double this[int i, int j]
        {
            get => _grid[i, j];
            set => _grid[i, j] = value;
        }

        public double MatrixAdd (ArrayBox other)
        {
            ArrayBox result = new ArrayBox (Height, Width);
            for (int i =0; i< Width; i++)
            {
                for(int j=0; j< Height; j++)
                {
                    result[i, j] = this[i, j] + other[i, j];
                }

            }
            return result;
        }

        public bool IsQuadratic() => Height == Width;

        public static bool ShapesMatch(ArrayBox a, ArrayBox b)
            => a.Height == b.Height && a.Width == b.Width;

        public static bool ShapesChain(ArrayBox a, ArrayBox b)
            => a.Width == b.Height;

        public static ArrayBox operator +(ArrayBox a, ArrayBox b)
        {
            var r = new ArrayBox(a.Height, a.Width);
            for (int i = 0; i < a.Height; i++)
                for (int j = 0; j < a.Width; j++)
                    r[i, j] = a[i, j] + b[i, j];
            return r;
        }

        public static ArrayBox operator -(ArrayBox a, ArrayBox b)
        {
            var r = new ArrayBox(a.Height, a.Width);
            for (int i = 0; i < a.Height; i++)
                for (int j = 0; j < a.Width; j++)
                    r[i, j] = a[i, j] - b[i, j];
            return r;
        }

        public static ArrayBox operator *(ArrayBox a, ArrayBox b)
        {
            var r = new ArrayBox(a.Height, b.Width);
            for (int i = 0; i < a.Height; i++)
                for (int j = 0; j < b.Width; j++)
                {
                    double acc = 0;
                    for (int k = 0; k < a.Width; k++)
                        acc += a[i, k] * b[k, j];
                    r[i, j] = acc;
                }
            return r;
        }

        public double GetDet2x2()
            => _grid[0, 0] * _grid[1, 1] - _grid[0, 1] * _grid[1, 0];

        public ArrayBox Flip()
        {
            if (!IsQuadratic() || Height != 2) return null;
            double d = GetDet2x2();
            if (d == 0) return null;

            var inv = new ArrayBox(2, 2);
            inv[0, 0] = _grid[1, 1] / d;
            inv[0, 1] = -_grid[0, 1] / d;
            inv[1, 0] = -_grid[1, 0] / d;
            inv[1, 1] = _grid[0, 0] / d;
            return inv;
        }

        public static ArrayBox operator /(ArrayBox a, ArrayBox b)
        {
            var flipped = b.Flip();
            return flipped == null ? null : a * flipped;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append('[');
            for (int i = 0; i < Height; i++)
            {
                if (i > 0) sb.Append("; ");
                for (int j = 0; j < Width; j++)
                {
                    if (j > 0) sb.Append(", ");
                    double v = Math.Round(_grid[i, j], 4);
                    if (v == 0) v = 0; 
                    sb.Append(v.ToString(CultureInfo.InvariantCulture));
                }
            }
            sb.Append(']');
            return sb.ToString();
        }
    }
}