using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace AccountApi.Models;

public class Account
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public Personal Personal { get; set; } = new();

    public Prof Prof { get; set; } = new();
}