using System.Xml.Serialization;

namespace Apping.Models;

public class StudentXml
{
    [XmlAttribute("id")]
    public int Id { get; set; }

    [XmlAttribute("group")]
    public string Group { get; set; } = "";
    [XmlAttribute("FullName")]
    public string FullName { get; set; } = "";
    [XmlAttribute("Faculty")]
    public string Faculty { get; set; } = "";
    public ContactXml Contact { get; set; } = new();
}

public class ContactXml
{
    [XmlAttribute("Email")]
    public string Email { get; set; } = "";

    [XmlAttribute("Phone")]
    public string Phone { get; set; } = "";

    [XmlAttribute("City")]
    public string City { get; set; } = "";

    [XmlAttribute("PostalCode")]
    public string PostalCode { get; set; } = "";
}