using System;
using System.IO;
namespace TaskFive;

public class Matrix {
    private double[,] _data; 
    public int Rows { get; }
    public int Cols { get; }

    public Matrix(int rows, int cols) {
        Rows = rows;
        Cols = cols;
        _data = new double[rows, cols];
    }
    public double this[int i, int j] {    
        get => _data[i, j];
        set => _data[i, j] = value;
    }

    public static Matrix FromFile(string fileName) {
        string[] lines = File.ReadAllLines(fileName);
        if (lines.Length == 0) throw new Exception($"Error: file '{fileName}' is empty!");

        int rows = lines.Length;
        int cols = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        Matrix matrix = new Matrix(rows, cols);

        for (int i = 0; i < rows; i++) {
            string[] nums = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (nums.Length != cols)
                throw new FormatException($"Error in '{fileName}': row {i + 1} has {nums.Length} elements, expected {cols}.");

            for (int j = 0; j < cols; j++) {
                matrix[i, j] = double.Parse(nums[j]);
            }
        }
        return matrix;
    }

    public static Matrix operator +(Matrix a, Matrix b) {
        if (a.Rows != b.Rows || a.Cols != b.Cols) throw new ArgumentException("Error: matrix must be the same size!");
        Matrix result = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] + b[i, j];
        return result;
    }

    public static Matrix operator -(Matrix a, Matrix b) {
        if (a.Rows != b.Rows || a.Cols != b.Cols) throw new ArgumentException("Error: matrix must be the same size!");
        Matrix result = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] - b[i, j];
        return result;
    }

    public static Matrix operator *(Matrix a, Matrix b) {
        if (a.Cols != b.Rows) throw new ArgumentException("Error: matrices cannot be multiplied with these dimensions.");
        Matrix result = new Matrix(a.Rows, b.Cols);
        for (int i = 0; i < a.Rows; i++) {
            for (int j = 0; j < b.Cols; j++) {
                double sum = 0;
                for (int k = 0; k < a.Cols; k++) sum += a[i, k] * b[k, j];
                result[i, j] = sum;
            }
        }
        return result;
    }

    public static Matrix operator /(Matrix a, Matrix b) {
        if (b.Rows != b.Cols) throw new ArgumentException("Error: divisor matrix must be square.");
        return a * b.Inverse();
    }

    private double Determinant() {
        if (Rows != Cols) throw new Exception("Matrix must be square.");
        double det = 0;
        if (Rows == 2) {
            det = _data[0, 0] * _data[1, 1] - _data[0, 1] * _data[1, 0];
        }
        else if (Rows == 3) {
            det = _data[0, 0] * _data[1, 1] * _data[2, 2] +
                    _data[0, 1] * _data[1, 2] * _data[2, 0] +
                    _data[0, 2] * _data[1, 0] * _data[2, 1] -
                    _data[0, 2] * _data[1, 1] * _data[2, 0] -
                    _data[0, 0] * _data[1, 2] * _data[2, 1] -
                    _data[0, 1] * _data[1, 0] * _data[2, 2];
        }
        if (det == 0) throw new Exception("Determinant is zero.");
        return det;
    }

    private Matrix Inverse() {
        double det = Determinant();
        Matrix result = new Matrix(Rows, Cols);
            
        if (Rows == 2) {
            result[0, 0] = _data[1, 1] / det;
            result[0, 1] = -_data[0, 1] / det;
            result[1, 0] = -_data[1, 0] / det;
            result[1, 1] = _data[0, 0] / det;
        }
        else if (Rows == 3) {
            result[0, 0] = (_data[1, 1] * _data[2, 2] - _data[1, 2] * _data[2, 1]) / det;
            result[0, 1] = (_data[0, 2] * _data[2, 1] - _data[0, 1] * _data[2, 2]) / det;
            result[0, 2] = (_data[0, 1] * _data[1, 2] - _data[0, 2] * _data[1, 1]) / det;
            result[1, 0] = (_data[1, 2] * _data[2, 0] - _data[1, 0] * _data[2, 2]) / det;
            result[1, 1] = (_data[0, 0] * _data[2, 2] - _data[0, 2] * _data[2, 0]) / det;
            result[1, 2] = (_data[0, 2] * _data[1, 0] - _data[0, 0] * _data[1, 2]) / det;
            result[2, 0] = (_data[1, 0] * _data[2, 1] - _data[1, 1] * _data[2, 0]) / det;
            result[2, 1] = (_data[0, 1] * _data[2, 0] - _data[0, 0] * _data[2, 1]) / det;
            result[2, 2] = (_data[0, 0] * _data[1, 1] - _data[0, 1] * _data[1, 0]) / det;
        }
        return result;
    }

    public void WriteOperation(StreamWriter sw, string op, Matrix b, Matrix result) {
        int maxRows = Math.Max(Math.Max(this.Rows, b.Rows), result.Rows);
        int middleRow = maxRows / 2;

        for (int i = 0; i < maxRows; i++) {
            if (i < this.Rows) {
                for (int j = 0; j < this.Cols; j++) sw.Write($"{this[i, j],3:0.##} ");
            } else sw.Write(new string(' ', this.Cols * 4));

            sw.Write(i == middleRow ? $"  {op}  " : "     ");

            if (i < b.Rows) {
                for (int j = 0; j < b.Cols; j++) sw.Write($"{b[i, j],3:0.##} ");
            } else sw.Write(new string(' ', b.Cols * 4));

            sw.Write(i == middleRow ? "  =  " : "     ");

            if (i < result.Rows) {
                for (int j = 0; j < result.Cols; j++) sw.Write($"{result[i, j],3:0.##} ");
            } else sw.Write(new string(' ', result.Cols * 4));

            sw.WriteLine();
        }
    }
}
