using EcommerceApi.Application.DTOs.Products;
using EcommerceApi.Application.Interfaces;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Application.Services;

public class ProductService(IAppDbContext context)
{
    public async Task<PagedResult<ProductResponse>> GetAllAsync(ProductFilterParams filter, CancellationToken ct = default)
    {
        var query = context.Products.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(p => p.Name.ToLower().Contains(filter.Search.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Category))
            query = query.Where(p => p.Category.ToLower() == filter.Category.ToLower());

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            _ => filter.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
        };

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(p => new ProductResponse(
                p.Id, p.Name, p.Description, p.Category, p.Price, p.StockQuantity, p.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<ProductResponse>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await context.Products.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct)
            ?? throw new DomainException("Produto não encontrado.");

        return new ProductResponse(
            product.Id, product.Name, product.Description, product.Category, product.Price, product.StockQuantity, product.CreatedAt);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var product = new Product(request.Name, request.Description, request.Category, request.Price, request.StockQuantity);

        context.Products.Add(product);
        await context.SaveChangesAsync(ct);

        return new ProductResponse(
            product.Id, product.Name, product.Description, product.Category, product.Price, product.StockQuantity, product.CreatedAt);
    }

    public async Task UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct)
            ?? throw new DomainException("Produto não encontrado.");

        product.Update(request.Name, request.Description, request.Category, request.Price, request.StockQuantity);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct)
            ?? throw new DomainException("Produto não encontrado.");

        context.Products.Remove(product);
        await context.SaveChangesAsync(ct);
    }
}
