using Repository.Enums.Types;

namespace BusinessLogic.Models.Product;

/// <summary>
/// Data transfer object for product read information.
/// </summary>
public record ProductReadModel(
    ulong Id,
    string Name,
    AgeRatingType AgeRating,
    string Description,
    decimal Price,
    uint Stock,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    ICollection<ulong> CategoryIds,
    IReadOnlyList<string> CategoryNames,
    ICollection<string> Images,
    double AverageRating = 0.0,
    int ReviewCount = 0);
