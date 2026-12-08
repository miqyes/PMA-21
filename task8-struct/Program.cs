using System.Text;

namespace Task8Struct;

class Program
{
    private const string InputFilePath = "students.txt";
    private const string OutputFilePath = "failed.txt";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Student> students;

        try
        {
            students = ReadStudents(InputFilePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"File {InputFilePath} not found");
            return;
        }

        Console.WriteLine("===== All students =====");
        foreach (Student student in students)
            Console.WriteLine(student);

        List<Student> failed = FindFailedStudents(students);

        Console.WriteLine();
        Console.WriteLine($"===== Did not pass the session (grade below {Student.PassGrade}) =====");

        List<string> lines = new List<string>();
        if (failed.Count == 0)
        {
            lines.Add("All students passed the session");
        }
        else
        {
            foreach (Student student in failed)
                lines.Add(student.ToString());
        }

        foreach (string line in lines)
            Console.WriteLine(line);

        File.WriteAllLines(OutputFilePath, lines);
        Console.WriteLine($"Saved in {OutputFilePath}");
    }

    static List<Student> FindFailedStudents(List<Student> students)
    {
        List<Student> failed = new List<Student>();

        foreach (Student student in students)
        {
            if (!student.PassedSession())
                failed.Add(student);
        }

        return failed;
    }

    static List<Student> ReadStudents(string path)
    {
        List<Student> students = new List<Student>();
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            try
            {
                students.Add(Student.Parse(lines[i]));
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Line {i + 1} skipped: {ex.Message}");
            }
        }

        return students;
    }
}
