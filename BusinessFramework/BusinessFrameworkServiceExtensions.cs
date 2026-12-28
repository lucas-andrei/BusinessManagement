using BusinessFramework.Repositories;
using BusinessFramework.Storage;
using Microsoft.Extensions.DependencyInjection;
using BusinessFramework.Database;
using Microsoft.Extensions.Configuration;
using BusinessFramework.Services;
namespace BusinessFramework;

public static class BusinessFrameworkServiceExtensions
{
    public static IServiceCollection AddBusinessFrameworkSql(
    this IServiceCollection services,
    IConfiguration configuration)
{
    services.AddSqlDatabase(configuration);

    services.AddScoped(
        typeof(IDataStorage<,>),
        typeof(SQLStorage<,>));

    services.AddScoped(typeof(StorageWrapper<,>));
    services.AddScoped(typeof(GenericRepository<,>));
    services.AddScoped<StockServiceIngredient>();
    services.AddScoped<StockServiceBeverage>();
    services.AddScoped(typeof(EntityLookupService<>));
    services.AddScoped<MenuService>();
    services.AddScoped<OrderService>();
    services.AddScoped<InventoryService>();
    return services;
}
    public static IServiceCollection AddBusinessFrameworkMongo(
    this IServiceCollection services,
    IConfiguration configuration)
{
    services.AddMongoDatabase(configuration);

    services.AddScoped(
        typeof(IDataStorage<,>),
        typeof(NoSQLStorage<,>));

    services.AddScoped(typeof(StorageWrapper<,>));
    services.AddScoped(typeof(GenericRepository<,>));
    services.AddScoped<StockServiceIngredient>();
    services.AddScoped<StockServiceBeverage>();
    services.AddScoped(typeof(EntityLookupService<>));
    services.AddScoped<MenuService>();
    services.AddScoped<OrderService>();
    services.AddScoped<InventoryService>();
    return services;
}
}