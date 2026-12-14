using BusinessFramework.Database;
using BusinessFramework.Storage;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace BusinessFramework.Storage;

public class SQLStorage<T, TId> : IDataStorage<T, TId>
    where T : class
{
    private readonly AppDbContext context;
    private readonly DbSet<T> dbSet;

    public SQLStorage(AppDbContext context)
    {
        this.context = context;
        dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(TId id)
    {
        return await dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await dbSet.ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await dbSet.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        dbSet.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TId id)
    {
        T? entity = await dbSet.FindAsync(id);

        if (entity == null)
            throw new KeyNotFoundException("Entitatea nu a fost gasita.");

        dbSet.Remove(entity);
        await context.SaveChangesAsync();
    }
    public async Task<T?> GetByPropertyAsync(
    Expression<Func<T, bool>> predicate)
    {
        return await dbSet.FirstOrDefaultAsync(predicate);
    }
}