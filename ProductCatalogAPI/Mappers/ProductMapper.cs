using System;
using ProductCatalogAPI.Dtos;
using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Mappers;

public static class ProductMapper
{
    public static ProductResponseDto ToResponseDto(Product product)
    {
        return new ProductResponseDto(product.Id, product.Name, product.Description, product.Category, product.ImageUrl, product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
    }
}
