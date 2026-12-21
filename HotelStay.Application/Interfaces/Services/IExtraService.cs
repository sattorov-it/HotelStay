using Application.Dtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IExtraService
{
    // отзывы
    Task<ApiResponse<string>> CreateReviewAsync(int guestId, int reservationId, CreateReviewDto request);
    Task<ApiResponse<List<ReviewDto>>> GetMyReviewsAsync(int guestId);
    Task<ApiResponse<List<ReviewDto>>> GetReviewsAsync();
    Task<ApiResponse<ReviewSummaryDto>> GetReviewSummaryAsync();

    // блокировки номеров
    Task<ApiResponse<List<RoomBlockDto>>> GetBlocksAsync();
    Task<ApiResponse<string>> CreateBlockAsync(CreateRoomBlockDto request);
    Task<ApiResponse<string>> DeleteBlockAsync(int id);

    // журнал уборки и заявки на обслуживание
    Task<ApiResponse<List<CleaningLogDto>>> GetCleaningLogAsync();
    Task<ApiResponse<List<MaintenanceDto>>> GetMaintenanceAsync();
    Task<ApiResponse<string>> CreateMaintenanceAsync(CreateMaintenanceDto request);
    Task<ApiResponse<string>> UpdateMaintenanceStatusAsync(int id, UpdateMaintenanceStatusDto request);

    // журнал действий
    Task<ApiResponse<List<AuditLogDto>>> GetAuditAsync();

    // уведомления
    Task<ApiResponse<List<NotificationDto>>> GetNotificationsAsync(int guestId);
    Task<ApiResponse<string>> MarkNotificationsReadAsync(int guestId);
    Task CreateCheckInRemindersAsync();

    // публичный каталог
    Task<ApiResponse<List<PublicRoomTypeDto>>> GetPublicRoomTypesAsync();
}
