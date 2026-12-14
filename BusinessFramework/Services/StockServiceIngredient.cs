using BusinessFramework.Models;
using BusinessFramework.Repositories;

namespace BusinessFramework.Services;

public class StockServiceIngredient : IStockService
{
    private readonly GenericRepository<Ingredient, Guid> repository;

    public StockServiceIngredient(
        GenericRepository<Ingredient, Guid> repository)
    {
        this.repository = repository;
    }

    public async Task<int?> GetStockAsync(Guid id)
    {
        Ingredient? ingredient = await repository.GetByIdAsync(id);

        return ingredient?.Quantity;
    }

    public async Task ModifyStockAsync(Guid id, int quantity)
    {
        Ingredient? ingredient = await repository.GetByIdAsync(id);

        if (ingredient == null)
            throw new KeyNotFoundException("Ingredientul nu exista.");

        ingredient.ModifyQuantity(quantity);

        await repository.UpdateAsync(ingredient);
    }
}