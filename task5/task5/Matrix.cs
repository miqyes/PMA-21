using System.Globalization;
using System.Text;
namespace task5;

public class Matrix
{
    public double[,] Values { get; }

    public int Rows => Values.GetLength(0);
    public int Columns => Values.GetLength(1);

    public Matrix(int rows, int columns)
    {
        Values = new double[rows, columns];
    }

    public override string ToString()
    {
        StringBuilder text = new StringBuilder();

        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                if (j > 0)
                    text.Append(" ");

                text.Append(Values[i, j].ToString(
                    CultureInfo.InvariantCulture));
            }

            text.AppendLine();
        }

        return text.ToString();
    }
}