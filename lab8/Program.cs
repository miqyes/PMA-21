namespace LinkedList;

class Program
{
    static void Main()
    {
        try
        {
            MyList<int> list = new MyList<int>();
            list.addElement(3);
            list.addElement(5);
            list.addElement(7);
            list.addElement(9);
            list.addElement(1);
            Console.WriteLine("List : " + list.ToString());
            Console.WriteLine("Size : " + list.getSize());
            list.insertElement(3, 6);
            Console.WriteLine("List (after insert) : " + list.ToString());
            Console.WriteLine("Size : " + list.getSize());
            list.deleteByIndex(0);
            list.deleteByElement(5);
            Console.WriteLine("List (after remove) : " + list.ToString());
            Console.WriteLine("Size : " + list.getSize());
            list.clear();
            Console.WriteLine(list.ToString());
            Console.WriteLine("Size : " + list.getSize());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
