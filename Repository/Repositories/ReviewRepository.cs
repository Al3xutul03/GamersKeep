using Microsoft.EntityFrameworkCore;
using Repository.Entity;
using Repository.Repositories.Abstractions;
using Repository.Repositories.Generic;

namespace Repository.Repositories;

/// <summary>
/// Repository implementation for verified product reviews.
/// </summary>
/// <param name="context">The database context to use.</param>
public class ReviewRepository(DbContext context) : BaseRepository<ulong, Review>(context, "Id"), IReviewRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Review>> GetVisibleByProductIdAsync(ulong productId)
    {
        return await _dbSet
            .Include(r => r.User)
            .Where(r => r.ProductId == productId && !r.IsHidden)
            .OrderByDescending(r => r.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Review>> GetVisibleByProductsAsync(IReadOnlyCollection<ulong> productIds)
    {
        if (productIds.Count == 0)
        {
            return [];
        }

        return await _dbSet
            .AsNoTracking()
            .Where(r => productIds.Contains(r.ProductId) && !r.IsHidden)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Review?> GetByUserAndProductAsync(ulong userId, ulong productId)
    {
        return await _dbSet
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Review>> GetAllForAdminAsync(bool? isHidden = null, ulong? productId = null)
    {
        var query = _dbSet
            .Include(r => r.User)
            .Include(r => r.Product)
            .AsNoTracking()
            .AsQueryable();

        if (isHidden.HasValue)
        {
            query = query.Where(r => r.IsHidden == isHidden.Value);
        }

        if (productId.HasValue)
        {
            query = query.Where(r => r.ProductId == productId.Value);
        }

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Review?> GetByIdWithDetailsAsync(ulong reviewId)
    {
        return await _dbSet
            .Include(r => r.User)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == reviewId);
    }
}
