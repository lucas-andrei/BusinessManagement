
using BusinessFramework.Models;
using BusinessFramework.Repositories;

namespace BusinessFramework.Services;

public class OrderService
{
    private readonly GenericRepository<FoodItem, Guid> foodRepository;
    private readonly GenericRepository<Beverage, Guid> beverageRepository;

    private readonly StockServiceIngredient ingredientStockService;
    private readonly StockServiceBeverage beverageStockService;

    public OrderService(
        GenericRepository<FoodItem, Guid> foodRepository,
        GenericRepository<Beverage, Guid> beverageRepository,
        StockServiceIngredient ingredientStockService,
        StockServiceBeverage beverageStockService)
    {
        this.foodRepository = foodRepository;
        this.beverageRepository = beverageRepository;
        this.ingredientStockService = ingredientStockService;
        this.beverageStockService = beverageStockService;
    }

    public async Task<Order> CreateOrderAsync(
        IEnumerable<OrderRequestItem> requestedItems)
    {
        if (requestedItems == null)
            throw new ArgumentNullException(nameof(requestedItems));

        Order order = new Order();

        Dictionary<Guid, FoodItem> foodItems = new();
        Dictionary<Guid, Beverage> beverages = new();

        // STEP 1: LOAD PRODUCTS AND BUILD ORDER

        foreach (OrderRequestItem requestedItem in requestedItems)
        {
            if (requestedItem == null)
                throw new ArgumentException("Element invalid in comanda.");

            if (requestedItem.Quantity <= 0)
                throw new ArgumentException("Cantitate invalida.");

            FoodItem? food = await foodRepository
                .GetByIdAsync(requestedItem.ProductId);

            if (food != null)
            {
                foodItems[food.Id] = food;

                OrderItem orderItem = new OrderItem(
                    food.Id,
                    food.Name,
                    requestedItem.Quantity,
                    food.Price
                );

                order.AddItem(orderItem);
                continue;
            }

            Beverage? beverage = await beverageRepository
                .GetByIdAsync(requestedItem.ProductId);

            if (beverage != null)
            {
                beverages[beverage.Id] = beverage;

                OrderItem orderItem = new OrderItem(
                    beverage.Id,
                    beverage.Name,
                    requestedItem.Quantity,
                    beverage.Price
                );

                order.AddItem(orderItem);
                continue;
            }

            throw new KeyNotFoundException(
                $"Produsul cu ID-ul {requestedItem.ProductId} nu exista."
            );
        }

        if (!order.GetItems().Any())
            throw new ArgumentException("Comanda este goala.");

        // STEP 2: VERIFY STOCK

        Dictionary<Guid, int> requiredIngredients = new();

        foreach (OrderItem item in order.GetItems())
        {
            if (foodItems.TryGetValue(item.ProductId, out FoodItem? food))
            {
                bool available = await food.VerifyStock(
                    item.Quantity,
                    ingredientStockService
                );

                if (!available)
                {
                    throw new InvalidOperationException(
                        $"Stoc insuficient pentru {food.Name}."
                    );
                }

                foreach (var ingredient in food.Ingredients)
                {
                    int required = ingredient.Value * item.Quantity;

                    if (requiredIngredients.ContainsKey(ingredient.Key))
                    {
                        requiredIngredients[ingredient.Key] += required;
                    }
                    else
                    {
                        requiredIngredients.Add(ingredient.Key, required);
                    }
                }
            }
            else if (beverages.TryGetValue(
                item.ProductId,
                out Beverage? beverage))
            {
                bool available = await beverage.VerifyStock(
                    item.Quantity,
                    beverageStockService
                );

                if (!available)
                {
                    throw new InvalidOperationException(
                        $"Stoc insuficient pentru {beverage.Name}."
                    );
                }
            }
        }

        // STEP 3: VERIFY TOTAL INGREDIENT REQUIREMENTS

        foreach (var ingredient in requiredIngredients)
        {
            int? available = await ingredientStockService
                .GetStockAsync(ingredient.Key);

            if (available == null || available < ingredient.Value)
            {
                throw new InvalidOperationException(
                    $"Stoc insuficient pentru ingredientul {ingredient.Key}."
                );
            }
        }

        // STEP 4: MODIFY STOCK

        foreach (OrderItem item in order.GetItems())
        {
            if (foodItems.TryGetValue(item.ProductId, out FoodItem? food))
            {
                await food.ModifyStockAsync(
                    item.Quantity,
                    ingredientStockService
                );
            }
            else if (beverages.ContainsKey(item.ProductId))
            {
                await beverageStockService.ModifyStockAsync(
                    item.ProductId,
                    -item.Quantity
                );
            }
        }

        // STEP 5: RETURN ORDER

        return order;
    }
}
