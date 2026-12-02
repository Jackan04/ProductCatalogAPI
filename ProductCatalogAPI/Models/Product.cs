namespace ProductCatalogAPI.Models;

public record Product
{
    public Guid ID { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    public decimal Price { get; set; }
    public int Stock { get; set; }

    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; set; }

    public Product(string name, string description, string category, string? imageUrl, decimal price, int stock)
    {
        Name = name;
        Description = description;

        Category = category;
        ImageUrl = imageUrl;

        Price = price;
        Stock = stock;

        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public Product(string name, string category, decimal price, int stock)
    {
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }
}
