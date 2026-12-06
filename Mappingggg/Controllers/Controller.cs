using Microsoft.AspNetCore.Mvc;
using Apping.Models;
using System.Text;
using System.Xml;

namespace Apping.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MappingController : ControllerBase
{
    [HttpPost("JsonToXml")]
    public IActionResult ToXml([FromBody] StudentJson student)
    {
        var result = Apping.Mapping.ToXml(student);

        var builder = new StringBuilder();

        var settings = new XmlWriterSettings
        {
            OmitXmlDeclaration = true,
            Indent = true
        };

        using (var writer = XmlWriter.Create(builder, settings))
        {
            writer.WriteStartElement("StudentXml");

            writer.WriteAttributeString("id", result.Id.ToString());
            writer.WriteAttributeString("group", result.Group);
            writer.WriteAttributeString("FullName", result.FullName);
            writer.WriteAttributeString("Faculty", result.Faculty);

            writer.WriteStartElement("Contact");

            writer.WriteAttributeString("Email", result.Contact.Email);
            writer.WriteAttributeString("Phone", result.Contact.Phone);
            writer.WriteAttributeString("City", result.Contact.City);
            writer.WriteAttributeString("PostalCode", result.Contact.PostalCode);

            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        return Content(builder.ToString(), "application/xml");
    }
}
