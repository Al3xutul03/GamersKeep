using Microsoft.EntityFrameworkCore;
using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories.Abstractions;
using Repository.Repositories.Generic;

namespace Repository.Repositories;

public class ReviewRepository(DbContext context) : BaseRepository<ulong, Review>(context, "Id"), IReviewRepository
{
    public async Task<IReadOnlyList<Review>> GetVisibleByProductAsync(ulong productId) =>
        await _dbSet.AsNoTracking()
            .Include(r => r.User)
            .Where(r => r.ProductId == productId && !r.IsHidden)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<IReadOnlyList<Review>> GetVisibleByProductsAsync(IReadOnlyCollection<ulong> productIds) =>
        await _dbSet.AsNoTracking()
            .Where(r => productIds.Contains(r.ProductId) && !r.IsHidden)
            .ToListAsync();

    public async Task<IReadOnlyList<Review>> GetAllWithDetailsAsync() =>
        await _dbSet.AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Product)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<Review?> GetByUserAndProductAsync(ulong userId, ulong productId) =>
        await _dbSet.FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);

    public async Task<bool> HasPurchasedAsync(ulong userId, ulong productId) =>
        await _context.Set<Order>().AnyAsync(o =>
            o.UserId == userId &&
            (o.Status == OrderStatusType.Paid ||
             o.Status == OrderStatusType.Shipped ||
             o.Status == OrderStatusType.Delivered) &&
            o.Items.Any(i => i.ProductId == productId));
}
