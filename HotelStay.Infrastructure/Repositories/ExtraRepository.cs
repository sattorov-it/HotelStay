using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ExtraRepository(ApplicationDbContext context) : IExtraRepository
{
    private readonly ApplicationDbContext _context = context;

    // ── отзывы ──

    public async Task<bool> ReviewExistsAsync(int reservationId) =>
        await _context.Reviews.AnyAsync(r => r.ReservationId == reservationId);

    public async Task AddReviewAsync(Review review)
    {
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Review>> GetReviewsAsync() =>
        await _context.Reviews.AsNoTracking()
            .Include(r => r.Guest).Include(r => r.Room)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<List<Review>> GetReviewsByGuestAsync(int guestId) =>
        await _context.Reviews.AsNoTracking()
            .Include(r => r.Guest).Include(r => r.Room)
            .Where(r => r.GuestId == guestId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    // ── блокировки номеров ──

    public async Task<List<RoomBlock>> GetBlocksAsync() =>
        await _context.RoomBlocks.AsNoTracking()
            .Include(b => b.Room)
            .OrderBy(b => b.StartDate)
            .ToListAsync();

    public async Task<RoomBlock?> GetBlockAsync(int id) =>
        await _context.RoomBlocks.FirstOrDefaultAsync(b => b.Id == id);

    public async Task AddBlockAsync(RoomBlock block)
    {
        _context.RoomBlocks.Add(block);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBlockAsync(RoomBlock block)
    {
        _context.RoomBlocks.Remove(block);
        await _context.SaveChangesAsync();
    }

    // проживание [checkIn, checkOut) пересекается с блокировкой [StartDate, EndDate], если начало блокировки раньше выезда, а конец не раньше заезда
    public async Task<bool> IsRoomBlockedAsync(int roomId, DateTime checkIn, DateTime checkOut) =>
        await _context.RoomBlocks.AnyAsync(b => b.RoomId == roomId && b.StartDate < checkOut && b.EndDate >= checkIn);

    public async Task<List<int>> GetBlockedRoomIdsAsync(DateTime checkIn, DateTime checkOut) =>
        await _context.RoomBlocks.AsNoTracking()
            .Where(b => b.StartDate < checkOut && b.EndDate >= checkIn)
            .Select(b => b.RoomId)
            .Distinct()
            .ToListAsync();

    // ── журнал уборки ──

    public async Task AddCleaningLogAsync(int roomId, string cleanedBy)
    {
        _context.CleaningLogs.Add(new CleaningLog { RoomId = roomId, CleanedBy = cleanedBy, CleanedAt = DateTime.UtcNow });
        await _context.SaveChangesAsync();
    }

    public async Task<List<CleaningLog>> GetCleaningLogAsync(int take) =>
        await _context.CleaningLogs.AsNoTracking()
            .Include(l => l.Room)
            .OrderByDescending(l => l.CleanedAt)
            .Take(take)
            .ToListAsync();

    // ── заявки на обслуживание ──

    public async Task<List<MaintenanceRequest>> GetMaintenanceAsync() =>
        await _context.MaintenanceRequests.AsNoTracking()
            .Include(m => m.Room)
            .OrderBy(m => m.Status == "Done")
            .ThenByDescending(m => m.CreatedAt)
            .ToListAsync();

    public async Task<MaintenanceRequest?> GetMaintenanceForUpdateAsync(int id) =>
        await _context.MaintenanceRequests.Include(m => m.Room).FirstOrDefaultAsync(m => m.Id == id);

    public async Task AddMaintenanceAsync(MaintenanceRequest request)
    {
        _context.MaintenanceRequests.Add(request);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

    // ── журнал действий ──

    public async Task AddAuditAsync(string userName, string action, int? objectId, string? details)
    {
        _context.AuditLogs.Add(new AuditLog
        {
            UserName = userName,
            Action = action,
            ObjectId = objectId,
            Details = details,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetAuditAsync(int take) =>
        await _context.AuditLogs.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .ToListAsync();

    // ── уведомления ──

    public async Task AddNotificationAsync(int guestId, string type, int? reservationId)
    {
        _context.Notifications.Add(new Notification
        {
            GuestId = guestId,
            Type = type,
            ReservationId = reservationId,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ReminderExistsAsync(int reservationId) =>
        await _context.Notifications.AnyAsync(n => n.ReservationId == reservationId && n.Type == "CheckInReminder");

    public async Task<List<Notification>> GetNotificationsAsync(int guestId, int take) =>
        await _context.Notifications.AsNoTracking()
            .Where(n => n.GuestId == guestId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .ToListAsync();

    public async Task<Notification?> GetNotificationAsync(int guestId, int id) =>
        await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.GuestId == guestId);

    public async Task MarkAllNotificationsReadAsync(int guestId)
    {
        var unread = await _context.Notifications.Where(n => n.GuestId == guestId && !n.IsRead).ToListAsync();
        foreach (var n in unread)
            n.IsRead = true;
        await _context.SaveChangesAsync();
    }
}
