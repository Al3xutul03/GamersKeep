using Repository.Enums.Types;

namespace BusinessLogic.Models.Product;

/// <summary>
/// Data transfer object for product create information.
/// </summary>
public record ProductCreateModel(
    string Name,
    AgeRatingType AgeRating,
    string Description,
    decimal Price,
    uint Stock,
    ICollection<ulong>? CategoryIds = null,
    ICollection<string>? Images = null);
