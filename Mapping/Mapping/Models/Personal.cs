using MongoDB.Bson.Serialization.Attributes;

namespace Mapping;
public class Personal
{
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public DateTime Birthday { get; set; }
}