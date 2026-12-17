using EcommerceApi.Application.DTOs.Orders;
using EcommerceApi.Application.Interfaces;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Application.Services;

public class OrderService(IAppDbContext context, IOrderNotificationService notificationService)
{
    public async Task<OrderResponse> CreateOrderAsync(Guid userId, CreateOrderRequest request, CancellationToken ct = default)
    {
        if (request.Items is null || request.Items.Count == 0)
            throw new DomainException("O pedido deve conter pelo menos um item.");

        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        var order = new Order(userId);
        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();

        var products = await context.Products
            .Where(p => productIds.Contains(p.Id) && p.IsActive)
            .ToDictionaryAsync(p => p.Id, ct);

        foreach (var item in request.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
                throw new DomainException($"Produto '{item.ProductId}' não encontrado ou inativo.");

            // Debita o estoque e calcula o total dentro da entidade de domínio
            order.AddItem(product, item.Quantity);
        }

        context.Orders.Add(order);
        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return MapToResponse(order);
    }

    public async Task<List<OrderResponse>> GetMyOrdersAsync(Guid userId, CancellationToken ct = default)
    {
        var orders = await context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

        return orders.Select(MapToResponse).ToList();
    }

    public async Task UpdateStatusAsync(Guid orderId, UpdateOrderStatusRequest request, CancellationToken ct = default)
    {
        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct)
            ?? throw new DomainException("Pedido não encontrado.");

        order.UpdateStatus(request.Status);
        await context.SaveChangesAsync(ct);

        // Notifica o cliente em tempo real via SignalR
        await notificationService.NotifyOrderStatusChangedAsync(order.UserId, order.Id, order.Status, ct);
    }

    private static OrderResponse MapToResponse(Order order) =>
        new(
            order.Id,
            order.UserId,
            order.Status,
            order.TotalAmount,
            order.CreatedAt,
            order.Items.Select(i => new OrderItemResponse(
                i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.SubTotal)).ToList());
}
