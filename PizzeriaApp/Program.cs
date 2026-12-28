
using BusinessFramework;
using BusinessFramework.Models;
using BusinessFramework.Services;
using BusinessFramework.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile(
            "appsettings.json",
            optional: false,
            reloadOnChange: true
        );
    })
    .ConfigureServices((context, services) =>
    {
        services.AddBusinessFrameworkMongo(context.Configuration);
    })
    .Build();

using (host)
{
    using IServiceScope scope = host.Services.CreateScope();

    InventoryService inventory =
        scope.ServiceProvider.GetRequiredService<InventoryService>();

    GenericRepository<Ingredient, Guid> ingredientRepository =
        scope.ServiceProvider.GetRequiredService<
            GenericRepository<Ingredient, Guid>>();

    GenericRepository<Beverage, Guid> beverageRepository =
        scope.ServiceProvider.GetRequiredService<
            GenericRepository<Beverage, Guid>>();

    Console.WriteLine("========== INVENTORY SERVICE TEST ==========");

    try
    {
        // STEP 1: LOAD ENTITIES

        var ingredients = await ingredientRepository.GetAllAsync();
        var beverages = await beverageRepository.GetAllAsync();

        Ingredient? flour = null;
        Beverage? cola = null;

        foreach (Ingredient ingredient in ingredients)
        {
            if (ingredient.Name == "Faina")
            {
                flour = ingredient;
                break;
            }
        }

        foreach (Beverage beverage in beverages)
        {
            if (beverage.Name == "Cola")
            {
                cola = beverage;
                break;
            }
        }

        if (flour == null)
            throw new KeyNotFoundException("Faina nu exista.");

        if (cola == null)
            throw new KeyNotFoundException("Cola nu exista.");

        Console.WriteLine("Entities loaded successfully.");

        // STEP 2: READ INITIAL STOCK

        Console.WriteLine("\n========== INITIAL STOCK ==========");

        int? initialFlourStock =
            await inventory.GetIngredientStockAsync(flour.Id);

        int? initialColaStock =
            await inventory.GetBeverageStockAsync(cola.Id);

        if (initialFlourStock == null || initialColaStock == null)
            throw new InvalidOperationException("Stoc indisponibil.");

        Console.WriteLine($"Faina: {initialFlourStock} g");
        Console.WriteLine($"Cola: {initialColaStock} units");

        // STEP 3: ADD STOCK

        Console.WriteLine("\n========== ADD STOCK ==========");

        int flourToAdd = Math.Min(
            100,
            1000 - initialFlourStock.Value
        );

        int colaToAdd = 5;

        if (flourToAdd > 0)
        {
            await inventory.AddIngredientStockAsync(
                flour.Id,
                flourToAdd
            );

            Console.WriteLine($"Added {flourToAdd} g flour.");
        }
        else
        {
            Console.WriteLine("Flour stock is already at maximum capacity.");
        }

        await inventory.AddBeverageStockAsync(
            cola.Id,
            colaToAdd
        );

        Console.WriteLine($"Added {colaToAdd} Cola units.");

        // STEP 4: READ UPDATED STOCK

        Console.WriteLine("\n========== UPDATED STOCK ==========");

        int? updatedFlourStock =
            await inventory.GetIngredientStockAsync(flour.Id);

        int? updatedColaStock =
            await inventory.GetBeverageStockAsync(cola.Id);

        Console.WriteLine($"Faina: {updatedFlourStock} g");
        Console.WriteLine($"Cola: {updatedColaStock} units");

        // STEP 5: VALIDATE RESULTS

        Console.WriteLine("\n========== VALIDATION ==========");

        bool flourPassed =
            updatedFlourStock == initialFlourStock + flourToAdd;

        bool colaPassed =
            updatedColaStock == initialColaStock + colaToAdd;

        Console.WriteLine(
            $"Flour stock test: {(flourPassed ? "PASS" : "FAIL")}"
        );

        Console.WriteLine(
            $"Cola stock test: {(colaPassed ? "PASS" : "FAIL")}"
        );

        // STEP 6: INVALID QUANTITY TEST

        Console.WriteLine("\n========== INVALID QUANTITY TEST ==========");

        try
        {
            await inventory.AddIngredientStockAsync(flour.Id, -100);

            Console.WriteLine("FAIL: Negative quantity was accepted.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("PASS: Negative quantity rejected.");
        }

        // STEP 7: FINAL RESULT

        Console.WriteLine("\n========== FINAL RESULT ==========");

        if (flourPassed && colaPassed)
            Console.WriteLine("ALL INVENTORY TESTS PASSED.");
        else
            Console.WriteLine("SOME INVENTORY TESTS FAILED.");
    }
    catch (Exception ex)
    {
        Console.WriteLine("\nTEST ERROR:");
        Console.WriteLine(ex);
    }
}
