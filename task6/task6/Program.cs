namespace task6;

class Program
{
    static void Main()
    {
        ListFileManager fileManager = new ListFileManager();
        MyLinkedList list = new MyLinkedList();

        int size = fileManager.ReadSize("input.txt");

        for (int i = 0; i < size; i++)
        {
            list.Add((i + 1) * 10);
        }

        Console.WriteLine("List: " + list);

        list.Insert(0, 15);
        Console.WriteLine("After insert: " + list);

        list.Remove(15);
        Console.WriteLine("After remove: " + list);

        Console.WriteLine("Count: " + list.Count);

        list.Clear();
        Console.WriteLine("Count after clear: " + list.Count);
    }
}