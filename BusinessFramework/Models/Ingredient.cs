
namespace BusinessFramework.Models;

public class Ingredient
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name {get; private set;}
    public int Quantity {get; private set;}
    private readonly int limit=10000;
    public Ingredient(string name, int quantity)
    {
        if (quantity < 0 || quantity > limit)
        throw new ArgumentException("Cantitate invalida.");
        Name=name;
        Quantity=quantity;
    }
     public void ModifyQuantity(int adaos)
    {
        int newQuantity = Quantity + adaos;

        if (newQuantity < 0 || newQuantity > limit)
            throw new ArgumentException("Cantitatea nu este valida.");

        Quantity = newQuantity;
    }
}