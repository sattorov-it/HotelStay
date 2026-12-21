using Domain.Entities;

namespace Application.Interfaces.Repositories;

/// <summary>Отзывы, блокировки номеров, журнал уборки, заявки, журнал действий и уведомления.</summary>
public interface IExtraRepository
{
    // отзывы
    Task<bool> ReviewExistsAsync(int reservationId);
    Task AddReviewAsync(Review review);
    Task<List<Review>> GetReviewsAsync();
    Task<List<Review>> GetReviewsByGuestAsync(int guestId);

    // блокировки номеров
    Task<List<RoomBlock>> GetBlocksAsync();
    Task<RoomBlock?> GetBlockAsync(int id);
    Task AddBlockAsync(RoomBlock block);
    Task DeleteBlockAsync(RoomBlock block);
    /// <summary>Заблокирован ли номер хотя бы на одну ночь периода [checkIn, checkOut).</summary>
    Task<bool> IsRoomBlockedAsync(int roomId, DateTime checkIn, DateTime checkOut);
    Task<List<int>> GetBlockedRoomIdsAsync(DateTime checkIn, DateTime checkOut);

    // журнал уборки
    Task AddCleaningLogAsync(int roomId, string cleanedBy);
    Task<List<CleaningLog>> GetCleaningLogAsync(int take);

    // заявки на обслуживание
    Task<List<MaintenanceRequest>> GetMaintenanceAsync();
    Task<MaintenanceRequest?> GetMaintenanceForUpdateAsync(int id);
    Task AddMaintenanceAsync(MaintenanceRequest request);
    Task SaveChangesAsync();

    // журнал действий
    Task AddAuditAsync(string userName, string action, int? objectId, string? details);
    Task<List<AuditLog>> GetAuditAsync(int take);

    // уведомления гостю
    Task AddNotificationAsync(int guestId, string type, int? reservationId);
    Task<bool> ReminderExistsAsync(int reservationId);
    Task<List<Notification>> GetNotificationsAsync(int guestId, int take);
    Task<Notification?> GetNotificationAsync(int guestId, int id);
    Task MarkAllNotificationsReadAsync(int guestId);
}
