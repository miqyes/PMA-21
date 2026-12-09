namespace ApiStudents.Models;

public class StudentPatchDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int? Score { get; set; }
}
