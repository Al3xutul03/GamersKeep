using BusinessLogic.Models.Review;
using BusinessLogic.Services.Abstractions;
using Repository.Entity;
using Repository.Enums.Behaviours;
using Repository.Repositories.Abstractions;

namespace BusinessLogic.Services;

public class ReviewService(
    IReviewRepository reviewRepository,
    IOrderRepository orderRepository,
    IProductRepository productRepository) : IReviewService
{
    public const int MinRating = 1;
    public const int MaxRating = 5;
    public const int MaxBodyLength = 2000;

    public async Task<ProductReviewsSummaryDto> GetProductReviewsSummaryAsync(ulong productId, ulong? currentUserId = null)
    {
        var visibleEntities = await reviewRepository.GetVisibleByProductIdAsync(productId);
        var visibleDtos = visibleEntities.Select(ToReviewDto).ToList();

        var reviewCount = visibleDtos.Count;
        var averageRating = reviewCount == 0
            ? 0.0
            : Math.Round(visibleDtos.Average(r => r.Rating), 2, MidpointRounding.AwayFromZero);

        var canUserReview = false;
        var isCurrentUserReviewHidden = false;
        ReviewDto? currentUserReview = null;

        if (currentUserId.HasValue && currentUserId.Value > 0)
        {
            var existing = await reviewRepository.GetByUserAndProductAsync(currentUserId.Value, productId);
            var hasDelivered = await orderRepository.HasUserDeliveredProductAsync(currentUserId.Value, productId);

            if (existing is { IsHidden: false })
            {
                currentUserReview = ToReviewDto(existing);
            }
            else if (existing is { IsHidden: true })
            {
                isCurrentUserReviewHidden = true;
            }

            // A verified buyer (Delivered order) can create or update their review unless an admin hid it.
            canUserReview = hasDelivered && (existing == null || !existing.IsHidden);
        }

        return new ProductReviewsSummaryDto(
            averageRating,
            reviewCount,
            visibleDtos,
            canUserReview,
            currentUserReview,
            isCurrentUserReviewHidden);
    }

    public async Task<IReadOnlyDictionary<ulong, RatingSummaryDto>> GetSummariesAsync(IEnumerable<ulong> productIds)
    {
        var ids = productIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<ulong, RatingSummaryDto>();
        }

        var reviews = await reviewRepository.GetVisibleByProductsAsync(ids);
        return reviews
            .GroupBy(r => r.ProductId)
            .ToDictionary(
                g => g.Key,
                g => new RatingSummaryDto(
                    Math.Round(g.Average(r => r.Rating), 2, MidpointRounding.AwayFromZero),
                    g.Count()));
    }

    public async Task<ReviewDto> CreateOrUpdateAsync(ReviewUpsertModel model)
    {
        if (model.Rating < MinRating || model.Rating > MaxRating)
        {
            throw new ArgumentOutOfRangeException(
                nameof(model),
                $"Rating-ul trebuie să fie între {MinRating} și {MaxRating} stele.");
        }

        var normalizedBody = string.IsNullOrWhiteSpace(model.Body) ? null : model.Body.Trim();
        if (normalizedBody is { Length: > MaxBodyLength })
        {
            throw new ArgumentException(
                $"Comentariul recenziei nu poate depăși {MaxBodyLength} de caractere.",
                nameof(model));
        }

        var product = await productRepository.GetByIdAsync(model.ProductId, IncludeBehaviour.NoInclude);
        if (product == null || product.DeletedAt != null)
        {
            throw new KeyNotFoundException($"Produsul #{model.ProductId} nu a fost găsit.");
        }

        var hasDeliveredOrder = await orderRepository.HasUserDeliveredProductAsync(model.UserId, model.ProductId);
        if (!hasDeliveredOrder)
        {
            throw new InvalidOperationException(
                "Poți lăsa o recenzie doar după ce comanda care conține acest produs a fost livrată.");
        }

        var now = DateTime.UtcNow;
        var existing = await reviewRepository.GetByUserAndProductAsync(model.UserId, model.ProductId);
        if (existing != null)
        {
            if (existing.IsHidden)
            {
                throw new InvalidOperationException(
                    "Recenzia ta a fost ascunsă de un administrator și nu mai poate fi modificată.");
            }

            existing.Rating = model.Rating;
            existing.Body = normalizedBody;
            existing.UpdatedAt = now;

            reviewRepository.Update(existing);
            await reviewRepository.SaveAsync();
            return ToReviewDto(existing);
        }

        var review = new Review
        {
            UserId = model.UserId,
            ProductId = model.ProductId,
            Rating = model.Rating,
            Body = normalizedBody,
            IsHidden = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        await reviewRepository.AddAsync(review);
        await reviewRepository.SaveAsync();

        var persisted = await reviewRepository.GetByIdWithDetailsAsync(review.Id) ?? review;
        return ToReviewDto(persisted);
    }

    public async Task<bool> DeleteOwnReviewAsync(ulong userId, ulong productId)
    {
        var existing = await reviewRepository.GetByUserAndProductAsync(userId, productId);
        if (existing == null)
        {
            return false;
        }

        if (existing.IsHidden)
        {
            throw new InvalidOperationException(
                "Recenzia ta a fost ascunsă de un administrator și nu poate fi ștearsă.");
        }

        reviewRepository.Delete(existing);
        await reviewRepository.SaveAsync();
        return true;
    }

    public async Task<IReadOnlyList<AdminReviewDto>> GetAllForAdminAsync(bool? isHidden = null, ulong? productId = null)
    {
        var reviews = await reviewRepository.GetAllForAdminAsync(isHidden, productId);
        return reviews.Select(ToAdminReviewDto).ToList();
    }

    public async Task<AdminReviewDto?> SetVisibilityAsync(ulong reviewId, bool isHidden)
    {
        var review = await reviewRepository.GetByIdWithDetailsAsync(reviewId);
        if (review == null)
        {
            return null;
        }

        if (review.IsHidden != isHidden)
        {
            review.IsHidden = isHidden;
            review.UpdatedAt = DateTime.UtcNow;
            reviewRepository.Update(review);
            await reviewRepository.SaveAsync();
        }

        return ToAdminReviewDto(review);
    }

    private static ReviewDto ToReviewDto(Review r) => new(
        r.Id,
        r.ProductId,
        r.UserId,
        r.User?.Name ?? $"User #{r.UserId}",
        r.Rating,
        r.Body,
        r.CreatedAt,
        r.UpdatedAt);

    private static AdminReviewDto ToAdminReviewDto(Review r) => new(
        r.Id,
        r.ProductId,
        r.Product?.Name ?? $"Produs #{r.ProductId}",
        r.UserId,
        r.User?.Name ?? $"User #{r.UserId}",
        r.User?.Email ?? string.Empty,
        r.Rating,
        r.Body,
        r.IsHidden,
        r.CreatedAt,
        r.UpdatedAt);
}
