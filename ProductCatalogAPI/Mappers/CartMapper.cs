using ProductCatalogAPI.Dtos;
using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Mappers;

public static class CartMapper
{
    public static CartResponseDto ToResponseDto(Cart cart)
    {
        var mappedCartItems = cart.Items.Select(c => 
                                                new CartItemResponseDto(
                                                c.Id, 
                                                c.Name, 
                                                c.Quantity, 
                                                c.UnitPrice, 
                                                c.ProductId
                                                ));
        
        
        return new CartResponseDto(cart.Id, mappedCartItems, cart.TotalPrice, cart.CreatedAt, cart.UpdatedAt);
    }
}
