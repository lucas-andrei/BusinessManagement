
using BusinessFramework.Models;
using BusinessFramework.Repositories;

namespace BusinessFramework.Services;

public class MenuService
{
    private readonly GenericRepository<FoodItem, Guid> foodRepository;
    private readonly GenericRepository<Beverage, Guid> beverageRepository;

    public Menu FoodMenu { get; private set; }
    public Menu BeverageMenu { get; private set; }

    public MenuService(
        GenericRepository<FoodItem, Guid> foodRepository,
        GenericRepository<Beverage, Guid> beverageRepository)
    {
        this.foodRepository = foodRepository;
        this.beverageRepository = beverageRepository;

        FoodMenu = new Menu();
        BeverageMenu = new Menu();
    }

    public async Task LoadMenusAsync()
    {
        await RefreshMenusAsync();
    }

    public async Task RefreshMenusAsync()
    {
        await RefreshFoodMenuAsync();
        await RefreshBeverageMenuAsync();
    }

    public async Task RefreshFoodMenuAsync()
    {
        IEnumerable<FoodItem> foodItems =
            await foodRepository.GetAllAsync();

        Menu newMenu = new Menu();

        foreach (FoodItem item in foodItems)
        {
            newMenu.AddOption(item);
        }

        FoodMenu = newMenu;
    }

    public async Task RefreshBeverageMenuAsync()
    {
        IEnumerable<Beverage> beverages =
            await beverageRepository.GetAllAsync();

        Menu newMenu = new Menu();

        foreach (Beverage beverage in beverages)
        {
            newMenu.AddOption(beverage);
        }

        BeverageMenu = newMenu;
    }
}
