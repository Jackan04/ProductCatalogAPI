using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCatalogAPI.Models;

public class Cart
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    // TotalPrice should not persist in the databse becuase it is calclated dynamically
    [NotMapped]
    public decimal TotalPrice => Items.Sum(i => i.UnitPrice * i.Quantity);
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
