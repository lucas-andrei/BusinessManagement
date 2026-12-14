namespace BusinessFramework.Services;

public interface IEntityLookupService<T>
{
    Task<Guid?> GetIdByNameAsync(string name);
}