using ProductCatalogAPI.Dtos;
using ProductCatalogAPI.Enums;

namespace ProductCatalogAPI.Services;

public interface IProductService
{
    public Task<IEnumerable<ProductResponseDto>> GetAllAsync(string? category);
    public Task<ProductResponseDto?> GetByIdAsync(Guid id);
    public Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
    public Task<ProductResponseDto?> UpdateAsync(Guid id, UpdateProductDto dto);
    public Task<StockUpdateResult> DecreaseStockAsync(Guid id, int quantity);
    public Task<bool> DeleteAsync(Guid id);
}
