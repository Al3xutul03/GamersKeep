using Repository.Entity;
using Repository.Enums.Types;
using Repository.Repositories.Generic;

namespace Repository.Repositories.Abstractions;

/// <summary>
/// Order repository interface for customer orders.
/// </summary>
public interface IOrderRepository : IBaseRepository<ulong, Order>
{
    /// <summary>
    /// Read all orders of a user, newest first, including their items.
    /// </summary>
    public Task<IEnumerable<Order>> GetByUserIdAsync(ulong userId);

    /// <summary>
    /// Read an order by its public order number, including its items,
    /// only if it belongs to the given user.
    /// </summary>
    public Task<Order?> GetUserOrderByNumberAsync(ulong userId, string orderNumber);

    /// <summary>
    /// Read any order by its public order number, including its items and customer (for admin views).
    /// </summary>
    public Task<Order?> GetByOrderNumberWithDetailsAsync(string orderNumber);

    /// <summary>
    /// Read all orders across all users, newest first, including customer and items, optionally filtered by status.
    /// </summary>
    public Task<IReadOnlyList<Order>> GetAllWithCustomerAsync(OrderStatusType? status = null);

    /// <summary>
    /// Read an order by its Stripe Checkout Session id, including its items.
    /// Used by the Stripe webhook.
    /// </summary>
    public Task<Order?> GetByStripeSessionIdAsync(string sessionId);

    /// <summary>
    /// Read an order by its id, including its items.
    /// </summary>
    public Task<Order?> GetWithItemsAsync(ulong orderId);

    /// <summary>
    /// Read an order by its id, including its items and the customer.
    /// </summary>
    public Task<Order?> GetWithDetailsAsync(ulong orderId);

    /// <summary>
    /// Check whether an order number is already in use.
    /// </summary>
    public Task<bool> OrderNumberExistsAsync(string orderNumber);

    /// <summary>
    /// Check whether a user has at least one delivered order containing the given product.
    /// Used to verify eligibility before submitting or updating a product review.
    /// </summary>
    public Task<bool> HasUserDeliveredProductAsync(ulong userId, ulong productId);
}
