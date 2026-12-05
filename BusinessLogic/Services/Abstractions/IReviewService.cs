using BusinessLogic.Models.Review;

namespace BusinessLogic.Services.Abstractions;

/// <summary>
/// Business logic service for verified product reviews, average rating summaries,
/// and administrator moderation controls.
/// </summary>
public interface IReviewService
{
    /// <summary>
    /// Returns the public visible reviews, average rating, review count, and (if a user is provided)
    /// whether that user is eligible to submit/update a review plus their current review.
    /// </summary>
    Task<ProductReviewsSummaryDto> GetProductReviewsSummaryAsync(ulong productId, ulong? currentUserId = null);

    /// <summary>
    /// Returns visible average rating and review count summaries keyed by product ID
    /// for catalog cards, recommendations, and wishlists.
    /// </summary>
    Task<IReadOnlyDictionary<ulong, RatingSummaryDto>> GetSummariesAsync(IEnumerable<ulong> productIds);

    /// <summary>
    /// Creates a new review or updates the buyer's existing review for a product.
    /// Only users with at least one Delivered order containing the product are permitted.
    /// </summary>
    Task<ReviewDto> CreateOrUpdateAsync(ReviewUpsertModel model);

    /// <summary>
    /// Deletes the current user's own non-hidden review for the given product.
    /// Returns false if no review exists for that user and product.
    /// </summary>
    Task<bool> DeleteOwnReviewAsync(ulong userId, ulong productId);

    /// <summary>
    /// Lists all reviews across all products for admin moderation, optionally filtered by
    /// hidden state and/or product ID.
    /// </summary>
    Task<IReadOnlyList<AdminReviewDto>> GetAllForAdminAsync(bool? isHidden = null, ulong? productId = null);

    /// <summary>
    /// Hides or unhides a review as an administrator.
    /// Returns null if the review does not exist.
    /// </summary>
    Task<AdminReviewDto?> SetVisibilityAsync(ulong reviewId, bool isHidden);
}
