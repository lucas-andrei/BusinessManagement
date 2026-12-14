namespace BusinessFramework.Models;

using BusinessFramework.Services;

public class Beverage : MenuOption
{
    public int Quantity { get; private set; }

    public Beverage(string name, float price, int quantity)
        : base(name, price)
    {
        if (quantity < 0)
            throw new ArgumentException("Cantitate invalida.");

        Quantity = quantity;
    }

    public void ModifyQuantity(int amount)
    {
        int newQuantity = Quantity + amount;

        if (newQuantity < 0)
            throw new ArgumentException("Stoc insuficient.");

        Quantity = newQuantity;
    }

    public override async Task<bool> VerifyStock(
        int necessary,
        IStockService stockService)
    {
        if (necessary <= 0)
            throw new ArgumentException("Cantitate invalida.");

        int? available = await stockService.GetStockAsync(Id);

        return available.HasValue && available >= necessary;
    }
}