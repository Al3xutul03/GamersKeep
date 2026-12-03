using AutoMapper;
using BusinessLogic.Exceptions;
using BusinessLogic.Models.Order;
using BusinessLogic.Services.Abstractions;
using Microsoft.Extensions.Logging;
using Repository.Entity;
using Repository.Enums.Behaviours;
using Repository.Enums.Types;
using Repository.Repositories.Abstractions;

namespace BusinessLogic.Services;

/// <summary>
/// Service managing customer order history, admin order queries, and strict order lifecycle state transitions.
/// </summary>
public class OrderService(
    IMapper mapper,
    IOrderRepository orderRepository,
    IStockService stockService,
    IEmailService emailService,
    IUserRepository userRepository,
    ILogger<OrderService> logger,
    ICartService? cartService = null,
    IProductService? productService = null) : IOrderService
{
    private readonly IMapper _mapper = mapper;
    private readonly IOrderRepository _orderRepository = orderRepository;
    private readonly IStockService _stockService = stockService;
    private readonly IEmailService _emailService = emailService;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ILogger<OrderService> _logger = logger;
    private readonly ICartService? _cartService = cartService;
    private readonly IProductService? _productService = productService;

    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderListingDto>> GetUserOrdersAsync(ulong userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);
        return orders.Select(_mapper.Map<OrderListingDto>).ToList();
    }

    /// <inheritdoc />
    public async Task<OrderDetailDto?> GetOrderByNumberAsync(ulong userId, string orderNumber, bool isAdmin = false)
    {
        var order = isAdmin
            ? await _orderRepository.GetByOrderNumberWithDetailsAsync(orderNumber)
            : await _orderRepository.GetUserOrderByNumberAsync(userId, orderNumber);

        return order != null ? _mapper.Map<OrderDetailDto>(order) : null;
    }

    /// <inheritdoc />
    public async Task<OrderDetailDto?> GetOrderByIdAsync(ulong orderId)
    {
        var order = await _orderRepository.GetWithDetailsAsync(orderId);
        return order != null ? _mapper.Map<OrderDetailDto>(order) : null;
    }

    /// <inheritdoc />
    public IReadOnlyList<OrderStatusType> GetAllowedAdminTransitions(OrderStatusType currentStatus) =>
        GetAllowedTransitionsForStatus(currentStatus);

    public static IReadOnlyList<OrderStatusType> GetAllowedTransitionsForStatus(OrderStatusType currentStatus) =>
        currentStatus switch
        {
            OrderStatusType.Unpaid => [OrderStatusType.Paid, OrderStatusType.Cancelled],
            OrderStatusType.Paid => [OrderStatusType.Shipped, OrderStatusType.Cancelled],
            OrderStatusType.Shipped => [OrderStatusType.Delivered],
            OrderStatusType.Delivered => [],
            OrderStatusType.Cancelled => [],
            _ => []
        };

    /// <inheritdoc />
    public async Task<bool> CancelOrderAsync(ulong userId, ulong orderId, bool isAdmin = false)
    {
        var existing = await _orderRepository.GetWithItemsAsync(orderId);
        if (existing == null)
        {
            return false;
        }

        if (!isAdmin && existing.UserId != userId)
        {
            _logger.LogWarning("User {UserId} attempted to cancel order {OrderId} belonging to user {OwnerId}.", userId, orderId, existing.UserId);
            return false;
        }

        if (existing.Status == OrderStatusType.Cancelled)
        {
            return true;
        }

        var result = await TransitionOrderStatusAsync(orderId, OrderStatusType.Cancelled, userId, isAdmin);
        return result.Success;
    }

    /// <inheritdoc />
    public async Task<OrderTransitionResult> TransitionOrderStatusAsync(
        ulong orderId,
        OrderStatusType targetStatus,
        ulong actorUserId,
        bool isAdmin)
    {
        var order = await _orderRepository.GetWithItemsAsync(orderId);
        if (order == null)
        {
            return new OrderTransitionResult(false, "Comanda nu a fost găsită.", null);
        }

        if (!isAdmin)
        {
            if (order.UserId != actorUserId)
            {
                _logger.LogWarning(
                    "User {ActorUserId} attempted to change status of order {OrderId} belonging to user {OwnerId}.",
                    actorUserId, orderId, order.UserId);
                return new OrderTransitionResult(false, "Nu ai permisiunea de a modifica această comandă.", order.Status);
            }

            if (targetStatus != OrderStatusType.Cancelled)
            {
                _logger.LogWarning(
                    "Non-admin user {ActorUserId} attempted admin-only transition {From} -> {To} on order {OrderId}.",
                    actorUserId, order.Status, targetStatus, orderId);
                return new OrderTransitionResult(false, "Doar administratorii pot efectua această tranziție de status.", order.Status);
            }
        }

        if (order.Status == targetStatus)
        {
            return new OrderTransitionResult(false, $"Comanda are deja statusul '{targetStatus}'.", order.Status);
        }

        var allowed = GetAllowedTransitionsForStatus(order.Status);
        if (!allowed.Contains(targetStatus))
        {
            _logger.LogWarning(
                "Rejected invalid order status transition {From} -> {To} for order {OrderNumber} (ID: {OrderId}).",
                order.Status, targetStatus, order.OrderNumber, orderId);
            return new OrderTransitionResult(
                false,
                $"Tranziția de la '{order.Status}' la '{targetStatus}' nu este permisă.",
                order.Status);
        }

        var now = DateTime.UtcNow;

        switch (targetStatus)
        {
            case OrderStatusType.Paid:
                try
                {
                    await _stockService.DecreaseStockForOrderAsync(orderId);
                }
                catch (InsufficientStockException ex)
                {
                    _logger.LogWarning(ex, "Cannot transition order {OrderNumber} to Paid due to insufficient stock.", order.OrderNumber);
                    return new OrderTransitionResult(false, ex.Message, order.Status);
                }

                order.Status = OrderStatusType.Paid;
                order.PaidAt = now;
                order.UpdatedAt = now;
                await _orderRepository.SaveAsync();

                if (_cartService != null)
                {
                    try
                    {
                        await _cartService.ClearCartAsync(order.UserId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to clear cart for user {UserId} after admin marked order {OrderNumber} as Paid.", order.UserId, order.OrderNumber);
                    }
                }

                await TrySendOrderEmailAsync(order, sendConfirmation: true);
                break;

            case OrderStatusType.Shipped:
                order.Status = OrderStatusType.Shipped;
                order.ShippedAt = now;
                order.UpdatedAt = now;
                await _orderRepository.SaveAsync();
                break;

            case OrderStatusType.Delivered:
                order.Status = OrderStatusType.Delivered;
                order.DeliveredAt = now;
                order.UpdatedAt = now;
                await _orderRepository.SaveAsync();
                break;

            case OrderStatusType.Cancelled:
                order.Status = OrderStatusType.Cancelled;
                order.CancelledAt = now;
                order.UpdatedAt = now;
                await _orderRepository.SaveAsync();

                await _stockService.RestoreStockForOrderAsync(orderId);
                await TrySendOrderEmailAsync(order, sendConfirmation: false);
                break;

            default:
                return new OrderTransitionResult(false, $"Statusul țintă '{targetStatus}' nu este suportat.", order.Status);
        }

        _logger.LogInformation(
            "Order {OrderNumber} (ID: {OrderId}) transitioned to {TargetStatus} by actor {ActorUserId} (isAdmin={IsAdmin}).",
            order.OrderNumber, orderId, targetStatus, actorUserId, isAdmin);

        return new OrderTransitionResult(true, null, order.Status);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<AdminOrderSummaryDto>> GetAllOrdersForAdminAsync(OrderStatusType? statusFilter = null)
    {
        var orders = await _orderRepository.GetAllWithCustomerAsync(statusFilter);
        return orders.Select(MapToAdminSummary).ToList();
    }

    /// <inheritdoc />
    public async Task<AdminDashboardDto> GetAdminDashboardMetricsAsync()
    {
        var allOrders = await _orderRepository.GetAllWithCustomerAsync(status: null);
        var utcToday = DateTime.UtcNow.Date;
        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);

        var ordersToday = allOrders.Count(o => o.CreatedAt >= utcToday);
        var revenueLast7Days = allOrders
            .Where(o => o.CreatedAt >= sevenDaysAgo &&
                        o.Status is OrderStatusType.Paid or OrderStatusType.Shipped or OrderStatusType.Delivered)
            .Sum(o => o.Total);
        var awaitingShipment = allOrders.Count(o => o.Status == OrderStatusType.Paid);
        var lowStockCount = _productService != null
            ? await _productService.GetLowStockCountAsync(threshold: 5)
            : 0;

        var recentOrders = allOrders
            .Take(5)
            .Select(MapToAdminSummary)
            .ToList();

        return new AdminDashboardDto(
            ordersToday,
            revenueLast7Days,
            awaitingShipment,
            lowStockCount,
            recentOrders);
    }

    private static AdminOrderSummaryDto MapToAdminSummary(Order order) =>
        new(
            order.Id,
            order.OrderNumber,
            order.User?.Name ?? order.ShippingFullName,
            order.User?.Email ?? string.Empty,
            order.CreatedAt,
            order.Total,
            order.Status,
            GetAllowedTransitionsForStatus(order.Status));

    private async Task TrySendOrderEmailAsync(Order order, bool sendConfirmation)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(order.UserId, IncludeBehaviour.NoInclude);
            if (user == null || string.IsNullOrWhiteSpace(user.Email))
            {
                return;
            }

            if (sendConfirmation)
            {
                await _emailService.SendOrderConfirmationEmailAsync(order, user.Email);
            }
            else
            {
                await _emailService.SendOrderCancellationEmailAsync(order, user.Email);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to enqueue order {EmailType} email for order {OrderNumber}.",
                sendConfirmation ? "confirmation" : "cancellation",
                order.OrderNumber);
        }
    }
}
