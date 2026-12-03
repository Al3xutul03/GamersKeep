using Repository.Entity;
using Repository.Enums.Behaviours;
using Repository.Repositories.Generic;

namespace Repository.Repositories.Abstractions;

/// <summary>
/// CartEntry repository interface for user cart entry information from the database.
/// </summary>
public interface ICartEntryRepository : IBaseRepository<(ulong UserId, ulong ProductId), CartEntry>
{
    /// <summary>
    /// Read all cart entries belonging to a specific user.
    /// </summary>
    public Task<IEnumerable<CartEntry>> GetByUserIdAsync(
        ulong userId,
        IncludeBehaviour behavior = IncludeBehaviour.NoInclude,
        Func<IQueryable<CartEntry>, IQueryable<CartEntry>>? includes = null);

    /// <summary>
    /// Removes all cart entries referencing a specific product (used when a product is soft-deleted).
    /// </summary>
    public Task RemoveByProductIdAsync(ulong productId);
}
