namespace BusinessFramework.Models;

public class OrderRequestItem
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }

    public OrderRequestItem(Guid productId, int quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("ID produs invalid.");

        if (quantity <= 0)
            throw new ArgumentException("Cantitate invalida.");

        ProductId = productId;
        Quantity = quantity;
    }
}