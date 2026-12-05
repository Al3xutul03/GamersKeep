namespace BusinessLogic.Models.Review;

public record ReviewDto(ulong Id, string UserName, int Rating, string? Body, DateTime CreatedAt);

public record AdminReviewDto(
    ulong Id,
    ulong ProductId,
    string ProductName,
    string UserName,
    int Rating,
    string? Body,
    bool IsHidden,
    DateTime CreatedAt);

public record RatingSummaryDto(double Average, int Count)
{
    public static readonly RatingSummaryDto Empty = new(0, 0);
}
