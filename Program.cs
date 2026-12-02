namespace TaskSix_ArrayList; 

class Program {
    static void Main() {
        ArrayList<int> list = new ArrayList<int>();

        try {
            Console.WriteLine("LIST: ");
            list.Add(1);
            list.Add(2);
            list.Add(8);
            list.Add(9);
            list.Add(10);
            Console.WriteLine(list);

            Console.WriteLine("\nADD number 3 with index 2 and number 11 with index 5 to the list:");
            list.AddByIndex(2, 3);
            list.AddByIndex(5, 11);
            Console.WriteLine(list);

            Console.WriteLine("\nREMOVE numbers 1 and 2 from the list:");
            list.Remove(0);
            list.Remove(1);
            Console.WriteLine(list);

            Console.WriteLine("\nCLEAR the list.");
            list.Clear();
            Console.WriteLine(list);
        } 
        catch (Exception ex) {
            Console.WriteLine(ex.Message);
        }
    }
}
