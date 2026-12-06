using System.ComponentModel.DataAnnotations;

namespace mapping.Dtos;

public class CreateStudentRequest
{
    [Required, MinLength(2)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MinLength(2)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Group { get; set; } = string.Empty;

    [Required]
    public DateTime BirthDate { get; set; }

    public List<GradeDto> Grades { get; set; } = new();
}

public class GradeDto
{
    [Required]
    public string Subject { get; set; } = string.Empty;

    [Range(0, 100)]
    public int Score { get; set; }
}