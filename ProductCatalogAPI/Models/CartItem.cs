namespace ProductCatalogAPI.Models;

public class CartItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid CartId { get; set; }
    public Cart Cart { get; set; } = null!;

    public CartItem(string name, int quantity, decimal unitPrice)
    {
        Name = name;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

}
