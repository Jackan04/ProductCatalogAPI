namespace ProductCatalogAPI.Dtos;

public record ProductResponseDto(
    Guid ID, 
    string Name,
    string Description, 
    string Category, 
    string? ImageUrl,
    decimal Price, 
    int Stock,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
public record CreateProductDto(
    string Name,
    string Description,
    string Category,
    string? ImageUrl,
    decimal Price,
    int Stock
);
public record UpdateProductDto(
    string Name,
    string Description,
    string Category,
    string? ImageUrl,
    decimal Price,
    int Stock
);