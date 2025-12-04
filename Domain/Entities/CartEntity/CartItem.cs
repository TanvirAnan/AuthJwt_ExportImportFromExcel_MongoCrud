using Domain.Common;

namespace Domain.Entities.CartEntity;

public class CartItem : BaseEntity<Guid>
{
 public Guid ProductId { get; set; }
 public string ProductName { get; set; } = string.Empty;
 public decimal UnitPrice { get; set; }
 public int Quantity { get; set; }

 public decimal TotalPrice => UnitPrice * Quantity;

 public static CartItem Create(Guid productId, string productName, decimal unitPrice, int quantity)
 {
 if (productId == Guid.Empty) throw new ArgumentException("ProductId cannot be empty", nameof(productId));
 if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentException("ProductName required", nameof(productName));
 if (unitPrice <0) throw new ArgumentOutOfRangeException(nameof(unitPrice), "UnitPrice cannot be negative");
 if (quantity <=0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero");
 return new CartItem
 {
 Id = Guid.NewGuid(),
 ProductId = productId,
 ProductName = productName,
 UnitPrice = unitPrice,
 Quantity = quantity
 };
 }
}
