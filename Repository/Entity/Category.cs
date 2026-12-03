namespace Repository.Entity;

/// <summary>
/// Categories that can be assigned to multiple products.
/// </summary>
public class Category
{
    public ulong Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ICollection<ProductCategory> Products { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
