using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Data;
using ProductCatalogAPI.Dtos;
using ProductCatalogAPI.Enums;
using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync(string? category)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(p => p.Category == category);
        }

        return await query
                        .Select(p => new ProductResponseDto(p.Id, p.Name, p.Description, p.Category, p.ImageUrl, p.Price, p.Stock, p.CreatedAt, p.UpdatedAt))
                        .ToListAsync();
    }
    public async Task<ProductResponseDto?> GetByIdAsync(Guid id)
    {
        return await _context.Products
                                 .Where(p => p.Id == id)
                                 .Select(p => new ProductResponseDto(p.Id, p.Name, p.Description, p.Category, p.ImageUrl, p.Price, p.Stock, p.CreatedAt, p.UpdatedAt))
                                 .FirstOrDefaultAsync();
    }
    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product(dto.Name, dto.Description, dto.Category, dto.ImageUrl, dto.Price, dto.Stock);
        _context.Add(product);
        await _context.SaveChangesAsync();

        return new ProductResponseDto(product.Id, product.Name, product.Description, product.Category, product.ImageUrl, product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
    }

    public async Task<ProductResponseDto?> UpdateAsync(Guid id, UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null) return null;

       _context.Entry(product).CurrentValues.SetValues(dto);
        product.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }
    public async Task<StockUpdateResult> DecreaseStockAsync(Guid id, int quantity)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null) return StockUpdateResult.NotFound;
        if (quantity < 1 || product.Stock < quantity) return StockUpdateResult.InsufficientStock;

        product.Stock -= quantity;
        await _context.SaveChangesAsync();

        return StockUpdateResult.Success;
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var rows = await _context.Products
                                .Where(p => p.Id == id)
                                .ExecuteDeleteAsync();

        return rows > 0;
    }
}
