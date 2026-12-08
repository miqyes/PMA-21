namespace ArrayListProject;

class Program
{
    static void printList<T>(ArrayList<T> list)
    {
        Console.Write("Elements: ");
        for (int i = 0; i < list.Size; i++)
        {
            Console.Write(list[i] + " ");
        }
        Console.WriteLine();
        Console.WriteLine($"Capacity: {list.Capacity} | Size: {list.Size}");
        Console.WriteLine();
    }

    static void Main()
    {
        ArrayList<int> list = new ArrayList<int>();

        Console.WriteLine("Adding 1 element");
        list.add(2);
        printList(list);

        Console.WriteLine("Adding the 9 elements");
        list.add(22);
        list.add(23);
        list.add(14);
        list.add(56);
        list.add(62);
        list.add(92);
        list.add(3);
        list.add(19);
        list.add(40);
        printList(list);

        Console.WriteLine("Adding 1 element");
        list.add(9);
        printList(list);

        try
        {
            Console.WriteLine("Insertion at index 3");
            list.insertByIndex(3, 100);
            printList(list);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Delete item 10");
            list.delete(10);
            printList(list);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Delete item 55");
            list.delete(55);
            printList(list);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine();
        }

        try
        {
            Console.WriteLine("Deletion at index 0");
            list.deleteByIndex(0);
            printList(list);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Element at index 2: " + list[2]);
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Clearing the list");
        list.clear();
        printList(list);
    }
}