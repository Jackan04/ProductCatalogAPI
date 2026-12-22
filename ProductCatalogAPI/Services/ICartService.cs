using ProductCatalogAPI.Dtos;

namespace ProductCatalogAPI.Services;

public interface ICartService
{
    public Task<IEnumerable<CartResponseDto>> GetAllAsync();
    public Task<CartResponseDto?> GetByIdAsync(Guid id);
    public Task<CartResponseDto?> CreateCartAsync(CreateCartItemDto dto);
    public Task<CartResponseDto?> AddItemAsync(CreateCartItemDto dto, Guid cartId);
    public Task<CartResponseDto?> RemoveItemAsync(Guid cartId, Guid cartItemId);
    public Task<CartResponseDto?> UpdateItemAsync(Guid cartId, Guid cartItemId, UpdateCartItemDto dto);
}
