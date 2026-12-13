using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Data;
using ProductCatalogAPI.Dtos;
using ProductCatalogAPI.Mappers;
using ProductCatalogAPI.Models;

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
    public async Task<CartResponseDto?> AddItemAsync(Guid? cartId, CreateCartItemDto dto)
    {
        Cart? cart;

        if (cartId is null)
        {
            cart = new();
            _context.Carts.Add(cart);
        }
        else
        {
            cart = await _context.Carts
                                    .Include(c => c.Items)
                                    .FirstOrDefaultAsync(c => c.Id == cartId.Value);

            if (cart is null) return null;
        }

        var product = await _context.Products.FindAsync(dto.ProductId);

        if (product is null) return null;

        var cartItem = new CartItem(product.Name, dto.Quantity, product.Price);

        cart.Items.Add(cartItem);
        cartItem.ProductId = product.Id;

        await _context.SaveChangesAsync();

        return CartMapper.ToResponseDto(cart);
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
