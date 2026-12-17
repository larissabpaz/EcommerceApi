using System.Security.Claims;
using EcommerceApi.Application.DTOs.Orders;
using EcommerceApi.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EcommerceApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(OrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var userId = GetAuthenticatedUserId();
        var order = await orderService.CreateOrderAsync(userId, request, ct);
        return CreatedAtAction(nameof(GetMyOrders), new { id = order.Id }, order);
    }

    [HttpGet("my-orders")]
    public async Task<ActionResult<List<OrderResponse>>> GetMyOrders(CancellationToken ct)
    {
        var userId = GetAuthenticatedUserId();
        var orders = await orderService.GetMyOrdersAsync(userId, ct);
        return Ok(orders);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusRequest request, CancellationToken ct)
    {
        await orderService.UpdateStatusAsync(id, request, ct);
        return NoContent();
    }

    private Guid GetAuthenticatedUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Usuário não identificado no token.");
        return Guid.Parse(claim);
    }
}
