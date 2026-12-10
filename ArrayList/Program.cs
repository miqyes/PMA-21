

using System;

namespace List
{
    class Program
    {
        static void printList(ArrayList list)
        {
            Console.WriteLine("Elements:");

            for (int i = 0; i < list.Size; i++)
            {
                Console.Write($"{list[i]} ");
            }

            Console.WriteLine();
            Console.WriteLine("Size:" + list.Size);
            Console.WriteLine("Capacity" + list.Capacity);
            
        }

        static void Main()
        {
            ArrayList myArrayList = new ArrayList(10);

            
            myArrayList.Add(2);

            printList(myArrayList);

            
            Console.WriteLine("\nIncreasing ArrayList");

            myArrayList.Add(7);
            myArrayList.Add(6);
            myArrayList.Add(6);
            myArrayList.Add(6);
            myArrayList.Add(6);
            myArrayList.Add(6);
            myArrayList.Add(6);
            myArrayList.Add(6);
            myArrayList.Add(6);

            printList(myArrayList);
            
            Console.WriteLine("\nIncreasing ArrayList");
            myArrayList.Add(4);
            
            printList(myArrayList);

            
            try
            {
                Console.WriteLine("\nInserting by index");

                myArrayList.Insert(2, 52);

                printList(myArrayList);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            
            try
            {
                Console.WriteLine("\nDeleting by value");

                myArrayList.DeleteValue(4);

                printList(myArrayList);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            
            try
            {
                Console.WriteLine("\nDeleting by index");

                myArrayList.DeleteIndex(2);

                printList(myArrayList);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            
            try
            {
                Console.WriteLine("\nAccess by index");

                Console.WriteLine(myArrayList[1]);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            
            Console.WriteLine("\nClear");

            myArrayList.Clear();

            printList(myArrayList);
        }
    }
}
