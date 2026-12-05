namespace Repository.Entity;

public class Review
{
    public ulong Id { get; set; }
    public ulong UserId { get; set; }
    public User? User { get; set; }
    public ulong ProductId { get; set; }
    public Product? Product { get; set; }
    public int Rating { get; set; }
    public string? Body { get; set; }
    public bool IsHidden { get; set; }
    public DateTime CreatedAt { get; set; }
}
