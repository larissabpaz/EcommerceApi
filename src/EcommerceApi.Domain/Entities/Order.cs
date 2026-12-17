using EcommerceApi.Domain.Enums;
using EcommerceApi.Domain.Exceptions;

namespace EcommerceApi.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public User? User { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private readonly List<OrderItem> _items = [];
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(Guid userId)
    {
        UserId = userId;
    }

    public void AddItem(Product product, int quantity)
    {
        product.DebitStock(quantity);
        var item = new OrderItem(Id, product.Id, product.Name, quantity, product.Price);
        _items.Add(item);
        RecalculateTotal();
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Não é possível alterar o status de um pedido cancelado.");

        Status = newStatus;
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Sum(i => i.SubTotal);
    }
}
