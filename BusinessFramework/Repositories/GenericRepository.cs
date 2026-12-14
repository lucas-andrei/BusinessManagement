
using BusinessFramework.Storage;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
namespace BusinessFramework.Repositories;

public class GenericRepository<T, TId>
{
    private readonly StorageWrapper<T, TId> storage;
    private readonly ILogger<GenericRepository<T, TId>> logger;
    public GenericRepository(
        StorageWrapper<T, TId> storage,
        ILogger<GenericRepository<T, TId>> logger)
    {
        this.storage = storage;
        this.logger = logger;
    }

    public async Task<T?> GetByIdAsync(TId id)
    {
        try
        {
            return await storage.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            logger.LogError("{ExceptionDetails}", ex.ToString());
            throw;
        }
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        try
        {
            return await storage.GetAllAsync();
        }
        catch (Exception ex)
        {
            logger.LogError("{ExceptionDetails}", ex.ToString());
            throw;
        }
    }

    public async Task AddAsync(T entity)
    {
        try
        {
            await storage.AddAsync(entity);
        }
        catch (Exception ex)
        {
            logger.LogError("{ExceptionDetails}", ex.ToString());
            throw;
        }
    }

    public async Task UpdateAsync(T entity)
    {
        try
        {
            await storage.UpdateAsync(entity);
        }
        catch (Exception ex)
        {
            logger.LogError("{ExceptionDetails}", ex.ToString());
            throw;
        }
    }

    public async Task DeleteAsync(TId id)
    {
        try
        {
            await storage.DeleteAsync(id);
        }
        catch (Exception ex)
        {
            logger.LogError("{ExceptionDetails}", ex.ToString());
            throw;
        }
    }
    public async Task<T?> GetByPropertyAsync(
    Expression<Func<T, bool>> predicate)
    {
    try
    {
        return await storage.GetByPropertyAsync(predicate);
    }
    catch (Exception ex)
    {
        logger.LogError("{ExceptionDetails}", ex.ToString());
        throw;
    }
}
}