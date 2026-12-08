using System.Text;

namespace Task9Dictionary;

class Program
{
    static Dictionary<int, Book> books = new Dictionary<int, Book>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("===== Add =====");
        AddBook(1, "Кобзар", "Тарас Шевченко", 1840);
        AddBook(2, "Тіні забутих предків", "Михайло Коцюбинський", 1911);
        AddBook(3, "Лісова пісня", "Леся Українка", 1912);
        AddBook(4, "Захар Беркут", "Іван Франко", 1883);
        AddBook(2, "Інша книга", "Інший автор", 2000);
        AddBook(5, "", "Без назви", 2000);
        AddBook(6, "Книга з майбутнього", "Хтось", 3000);
        PrintAll();

        Console.WriteLine();
        Console.WriteLine("===== Find =====");
        FindBook(3);
        FindBook(10);

        Console.WriteLine();
        Console.WriteLine("===== Update =====");
        UpdateBook(4, "Захар Беркут", "Іван Франко", 1882);
        UpdateBook(10, "Неіснуюча", "Ніхто", 2000);
        PrintAll();

        Console.WriteLine();
        Console.WriteLine("===== Remove =====");
        RemoveBook(1);
        RemoveBook(1);
        PrintAll();
    }

    static void AddBook(int id, string title, string author, int year)
    {
        if (books.ContainsKey(id))
        {
            Console.WriteLine($"Error: book with id {id} already exists");
            return;
        }

        try
        {
            Book book = new Book(title, author, year);
            books.Add(id, book);
            Console.WriteLine($"Added [{id}] {book}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: cannot add book with id {id}, {ex.Message}");
        }
    }

    static void FindBook(int id)
    {
        Book book;
        if (books.TryGetValue(id, out book))
            Console.WriteLine($"Found [{id}] {book}");
        else
            Console.WriteLine($"Error: book with id {id} not found");
    }

    static void UpdateBook(int id, string title, string author, int year)
    {
        if (!books.ContainsKey(id))
        {
            Console.WriteLine($"Error: cannot update, book with id {id} not found");
            return;
        }

        try
        {
            Book oldBook = books[id];
            books[id] = new Book(title, author, year);
            Console.WriteLine($"Updated [{id}] {oldBook} -> {books[id]}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: cannot update book with id {id}, {ex.Message}");
        }
    }

    static void RemoveBook(int id)
    {
        if (books.Remove(id))
            Console.WriteLine($"Removed book with id {id}");
        else
            Console.WriteLine($"Error: cannot remove, book with id {id} not found");
    }

    static void PrintAll()
    {
        Console.WriteLine($"--- Books in dictionary: {books.Count} ---");

        if (books.Count == 0)
        {
            Console.WriteLine("Dictionary is empty");
            return;
        }

        foreach (KeyValuePair<int, Book> pair in books)
            Console.WriteLine($"[{pair.Key}] {pair.Value}");
    }
}
