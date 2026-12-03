using Repository.Enums.Types;

namespace BusinessLogic.Models.Order;

/// <summary>
/// Data transfer object for a line item within an order.
/// </summary>
public record OrderItemDto(
    ulong ProductId,
    string ProductName,
    decimal UnitPrice,
    uint Quantity,
    decimal TotalPrice);

/// <summary>
/// Data transfer object for order history listings.
/// </summary>
public record OrderListingDto(
    ulong Id,
    string OrderNumber,
    OrderStatusType Status,
    DateTime CreatedAt,
    decimal Subtotal,
    decimal DeliveryCost,
    decimal Total,
    int ItemCount,
    IReadOnlyList<OrderItemDto> Items);

/// <summary>
/// Data transfer object for full order details and receipts.
/// </summary>
public record OrderDetailDto(
    ulong Id,
    string OrderNumber,
    OrderStatusType Status,
    DateTime CreatedAt,
    DateTime? PaidAt,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    DateTime? CancelledAt,
    string ShippingFullName,
    string ShippingPhone,
    string ShippingStreet,
    string ShippingCity,
    string ShippingCounty,
    string ShippingPostalCode,
    string DeliveryMethodName,
    decimal DeliveryCost,
    decimal Subtotal,
    decimal Total,
    IReadOnlyList<OrderItemDto> Items,
    string? CustomerName = null,
    string? CustomerEmail = null);

/// <summary>
/// Result of attempting an order lifecycle status transition.
/// </summary>
public record OrderTransitionResult(
    bool Success,
    string? ErrorMessage,
    OrderStatusType? NewStatus);

/// <summary>
/// Summary row for admin order tables with allowed next lifecycle transitions.
/// </summary>
public record AdminOrderSummaryDto(
    ulong Id,
    string OrderNumber,
    string CustomerName,
    string CustomerEmail,
    DateTime CreatedAt,
    decimal Total,
    OrderStatusType Status,
    IReadOnlyList<OrderStatusType> AllowedTransitions);

/// <summary>
/// Live database-backed metrics and recent orders for the Admin Dashboard.
/// </summary>
public record AdminDashboardDto(
    int OrdersToday,
    decimal RevenueLast7Days,
    int AwaitingShipment,
    int LowStockCount,
    IReadOnlyList<AdminOrderSummaryDto> RecentOrders);
