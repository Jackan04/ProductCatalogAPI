using ProductCatalogAPI.Enums;

namespace ProductCatalogAPI.Models;

public class Order
{
    public Guid ID { get; init; }
    public string OrderAdress { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; set; }
    public OrderStatus Status { get; set; }

    public Guid CartId { get; set; }
    public Cart Cart { get; set; }
    
    public Order(Cart cart)
    {
        ID = Guid.NewGuid();
        OrderAdress = string.Empty;
        Cart = cart;
        CreatedAt = DateTime.Now;
        Status = OrderStatus.Pending;
    }

}
