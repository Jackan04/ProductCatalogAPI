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

    public async Task<CartResponseDto?> CreateCartAsync(CreateCartItemDto dto)
    {
        if (dto.Quantity <= 0) return null;

        var product = await _context.Products.FindAsync(dto.ProductId);

        if (product is null || dto.Quantity > product.Stock) return null;

        var cart = new Cart();

        _context.Carts.Add(cart);

        var cartItem = new CartItem(product.Name, dto.Quantity, product.Price);

        cart.Items.Add(cartItem);
        cartItem.ProductId = product.Id;

        await _context.SaveChangesAsync();

        return CartMapper.ToResponseDto(cart);
    }
    public async Task<CartResponseDto?> AddItemAsync(CreateCartItemDto dto, Guid cartId)
    {
        if (dto.Quantity <= 0) return null;

        var product = await _context.Products.FindAsync(dto.ProductId);

        if (product is null) return null;

        var cart = await _context.Carts
                                    .Include(c => c.Items)
                                    .FirstOrDefaultAsync(c => c.Id == cartId);

        if (cart is null) return null;

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);

        var requestedQuantity = dto.Quantity + (existingItem?.Quantity ?? 0);

        if (requestedQuantity > product.Stock) return null;

        if (existingItem is not null)
        {
            existingItem.Quantity += dto.Quantity;
        }
        else
        {
            var cartItem = new CartItem(product.Name, dto.Quantity, product.Price);
            cartItem.ProductId = product.Id;
            cart.Items.Add(cartItem);
        }

        await _context.SaveChangesAsync();

        return CartMapper.ToResponseDto(cart);
    }

    public async Task<CartResponseDto?> RemoveItemAsync(Guid cartId, Guid cartItemId)
    {
        await _context.Items
                        .Where(i => i.Id == cartItemId && i.CartId == cartId)
                        .ExecuteDeleteAsync();

        var cart = await _context.Carts
                                .AsNoTracking()
                                .Include(c => c.Items)
                                .FirstOrDefaultAsync(c => c.Id == cartId);

        return cart is null ? null : CartMapper.ToResponseDto(cart);
    }

    public async Task<CartResponseDto?> UpdateItemAsync(Guid cartId, Guid cartItemId, UpdateCartItemDto dto)
    {
        var item = await _context.Items.FirstOrDefaultAsync(i => i.CartId == cartId && i.Id == cartItemId);

        if (item is null) return null;

        item.Quantity = dto.Quantity;

        await _context.SaveChangesAsync();

        var cart = await _context.Carts
                                    .AsNoTracking()
                                    .Include(c => c.Items)
                                    .FirstOrDefaultAsync(c => c.Id == cartId);

        return cart is null ? null : CartMapper.ToResponseDto(cart);
    }
}
