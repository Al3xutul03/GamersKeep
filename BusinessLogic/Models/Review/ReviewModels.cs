namespace BusinessLogic.Models.Review;

public record ReviewDto(
    ulong Id,
    ulong ProductId,
    ulong UserId,
    string AuthorName,
    int Rating,
    string? Body,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record AdminReviewDto(
    ulong Id,
    ulong ProductId,
    string ProductName,
    ulong UserId,
    string AuthorName,
    string AuthorEmail,
    int Rating,
    string? Body,
    bool IsHidden,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record ReviewUpsertModel(
    ulong UserId,
    ulong ProductId,
    int Rating,
    string? Body = null);

public record RatingSummaryDto(double Average, int Count)
{
    public static readonly RatingSummaryDto Empty = new(0, 0);
}

public record ProductReviewsSummaryDto(
    double AverageRating,
    int ReviewCount,
    IReadOnlyList<ReviewDto> Reviews,
    bool CanUserReview,
    ReviewDto? CurrentUserReview,
    bool IsCurrentUserReviewHidden = false);
