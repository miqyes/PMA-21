using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace Mapping;
public class Account
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }
    public Personal Personal { get; set; } = new();
    public Prof Prof { get; set; } = new();
}