
using BusinessFramework.Models;
using BusinessFramework.Repositories;
namespace BusinessFramework.Services;

public class InventoryService
{
    private readonly StockServiceIngredient ingredientStockService;
    private readonly StockServiceBeverage beverageStockService;
    private readonly GenericRepository<Ingredient, Guid> ingredientRepository;
    private readonly GenericRepository<Beverage, Guid> beverageRepository;
    private readonly GenericRepository<FoodItem, Guid> foodRepository;
    private readonly EntityLookupService<Ingredient> ingredientLookup;
    public InventoryService(
    StockServiceIngredient ingredientStockService,
    StockServiceBeverage beverageStockService,
    GenericRepository<Ingredient, Guid> ingredientRepository,
    GenericRepository<Beverage, Guid> beverageRepository,
    GenericRepository<FoodItem, Guid> foodRepository,
    EntityLookupService<Ingredient> ingredientLookup)
    {
        this.ingredientStockService = ingredientStockService;
        this.beverageStockService = beverageStockService;
        this.ingredientRepository = ingredientRepository;
        this.beverageRepository = beverageRepository;
        this.foodRepository = foodRepository;
        this.ingredientLookup = ingredientLookup;
    }

    public async Task<int?> GetIngredientStockAsync(Guid ingredientId)
    {
        if (ingredientId == Guid.Empty)
            throw new ArgumentException("ID ingredient invalid.");

        return await ingredientStockService.GetStockAsync(ingredientId);
    }

    public async Task<int?> GetBeverageStockAsync(Guid beverageId)
    {
        if (beverageId == Guid.Empty)
            throw new ArgumentException("ID bautura invalid.");

        return await beverageStockService.GetStockAsync(beverageId);
    }

    public async Task AddIngredientStockAsync(Guid ingredientId, int quantity)
    {
        if (ingredientId == Guid.Empty)
            throw new ArgumentException("ID ingredient invalid.");

        if (quantity <= 0)
            throw new ArgumentException("Cantitate invalida.");

        await ingredientStockService.ModifyStockAsync(
            ingredientId,
            quantity
        );
    }

    public async Task AddBeverageStockAsync(Guid beverageId, int quantity)
    {
        if (beverageId == Guid.Empty)
            throw new ArgumentException("ID bautura invalid.");

        if (quantity <= 0)
            throw new ArgumentException("Cantitate invalida.");

        await beverageStockService.ModifyStockAsync(
            beverageId,
            quantity
        );
    }
    public async Task<Ingredient> CreateIngredientAsync(
    string name,
    int initialQuantity)
{
    if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Numele ingredientului este invalid.");

    Ingredient? existing = await ingredientRepository
        .GetByPropertyAsync(x => x.Name == name);

    if (existing != null)
        throw new ArgumentException("Ingredientul exista deja.");

    Ingredient ingredient = new Ingredient(name, initialQuantity);

    await ingredientRepository.AddAsync(ingredient);

    return ingredient;
}

public async Task<Beverage> CreateBeverageAsync(
    string name,
    float price,
    int initialQuantity)
{
    if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Numele bauturii este invalid.");

    Beverage? existing = await beverageRepository
        .GetByPropertyAsync(x => x.Name == name);

    if (existing != null)
        throw new ArgumentException("Bautura exista deja.");

    Beverage beverage = new Beverage(name, price, initialQuantity);

    await beverageRepository.AddAsync(beverage);

    return beverage;
}

public async Task<FoodItem> CreateFoodItemAsync(
    string name,
    float price,
    IEnumerable<(string IngredientName, int Quantity)> recipe)
{
    if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Numele produsului este invalid.");

    if (recipe == null)
        throw new ArgumentException("Reteta este invalida.");

    FoodItem? existing = await foodRepository
        .GetByPropertyAsync(x => x.Name == name);

    if (existing != null)
        throw new ArgumentException("Produsul exista deja.");

    List<(string IngredientName, int Quantity)> ingredients =
        recipe.ToList();

    if (ingredients.Count == 0)
        throw new ArgumentException("Reteta trebuie sa contina ingrediente.");

    FoodItem foodItem = new FoodItem(name, price);

    foreach (var ingredient in ingredients)
    {
        await foodItem.AddIngredientAsync(
            ingredient.IngredientName,
            ingredient.Quantity,
            ingredientLookup
        );
    }

    await foodRepository.AddAsync(foodItem);

    return foodItem;
}
}
