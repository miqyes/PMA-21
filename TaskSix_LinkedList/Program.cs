namespace TaskSix_LinkedList;

class Program {
    static void Main() {
        LinkedList<int> list = new LinkedList<int>();

        try {
            Console.WriteLine("ADD elements (1, 2, 8, 9, 10):");
            list.Add(1);
            list.Add(2);
            list.Add(8);
            list.Add(9);
            list.Add(10);
            Console.WriteLine(list);

            Console.WriteLine("\nADD BY INDEX (3 at index 2, 11 at index 6):");
            list.AddByIndex(2, 3);
            list.AddByIndex(6, 11);
            Console.WriteLine(list);

            Console.WriteLine("\nREMOVE elements (index 0, index 2, last element):");
            Console.WriteLine($"Removed: {list.Remove(0)}");
            Console.WriteLine($"Removed: {list.Remove(2)}");
            Console.WriteLine($"Removed: {list.Remove(list.Count - 1)}");
            Console.WriteLine("List after remove: " + list);

            Console.WriteLine("\nCLEAR list:");
            list.Clear();
            Console.WriteLine($"Is empty: {list.IsEmpty()}");
        }
        catch (Exception ex) {
            Console.WriteLine(ex.Message);
        }
    }
}
