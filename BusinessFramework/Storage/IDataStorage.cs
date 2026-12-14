namespace BusinessFramework.Storage;
using System.Linq.Expressions;
public interface IDataStorage<T, TId>
{
    Task<T?> GetByIdAsync(TId id);

    Task<IEnumerable<T>> GetAllAsync();

    Task AddAsync(T entity);

    Task UpdateAsync(T entity);

    Task DeleteAsync(TId id);
    Task<T?> GetByPropertyAsync(Expression<Func<T, bool>> predicate);
}
