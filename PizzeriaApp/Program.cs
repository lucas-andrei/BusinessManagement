using BusinessFramework;
using BusinessFramework.Database;
using BusinessFramework.Models;
using BusinessFramework.Repositories;
using BusinessFramework.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddBusinessFrameworkSql(builder.Configuration);

var app = builder.Build();

Console.WriteLine("Aplicatia a pornit!");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await dbContext.Database.EnsureCreatedAsync();

    Console.WriteLine(
        $"Database: {dbContext.Database.GetDbConnection().DataSource}"
    );

    var ingredientLookup = scope.ServiceProvider
        .GetRequiredService<EntityLookupService<Ingredient>>();

    var foodItemRepository = scope.ServiceProvider
        .GetRequiredService<GenericRepository<FoodItem, Guid>>();

    var beverageRepository = scope.ServiceProvider
        .GetRequiredService<GenericRepository<Beverage, Guid>>();
    var ingredientRepository = scope.ServiceProvider
    .GetRequiredService<GenericRepository<Ingredient, Guid>>();
    FoodItem pizza = new FoodItem("Pizza Margherita", 25.0f);
    Ingredient flour = new Ingredient("Faina", 1000);
    Ingredient mozzarella = new Ingredient("Mozzarella", 500);
    await ingredientRepository.AddAsync(flour);
    await ingredientRepository.AddAsync(mozzarella);
    await pizza.AddIngredientAsync("Faina", 100, ingredientLookup);
    await pizza.AddIngredientAsync("Mozzarella", 150, ingredientLookup);

    Beverage cola = new Beverage("Cola", 8.5f, 20);

    await foodItemRepository.AddAsync(pizza);
    await beverageRepository.AddAsync(cola);

    Console.WriteLine("Produsele au fost salvate!");
}

Console.WriteLine("Dupa RunAsync");
await app.RunAsync();