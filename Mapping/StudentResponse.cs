using System.Xml.Serialization;

namespace mapping.Dtos;

[XmlRoot("Student")]
public class StudentResponse
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    [XmlArray("Grades")]
    [XmlArrayItem("Grade")]
    public List<GradeResponse> Grades { get; set; } = new();

    public double AverageGrade { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GradeResponse
{
    public string Subject { get; set; } = string.Empty;
    public int Score { get; set; }
}