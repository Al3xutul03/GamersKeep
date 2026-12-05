using BusinessLogic.Models.Review;
using BusinessLogic.Services.Abstractions;
using Repository.Entity;
using Repository.Enums.Behaviours;
using Repository.Repositories.Abstractions;

namespace BusinessLogic.Services;

public class ReviewService(IReviewRepository reviewRepository) : IReviewService
{
    public const int MaxBodyLength = 1000;

    public async Task<IReadOnlyList<ReviewDto>> GetProductReviewsAsync(ulong productId)
    {
        var reviews = await reviewRepository.GetVisibleByProductAsync(productId);
        return reviews
            .Select(r => new ReviewDto(r.Id, r.User?.Name ?? "Client", r.Rating, r.Body, r.CreatedAt))
            .ToList();
    }

    public async Task<IReadOnlyDictionary<ulong, RatingSummaryDto>> GetSummariesAsync(IEnumerable<ulong> productIds)
    {
        var ids = productIds.Distinct().ToList();
        var reviews = await reviewRepository.GetVisibleByProductsAsync(ids);
        return reviews
            .GroupBy(r => r.ProductId)
            .ToDictionary(g => g.Key, g => new RatingSummaryDto(g.Average(r => r.Rating), g.Count()));
    }

    public async Task<bool> CanReviewAsync(ulong userId, ulong productId) =>
        await reviewRepository.HasPurchasedAsync(userId, productId) &&
        await reviewRepository.GetByUserAndProductAsync(userId, productId) == null;

    public async Task AddAsync(ulong userId, ulong productId, int rating, string? body)
    {
        if (rating is < 1 or > 5)
        {
            throw new ArgumentException("Alege o notă între 1 și 5 stele.");
        }

        var text = string.IsNullOrWhiteSpace(body) ? null : body.Trim();
        if (text?.Length > MaxBodyLength)
        {
            throw new ArgumentException($"Recenzia poate avea cel mult {MaxBodyLength} de caractere.");
        }

        if (!await CanReviewAsync(userId, productId))
        {
            throw new InvalidOperationException("Poți lăsa o singură recenzie, doar pentru un produs cumpărat.");
        }

        await reviewRepository.AddAsync(new Review
        {
            UserId = userId,
            ProductId = productId,
            Rating = rating,
            Body = text,
            CreatedAt = DateTime.UtcNow
        });
        await reviewRepository.SaveAsync();
    }

    public async Task<IReadOnlyList<AdminReviewDto>> GetAllForAdminAsync()
    {
        var reviews = await reviewRepository.GetAllWithDetailsAsync();
        return reviews
            .Select(r => new AdminReviewDto(
                r.Id,
                r.ProductId,
                r.Product?.Name ?? $"Produs #{r.ProductId}",
                r.User?.Name ?? "Client",
                r.Rating,
                r.Body,
                r.IsHidden,
                r.CreatedAt))
            .ToList();
    }

    public async Task<bool> ToggleVisibilityAsync(ulong reviewId)
    {
        var review = await reviewRepository.GetByIdAsync(reviewId, IncludeBehaviour.NoInclude);
        if (review == null)
        {
            return false;
        }

        review.IsHidden = !review.IsHidden;
        await reviewRepository.SaveAsync();
        return true;
    }
}
