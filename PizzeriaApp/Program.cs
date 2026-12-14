using BusinessFramework.Database;
using BusinessFramework.Models;
using BusinessFramework.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var services = new ServiceCollection();

services.AddMongoDatabase(configuration);

services.AddScoped(typeof(IDataStorage<,>), typeof(NoSQLStorage<,>));

var serviceProvider = services.BuildServiceProvider();

using var scope = serviceProvider.CreateScope();

var storage = scope.ServiceProvider
    .GetRequiredService<IDataStorage<Ingredient, Guid>>();

try
{
    // 1. Inserare
    var ingredient = new Ingredient("TestMozzarella", 500);

    await storage.AddAsync(ingredient);

    Console.WriteLine("Ingredient inserat.");

    // 2. Citire după ID
    var found = await storage.GetByIdAsync(ingredient.Id);

    Console.WriteLine(
        found != null
            ? $"Gasit: {found.Name}, cantitate: {found.Quantity}"
            : "Ingredientul nu a fost gasit."
    );

    // 3. Citire după proprietate
    var byName = await storage.GetByPropertyAsync(
        x => x.Name == "TestMozzarella"
    );

    Console.WriteLine(
        byName != null
            ? $"Cautare dupa nume: {byName.Name}"
            : "Cautarea dupa nume a esuat."
    );

    // 4. Citire toate
    var all = await storage.GetAllAsync();

    Console.WriteLine($"Total ingrediente: {all.Count()}");

    // 5. Actualizare
    ingredient.ModifyQuantity(100);

    await storage.UpdateAsync(ingredient);

    var updated = await storage.GetByIdAsync(ingredient.Id);

    Console.WriteLine(
        $"Cantitate dupa update: {updated?.Quantity}"
    );

    // 6. Stergere
    await storage.DeleteAsync(ingredient.Id);

    var deleted = await storage.GetByIdAsync(ingredient.Id);

    Console.WriteLine(
        deleted == null
            ? "Ingredient sters cu succes."
            : "Stergerea a esuat."
    );
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}