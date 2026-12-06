using Apping.Models;

namespace Apping;

public static class Mapping
{
    public static StudentXml ToXml(StudentJson s) => new()
    {
        Id = s.Id,
        Group = s.Group,
        FullName = s.FirstName + " " + s.LastName,
        Faculty = s.Faculty,
        Contact = new ContactXml
        {
            Email = s.Contact.Email,
            Phone = s.Contact.Phone,
            City = s.Contact.Address.NativeCity,
            PostalCode = s.Contact.Address.PostalCode
        }
    };
}