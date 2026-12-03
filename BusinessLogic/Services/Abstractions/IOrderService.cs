using BusinessLogic.Models.Order;
using Repository.Enums.Types;

namespace BusinessLogic.Services.Abstractions;

/// <summary>
/// Service managing customer order history, admin order queries, and strict order lifecycle state transitions.
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Retrieves all orders placed by the user, newest first, for the order history view.
    /// </summary>
    public Task<IReadOnlyList<OrderListingDto>> GetUserOrdersAsync(ulong userId);

    /// <summary>
    /// Retrieves full order details by order number for a specific user (or any order when <paramref name="isAdmin"/> is <c>true</c>).
    /// </summary>
    public Task<OrderDetailDto?> GetOrderByNumberAsync(ulong userId, string orderNumber, bool isAdmin = false);

    /// <summary>
    /// Retrieves full order details by order ID.
    /// </summary>
    public Task<OrderDetailDto?> GetOrderByIdAsync(ulong orderId);

    /// <summary>
    /// Cancels an order when permitted by the order lifecycle state machine. If stock was deducted, restores it atomically.
    /// </summary>
    public Task<bool> CancelOrderAsync(ulong userId, ulong orderId, bool isAdmin = false);

    /// <summary>
    /// Returns the valid next lifecycle statuses reachable from <paramref name="currentStatus"/> for an administrator.
    /// </summary>
    public IReadOnlyList<OrderStatusType> GetAllowedAdminTransitions(OrderStatusType currentStatus);

    /// <summary>
    /// Transitions an order to <paramref name="targetStatus"/>, enforcing role permissions, valid state machine edges,
    /// stock deduction/restoration side effects, audit timestamps, and transactional emails.
    /// </summary>
    public Task<OrderTransitionResult> TransitionOrderStatusAsync(
        ulong orderId,
        OrderStatusType targetStatus,
        ulong actorUserId,
        bool isAdmin);

    /// <summary>
    /// Retrieves all orders for the admin panel, optionally filtered by status, newest first.
    /// </summary>
    public Task<IReadOnlyList<AdminOrderSummaryDto>> GetAllOrdersForAdminAsync(OrderStatusType? statusFilter = null);

    /// <summary>
    /// Computes real-time KPIs and recent orders for the Admin Dashboard.
    /// </summary>
    public Task<AdminDashboardDto> GetAdminDashboardMetricsAsync();
}
