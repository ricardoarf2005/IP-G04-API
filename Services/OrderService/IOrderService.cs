using AssetLog.Api.DTOs;
using AssetLog.Api.DTOs.Tracking;
using AssetLog.Api.Models.Enums;

namespace AssetLog.Api.Services.OrderService
{
    public interface IOrderService
    {
        Task<List<OrderSummaryDto>> GetUserOrdersAsync(int userId, CancellationToken cancellationToken = default);
        Task<List<OrderSummaryDto>> GetApproverOrdersAsync(int approverId, CancellationToken cancellationToken = default);
        Task<List<OrderSummaryDto>> GetOrdersByStatusAsync(StatusEnum status, CancellationToken cancellationToken = default);
        Task<OrderDetailDto?> GetOrderDetailsAsync(int orderId, int? userId = null, CancellationToken cancellationToken = default);
        Task<OrderDetailDto> CreateOrderAsync(int userId, CreateOrderRequestDto request, CancellationToken cancellationToken = default);
        Task<OrderDetailDto> UpdateOrderStatusAsync(int orderId, int currentUserId, UpdateOrderStatusRequestDto request, CancellationToken cancellationToken = default);
        Task<OrderDetailDto> UpdateExpectedDeliveryDateAsync(int orderId, int approverId, UpdateExpectedDeliveryDateRequestDto request, CancellationToken cancellationToken = default);
        Task<OrderDetailDto> UpdateExpectedPickupDateAsync(int orderId, int requesterId, UpdateExpectedPickupDateRequestDto request, CancellationToken cancellationToken = default);
        Task<List<TrackingNotificationDto>> GetUserNotificationsAsync(int userId, bool? isRead = null, CancellationToken cancellationToken = default);
        Task<TrackingNotificationDto?> MarkNotificationAsReadAsync(int trackingId, int currentUserId, CancellationToken cancellationToken = default);
        Task<int> MarkUserNotificationsAsReadAsync(int userId, List<int>? trackingIds = null, CancellationToken cancellationToken = default);
    }
}
