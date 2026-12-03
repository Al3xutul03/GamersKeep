using Repository.Enums.Types;

namespace BusinessLogic.Models.Product;

public record ProductListingModel(
    ulong Id,
    string Name,
    AgeRatingType AgeRating,
    string ShortDescription,
    decimal Price,
    uint Stock,
    ICollection<ulong> CategoryIds,
    IReadOnlyList<string> CategoryNames,
    string FirstImageUrl,
    double AverageRating = 0.0,
    int ReviewCount = 0);
