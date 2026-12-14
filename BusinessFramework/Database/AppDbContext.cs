using Microsoft.EntityFrameworkCore;
using BusinessFramework.Models;
namespace BusinessFramework.Database;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ingredient> Ingredients { get; private set; }
    public DbSet<Beverage> Beverages { get; private set; }
    public DbSet<FoodItem> FoodItems { get; private set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var ingredientsConverter = new ValueConverter<Dictionary<Guid, int>, string>(
            ingredients => JsonSerializer.Serialize(ingredients, (JsonSerializerOptions?)null),
            json => JsonSerializer.Deserialize<Dictionary<Guid, int>>(json, (JsonSerializerOptions?)null)!
        );

        modelBuilder.Entity<FoodItem>()
            .Property(foodItem => foodItem.Ingredients)
            .HasConversion(ingredientsConverter);
    }
}