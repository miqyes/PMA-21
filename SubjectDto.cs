namespace mapping.Dto;

public class SubjectDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string SecondName { get; set; } = "";
    public int Age { get; set; }
    public int BirthDate { get; set; }
    public AddressDto Address { get; set; } = new AddressDto();
    public Contact Contact { get; set; } = new Contact();
    public WorkDto Work { get; set; } = new WorkDto();
    
}