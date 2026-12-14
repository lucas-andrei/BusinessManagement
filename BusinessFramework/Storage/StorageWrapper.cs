namespace BusinessFramework.Storage;
using System.Linq.Expressions;
public class StorageWrapper<T, TId>
{
    private readonly IDataStorage<T, TId> storage;

    public StorageWrapper(IDataStorage<T, TId> storage)
    {
        this.storage = storage;
    }
    public Task<T?> GetByIdAsync(TId id)
    {
        return storage.GetByIdAsync(id);
    }

    public Task<IEnumerable<T>> GetAllAsync()
    {
        return storage.GetAllAsync();
    }

    public Task AddAsync(T entity)
    {
        return storage.AddAsync(entity);
    }

    public Task UpdateAsync(T entity)
    {
        return storage.UpdateAsync(entity);
    }

    public Task DeleteAsync(TId id)
    {
        return storage.DeleteAsync(id);
    }
    public Task<T?> GetByPropertyAsync(
    Expression<Func<T, bool>> predicate)
    => storage.GetByPropertyAsync(predicate);
}