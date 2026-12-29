using Microsoft.AspNetCore.Mvc;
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