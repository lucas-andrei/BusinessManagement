
using System.Linq;

namespace BusinessFramework.Models;

public class Order
{
    public Guid Id { get; private set; }
    public List<OrderItem> Items { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public float TotalPrice =>
        Items.Sum(item => item.TotalPrice);

    public Order()
    {
        Id = Guid.NewGuid();
        Items = new List<OrderItem>();
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItem(OrderItem item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        OrderItem? existingItem = Items.FirstOrDefault(
            x => x.ProductId == item.ProductId
        );

        if (existingItem != null)
        {
            existingItem.ModifyQuantity(
                existingItem.Quantity + item.Quantity
            );
        }
        else
        {
            Items.Add(item);
        }
    }

    public void RemoveItem(Guid productId)
    {
        OrderItem? item = Items.FirstOrDefault(
            x => x.ProductId == productId
        );

        if (item == null)
            throw new KeyNotFoundException(
                "Produsul nu exista in comanda."
            );

        Items.Remove(item);
    }

    public void ModifyItemQuantity(
        Guid productId,
        int newQuantity)
    {
        OrderItem? item = Items.FirstOrDefault(
            x => x.ProductId == productId
        );

        if (item == null)
            throw new KeyNotFoundException(
                "Produsul nu exista in comanda."
            );

        item.ModifyQuantity(newQuantity);
    }

    public IEnumerable<OrderItem> GetItems()
    {
        return Items;
    }
}
