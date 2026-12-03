namespace Repository.Entity;

/// <summary>
/// Database model for a verified product review left by a customer.
/// </summary>
public class Review
{
    /// <summary>
    /// Primary key.
    /// </summary>
    public ulong Id { get; set; }

    /// <summary>
    /// The customer who authored the review.
    /// </summary>
    public ulong UserId { get; set; }
    public User? User { get; set; }

    /// <summary>
    /// The product being reviewed.
    /// </summary>
    public ulong ProductId { get; set; }
    public Product? Product { get; set; }

    /// <summary>
    /// Star rating from 1 to 5.
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Optional review comment text.
    /// </summary>
    public string? Body { get; set; }

    /// <summary>
    /// Indicates whether an administrator has hidden this review from public display
    /// and excluded it from average rating calculations.
    /// </summary>
    public bool IsHidden { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
