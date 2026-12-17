using EcommerceApi.Application.DTOs.Orders;
using EcommerceApi.Application.Interfaces;
using EcommerceApi.Application.Services;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Enums;
using EcommerceApi.Domain.Exceptions;
using EcommerceApi.UnitTests.Helpers;
using Moq;

namespace EcommerceApi.UnitTests.Services;

public class OrderServiceTests
{
    private readonly TestDbContext _context = new();
    private readonly Mock<IOrderNotificationService> _notificationMock = new();
    private readonly OrderService _sut; // System Under Test

    public OrderServiceTests()
    {
        _sut = new OrderService(_context, _notificationMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_ComEstoqueSuficiente_DeveCriarPedidoEDebitarEstoque()
    {
        // Arrange (Preparação)
        var user = new User("Maria Silva", "maria@email.com", "hash123");
        var product = new Product("Teclado Mecânico", "Switch Brown", "Periféricos", 350.00m, 10);

        _context.Users.Add(user);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var request = new CreateOrderRequest([
            new OrderItemRequest(product.Id, 2)
        ]);

        // Act (Ação)
        var result = await _sut.CreateOrderAsync(user.Id, request);

        // Assert (Validação)
        Assert.NotNull(result);
        Assert.Equal(700.00m, result.TotalAmount);
        Assert.Equal(OrderStatus.Pending, result.Status);
        Assert.Single(result.Items);

        // Verifica se o estoque baixou de 10 para 8 no banco
        var updatedProduct = await _context.Products.FindAsync(product.Id);
        Assert.Equal(8, updatedProduct!.StockQuantity);
    }

    [Fact]
    public async Task CreateOrderAsync_QuandoEstoqueInsuficiente_DeveLancarDomainExceptionENaoAlterarEstoque()
    {
        // Arrange
        var user = new User("João Souza", "joao@email.com", "hash123");
        var product = new Product("Monitor 4K", "27 polegadas", "Monitores", 2000.00m, 1);

        _context.Users.Add(user);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var request = new CreateOrderRequest([
            new OrderItemRequest(product.Id, 5) // Pedindo 5, mas só tem 1
        ]);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainException>(
            () => _sut.CreateOrderAsync(user.Id, request));

        Assert.Contains("Estoque insuficiente", exception.Message);
        Assert.Equal(1, (await _context.Products.FindAsync(product.Id))!.StockQuantity);
    }

    [Fact]
    public async Task UpdateStatusAsync_QuandoStatusMudar_DeveAtualizarEDispararNotificacaoSignalR()
    {
        // Arrange
        var user = new User("Ana Costa", "ana@email.com", "hash123");
        var product = new Product("Mouse Gamer", "Sem fio", "Periféricos", 150.00m, 5);
        var order = new Order(user.Id);
        order.AddItem(product, 1);

        _context.Users.Add(user);
        _context.Products.Add(product);
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Act
        await _sut.UpdateStatusAsync(order.Id, new UpdateOrderStatusRequest(OrderStatus.Shipped));

        // Assert
        var updatedOrder = await _context.Orders.FindAsync(order.Id);
        Assert.Equal(OrderStatus.Shipped, updatedOrder!.Status);

        // Garante que o método de notificação em tempo real foi chamado exatamente 1 vez
        _notificationMock.Verify(
            n => n.NotifyOrderStatusChangedAsync(user.Id, order.Id, OrderStatus.Shipped, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
