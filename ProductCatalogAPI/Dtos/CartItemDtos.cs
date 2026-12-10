namespace ProductCatalogAPI.Dtos;

public record CartItemResponseDto(
    Guid Id,
    string Name,
    int Quantity,
    decimal UnitPrice,
    Guid productId
);

public record CreateCartItemDto(
    int Quantity,
    Guid ProductId
);

public record UpdateCartItemDto(int Quantity);