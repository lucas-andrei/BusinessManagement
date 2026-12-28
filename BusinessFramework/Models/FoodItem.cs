// namespace BusinessFramework.Models;

// public class FoodItem : MenuOption
// {
//     public Dictionary<Ingredient, int> Ingredients { get; private set; }

//     public FoodItem(string name, float price)
//         : base(name, price)
//     {
//         Ingredients = new Dictionary<Ingredient, int>();
//     }

//     public void AddIngredient(Ingredient ingredient, int quantity)
//     {
//         if (quantity <= 0)
//             throw new ArgumentException("Cantitate invalida.");

//         Ingredients.Add(ingredient, quantity);
//     }

//     public override bool VerifyStock(int necessary)
//     {
//         if (necessary <= 0)
//             throw new ArgumentException("Cantitate invalida.");
//         foreach (var ingredient in Ingredients)
//         {
//             if (ingredient.Key.Quantity < ingredient.Value*necessary)
//                 return false;
//             //else ingredient.Key.ModifyQuantity(ingredient.Value*necessary);
//         }
//         return true;
//     }
// }
namespace BusinessFramework.Models;
using BusinessFramework.Services;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
public class FoodItem : MenuOption
{
    [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfDocuments)]
    public Dictionary<Guid, int> Ingredients { get; private set; }
    public FoodItem(string name, float price)
    : base(name, price)
    {
        Ingredients = new Dictionary<Guid, int>();
    }
   public async Task AddIngredientAsync(
        string ingredientName,
        int quantity,
        EntityLookupService<Ingredient> lookupService)
    {
        if (quantity <= 0)
            throw new ArgumentException("Cantitate invalida.");

        Guid? ingredientId =
            await lookupService.GetIdByNameAsync(ingredientName);

        if (ingredientId == null)
            throw new KeyNotFoundException("Ingredientul nu exista.");

        Ingredients.Add(ingredientId.Value, quantity);
    }

    public override async Task<bool> VerifyStock(
        int necessary,
        IStockService stockService)
    {
        if (necessary <= 0)
            throw new ArgumentException("Cantitate invalida.");

        foreach (var ingredient in Ingredients)
        {
            int requiredQuantity = ingredient.Value * necessary;

            int? availableQuantity =
                await stockService.GetStockAsync(ingredient.Key);

            if (availableQuantity == null ||
                availableQuantity < requiredQuantity)
            {
                return false;
            }
        }

        return true;
    }
    public async Task ModifyStockAsync(
        int multiplier,
        IStockService stockService)
    {
        if (multiplier == 0)
            throw new ArgumentException("Cantitate invalida.");

        foreach (var ingredient in Ingredients)
        {
            await stockService.ModifyStockAsync(
                ingredient.Key,
                -ingredient.Value * multiplier);
        }
    }
}


