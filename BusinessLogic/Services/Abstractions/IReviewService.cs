using BusinessLogic.Models.Review;

namespace BusinessLogic.Services.Abstractions;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetProductReviewsAsync(ulong productId);

    Task<IReadOnlyDictionary<ulong, RatingSummaryDto>> GetSummariesAsync(IEnumerable<ulong> productIds);

    Task<bool> CanReviewAsync(ulong userId, ulong productId);

    Task AddAsync(ulong userId, ulong productId, int rating, string? body);

    Task<IReadOnlyList<AdminReviewDto>> GetAllForAdminAsync();

    Task<bool> ToggleVisibilityAsync(ulong reviewId);
}
