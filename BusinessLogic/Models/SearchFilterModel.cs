using BusinessLogic.Enums.Types;
using Repository.Enums.Types;

namespace BusinessLogic.Models;

#pragma warning disable CS0618
public record SearchFilterModel(
    string SearchQuery = "",
    AgeRatingType? AgeRating = null,
    ulong? CategoryId = null,
    string? CategorySlug = null,
    SortByType SortBy = SortByType.None,
    bool SortDescending = false,
    bool IncludeOutOfStock = false,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    CategoryType? Category = null);
#pragma warning restore CS0618
