namespace arraylist
{
    class Program
    {
        static void Main()
        {
            ArrayList<int> list = new ArrayList<int>();

            try
            {
                Console.WriteLine("List:");
                list.Add(2);
                Console.WriteLine(list);
                Console.WriteLine("Count: " + list.Count);
                Console.WriteLine("Capacity: " + list.Capacity);
                list.Add(4);
                list.Add(6);
                list.Add(8);
                list.Add(10);
                list.Add(1);
                list.Add(5);
                list.Add(3);
                list.Add(7);
                list.Add(9);
                Console.WriteLine(list);
                Console.WriteLine("Count: " + list.Count);
                Console.WriteLine("Capacity: " + list.Capacity);

                Console.WriteLine("Add number 7 with index 3 and number 16 with index 5 to list:");
                list.AddByIndex(3, 7);
                list.AddByIndex(5, 16);
                Console.WriteLine(list);
                Console.WriteLine("Count: " + list.Count);
                Console.WriteLine("Capacity: " + list.Capacity);

                Console.WriteLine("Remove numbers 4 and 10 from list:");
                list.Remove(1);
                list.Remove(5);
                Console.WriteLine(list);
                Console.WriteLine("Count: " + list.Count);
                Console.WriteLine("Capacity: " + list.Capacity);

                Console.WriteLine("Clear list:");
                list.Clear();
                Console.WriteLine(list);
                Console.WriteLine("Count: " + list.Count);
                Console.WriteLine("Capacity: " + list.Capacity);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
