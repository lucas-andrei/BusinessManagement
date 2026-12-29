using Microsoft.AspNetCore.Mvc;
using BusinessFramework.Models;
using BusinessFramework.Services;

namespace PizzeriaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService orderService;

    public OrdersController(OrderService orderService)
    {
        this.orderService = orderService;
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(
        [FromBody] List<OrderRequestItem> items)
    {
        try
        {
            Order order = await orderService.CreateOrderAsync(items);

            return Ok(order);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}