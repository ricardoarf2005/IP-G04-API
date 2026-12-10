using AssetLog.Api.DTOs;
using AssetLog.Api.DTOs.Tracking;
using AssetLog.Api.Models.Enums;
using AssetLog.Api.Services.OrderService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AssetLog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(IOrderService orderService) : ControllerBase
    {
        // GET /api/order/user/{userId} -> orders do user
        [HttpGet("user/{userId:int}")]
        public async Task<ActionResult<List<OrderSummaryDto>>> GetUserOrders(
            [FromRoute] int userId,
            CancellationToken cancellationToken)
        {
            var orders = await orderService.GetUserOrdersAsync(userId, cancellationToken);
            return Ok(orders);
        }

        // GET /api/order/approver/{approverId} -> orders do approver
        [HttpGet("approver/{approverId:int}")]
        public async Task<ActionResult<List<OrderSummaryDto>>> GetApproverOrders(
            [FromRoute] int approverId,
            CancellationToken cancellationToken)
        {
            var orders = await orderService.GetApproverOrdersAsync(approverId, cancellationToken);
            return Ok(orders);
        }

        // GET /api/order/status/{status} -> orders com um certo estado
        [HttpGet("status/{status}")]
        public async Task<ActionResult<List<OrderSummaryDto>>> GetOrdersByStatus(
            [FromRoute] StatusEnum status,
            CancellationToken cancellationToken)
        {
            var orders = await orderService.GetOrdersByStatusAsync(status, cancellationToken);
            return Ok(orders);
        }

        // GET /api/order/{orderId} -> Detalhes da order
        [HttpGet("{orderId:int}")]
        public async Task<ActionResult<OrderDetailDto>> GetOrderDetails(
            [FromRoute] int orderId,
            CancellationToken cancellationToken)
        {
            var order = await orderService.GetOrderDetailsAsync(orderId, null, cancellationToken);
            if (order is null)
            {
                return NotFound(new { message = $"Order with ID {orderId} was not found." });
            }

            return Ok(order);
        }

        // GET /api/order/user/{userId}/{orderId}
        [HttpGet("user/{userId:int}/{orderId:int}")]
        public async Task<ActionResult<OrderDetailDto>> GetOrderDetails(
            [FromRoute] int orderId,
            [FromRoute] int userId,
            CancellationToken cancellationToken)
        {
            var order = await orderService.GetOrderDetailsAsync(orderId, userId, cancellationToken);
            if (order is null)
            {
                return NotFound(new { message = $"Order with ID {orderId} was not found." });
            }

            return Ok(order);
        }

        // POST /api/order -> adicionar order
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderDetailDto>> CreateOrder(
            [FromBody] CreateOrderRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            try
            {
                var createdOrder = await orderService.CreateOrderAsync(currentUserId, request, cancellationToken);
                return CreatedAtAction(nameof(GetOrderDetails), new { orderId = createdOrder.Id }, createdOrder);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /api/order/{orderId}/status -> atualizar estado
        [Authorize]
        [HttpPut("{orderId:int}/status")]
        public async Task<ActionResult<OrderDetailDto>> UpdateOrderStatus(
            [FromRoute] int orderId,
            [FromBody] UpdateOrderStatusRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            try
            {
                var updatedOrder = await orderService.UpdateOrderStatusAsync(orderId, currentUserId, request, cancellationToken);
                return Ok(updatedOrder);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /api/order/{orderId}/expected-delivery-date -> alteração da data de entrega expectável
        [Authorize]
        [HttpPut("{orderId:int}/expected-delivery-date")]
        public async Task<ActionResult<OrderDetailDto>> UpdateExpectedDeliveryDate(
            [FromRoute] int orderId,
            [FromBody] UpdateExpectedDeliveryDateRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            try
            {
                var updatedOrder = await orderService.UpdateExpectedDeliveryDateAsync(orderId, currentUserId, request, cancellationToken);
                return Ok(updatedOrder);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /api/order/{orderId}/expected-pickup-date -> alteração da data de levantamento provável pelo requisitante (antes de APPROVED)
        [Authorize]
        [HttpPut("{orderId:int}/expected-pickup-date")]
        public async Task<ActionResult<OrderDetailDto>> UpdateExpectedPickupDate(
            [FromRoute] int orderId,
            [FromBody] UpdateExpectedPickupDateRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            try
            {
                var updatedOrder = await orderService.UpdateExpectedPickupDateAsync(orderId, currentUserId, request, cancellationToken);
                return Ok(updatedOrder);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /api/order/notification/user/{userId}?isRead=true|false -> mostrar todas (filtragem por lidas e não lidas)
        [Authorize]
        [HttpGet("notification/user/{userId:int}")]
        public async Task<ActionResult<List<TrackingNotificationDto>>> GetUserNotifications(
            [FromRoute] int userId,
            [FromQuery] bool? isRead,
            CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            if (userId != currentUserId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Não tem permissão para consultar notificações de outro utilizador." });
            }

            var notifications = await orderService.GetUserNotificationsAsync(userId, isRead, cancellationToken);
            return Ok(notifications);
        }

        // PUT /api/order/notification/{trackingId}/read -> atualizar uma notificação de não lida para lida
        [Authorize]
        [HttpPut("notification/{trackingId:int}/read")]
        public async Task<ActionResult<TrackingNotificationDto>> MarkNotificationAsRead(
            [FromRoute] int trackingId,
            CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            try
            {
                var tracking = await orderService.MarkNotificationAsReadAsync(trackingId, currentUserId, cancellationToken);
                if (tracking is null)
                {
                    return NotFound(new { message = $"Tracking with ID {trackingId} was not found." });
                }

                return Ok(tracking);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        // PUT /api/order/notification/user/{userId}/read -> atualizar todas (ou lista de IDs) de não lidas para lidas
        [Authorize]
        [HttpPut("notification/user/{userId:int}/read")]
        public async Task<IActionResult> MarkUserNotificationsAsRead(
            [FromRoute] int userId,
            [FromBody] List<int>? notificationIds,
            CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            if (userId != currentUserId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Não tem permissão para marcar notificações de outro utilizador como lidas." });
            }

            var updatedCount = await orderService.MarkUserNotificationsAsReadAsync(userId, notificationIds, cancellationToken);
            return Ok(new { updatedCount });
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out userId);
        }
    }
}
