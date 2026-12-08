namespace Task9Dictionary;

public class Book
{
    public string Title { get; private set; }
    public string Author { get; private set; }
    public int Year { get; private set; }

    public Book(string title, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("title cannot be empty");
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("author cannot be empty");
        if (year < 1 || year > DateTime.Now.Year)
            throw new ArgumentException($"year must be from 1 to {DateTime.Now.Year}");

        Title = title;
        Author = author;
        Year = year;
    }

    public override string ToString()
    {
        return $"\"{Title}\" - {Author}, {Year}";
    }
}
