using EcommerceApi.Application.Interfaces;
using EcommerceApi.Domain.Enums;
using Microsoft.AspNetCore.SignalR;

namespace EcommerceApi.Infrastructure.RealTime;

public class OrderNotificationService(IHubContext<OrderHub> hubContext) : IOrderNotificationService
{
    public async Task NotifyOrderStatusChangedAsync(Guid userId, Guid orderId, OrderStatus newStatus, CancellationToken ct = default)
    {
        await hubContext.Clients.Group($"user-{userId}").SendAsync(
            "OrderStatusUpdated",
            new
            {
                OrderId = orderId,
                Status = newStatus.ToString(),
                UpdatedAt = DateTime.UtcNow
            },
            ct);
    }
}
