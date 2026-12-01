namespace task5;
class Program
{
    static void Main()
    {
        Matrix a;
        Matrix b;

        try
        {
            a = MatrixFileManager.ReadFirstMatrix();
            b = MatrixFileManager.ReadSecondMatrix();
        }
        catch (IOException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        Console.WriteLine("Matrix A:\n" + a);
        Console.WriteLine("Matrix B:\n" + b);

        while (true)
        {
            ShowMenu();
            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
                break;

            try
            {
                Matrix result;
                string operation;

                switch (choice)
                {
                    case "1":
                        result = MatrixCalculator.Add(a, b);
                        operation = "+";
                        break;
                    case "2":
                        result = MatrixCalculator.Subtract(a, b);
                        operation = "-";
                        break;
                    case "3":
                        result = MatrixCalculator.Multiply(a, b);
                        operation = "*";
                        break;
                    case "4":
                        result = MatrixCalculator.Divide(a, b);
                        operation = "/";
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        continue;
                }

                Console.WriteLine("Результат:\n" + result);
                MatrixFileManager.SaveResult(a, b, operation, result);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Substraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");
        Console.WriteLine("0. Exit");
        Console.Write("Choose an option dear Mr. Oleh: ");
    }
}