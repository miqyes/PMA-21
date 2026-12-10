namespace MatrixCalculator
{

    class Calculator
    {
        
        public static List<List<float>> SumMatrix(List<List<float>> firstMatrix, List<List<float>> secondMatrix)
        {
            
            List<List<float>> sumMatrix = new List<List<float>>();
            for (int i = 0; i < firstMatrix.Count; i++)
            {
                sumMatrix.Add(new List<float>());
                
                for (int j=0; j<firstMatrix.Count; j++)
                {
                    sumMatrix[i].Add(firstMatrix[i][j] + secondMatrix[i][j]);
                }
            }
            
            return sumMatrix;
        }
        
        public static List<List<float>> DifferentMatrix(List<List<float>> firstMatrix, List<List<float>> secondMatrix)
        {
            List<List<float>> differentMatrix = new List<List<float>>();
            for (int i = 0; i < firstMatrix.Count; i++)
            {
                differentMatrix.Add(new List<float>());
                for(int j=0; j<firstMatrix.Count; j++)
                {
                    differentMatrix[i].Add(firstMatrix[i][j] - secondMatrix[i][j]);
                }
            }

            return differentMatrix;
        }

        public static List<List<float>> ProductMatrix(List<List<float>> firstMatrix, List<List<float>> secondMatrix)
        {
            List<List<float>> productMatrix = new List<List<float>>();
            for (int i = 0; i < firstMatrix.Count; i++)
            {
                
                productMatrix.Add(new List<float>());
                for (int j = 0; j < firstMatrix.Count; j++)
                {
                    float sum = 0;
                    for (int k = 0; k < firstMatrix.Count; k++)
                    {
                        sum += firstMatrix[i][k] * secondMatrix[k][j];
                    }
                    productMatrix[i].Add(sum);
                    
                }
            }

            return productMatrix;
        }
        public static float DetMatrix(List<List<float>> matrix)
                {
                    List<float> detMatrix = new List<float>();
                    float numbersFirst=1;
                    float numbersSecond=1;
                    float det=0;
                    for (int i = 0; i < matrix.Count; i++)
                    {
                        for (int j = 0; j < matrix.Count; j++)
                        {
                            
                            if (i == j)
                            {
                                numbersFirst *= matrix[i][j];
        
                            }
                            else
                            {
                                numbersSecond *= matrix[i][j];
                            }
                        }
                        
                    }
        
                    
                    det=numbersFirst-numbersSecond;
                    detMatrix.Add(det);
                   
                    
                    return det;
                }


        public static List<List<float>> InverseMatrix(List<List<float>> matrix)
        {
            List<List<float>> inverseMatrix = new List<List<float>>();
            float det = DetMatrix(matrix);

            for (int i = 0; i < matrix.Count; i++)
            {
                inverseMatrix.Add(new List<float>());
                for (int j = 0; j < matrix.Count; j++)
                {
                    float value;   
                    if (i == j)
                    {
                        value = matrix[1 - i][ 1 - j] / det;

                    }
                    else
                    {
                        value = -matrix[i][ j] / det;
                    }
                    inverseMatrix[i].Add(value);
                }
                
            }
            

            return inverseMatrix;
        }

        public static List<List<float>> DivisionMatrix(List<List<float>> firstMatrix, List<List<float>> secondMatrix)
        {
           
            if (firstMatrix.Count != secondMatrix.Count)
            {
                throw new Exception("Matrixs have different sizes");
            }

            List<List<float>> inverseMatrix = InverseMatrix(secondMatrix);
            
            List<List<float>> divisionMatrix = ProductMatrix(firstMatrix, inverseMatrix);

            return divisionMatrix;
            
        }
        

    }
} 
