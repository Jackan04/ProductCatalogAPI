namespace ProductCatalogAPI.Models;

public class CartItem
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Guid ProductId { get; init; }
    public Product Product { get; set; }
    public Guid CartId { get; init; }
    public Cart Cart { get; init; }

    public CartItem(string name, int quantity, decimal unitPrice, Product product, Cart cart)
    {
        Name = name;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Product = product;
        Cart = cart;
    }


}
