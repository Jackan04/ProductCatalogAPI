using System;
using ProductCatalogAPI.Dtos;

namespace ProductCatalogAPI.Services;

public class CartService : ICartService
{
    public Task<CartItemResponseDto?> AddItemAsync(Guid cartId, CreateCartItemDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<CartResponseDto> CreateAsync(CreateCartDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<CartResponseDto>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<CartResponseDto?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveItemAsync(Guid cartId, Guid cartItemId)
    {
        throw new NotImplementedException();
    }

    public Task<CartItemResponseDto?> UpdateItemAsync(Guid cartId, Guid cartItemId, UpdateCartItemDto dto)
    {
        throw new NotImplementedException();
    }
}
