
using BusinessFramework.Models;

// ==========================================
// FOOD MENU TEST
// ==========================================

Console.WriteLine("\n========== FOOD MENU TEST ==========");

Menu foodMenu = new Menu();

// Cream produsele
var pizza = new FoodItem("Margherita", 25.0f);
var burger = new FoodItem("Burger", 30.0f);

// Adaugam produsele
foodMenu.AddOption(pizza);
foodMenu.AddOption(burger);

Console.WriteLine("Produse adaugate in FoodMenu.");

// Afisam toate produsele
Console.WriteLine("\nProduse disponibile:");

foreach (var option in foodMenu.GetAllOptions())
{
    Console.WriteLine(
        $"Nume: {option.Name}, Pret: {option.Price}, ID: {option.Id}"
    );
}

// Cautam dupa nume si obtinem ID-ul
Guid? pizzaId = foodMenu.FindOptionId("Margherita");

Console.WriteLine(
    pizzaId.HasValue
        ? $"\nID Margherita: {pizzaId}"
        : "\nMargherita nu a fost gasita."
);

// Verificam corectitudinea ID-ului
Console.WriteLine(
    $"ID corect: {pizzaId == pizza.Id}"
);

// Cautam un produs inexistent
Guid? unknownFoodId = foodMenu.FindOptionId("Sushi");

Console.WriteLine(
    $"Produs inexistent returneaza null: {unknownFoodId == null}"
);

// Stergem un produs
foodMenu.RemoveOption("Burger");

Console.WriteLine("\nBurger eliminat.");

Console.WriteLine(
    $"Burger mai exista: {foodMenu.FindOptionId("Burger") != null}"
);

Console.WriteLine(
    $"Numar produse ramase: {foodMenu.GetAllOptions().Count()}"
);


// ==========================================
// BEVERAGE MENU TEST
// ==========================================

Console.WriteLine("\n========== BEVERAGE MENU TEST ==========");

Menu beverageMenu = new Menu();

// Cream bauturile
var cola = new Beverage("Cola", 8.5f, 20);
var water = new Beverage("Apa", 5.0f, 30);

// Adaugam bauturile
beverageMenu.AddOption(cola);
beverageMenu.AddOption(water);

Console.WriteLine("Produse adaugate in BeverageMenu.");

// Afisam toate produsele
Console.WriteLine("\nProduse disponibile:");

foreach (var option in beverageMenu.GetAllOptions())
{
    Console.WriteLine(
        $"Nume: {option.Name}, Pret: {option.Price}, ID: {option.Id}"
    );
}

// Cautam dupa nume si obtinem ID-ul
Guid? colaId = beverageMenu.FindOptionId("Cola");

Console.WriteLine(
    colaId.HasValue
        ? $"\nID Cola: {colaId}"
        : "\nCola nu a fost gasita."
);

// Verificam corectitudinea ID-ului
Console.WriteLine(
    $"ID corect: {colaId == cola.Id}"
);

// Cautam o bautura inexistenta
Guid? unknownBeverageId = beverageMenu.FindOptionId("Fanta");

Console.WriteLine(
    $"Produs inexistent returneaza null: {unknownBeverageId == null}"
);

// Stergem o bautura
beverageMenu.RemoveOption("Apa");

Console.WriteLine("\nApa eliminata.");

Console.WriteLine(
    $"Apa mai exista: {beverageMenu.FindOptionId("Apa") != null}"
);

Console.WriteLine(
    $"Numar produse ramase: {beverageMenu.GetAllOptions().Count()}"
);


// ==========================================
// MENU SEPARATION TEST
// ==========================================

Console.WriteLine("\n========== MENU SEPARATION TEST ==========");

Console.WriteLine(
    $"Margherita in BeverageMenu: {beverageMenu.FindOptionId("Margherita") != null}"
);

Console.WriteLine(
    $"Cola in FoodMenu: {foodMenu.FindOptionId("Cola") != null}"
);

Console.WriteLine("\n========== TESTS FINISHED ==========");
