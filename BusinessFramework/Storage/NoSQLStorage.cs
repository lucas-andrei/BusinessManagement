using BusinessFramework.Database;
using BusinessFramework.Storage;
using MongoDB.Driver;
using System.Linq.Expressions;
namespace BusinessFramework.Storage;

public class NoSQLStorage<T, TId> : IDataStorage<T, TId>
    where T : class
{
    private readonly IMongoCollection<T> collection;

    public NoSQLStorage(MongoDbProvider provider)
    {
        collection = provider.GetCollection<T>(
            typeof(T).Name
        );
    }

    public async Task<T?> GetByIdAsync(TId id)
    {
        var filter = Builders<T>.Filter.Eq<TId>("_id", id);

        return await collection
            .Find(filter)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await collection
            .Find(Builders<T>.Filter.Empty)
            .ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await collection.InsertOneAsync(entity);
    }

    public async Task UpdateAsync(T entity)
    {
        var idProperty = typeof(T).GetProperty("Id");

        if (idProperty == null)
            throw new InvalidOperationException(
                "Entitatea nu are proprietatea Id."
            );

        var id = idProperty.GetValue(entity);

        var filter = Builders<T>.Filter.Eq("_id", id);

        var result = await collection.ReplaceOneAsync(
            filter,
            entity
        );

        if (result.MatchedCount == 0)
            throw new KeyNotFoundException(
                "Entitatea nu a fost gasita."
            );
    }

    public async Task DeleteAsync(TId id)
    {
        var filter = Builders<T>.Filter.Eq<TId>("_id", id);

        var result = await collection.DeleteOneAsync(filter);

        if (result.DeletedCount == 0)
            throw new KeyNotFoundException(
                "Entitatea nu a fost gasita."
            );
    }
    public async Task<T?> GetByPropertyAsync(
    Expression<Func<T, bool>> predicate)
{
    var filter = Builders<T>.Filter.Where(predicate);

    return await collection
        .Find(filter)
        .FirstOrDefaultAsync();
}
}