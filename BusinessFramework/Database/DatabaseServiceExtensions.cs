using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace BusinessFramework.Database;

public static class DatabaseServiceExtensions
{
    public static IServiceCollection AddSqlDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString =
            configuration.GetConnectionString("BusinessDatabase")
            ?? throw new InvalidOperationException(
                "Connection string-ul BusinessDatabase nu a fost definit."
            );

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        return services;
    }
}