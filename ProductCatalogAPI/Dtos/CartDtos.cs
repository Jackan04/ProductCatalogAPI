using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Dtos;

public record CartResponseDto(
    Guid Id,
    IEnumerable<CartItemResponseDto> Items,
    decimal TotalPrice,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);


public record CreateCartDto(
    IEnumerable<CreateCartItemDto> Items
);

public record UpdateCartDto(
    IEnumerable<CreateCartItemDto> Items
);