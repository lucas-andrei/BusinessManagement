using System.Dynamic;
namespace BusinessFramework.Models;
using BusinessFramework.Services;
public abstract class MenuOption
{
    public string Name {get; private set;}
    public float Price {get; private set;}
    public Guid Id { get; private set; } = Guid.NewGuid();
    public MenuOption(string name, float price)
    {
        if (price <=0)
            throw new ArgumentException("Pret invalid.");

        if (string.IsNullOrWhiteSpace(name))
    throw new ArgumentException("Nume invalid.");
        Name=name;
        Price=price;
    }
    
    public abstract Task<bool> VerifyStock(
        int necessary,
        IStockService stockService);
}