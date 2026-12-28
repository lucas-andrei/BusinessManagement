
namespace BusinessFramework.Models;

public class OrderItem
{
    public Guid ProductId { get; private set; }
    public string Name { get; private set; }
    public int Quantity { get; private set; }
    public float UnitPrice { get; private set; }

    public float TotalPrice => Quantity * UnitPrice;

    public OrderItem(
        Guid productId,
        string name,
        int quantity,
        float unitPrice)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("ID produs invalid.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Numele produsului este invalid.");

        if (quantity <= 0)
            throw new ArgumentException("Cantitate invalida.");

        if (unitPrice < 0)
            throw new ArgumentException("Pret invalid.");

        ProductId = productId;
        Name = name;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public void ModifyQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Cantitate invalida.");

        Quantity = newQuantity;
    }
}
