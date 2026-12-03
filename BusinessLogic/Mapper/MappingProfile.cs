using AutoMapper;
using BusinessLogic.Json;
using BusinessLogic.Json.Model;
using BusinessLogic.Models.Address;
using BusinessLogic.Models.CartEntry;
using BusinessLogic.Models.Category;
using BusinessLogic.Models.DeliveryMethod;
using BusinessLogic.Models.Order;
using BusinessLogic.Models.Product;
using BusinessLogic.Models.User;
using Newtonsoft.Json;
using Repository.Entity;

namespace BusinessLogic.Mapper;

/// <summary>
/// Business logic service for AutoMapper configuration.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserCreateModel, User>()
            .ForMember(dest => dest.Settings,
                opt => opt.MapFrom(src => JsonConvert.SerializeObject(new UserSettings(), AppJsonSettings.Default)));

        CreateMap<User, UserReadModel>()
            .ForCtorParam(nameof(UserReadModel.Settings),
                opt => opt.MapFrom(src => JsonConvert.DeserializeObject<UserSettings>(src.Settings, AppJsonSettings.Default)));

        CreateMap<UserUpdateModel, User>()
            .ForMember(dest => dest.Settings,
                opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Settings, AppJsonSettings.Default)));

        CreateMap<ProductCreateModel, Product>()
            .ForMember(dest => dest.Categories,
                opt => opt.MapFrom(src => src.CategoryIds != null
                    ? src.CategoryIds.Distinct().Select(id => new ProductCategory { CategoryId = id }).ToList()
                    : new List<ProductCategory>()))
            .ForMember(dest => dest.Images,
                opt => opt.MapFrom(src => src.Images != null
                    ? src.Images.Where(i => !string.IsNullOrWhiteSpace(i)).Distinct().Select(i => new ProductImage { ImageUrl = i }).ToList()
                    : new List<ProductImage>()));

        CreateMap<Product, ProductReadModel>()
            .ForCtorParam(nameof(ProductReadModel.CategoryIds),
                opt => opt.MapFrom(src => src.Categories != null
                    ? src.Categories
                        .Where(pc => pc.DeletedAt == null && (pc.Category == null || pc.Category.DeletedAt == null))
                        .Select(pc => pc.CategoryId)
                        .ToList()
                    : new List<ulong>()))
            .ForCtorParam(nameof(ProductReadModel.CategoryNames),
                opt => opt.MapFrom(src => src.Categories != null
                    ? src.Categories
                        .Where(pc => pc.DeletedAt == null && pc.Category != null && pc.Category.DeletedAt == null)
                        .Select(pc => pc.Category!.Name)
                        .OrderBy(n => n)
                        .ToList()
                    : new List<string>()))
            .ForCtorParam(nameof(ProductReadModel.Images),
                opt => opt.MapFrom(src => src.Images != null
                    ? src.Images.Where(pi => pi.DeletedAt == null).Select(pi => pi.ImageUrl).ToList()
                    : new List<string>()))
            .ForCtorParam(nameof(ProductReadModel.AverageRating),
                opt => opt.MapFrom(src => ComputeVisibleAverageRating(src.Reviews)))
            .ForCtorParam(nameof(ProductReadModel.ReviewCount),
                opt => opt.MapFrom(src => ComputeVisibleReviewCount(src.Reviews)));

        CreateMap<Product, ProductListingModel>()
            .ForCtorParam(nameof(ProductListingModel.ShortDescription),
                opt => opt.MapFrom(src => src.Description.Length > 100
                    ? src.Description.Substring(0, 100) + "..."
                    : src.Description))
            .ForCtorParam(nameof(ProductListingModel.CategoryIds),
                opt => opt.MapFrom(src => src.Categories != null
                    ? src.Categories
                        .Where(pc => pc.DeletedAt == null && (pc.Category == null || pc.Category.DeletedAt == null))
                        .Select(pc => pc.CategoryId)
                        .ToList()
                    : new List<ulong>()))
            .ForCtorParam(nameof(ProductListingModel.CategoryNames),
                opt => opt.MapFrom(src => src.Categories != null
                    ? src.Categories
                        .Where(pc => pc.DeletedAt == null && pc.Category != null && pc.Category.DeletedAt == null)
                        .Select(pc => pc.Category!.Name)
                        .OrderBy(n => n)
                        .ToList()
                    : new List<string>()))
            .ForCtorParam(nameof(ProductListingModel.FirstImageUrl),
                opt => opt.MapFrom(src => src.Images != null && src.Images.Any(pi => pi.DeletedAt == null)
                    ? src.Images.First(pi => pi.DeletedAt == null).ImageUrl
                    : string.Empty))
            .ForCtorParam(nameof(ProductListingModel.AverageRating),
                opt => opt.MapFrom(src => ComputeVisibleAverageRating(src.Reviews)))
            .ForCtorParam(nameof(ProductListingModel.ReviewCount),
                opt => opt.MapFrom(src => ComputeVisibleReviewCount(src.Reviews)));

        CreateMap<ProductUpdateModel, Product>()
            .ForMember(dest => dest.Categories,
                opt => opt.MapFrom(src => src.CategoryIds != null
                    ? src.CategoryIds.Distinct().Select(id => new ProductCategory { ProductId = src.Id, CategoryId = id }).ToList()
                    : new List<ProductCategory>()))
            .ForMember(dest => dest.Images,
                opt => opt.MapFrom(src => src.Images != null
                    ? src.Images.Where(i => !string.IsNullOrWhiteSpace(i)).Distinct().Select(i => new ProductImage { ProductId = src.Id, ImageUrl = i }).ToList()
                    : new List<ProductImage>()));

        CreateMap<CartEntryCreateModel, CartEntry>();
        CreateMap<CartEntry, CartEntryReadModel>()
            .ForCtorParam(nameof(CartEntryReadModel.Product),
                opt => opt.MapFrom(src => src.Product));
        CreateMap<CartEntryUpdateModel, CartEntry>();

        // Address mappings
        CreateMap<Address, AddressDto>();
        CreateMap<AddressCreateModel, Address>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // DeliveryMethod mappings
        CreateMap<DeliveryMethod, DeliveryMethodDto>();

        // Category mappings
        CreateMap<Category, CategoryDto>()
            .ForCtorParam(nameof(CategoryDto.ProductCount),
                opt => opt.MapFrom(src => src.Products != null
                    ? src.Products.Count(pc => pc.DeletedAt == null && (pc.Product == null || pc.Product.DeletedAt == null))
                    : 0));

        // Order mappings
        CreateMap<OrderItem, OrderItemDto>()
            .ForCtorParam(nameof(OrderItemDto.TotalPrice),
                opt => opt.MapFrom(src => src.UnitPrice * src.Quantity));

        CreateMap<Order, OrderListingDto>()
            .ForCtorParam(nameof(OrderListingDto.ItemCount),
                opt => opt.MapFrom(src => src.Items.Count))
            .ForCtorParam(nameof(OrderListingDto.Items),
                opt => opt.MapFrom(src => src.Items));

        CreateMap<Order, OrderDetailDto>()
            .ForCtorParam(nameof(OrderDetailDto.Items),
                opt => opt.MapFrom(src => src.Items))
            .ForCtorParam(nameof(OrderDetailDto.CustomerName),
                opt => opt.MapFrom(src => src.User != null ? src.User.Name : src.ShippingFullName))
            .ForCtorParam(nameof(OrderDetailDto.CustomerEmail),
                opt => opt.MapFrom(src => src.User != null ? src.User.Email : null));
    }

    private static double ComputeVisibleAverageRating(ICollection<Review>? reviews)
    {
        if (reviews == null)
        {
            return 0.0;
        }

        var visible = reviews.Where(r => !r.IsHidden).ToList();
        return visible.Count == 0
            ? 0.0
            : Math.Round(visible.Average(r => r.Rating), 2, MidpointRounding.AwayFromZero);
    }

    private static int ComputeVisibleReviewCount(ICollection<Review>? reviews)
    {
        return reviews?.Count(r => !r.IsHidden) ?? 0;
    }
}
