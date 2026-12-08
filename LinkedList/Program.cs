namespace LinkedListProject;

class Program
{
    static void printList<T>(LinkedList<T> list)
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
        LinkedList<int> list = new LinkedList<int>();

        Console.WriteLine("Adding elements");
        list.add(3);
        list.add(9);
        list.add(14);
        list.add(21);
        list.add(5);
        list.add(11);
        printList(list);

        try
        {
            Console.WriteLine("Insertion at index 2");
            list.insertByIndex(2, 77);
            printList(list);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Deleting element 21");
            list.delete(21);
            printList(list);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Deleting element 100");
            list.delete(100);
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
            Console.WriteLine("Element at index 1: " + list[1]);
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