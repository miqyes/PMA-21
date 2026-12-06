using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string[] s = File.ReadAllText("input.txt").Split(',');
            long a = long.Parse(s[0]);
            long b = long.Parse(s[1]);
            int n = int.Parse(File.ReadAllText("steps.txt"));
            if (n < 2) throw new Exception("кроків має бути хоча б 2");

            string res = a + "," + b;
            for (int i = 2; i < n; i++)
            {
                long c = a + b;
                res += "," + c;
                a = b;
                b = c;
            }

            File.WriteAllText("output.txt", res);
            Console.WriteLine(res);
        }
        catch (Exception e)
        {
            Console.WriteLine("Помилка: " + e.Message);
        }
    }
}