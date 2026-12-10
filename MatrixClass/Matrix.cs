using System.ComponentModel;

namespace ClassMatrixCalculator
{
    class Matrix
    {
        private List<List<float>> matrix;

        public Matrix(List<List<float>> numberMatrix)
        {
            matrix = numberMatrix;
        }

        public List<List<float>> getMatrix()
        {
            return matrix;
        }

        public float this[int row, int col]
        {
            get { return matrix[row][col]; }
        }

        public int Row
        {
            get { return matrix.Count; }
        }

        public int Col
        {
            get { return matrix[0].Count; }
        }

        public Matrix SumMatrix(Matrix second)
        {
            if (this.Row != second.Row || this.Col != second.Col)
            {
                throw new Exception("Matrix lengths do not match");
            }

            List<List<float>> sumMatrix = new List<List<float>>();

            for (int i = 0; i < this.Row; i++)
            {
                sumMatrix.Add(new List<float>());

                for (int j = 0; j < this.Col; j++)
                {
                    sumMatrix[i].Add(this[i, j] + second[i, j]);
                }
            }

            return new Matrix(sumMatrix);
        }

        public Matrix DifferenceMatrix(Matrix second)
        {
            if (this.Row != second.Row || this.Col != second.Col)
            {
                throw new Exception("Matrix lengths do not match");
            }

            List<List<float>> differenceMatrix = new List<List<float>>();

            for (int i = 0; i < this.Row; i++)
            {
                differenceMatrix.Add(new List<float>());

                for (int j = 0; j < this.Col; j++)
                {
                    differenceMatrix[i].Add(this[i, j] - second[i, j]);
                }
            }

            return new Matrix(differenceMatrix);
        }

        public Matrix ProductMatrix(Matrix second)
        {
            if (this.Row != second.Row || this.Col != second.Col || this.Row != second.Col)
            {
                throw new Exception("Matrix lengths do not match");
            }

            List<List<float>> productMatrix = new List<List<float>>();

            for (int i = 0; i < this.Row; i++)
            {
                productMatrix.Add(new List<float>());

                for (int j = 0; j < this.Col; j++)
                {
                    float sum = 0;

                    for (int k = 0; k < this.Col; k++)
                    {
                        sum += this[i, k] * second[k, j];
                    }

                    productMatrix[i].Add(sum);
                }
            }

            return new Matrix(productMatrix);
        }

        public float DetMatrix()
        {
            List<float> detMatrix = new List<float>();

            float numbersFirst = 1;
            float numbersSecond = 1;
            float det = 0;

            if (this.Row != this.Col)
            {
                throw new Exception("Matrix length not match");
            }

            for (int i = 0; i < this.Row; i++)
            {
                for (int j = 0; j < this.Col; j++)
                {
                    if (i == j)
                    {
                        numbersFirst *= this[i, j];
                    }
                    else
                    {
                        numbersSecond *= this[i, j];
                    }
                }
            }

            det = numbersFirst - numbersSecond;
            detMatrix.Add(det);

            return det;
        }

        public Matrix InverseMatrix()
        {
            List<List<float>> inverseMatrix = new List<List<float>>();

            float det = this.DetMatrix();

            if (det == 0)
            {
                throw new Exception("det=0");
            }

            for (int i = 0; i < this.Row; i++)
            {
                inverseMatrix.Add(new List<float>());

                for (int j = 0; j < this.Col; j++)
                {
                    float value;

                    if (i == j)
                    {
                        value = this[1 - i, 1 - j] / det;
                    }
                    else
                    {
                        value = -this[i, j] / det;
                    }

                    inverseMatrix[i].Add(value);
                }
            }

            return new Matrix(inverseMatrix);
        }

        public Matrix DivisionMatrix(Matrix second)
        {
            if (this.Row != second.Row || this.Col != second.Col)
            {
                throw new Exception("Matrixs have different sizes");
            }

            Matrix inverseMatrix = second.InverseMatrix();

            Matrix divisionMatrix = this.ProductMatrix(inverseMatrix);

            return divisionMatrix;
        }
    }
}
