using EcommerceApi.Domain.Enums;

namespace EcommerceApi.Application.DTOs.Orders;

public record OrderItemRequest(Guid ProductId, int Quantity);

public record CreateOrderRequest(List<OrderItemRequest> Items);

public record UpdateOrderStatusRequest(OrderStatus Status);

public record OrderItemResponse(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal SubTotal);

public record OrderResponse(
    Guid Id,
    Guid UserId,
    OrderStatus Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    List<OrderItemResponse> Items);
