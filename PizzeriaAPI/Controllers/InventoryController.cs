
using Microsoft.AspNetCore.Mvc;
using BusinessFramework.Models;
using BusinessFramework.Services;
using PizzeriaAPI.DTOs;

namespace PizzeriaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService inventoryService;

    public InventoryController(InventoryService inventoryService)
    {
        this.inventoryService = inventoryService;
    }

    // CREATE INGREDIENT

    [HttpPost("ingredients")]
    public async Task<IActionResult> CreateIngredient(
        [FromBody] CreateIngredientRequest request)
    {
        try
        {
            Ingredient ingredient =
                await inventoryService.CreateIngredientAsync(
                    request.Name,
                    request.InitialQuantity
                );

            return Created(
                $"/api/Inventory/ingredients/{ingredient.Id}",
                ingredient
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // CREATE BEVERAGE

    [HttpPost("beverages")]
    public async Task<IActionResult> CreateBeverage(
        [FromBody] CreateBeverageRequest request)
    {
        try
        {
            Beverage beverage =
                await inventoryService.CreateBeverageAsync(
                    request.Name,
                    request.Price,
                    request.InitialQuantity
                );

            return Created(
                $"/api/Inventory/beverages/{beverage.Id}",
                beverage
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // CREATE FOOD ITEM

    [HttpPost("food")]
    public async Task<IActionResult> CreateFoodItem(
        [FromBody] CreateFoodItemRequest request)
    {
        try
        {
            List<(string IngredientName, int Quantity)> recipe = new();

            foreach (RecipeIngredientRequest ingredient in request.Ingredients)
            {
                recipe.Add((
                    ingredient.IngredientName,
                    ingredient.Quantity
                ));
            }

            FoodItem foodItem =
                await inventoryService.CreateFoodItemAsync(
                    request.Name,
                    request.Price,
                    recipe
                );

            return Created(
                "/api/Menus/food",
                new
                {
                    foodItem.Id,
                    foodItem.Name,
                    foodItem.Price
                }
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // ADD INGREDIENT STOCK

    [HttpPost("ingredients/{id}")]
    public async Task<IActionResult> AddIngredientStock(
        Guid id,
        [FromBody] AddStockRequest request)
    {
        try
        {
            await inventoryService.AddIngredientStockAsync(
                id,
                request.Quantity
            );

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // ADD BEVERAGE STOCK

    [HttpPost("beverages/{id}")]
    public async Task<IActionResult> AddBeverageStock(
        Guid id,
        [FromBody] AddStockRequest request)
    {
        try
        {
            await inventoryService.AddBeverageStockAsync(
                id,
                request.Quantity
            );

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // GET INGREDIENT STOCK

    [HttpGet("ingredients/{id}")]
    public async Task<IActionResult> GetIngredientStock(Guid id)
    {
        try
        {
            int? stock = await inventoryService.GetIngredientStockAsync(id);
            return Ok(stock);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET BEVERAGE STOCK

    [HttpGet("beverages/{id}")]
    public async Task<IActionResult> GetBeverageStock(Guid id)
    {
        try
        {
            int? stock = await inventoryService.GetBeverageStockAsync(id);
            return Ok(stock);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
