namespace ProductCatalogAPI.Models;

public record Product
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; }
    public string Description { get; set; }

    public string Category { get; set; }
    public string? ImageUrl { get; set; }

    public decimal Price { get; set; }
    public int Stock { get; set; }

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; } = null;

    public Product(string name, string description, string category, string? imageUrl, decimal price, int stock)
    {
        Name = name;
        Description = description;

        Category = category;
        ImageUrl = imageUrl;

        Price = price;
        Stock = stock;
    }
}
