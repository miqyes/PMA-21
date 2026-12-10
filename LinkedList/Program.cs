namespace LinkedList;

class Program
{
    static void PrintList<T>(LinkedList<T> list)
    {
        Console.WriteLine("List elements:");

        for (int i = 0; i < list.Size; i++)
        {
            Console.Write($"{list[i]} ");
        }

        Console.WriteLine();
    }

    static void Main()
    {
        LinkedList<int> myList = new LinkedList<int>();

        myList.add(2);
        myList.add(5);
        myList.add(8);
        myList.add(10);
        myList.add(4);
        myList.add(7);

        PrintList(myList);

        try
        {
            Console.WriteLine("Insert by index:");
            myList.insertByIndex(2, 52);
            PrintList(myList);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Delete by value:");
            myList.delete(6);
            PrintList(myList);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Delete by index:");
            myList.deleteByIndex(2);
            PrintList(myList);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Access by index:");
            Console.WriteLine(myList[1]);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Clear list:");
        myList.clear();
        PrintList(myList);
    }
}
