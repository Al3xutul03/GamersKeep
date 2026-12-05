using Repository.Entity;
using Repository.Repositories.Generic;

namespace Repository.Repositories.Abstractions;

public interface IReviewRepository : IBaseRepository<ulong, Review>
{
    Task<IReadOnlyList<Review>> GetVisibleByProductAsync(ulong productId);

    Task<IReadOnlyList<Review>> GetVisibleByProductsAsync(IReadOnlyCollection<ulong> productIds);

    Task<IReadOnlyList<Review>> GetAllWithDetailsAsync();

    Task<Review?> GetByUserAndProductAsync(ulong userId, ulong productId);

    Task<bool> HasPurchasedAsync(ulong userId, ulong productId);
}
