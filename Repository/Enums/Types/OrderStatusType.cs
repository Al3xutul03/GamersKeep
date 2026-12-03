namespace Repository.Enums.Types;

/// <summary>
/// Lifecycle status of an <see cref="Entity.Order"/>.
/// </summary>
public enum OrderStatusType
{
    /// <summary>
    /// Newly placed order awaiting payment confirmation.
    /// </summary>
    Unpaid,

    /// <summary>
    /// Payment confirmed (via Stripe webhook or admin confirmation).
    /// Stock has been deducted for the order items.
    /// </summary>
    Paid,

    /// <summary>
    /// Order has been handed over to the courier / shipped to the customer.
    /// </summary>
    Shipped,

    /// <summary>
    /// Order has been delivered to the customer (terminal state).
    /// </summary>
    Delivered,

    /// <summary>
    /// Order was cancelled (terminal state). If it had been paid, stock is restored.
    /// </summary>
    Cancelled,
}
