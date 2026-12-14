using System.Linq.Expressions;
using BusinessFramework.Repositories;

namespace BusinessFramework.Services;

public class EntityLookupService<T>
{
    private readonly GenericRepository<T, Guid> repository;

    public EntityLookupService(GenericRepository<T, Guid> repository)
    {
        this.repository = repository;
    }

    public async Task<Guid?> GetIdByNameAsync(string name)
    {
        var parameter = Expression.Parameter(typeof(T), "entity");

        var nameProperty = Expression.Property(parameter, "Name");
        var nameValue = Expression.Constant(name);

        var condition = Expression.Equal(nameProperty, nameValue);

        var predicate = Expression.Lambda<Func<T, bool>>(
            condition,
            parameter
        );

        T? entity = await repository.GetByPropertyAsync(predicate);

        if (entity == null)
            return null;

        return (Guid?)typeof(T)
            .GetProperty("Id")!
            .GetValue(entity);
    }
}