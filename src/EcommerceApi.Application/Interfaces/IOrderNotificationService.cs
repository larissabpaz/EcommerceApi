using EcommerceApi.Domain.Enums;

namespace EcommerceApi.Application.Interfaces;

public interface IOrderNotificationService
{
    Task NotifyOrderStatusChangedAsync(Guid userId, Guid orderId, OrderStatus newStatus, CancellationToken ct = default);
}
