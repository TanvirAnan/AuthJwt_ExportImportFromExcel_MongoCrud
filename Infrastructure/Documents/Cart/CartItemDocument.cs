using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Infrastructure.Documents.Cart;

public class CartItemDocument
{
 [BsonId]
 [BsonRepresentation(BsonType.String)]
 public Guid Id { get; set; }

 [BsonRepresentation(BsonType.String)]
 public Guid ProductId { get; set; }

 public string ProductName { get; set; } = string.Empty;

 public decimal UnitPrice { get; set; }

 public int Quantity { get; set; }
}