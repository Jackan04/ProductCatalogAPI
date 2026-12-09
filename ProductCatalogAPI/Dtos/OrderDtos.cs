using ProductCatalogAPI.Enums;

namespace ProductCatalogAPI.Dtos;

public record OrderResponseDto(
    Guid Id,
    string OrderAdress,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    OrderStatus Status,
    Guid CartId
);

public record CreateOrderDto(
    string OrderAddress,
    Guid CartId
);

public record UpdateOrderDto(
    string OrderAddress
);
