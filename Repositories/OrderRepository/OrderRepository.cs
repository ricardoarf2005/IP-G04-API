using AssetLog.Api.Data;
using AssetLog.Api.Models;

using AssetLog.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetLog.Api.Repositories.OrderRepository
{
    public class OrderRepository(AppDbContext db) : IOrderRepository
    {
        public async Task<List<Order>> GetUserOrdersAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await db.Orders
                .Include(o => o.User)
                .Include(o => o.Approver)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Equipment)
                .Include(o => o.Trackings)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreationDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Order>> GetApproverOrdersAsync(int approverId, CancellationToken cancellationToken = default)
        {
            return await db.Orders
                .Include(o => o.User)
                .Include(o => o.Approver)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Equipment)
                .Include(o => o.Trackings)
                .Where(o => o.ApproverId == approverId)
                .OrderByDescending(o => o.CreationDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Order>> GetOrdersByStatusAsync(StatusEnum status, CancellationToken cancellationToken = default)
        {
            return await db.Orders
                .Include(o => o.User)
                .Include(o => o.Approver)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Equipment)
                .Include(o => o.Trackings)
                .Where(o => o.Status == status)
                .OrderByDescending(o => o.CreationDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<Order?> GetOrderByIdWithDetailsAsync(int orderId, CancellationToken cancellationToken = default)
        {
            return await db.Orders
                .Include(o => o.User)
                .Include(o => o.Approver)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Equipment)
                .Include(o => o.Trackings)
                    .ThenInclude(t => t.Approver)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        }

        public async Task AddOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            await db.Orders.AddAsync(order, cancellationToken);
        }

        public async Task AddStockNotificationAsync(StockNotification stockNotification, CancellationToken cancellationToken = default)
        {
            await db.StockNotifications.AddAsync(stockNotification, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
