using System;

class Program
{
    static void Main()
    {
        MyArrayList list = new MyArrayList();

        list.Add(1);
        Print("Додали 1 елемент", list);

        for (int i = 2; i <= 10; i++)
        {
            list.Add(i);
        }
        Print("Додали ще 9 елементів", list);

        list.Add(11);
        Print("Додали ще 1 елемент", list);

        list.Insert(3, 100);
        Print("Вставили 100 за індексом 3", list);

        int removed = list.RemoveAt(10);
        Print("Видалили елемент за індексом 10 (значення " + removed + ")", list);

        removed = list.RemoveAt(0);
        Print("Видалили елемент за індексом 0 (значення " + removed + ")", list);

        Console.WriteLine("Елемент за індексом 5: " + list.Get(5));

        list.Clear();
        Print("Очистили список", list);
    }

    static void Print(string action, MyArrayList list)
    {
        Console.WriteLine(action + ": " + list + " | Size = " + list.Size + " | Capacity = " + list.Capacity);
    }
}