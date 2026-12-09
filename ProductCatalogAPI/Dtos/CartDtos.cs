using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Dtos;

public record CartResponseDto(
    Guid Id,
    ICollection<CartItemResponseDto> Items,
    decimal TotalPrice,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);


public record CreateCartDto(
    ICollection<CreateCartItemDto> Items
);

public record UpdateCartDto(
    ICollection<CreateCartItemDto> Items
);