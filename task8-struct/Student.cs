using System.Globalization;

namespace Task8Struct;

public struct Student
{
    public const int PassGrade = 60;

    public string FirstName;
    public string LastName;
    public DateTime BirthDate;
    public List<int> Grades;

    public Student(string firstName, string lastName, DateTime birthDate, List<int> grades)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        Grades = grades;
    }

    public bool PassedSession()
    {
        if (Grades.Count == 0)
            return false;

        foreach (int grade in Grades)
        {
            if (grade < PassGrade)
                return false;
        }
        return true;
    }

    public static Student Parse(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 4)
            throw new FormatException("expected 4 fields: first name;last name;birth date;grades");

        string firstName = parts[0].Trim();
        string lastName = parts[1].Trim();
        if (firstName == "" || lastName == "")
            throw new FormatException("first name and last name cannot be empty");

        DateTime birthDate;
        if (!DateTime.TryParseExact(parts[2].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
            throw new FormatException($"'{parts[2].Trim()}' is not a valid date (dd.MM.yyyy)");

        List<int> grades = new List<int>();
        foreach (string part in parts[3].Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            int grade;
            if (!int.TryParse(part.Trim(), out grade))
                throw new FormatException($"'{part.Trim()}' is not a grade");
            if (grade < 0 || grade > 100)
                throw new FormatException($"grade {grade} must be from 0 to 100");
            grades.Add(grade);
        }

        return new Student(firstName, lastName, birthDate, grades);
    }

    public override string ToString()
    {
        return $"{LastName} {FirstName}, born {BirthDate:dd.MM.yyyy}, grades: {string.Join(", ", Grades)}";
    }
}
