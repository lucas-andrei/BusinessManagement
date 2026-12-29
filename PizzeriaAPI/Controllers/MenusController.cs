using Microsoft.AspNetCore.Mvc;
using BusinessFramework.Services;
using BusinessFramework.Models;
using PizzeriaAPI.DTOs;

namespace PizzeriaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenusController : ControllerBase
{
    private readonly MenuService menuService;

    public MenusController(MenuService menuService)
    {
        this.menuService = menuService;
    }

    [HttpGet("food")]
    public async Task<ActionResult<List<MenuOptionResponse>>> GetFoodMenu()
    {
        await menuService.RefreshFoodMenuAsync();

        List<MenuOptionResponse> response = new();

        foreach (MenuOption option in menuService.FoodMenu.GetAllOptions())
        {
            response.Add(new MenuOptionResponse(
                option.Id,
                option.Name,
                option.Price,
                "Food"
            ));
        }

        return Ok(response);
    }

    [HttpGet("beverages")]
    public async Task<ActionResult<List<MenuOptionResponse>>> GetBeverageMenu()
    {
        await menuService.RefreshBeverageMenuAsync();

        List<MenuOptionResponse> response = new();

        foreach (MenuOption option in menuService.BeverageMenu.GetAllOptions())
        {
            response.Add(new MenuOptionResponse(
                option.Id,
                option.Name,
                option.Price,
                "Beverage"
            ));
        }

        return Ok(response);
    }
}