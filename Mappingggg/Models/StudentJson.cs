namespace Apping.Models;

public class StudentJson
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public ContactJson Contact { get; set; } = new();
    public string Group { get; set; } = "";
    public string Faculty { get; set; } = "";
}

public class ContactJson
{
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public AddressJson Address { get; set; } = new();
}

public class AddressJson
{
    public string NativeCity { get; set; } = "";
    public string PostalCode { get; set; } = "";
}