
using BusinessFramework.Models;

namespace BusinessFramework.Services;

public class InventoryService
{
    private readonly StockServiceIngredient ingredientStockService;
    private readonly StockServiceBeverage beverageStockService;

    public InventoryService(
        StockServiceIngredient ingredientStockService,
        StockServiceBeverage beverageStockService)
    {
        this.ingredientStockService = ingredientStockService;
        this.beverageStockService = beverageStockService;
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
}
