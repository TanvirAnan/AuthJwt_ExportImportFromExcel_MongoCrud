using Domain.Common;

namespace Domain.Entities.CartEntity;

public class Cart : BaseEntity<Guid>
{
 public Guid UserId { get; set; }
 public List<CartItem> Items { get; set; } = new();

 public decimal Subtotal => Items.Sum(i => i.TotalPrice);

 public void AddItem(CartItem item)
 {
 if (item is null) throw new ArgumentNullException(nameof(item));
 if (item.Quantity <=0) throw new ArgumentOutOfRangeException(nameof(item.Quantity), "Quantity must be positive");
 var existing = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
 if (existing is null)
 {
 Items.Add(item);
 }
 else
 {
 existing.Quantity += item.Quantity;
 existing.UnitPrice = item.UnitPrice; // last price wins
 }
 }

 public void RemoveItemById(Guid cartItemId)
 {
 Items.RemoveAll(i => i.Id == cartItemId);
 }

 public void RemoveAll()
 {
 Items.Clear();
 }
}
