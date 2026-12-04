using AssetLog.Api.Data;
using AssetLog.Api.Models;
using AssetLog.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetLog.Api.Repositories.TrackingRepository;

public class TrackingRepository(AppDbContext db) : ITrackingRepository
{
    public async Task<List<Tracking>> GetApproverTrackingsAsync(int approverId, CancellationToken cancellationToken = default)
    {
        return await db.Trackings
            .AsNoTracking()
            .Where(t => t.ApproverId == approverId)
            .Include(t => t.Order)
            .Include(t => t.Approver)
            .OrderByDescending(t => t.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Tracking>> GetTrackingsByStatusAsync(StatusEnum status, CancellationToken cancellationToken = default)
    {
        return await db.Trackings
            .AsNoTracking()
            .Where(t => t.Status == status)
            .Include(t => t.Order)
            .Include(t => t.Approver)
            .OrderByDescending(t => t.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Tracking>> GetTrackingsByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await db.Trackings
            .AsNoTracking()
            .Where(t => t.OrderId == orderId)
            .Include(t => t.Order)
            .Include(t => t.Approver)
            .OrderByDescending(t => t.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tracking?> GetTrackingByIdAsync(int trackingId, CancellationToken cancellationToken = default)
    {
        return await db.Trackings
            .AsNoTracking()
            .Where(t => t.Id == trackingId)
            .Include(t => t.Order)
            .Include(t => t.Approver)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<Tracking>> GetAllTrackingsAsync(CancellationToken cancellationToken = default)
    {
        return await db.Trackings
            .AsNoTracking()
            .Include(t => t.Order)
            .Include(t => t.Approver)
            .OrderByDescending(t => t.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task AddTrackingAsync(Tracking tracking, CancellationToken cancellationToken = default)
    {
        await db.Trackings.AddAsync(tracking, cancellationToken);
    }

    public async Task<List<Tracking>> GetUserTrackingsAsync(int userId, bool? isRead, CancellationToken cancellationToken = default)
    {
        var query = db.Trackings
            .AsNoTracking()
            .Include(t => t.Order)
            .Include(t => t.Approver)
            .Where(t => t.UserId == userId);

        if (isRead.HasValue)
        {
            query = query.Where(t => t.IsRead == isRead.Value);
        }

        return await query
            .OrderByDescending(t => t.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tracking?> GetTrackingAsync(int trackingId, CancellationToken cancellationToken = default)
    {
        return await db.Trackings
            .Include(t => t.Order)
            .Include(t => t.Approver)
            .FirstOrDefaultAsync(t => t.Id == trackingId, cancellationToken);
    }

    public async Task<List<Tracking>> GetUnreadTrackingsByUserAsync(int userId, List<int>? trackingIds, CancellationToken cancellationToken = default)
    {
        var query = db.Trackings
            .Where(t => t.UserId == userId && !t.IsRead);

        if (trackingIds is { Count: > 0 })
        {
            query = query.Where(t => trackingIds.Contains(t.Id));
        }

        return await query.ToListAsync(cancellationToken);
    }
}