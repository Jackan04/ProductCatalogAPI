using ProductCatalogAPI.Dtos;

namespace ProductCatalogAPI.Services;

public interface ICartService
{
    public Task<IEnumerable<CartResponseDto>> GetAllAsync();
    public Task<CartResponseDto?> GetByIdAsync(Guid id);
    public Task<CartResponseDto?> AddItemAsync(Guid? cartId, CreateCartItemDto dto);
    public Task<CartResponseDto?> RemoveItemAsync(Guid cartId, Guid cartItemId);
    public Task<CartResponseDto?> UpdateItemAsync(Guid cartId, Guid cartItemId, UpdateCartItemDto dto);
}
