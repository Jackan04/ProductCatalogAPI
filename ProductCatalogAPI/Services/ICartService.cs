using ProductCatalogAPI.Dtos;

namespace ProductCatalogAPI.Services;

public interface ICartService
{
    public Task<IEnumerable<CartResponseDto>> GetAllAsync();
    public Task<CartResponseDto?> GetByIdAsync(Guid id);
    public Task<CartResponseDto> CreateAsync(CreateCartDto dto);
    public Task<bool> DeleteAsync(Guid id);
    public Task<CartItemResponseDto?> AddItemAsync(Guid cartId, CreateCartItemDto dto);
    public Task<bool> RemoveItemAsync(Guid cartId, Guid cartItemId);
    public Task<CartItemResponseDto?> UpdateItemAsync(Guid cartId, Guid cartItemId, UpdateCartItemDto dto);
}
