using BusinessFramework.Models;
using BusinessFramework.Repositories;

namespace BusinessFramework.Services;

public class StockServiceBeverage : IStockService
{
    private readonly GenericRepository<Beverage, Guid> repository;

    public StockServiceBeverage(
        GenericRepository<Beverage, Guid> repository)
    {
        this.repository = repository;
    }

    public async Task<int?> GetStockAsync(Guid id)
    {
        Beverage? beverage = await repository.GetByIdAsync(id);

        return beverage?.Quantity;
    }

    public async Task ModifyStockAsync(Guid id, int quantity)
    {
        Beverage? beverage = await repository.GetByIdAsync(id);

        if (beverage == null)
            throw new KeyNotFoundException("Bautura nu exista.");

        beverage.ModifyQuantity(quantity);

        await repository.UpdateAsync(beverage);
    }
}