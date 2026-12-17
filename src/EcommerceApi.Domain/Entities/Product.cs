using EcommerceApi.Domain.Exceptions;

namespace EcommerceApi.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private Product() { }

    public Product(string name, string description, string category, decimal price, int stockQuantity)
    {
        if (price <= 0) throw new DomainException("O preço do produto deve ser maior que zero.");
        if (stockQuantity < 0) throw new DomainException("O estoque inicial não pode ser negativo.");

        Name = name;
        Description = description;
        Category = category;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public void Update(string name, string description, string category, decimal price, int stockQuantity)
    {
        if (price <= 0) throw new DomainException("O preço do produto deve ser maior que zero.");
        if (stockQuantity < 0) throw new DomainException("O estoque não pode ser negativo.");

        Name = name;
        Description = description;
        Category = category;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public void DebitStock(int quantity)
    {
        if (quantity <= 0) throw new DomainException("A quantidade deve ser maior que zero.");
        if (StockQuantity < quantity) throw new DomainException($"Estoque insuficiente para o produto '{Name}'.");

        StockQuantity -= quantity;
    }

    public void RestoreStock(int quantity)
    {
        if (quantity > 0) StockQuantity += quantity;
    }
}
