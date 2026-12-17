namespace EcommerceApi.Application.DTOs.Products;

public record CreateProductRequest(
    string Name,
    string Description,
    string Category,
    decimal Price,
    int StockQuantity);

public record UpdateProductRequest(
    string Name,
    string Description,
    string Category,
    decimal Price,
    int StockQuantity);

public record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    int StockQuantity,
    DateTime CreatedAt);

public record ProductFilterParams(
    string? Search = null,
    string? Category = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? InStockOnly = null,
    string? SortBy = "name",
    bool SortDescending = false,
    int PageNumber = 1,
    int PageSize = 10);
