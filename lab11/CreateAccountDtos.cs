namespace AccountApi.DTOs;

public class CreateAccountDto
{
    public string Name { get; set; } = string.Empty;

    public string Surname { get; set; } = string.Empty;

    public DateTime Birthday { get; set; }

    public DateTime Start { get; set; }
}