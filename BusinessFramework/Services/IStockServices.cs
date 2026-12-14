namespace BusinessFramework.Services;

public interface IStockService
{
    Task<int?> GetStockAsync(Guid id);

    Task ModifyStockAsync(Guid id, int quantity);
}