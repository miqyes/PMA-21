using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace mapping.Models;

public class Student
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;

    [BsonDateTimeOptions(DateOnly = true)]
    public DateTime BirthDate { get; set; }

    public List<Grade> Grades { get; set; } = new();

    public double AverageGrade { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class Grade
{
    public string Subject { get; set; } = string.Empty;
    public int Score { get; set; }
}