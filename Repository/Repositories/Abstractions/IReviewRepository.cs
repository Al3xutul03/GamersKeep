using Repository.Entity;
using Repository.Repositories.Generic;

namespace Repository.Repositories.Abstractions;

/// <summary>
/// Repository interface for verified product reviews.
/// </summary>
public interface IReviewRepository : IBaseRepository<ulong, Review>
{
    /// <summary>
    /// Read all visible (non-hidden) reviews for a product, newest first, including their author.
    /// </summary>
    Task<IReadOnlyList<Review>> GetVisibleByProductIdAsync(ulong productId);

    /// <summary>
    /// Read all visible (non-hidden) reviews across a batch of products (used for rating summaries).
    /// </summary>
    Task<IReadOnlyList<Review>> GetVisibleByProductsAsync(IReadOnlyCollection<ulong> productIds);

    /// <summary>
    /// Read a user's existing review for a product (if any), including author info.
    /// </summary>
    Task<Review?> GetByUserAndProductAsync(ulong userId, ulong productId);

    /// <summary>
    /// Read all reviews across all products for admin moderation, newest first,
    /// optionally filtered by visibility and/or product.
    /// </summary>
    Task<IReadOnlyList<Review>> GetAllForAdminAsync(bool? isHidden = null, ulong? productId = null);

    /// <summary>
    /// Read a review by its primary key, including author and product details.
    /// </summary>
    Task<Review?> GetByIdWithDetailsAsync(ulong reviewId);
}
