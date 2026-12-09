using System;
using System.IO;

namespace CollectionsApp
{
    public class Programm
    {
        static void Main()
        {
            string path = "result.txt";

            using (StreamWriter writer = new StreamWriter(path, false))
            {
                ArrayList<int> oddList = new ArrayList<int>();
                LinkedList<int> evenList = new LinkedList<int>();

                bool running = true;

                while (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("--- Menu ---");
                    Console.WriteLine("1. Add number (auto-sort by parity)");
                    Console.WriteLine("2. Insert number by index (auto-sort)");
                    Console.WriteLine("3. Remove by value (from both lists)");
                    Console.WriteLine("4. Remove by index (from both lists)");
                    Console.WriteLine("5. Show lists");
                    Console.WriteLine("6. Clear both lists");
                    Console.WriteLine("0. Exit");
                    Console.Write("Choice: ");

                    string choice = Console.ReadLine();
                    writer.WriteLine("Choice: " + choice);

                    switch (choice)
                    {
                        case "1":
                            {
                                Console.Write("Value to add: ");
                                string raw = Console.ReadLine();
                                writer.WriteLine("  Value to add: " + raw);

                                int value;
                                if (int.TryParse(raw, out value))
                                {
                                    if (value % 2 != 0)
                                    {
                                        oddList.Add(value);
                                        Console.WriteLine("Added " + value + " to ArrayList (odd).");
                                        writer.WriteLine("  -> Added " + value + " to ArrayList (odd).");
                                    }
                                    else
                                    {
                                        evenList.Add(value);
                                        Console.WriteLine("Added " + value + " to LinkedList (even).");
                                        writer.WriteLine("  -> Added " + value + " to LinkedList (even).");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid number.");
                                    writer.WriteLine("  -> invalid number, skipped");
                                }
                                break;
                            }

                        case "2":
                            {
                                Console.Write("Value to insert: ");
                                string rawValue = Console.ReadLine();
                                Console.Write("Index: ");
                                string rawIndex = Console.ReadLine();

                                writer.WriteLine("  Insert value: " + rawValue + ", index: " + rawIndex);

                                int value;
                                int index;

                                if (int.TryParse(rawValue, out value) && int.TryParse(rawIndex, out index))
                                {
                                    try
                                    {
                                        if (value % 2 != 0)
                                        {
                                            oddList.Insert(index, value);
                                            Console.WriteLine("Inserted " + value + " at index " + index + " in ArrayList (odd).");
                                            writer.WriteLine("  -> Inserted " + value + " at index " + index + " in ArrayList (odd).");
                                        }
                                        else
                                        {
                                            evenList.Insert(index, value);
                                            Console.WriteLine("Inserted " + value + " at index " + index + " in LinkedList (even).");
                                            writer.WriteLine("  -> Inserted " + value + " at index " + index + " in LinkedList (even).");
                                        }
                                    }
                                    catch (ArgumentOutOfRangeException ex)
                                    {
                                        Console.WriteLine("Error: " + ex.Message);
                                        writer.WriteLine("  -> error: " + ex.Message);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input.");
                                    writer.WriteLine("  -> invalid input, skipped");
                                }
                                break;
                            }

                        case "3":
                            {
                                Console.Write("Value to remove: ");
                                string raw = Console.ReadLine();
                                writer.WriteLine("  Value to remove: " + raw);

                                int value;
                                if (int.TryParse(raw, out value))
                                {
                                    bool removedA = oddList.Remove(value);
                                    bool removedL = evenList.Remove(value);

                                    Console.WriteLine("ArrayList: " + (removedA ? "removed" : "not found"));
                                    Console.WriteLine("LinkedList: " + (removedL ? "removed" : "not found"));

                                    writer.WriteLine("  -> ArrayList: " + (removedA ? "removed" : "not found"));
                                    writer.WriteLine("  -> LinkedList: " + (removedL ? "removed" : "not found"));
                                }
                                else
                                {
                                    Console.WriteLine("Invalid number.");
                                    writer.WriteLine("  -> invalid number, skipped");
                                }
                                break;
                            }

                        case "4":
                            {
                                Console.Write("Index to remove: ");
                                string raw = Console.ReadLine();
                                writer.WriteLine("  Index to remove: " + raw);

                                int index;
                                if (int.TryParse(raw, out index))
                                {
                                    try
                                    {
                                        int removedA = oddList.RemoveAt(index);
                                        Console.WriteLine("ArrayList: removed " + removedA);
                                        writer.WriteLine("  -> ArrayList: removed " + removedA);
                                    }
                                    catch (ArgumentOutOfRangeException)
                                    {
                                        Console.WriteLine("ArrayList: index out of range.");
                                        writer.WriteLine("  -> ArrayList: index out of range.");
                                    }

                                    try
                                    {
                                        int removedL = evenList.RemoveAt(index);
                                        Console.WriteLine("LinkedList: removed " + removedL);
                                        writer.WriteLine("  -> LinkedList: removed " + removedL);
                                    }
                                    catch (ArgumentOutOfRangeException)
                                    {
                                        Console.WriteLine("LinkedList: index out of range.");
                                        writer.WriteLine("  -> LinkedList: index out of range.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid index.");
                                    writer.WriteLine("  -> invalid index, skipped");
                                }
                                break;
                            }

                        case "5":
                            {
                                Console.WriteLine("ArrayList (odd):  " + oddList + "  (Count = " + oddList.Count + ", Capacity = " + oddList.Capacity + ")");
                                Console.WriteLine("LinkedList (even): " + evenList + "  (Count = " + evenList.Count + ")");

                                writer.WriteLine("  ArrayList (odd):  " + oddList + "  (Count = " + oddList.Count + ", Capacity = " + oddList.Capacity + ")");
                                writer.WriteLine("  LinkedList (even): " + evenList + "  (Count = " + evenList.Count + ")");
                                break;
                            }

                        case "6":
                            {
                                oddList.Clear();
                                evenList.Clear();
                                Console.WriteLine("Both lists cleared.");
                                writer.WriteLine("  -> both lists cleared");
                                break;
                            }

                        case "0":
                            {
                                running = false;
                                Console.WriteLine("Exiting...");
                                writer.WriteLine("  -> exiting");
                                break;
                            }

                        default:
                            {
                                Console.WriteLine("Unknown command.");
                                writer.WriteLine("  -> unknown command");
                                break;
                            }
                    }
                }

                writer.WriteLine();
                writer.WriteLine("=== Final state ===");
                writer.WriteLine("ArrayList (odd):  " + oddList);
                writer.WriteLine("LinkedList (even): " + evenList);
            }

            Console.WriteLine("All actions saved to file: " + Path.GetFullPath("result.txt"));
            Console.ReadKey();
        }
    }
}
