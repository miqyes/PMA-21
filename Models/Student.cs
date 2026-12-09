using System.ComponentModel.DataAnnotations;

namespace ApiStudents.Models;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty; 
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public int Score { get; set; }
}
