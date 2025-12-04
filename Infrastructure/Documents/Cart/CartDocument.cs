using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Infrastructure.Documents.Cart;

public class CartDocument
{
 [BsonId]
 [BsonRepresentation(BsonType.String)]
 public Guid Id { get; set; }

 [BsonRepresentation(BsonType.String)]
 public Guid UserId { get; set; }

 public DateTimeOffset CreatedAt { get; set; }


 [BsonRepresentation(BsonType.String)]
 public Guid CreatedBy { get; set; }

 public DateTimeOffset LastUpdatedAt { get; set; }


 [BsonRepresentation(BsonType.String)]
 public Guid LastUpdatedBy { get; set; }



 public List<CartItemDocument> Items { get; set; } = new();
}