namespace Task6Lists;

class Program
{
    static void Main()
    {
        TestArrayList();
        Console.WriteLine();
        TestLinkedList();
    }

    static void TestArrayList()
    {
        Console.WriteLine("===== MyArrayList =====");

        MyArrayList<int> list = new MyArrayList<int>(10);
        for (int i = 1; i <= 10; i++)
            list.Add(i * 10);

        Console.WriteLine($"After adding 10 elements: {list}");
        Console.WriteLine($"Count = {list.Count}, Capacity = {list.Capacity}");

        list.Add(110);
        Console.WriteLine($"After adding 11th element: {list}");
        Console.WriteLine($"Count = {list.Count}, Capacity = {list.Capacity}");

        list.Insert(0, 5);
        list.Insert(5, 999);
        Console.WriteLine($"After Insert(0, 5) and Insert(5, 999): {list}");

        list.RemoveAt(5);
        Console.WriteLine($"After RemoveAt(5): {list}");

        bool removed = list.Remove(110);
        Console.WriteLine($"Remove(110) -> {removed}: {list}");

        removed = list.Remove(12345);
        Console.WriteLine($"Remove(12345) -> {removed}: {list}");

        list[0] = 1;
        Console.WriteLine($"list[0] = 1: {list}");
        Console.WriteLine($"list[3] = {list[3]}");

        try
        {
            Console.WriteLine(list[50]);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            list.Insert(-1, 7);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        list.Clear();
        Console.WriteLine($"After Clear(): {list}, Count = {list.Count}, Capacity = {list.Capacity}");
    }

    static void TestLinkedList()
    {
        Console.WriteLine("===== MyLinkedList =====");

        MyLinkedList<string> list = new MyLinkedList<string>();
        list.Add("A");
        list.Add("B");
        list.Add("C");
        list.Add("D");
        Console.WriteLine($"After adding A, B, C, D: {list}");
        Console.WriteLine($"Reversed (by Previous links): {list.ToReversedString()}");

        list.Insert(0, "Start");
        list.Insert(3, "Middle");
        list.Insert(list.Count, "End");
        Console.WriteLine($"After Insert(0), Insert(3), Insert(Count): {list}");

        list.RemoveAt(0);
        Console.WriteLine($"After RemoveAt(0): {list}");

        bool removed = list.Remove("Middle");
        Console.WriteLine($"Remove(\"Middle\") -> {removed}: {list}");

        removed = list.Remove("X");
        Console.WriteLine($"Remove(\"X\") -> {removed}: {list}");

        list[1] = "b";
        Console.WriteLine($"list[1] = \"b\": {list}");
        Console.WriteLine($"list[2] = {list[2]}, Count = {list.Count}");

        try
        {
            list.RemoveAt(10);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        list.Clear();
        Console.WriteLine($"After Clear(): {list}, Count = {list.Count}");
    }
}
