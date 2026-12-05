using AssetLog.Api.DTOs;
using AssetLog.Api.DTOs.Tracking;
using AssetLog.Api.Models;
using AssetLog.Api.Models.Enums;
using AssetLog.Api.Repositories.EquipmentRepository;
using AssetLog.Api.Repositories.OrderRepository;
using AssetLog.Api.Repositories.TrackingRepository;
using AssetLog.Api.Repositories.UserRepository;
using AssetLog.Api.Services.EmailService;

namespace AssetLog.Api.Services.OrderService
{
    public class OrderService(IOrderRepository orderRepository, ITrackingRepository trackingRepository,
            IUserRepository userRepository, IEquipmentRepository equipmentRepository, IEmailService emailService) : IOrderService
    {
        private static readonly Dictionary<StatusEnum, HashSet<StatusEnum>> AllowedItTransitions = new()
        {
            [StatusEnum.OPENED] = [StatusEnum.PENDING, StatusEnum.APPROVED, StatusEnum.REJECTED],
            [StatusEnum.PENDING] = [StatusEnum.APPROVED, StatusEnum.REJECTED],
            [StatusEnum.BLOCKED] = [StatusEnum.APPROVED, StatusEnum.REJECTED],
            [StatusEnum.APPROVED] = [StatusEnum.ONGOING, StatusEnum.CLOSED],
            [StatusEnum.ONGOING] = [StatusEnum.RETURNED],
            [StatusEnum.RETURNED] = [StatusEnum.CLOSED, StatusEnum.RETURNREJECTED]
        };

        private static bool IsTerminalStatus(StatusEnum status) =>
            status is StatusEnum.CLOSED or StatusEnum.REJECTED or StatusEnum.RETURNREJECTED;
        public async Task<List<OrderSummaryDto>> GetUserOrdersAsync(int userId, CancellationToken cancellationToken = default)
        {
            var orders = await orderRepository.GetUserOrdersAsync(userId, cancellationToken);
            return orders.Select(MapToSummaryDto).ToList();
        }

        public async Task<List<OrderSummaryDto>> GetApproverOrdersAsync(int approverId, CancellationToken cancellationToken = default)
        {
            var orders = await orderRepository.GetApproverOrdersAsync(approverId, cancellationToken);
            return orders.Select(MapToSummaryDto).ToList();
        }

        public async Task<List<OrderSummaryDto>> GetOrdersByStatusAsync(StatusEnum status, CancellationToken cancellationToken = default)
        {
            var orders = await orderRepository.GetOrdersByStatusAsync(status, cancellationToken);
            return orders.Select(MapToSummaryDto).ToList();
        }

        public async Task<OrderDetailDto?> GetOrderDetailsAsync(int orderId, int? userId = null, CancellationToken cancellationToken = default)
        {
            var order = await orderRepository.GetOrderByIdWithDetailsAsync(orderId, cancellationToken);
            if (order is null)
            {
                return null;
            }

            if (userId.HasValue && order.UserId != userId.Value)
            {
                return null;
            }

            return MapToDetailDto(order);
        }

        public async Task<OrderDetailDto> CreateOrderAsync(CreateOrderRequestDto request, CancellationToken cancellationToken = default)
        {
            var user = await userRepository.GetUserById(request.UserId, cancellationToken)
                ?? throw new KeyNotFoundException($"User with ID {request.UserId} was not found.");

            if (request.Items is null || request.Items.Count == 0)
            {
                throw new ArgumentException("Order must contain at least one item.");
            }

            var equipmentIds = request.Items.Select(i => i.EquipmentId).Distinct().ToList();
            var equipments = await equipmentRepository.GetEquipmentsByIds(equipmentIds, cancellationToken);

            if (equipments.Count != equipmentIds.Count)
            {
                var foundIds = equipments.Select(e => e.Id).ToHashSet();
                var missingIds = equipmentIds.Where(id => !foundIds.Contains(id));
                throw new KeyNotFoundException($"Equipment(s) not found: {string.Join(", ", missingIds)}.");
            }

            var inactiveEquipments = equipments.Where(e => !e.IsActive).ToList();
            if (inactiveEquipments.Count > 0)
            {
                throw new InvalidOperationException($"Cannot order inactive equipment(s): {string.Join(", ", inactiveEquipments.Select(e => e.Name))}.");
            }

            var outOfStockEquipments = equipments.Where(e => e.Stock <= 0).ToList();
            if (outOfStockEquipments.Count > 0)
            {
                throw new InvalidOperationException($"Cannot order out-of-stock equipment(s): {string.Join(", ", outOfStockEquipments.Select(e => e.Name))}.");
            }

            var now = DateTime.UtcNow;
            if (request.ExpectedDeliveryDate.HasValue && request.ExpectedDeliveryDate.Value.Date < now.Date)
            {
                throw new ArgumentException("A data de entrega expectável não pode ser anterior à data atual.");
            }
            var order = new Order
            {
                UserId = user.Id,
                ApproverId = null,
                CreationDate = now,
                Status = StatusEnum.OPENED,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate ?? now.AddDays(7),
                OrderItems = request.Items
                    .GroupBy(i => i.EquipmentId)
                    .Select(g => new OrderItem
                    {
                        EquipmentId = g.Key,
                        Quantity = g.Sum(x => x.Quantity)
                    })
                    .ToList()
            };

            await orderRepository.AddOrderAsync(order, cancellationToken);
            await orderRepository.SaveChangesAsync(cancellationToken);

            var createdOrder = await orderRepository.GetOrderByIdWithDetailsAsync(order.Id, cancellationToken);
            return MapToDetailDto(createdOrder!);
        }

        public async Task<OrderDetailDto> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusRequestDto request, CancellationToken cancellationToken = default)
        {
            var order = await orderRepository.GetOrderByIdWithDetailsAsync(orderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Order with ID {orderId} was not found.");

            var approver = await userRepository.GetUserById(request.ApproverId, cancellationToken)
                ?? throw new KeyNotFoundException($"Approver with ID {request.ApproverId} was not found.");

            var stockAlertMessages = new List<string>();

            var previousStatus = order.Status;
            var targetStatus = request.Status;

            if (IsTerminalStatus(previousStatus))
            {
                throw new InvalidOperationException($"Não é possível alterar o estado de um pedido que já se encontra no estado terminal {previousStatus}.");
            }

            bool isRequesterCancelling = approver.Id == order.UserId;
            if (isRequesterCancelling)
            {
                var canCancel = targetStatus == StatusEnum.CLOSED &&
                    (previousStatus == StatusEnum.OPENED || previousStatus == StatusEnum.PENDING || previousStatus == StatusEnum.BLOCKED);

                if (!canCancel)
                {
                    throw new InvalidOperationException("O colaborador apenas pode cancelar (CLOSED) o seu próprio pedido antes de este ser aprovado.");
                }

                if (string.IsNullOrWhiteSpace(request.Comments))
                {
                    throw new ArgumentException("É obrigatório indicar um motivo nos comentários para cancelar o pedido.");
                }
            }
            else
            {
                if (order.ApproverId.HasValue && order.ApproverId.Value != approver.Id)
                {
                    throw new InvalidOperationException($"Apenas o aprovador atribuído ({order.Approver?.Name ?? $"#{order.ApproverId}"}) pode alterar o estado deste pedido.");
                }

                if (approver.Department != DepartmentEnum.IT ||
                    (approver.Role != RoleEnum.MANAGER && approver.Role != RoleEnum.EMPLOYEE))
                {
                    throw new InvalidOperationException("O aprovador tem de pertencer ao departamento de IT com perfil Manager ou Employee.");
                }

                if (!AllowedItTransitions.TryGetValue(previousStatus, out var allowedTargets) ||
                    !allowedTargets.Contains(targetStatus))
                {
                    throw new InvalidOperationException($"Transição de estado inválida de {previousStatus} para {targetStatus}.");
                }

                if (targetStatus == StatusEnum.REJECTED && string.IsNullOrWhiteSpace(request.Comments))
                {
                    throw new ArgumentException("É obrigatório indicar um motivo nos comentários para rejeitar o pedido.");
                }

                if (targetStatus == StatusEnum.RETURNREJECTED && string.IsNullOrWhiteSpace(request.Comments))
                {
                    throw new ArgumentException("É obrigatório indicar um motivo nos comentários para rejeitar a devolução.");
                }

                order.ApproverId = approver.Id;
                order.Approver = approver;
            }

            string notificationMessage;

            if (targetStatus == StatusEnum.APPROVED && previousStatus != StatusEnum.APPROVED)
            {
                var insufficientItems = order.OrderItems
                    .Where(oi => oi.Equipment.Stock < oi.Quantity)
                    .ToList();

                if (insufficientItems.Count > 0)
                {
                    targetStatus = StatusEnum.BLOCKED;
                    var itemNames = string.Join(", ", insufficientItems.Select(i => $"{i.Equipment.Name} (requested: {i.Quantity}, available: {i.Equipment.Stock})"));
                    notificationMessage = $"Order #{order.Id} was blocked due to insufficient stock for: {itemNames}.";

                    foreach (var item in insufficientItems)
                    {
                        //Vale a pena?
                        //stockAlertMessages.Add($"Insufficient stock for '{item.Equipment.Name}' on Order #{order.Id}. Requested: {item.Quantity}, Available: {item.Equipment.Stock}.");

                        await orderRepository.AddStockNotificationAsync(new StockNotification
                        {
                            ApproverId = approver.Id,
                            EquipmentId = item.EquipmentId,
                            IsRead = false,
                            Message = $"Insufficient stock for '{item.Equipment.Name}' on Order #{order.Id}. Requested: {item.Quantity}, Available: {item.Equipment.Stock}."
                        }, cancellationToken);
                    }
                }
                else
                {
                    foreach (var item in order.OrderItems)
                    {
                        item.Equipment.Stock -= item.Quantity;

                        if (item.Equipment.Stock <= item.Equipment.MinStock)
                        {
                            stockAlertMessages.Add(
                                $"'{item.Equipment.Name}' is low on stock. " +
                                $"Current: {item.Equipment.Stock}; minimum: {item.Equipment.MinStock}.");

                            await orderRepository.AddStockNotificationAsync(new StockNotification
                            {
                                ApproverId = approver.Id,
                                EquipmentId = item.EquipmentId,
                                IsRead = false,
                                Message = $"Low stock alert for '{item.Equipment.Name}'. Current stock: {item.Equipment.Stock} (MinStock: {item.Equipment.MinStock})."
                            }, cancellationToken);
                        }
                    }

                    notificationMessage = $"Order #{order.Id} status updated to {targetStatus} by {approver.Name}.";
                }
            }
            else if (targetStatus == StatusEnum.RETURNED && previousStatus != StatusEnum.RETURNED)
            {
                notificationMessage = $"Order #{order.Id} items were returned and status updated to {targetStatus} by {approver.Name}.";
            }
            else if (targetStatus == StatusEnum.CLOSED &&
                     previousStatus != StatusEnum.CLOSED &&
                     (previousStatus == StatusEnum.RETURNED || previousStatus == StatusEnum.APPROVED))
            {
                foreach (var item in order.OrderItems)
                {
                    item.Equipment.Stock += item.Quantity;
                }

                notificationMessage = previousStatus == StatusEnum.RETURNED
                    ? $"Order #{order.Id} items were verified in good condition, stock replenished, and status updated to {targetStatus} by {approver.Name}."
                    : $"Order #{order.Id} was closed before delivery, stock replenished, and status updated to {targetStatus} by {approver.Name}.";
            }
            else
            {
                notificationMessage = $"Order #{order.Id} status updated to {targetStatus} by {approver.Name}.";
            }

            if (!string.IsNullOrWhiteSpace(request.Comments))
            {
                notificationMessage += $" Comments: {request.Comments}";
            }

            order.Status = targetStatus;

            var now = DateTime.UtcNow;
            var tracking = new Tracking
            {
                UserId = order.UserId,
                ApproverId = approver.Id,
                OrderId = order.Id,
                Date = now,
                Status = targetStatus,
                Comments = request.Comments,
                NotificationMessage = notificationMessage,
                IsRead = false
            };

            await trackingRepository.AddTrackingAsync(tracking, cancellationToken);
            await orderRepository.SaveChangesAsync(cancellationToken);

            if (stockAlertMessages.Count > 0)
            {
                var items = string.Join("", stockAlertMessages.Select(message =>
                $"<li>{System.Net.WebUtility.HtmlEncode(message)}</li>"));

                var body = $"<p>Stock alerts for order #{order.Id}:</p><ul>{items}</ul>";

                await emailService.SendEmailAsync(
                    "francisca.andrade.56943@msft.cesae.pt",
                    $"AssetLog stock alert - Order #{order.Id}",
                    body,
                    cancellationToken);
            }

            var updatedOrder = await orderRepository.GetOrderByIdWithDetailsAsync(order.Id, cancellationToken);
            return MapToDetailDto(updatedOrder!);
        }

        public async Task<OrderDetailDto> UpdateExpectedDeliveryDateAsync(int orderId, UpdateExpectedDeliveryDateRequestDto request, CancellationToken cancellationToken = default)
        {
            var order = await orderRepository.GetOrderByIdWithDetailsAsync(orderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Order with ID {orderId} was not found.");

            var approver = await userRepository.GetUserById(request.ApproverId, cancellationToken)
                ?? throw new KeyNotFoundException($"Approver with ID {request.ApproverId} was not found.");

            if (IsTerminalStatus(order.Status))
            {
                throw new InvalidOperationException($"Não é possível alterar a data de entrega de um pedido no estado terminal {order.Status}.");
            }

            if (approver.Id == order.UserId)
            {
                throw new InvalidOperationException("O requisitante não pode ser o aprovador do seu próprio pedido.");
            }

            if (order.ApproverId.HasValue && order.ApproverId.Value != approver.Id)
            {
                throw new InvalidOperationException($"Apenas o aprovador atribuído ({order.Approver?.Name ?? $"#{order.ApproverId}"}) pode alterar a data de entrega deste pedido.");
            }

            if (approver.Department != DepartmentEnum.IT ||
                (approver.Role != RoleEnum.MANAGER && approver.Role != RoleEnum.EMPLOYEE))
            {
                throw new InvalidOperationException("O aprovador tem de pertencer ao departamento de IT com perfil Manager ou Employee.");
            }

            var now = DateTime.UtcNow;
            if (request.ExpectedDeliveryDate.Date < now.Date)
            {
                throw new ArgumentException("A nova data de entrega expectável não pode ser anterior à data atual.");
            }

            order.ExpectedDeliveryDate = request.ExpectedDeliveryDate;
            order.ApproverId ??= approver.Id;

            var message = $"Order #{order.Id} expected delivery date updated to {request.ExpectedDeliveryDate:yyyy-MM-dd} by {approver.Name}.";
            if (!string.IsNullOrWhiteSpace(request.Comments))
            {
                message += $" Comments: {request.Comments}";
            }

            var tracking = new Tracking
            {
                UserId = order.UserId,
                ApproverId = approver.Id,
                OrderId = order.Id,
                Date = now,
                Status = order.Status,
                Comments = request.Comments ?? $"Expected delivery date changed to {request.ExpectedDeliveryDate:yyyy-MM-dd}",
                NotificationMessage = message,
                IsRead = false
            };

            await trackingRepository.AddTrackingAsync(tracking, cancellationToken);
            await orderRepository.SaveChangesAsync(cancellationToken);

            var updatedOrder = await orderRepository.GetOrderByIdWithDetailsAsync(order.Id, cancellationToken);
            return MapToDetailDto(updatedOrder!);
        }

        public async Task<List<TrackingNotificationDto>> GetUserNotificationsAsync(int userId, bool? isRead = null, CancellationToken cancellationToken = default)
        {
            var trackings = await trackingRepository.GetUserTrackingsAsync(userId, isRead, cancellationToken);
            return trackings.Select(MapToNotificationDto).ToList();
        }

        public async Task<TrackingNotificationDto?> MarkNotificationAsReadAsync(int trackingId, int currentUserId, CancellationToken cancellationToken = default)
        {
            var tracking = await trackingRepository.GetTrackingAsync(trackingId, cancellationToken);
            if (tracking is null)
            {
                return null;
            }

            if (tracking.UserId != currentUserId)
            {
                throw new UnauthorizedAccessException("Não tem permissão para marcar notificações de outro utilizador como lidas.");
            }

            if (!tracking.IsRead)
            {
                tracking.IsRead = true;
                await orderRepository.SaveChangesAsync(cancellationToken);
            }

            return MapToNotificationDto(tracking);
        }

        public async Task<int> MarkUserNotificationsAsReadAsync(int userId, List<int>? trackingIds = null, CancellationToken cancellationToken = default)
        {
            var unreadTrackingNotifications = await trackingRepository.GetUnreadTrackingsByUserAsync(userId, trackingIds, cancellationToken);
            foreach (var trackingNotification in unreadTrackingNotifications)
            {
                trackingNotification.IsRead = true;
            }

            if (unreadTrackingNotifications.Count > 0)
            {
                await orderRepository.SaveChangesAsync(cancellationToken);
            }

            return unreadTrackingNotifications.Count;
        }

        private static OrderSummaryDto MapToSummaryDto(Order order)
        {
            return new OrderSummaryDto
            {
                Id = order.Id,
                UserId = order.UserId,
                UserName = order.User?.Name ?? string.Empty,
                ApproverId = order.ApproverId,
                ApproverName = order.Approver?.Name,
                CreationDate = order.CreationDate,
                Status = order.Status,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                Items = order.OrderItems.Select(oi => new OrderItemSummaryDto
                {
                    Id = oi.Id,
                    EquipmentId = oi.EquipmentId,
                    EquipmentName = oi.Equipment?.Name ?? string.Empty,
                    Quantity = oi.Quantity
                }).ToList()
            };
        }

        private static OrderDetailDto MapToDetailDto(Order order)
        {
            return new OrderDetailDto
            {
                Id = order.Id,
                UserId = order.UserId,
                UserName = order.User?.Name ?? string.Empty,
                ApproverId = order.ApproverId,
                ApproverName = order.Approver?.Name,
                CreationDate = order.CreationDate,
                Status = order.Status,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                Items = order.OrderItems.Select(oi => new OrderItemDetailDto
                {
                    Id = oi.Id,
                    EquipmentId = oi.EquipmentId,
                    EquipmentName = oi.Equipment?.Name ?? string.Empty,
                    Description = oi.Equipment?.Description ?? string.Empty,
                    Category = oi.Equipment?.Category ?? default,
                    Quantity = oi.Quantity
                }).ToList(),
                Trackings = order.Trackings
                    .OrderByDescending(t => t.Date)
                    .Select(t => new DTOs.TrackingDto
                    {
                        Id = t.Id,
                        ApproverId = t.ApproverId,
                        ApproverName = t.Approver?.Name ?? string.Empty,
                        Date = t.Date,
                        Status = t.Status,
                        Comments = t.Comments
                    }).ToList()
            };
        }

        private static TrackingNotificationDto MapToNotificationDto(Tracking tracking)
        {
            return new TrackingNotificationDto
            {
                Id = tracking.Id,
                UserId = tracking.UserId,
                OrderId = tracking.OrderId,
                Status = tracking.Status,
                Message = tracking.NotificationMessage,
                Date = tracking.Date,
                IsRead = tracking.IsRead
            };
        }
    }
}
