using BusinessLogic.Models.Category;
using BusinessLogic.Models.Order;
using BusinessLogic.Models.Product;
using BusinessLogic.Models.Review;
using Repository.Enums.Types;
using System.ComponentModel.DataAnnotations;

namespace Application.Models.Admin;

public record AdminDashboardViewModel(
    int OrdersToday,
    decimal RevenueLast7Days,
    int AwaitingShipment,
    int LowStockCount,
    IReadOnlyList<AdminOrderSummaryDto> RecentOrders);

public record AdminOrdersViewModel(
    IReadOnlyList<AdminOrderSummaryDto> Orders,
    OrderStatusType? ActiveStatus);

public record AdminOrderDetailsViewModel(
    OrderDetailDto Order,
    IReadOnlyList<OrderStatusType> AllowedTransitions);

public record AdminProductsViewModel(
    IReadOnlyList<ProductListingModel> Products,
    IReadOnlyList<CategoryDto> Categories,
    string? SearchQuery,
    ulong? CategoryId);

public class AdminProductFormViewModel
{
    public ulong? Id { get; set; }

    [Required(ErrorMessage = "Numele produsului este obligatoriu.")]
    [StringLength(255, ErrorMessage = "Numele nu poate depăși 255 de caractere.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public AgeRatingType AgeRating { get; set; } = AgeRatingType.SevenPlus;

    [Required(ErrorMessage = "Descrierea este obligatorie.")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 999999.99, ErrorMessage = "Prețul trebuie să fie cel puțin 0 RON.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stocul nu poate fi negativ.")]
    public uint Stock { get; set; }

    public List<ulong> SelectedCategoryIds { get; set; } = [];

    public List<string> ExistingImages { get; set; } = [];

    public List<string> RemovedImages { get; set; } = [];

    public List<IFormFile>? NewImages { get; set; }

    public IReadOnlyList<CategoryDto> AvailableCategories { get; set; } = [];

    public bool IsEdit => Id.HasValue;
}

public class AdminCategoryFormViewModel
{
    public ulong? Id { get; set; }

    [Required(ErrorMessage = "Numele categoriei este obligatoriu.")]
    [StringLength(100, ErrorMessage = "Numele nu poate depăși 100 de caractere.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Slug-ul nu poate depăși 100 de caractere.")]
    public string? Slug { get; set; }

    [Required(ErrorMessage = "Descrierea categoriei este obligatorie.")]
    public string Description { get; set; } = string.Empty;
}

public record AdminCategoriesViewModel(
    IReadOnlyList<CategoryDto> Categories,
    AdminCategoryFormViewModel NewCategory);

public record AdminReviewsViewModel(
    IReadOnlyList<AdminReviewDto> Reviews,
    bool? IsHiddenFilter,
    ulong? ProductIdFilter);
