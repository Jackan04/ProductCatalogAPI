using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Data;
using ProductCatalogAPI.Dtos;
using ProductCatalogAPI.Mappers;

namespace ProductCatalogAPI.Services;

public class CartService : ICartService
{

    private readonly ApplicationDbContext _context;

    public CartService(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<CartResponseDto>> GetAllAsync()
    {
        return await _context.Carts
                                .AsNoTracking()
                                .Select(c => CartMapper.ToResponseDto(c))
                                .ToListAsync();
    }

    public async Task<CartResponseDto?> GetByIdAsync(Guid id)
    {
        return await _context.Carts
                                .AsNoTracking()
                                .Where(c => c.Id == id)
                                .Select(c => CartMapper.ToResponseDto(c))
                                .FirstOrDefaultAsync();
    }
    public Task<CartResponseDto> CreateAsync(CreateCartDto dto)
    {
        throw new NotImplementedException();
    }
    public Task<bool> DeleteAsync(Guid id)
    {
        throw new NotImplementedException();
    }
    public Task<CartItemResponseDto?> AddItemAsync(Guid cartId, CreateCartItemDto dto)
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
