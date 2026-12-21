using System.Net;
using Application.Common;
using Application.Dtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services;

/// <summary>Отзывы, блокировки номеров, журнал уборки, заявки на обслуживание, журнал действий, уведомления и публичный каталог.</summary>
public class ExtraService(
    IExtraRepository extraRepository,
    IReservationRepository reservationRepository,
    IRoomRepository roomRepository,
    ICurrentUserService currentUser) : IExtraService
{
    private readonly IExtraRepository extras = extraRepository;
    private readonly IReservationRepository reservations = reservationRepository;
    private readonly IRoomRepository rooms = roomRepository;

    // ───────────────────────── отзывы ─────────────────────────

    public async Task<ApiResponse<string>> CreateReviewAsync(int guestId, int reservationId, CreateReviewDto request)
    {
        if (request.Rating < 1 || request.Rating > 5)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Rating must be between 1 and 5.");

        var reservation = await reservations.GetByIdAsync(reservationId);
        if (reservation == null || reservation.GuestId != guestId)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Reservation with id {reservationId} not found.");

        if (reservation.Status != ReservationStatus.CheckedOut)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "A review can be left only after check-out.");

        if (await extras.ReviewExistsAsync(reservationId))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "You have already left a review for this reservation.");

        var comment = request.Comment?.Trim();
        await extras.AddReviewAsync(new Review
        {
            ReservationId = reservationId,
            GuestId = guestId,
            RoomId = reservation.RoomId,
            Rating = request.Rating,
            Comment = string.IsNullOrEmpty(comment) ? null : comment
        });

        return new ApiResponse<string>(HttpStatusCode.OK, "Review added.");
    }

    public async Task<ApiResponse<List<ReviewDto>>> GetMyReviewsAsync(int guestId)
    {
        var list = await extras.GetReviewsByGuestAsync(guestId);
        return new ApiResponse<List<ReviewDto>>(HttpStatusCode.OK, "My reviews.", list.Select(ToDto).ToList());
    }

    public async Task<ApiResponse<List<ReviewDto>>> GetReviewsAsync()
    {
        var list = await extras.GetReviewsAsync();
        return new ApiResponse<List<ReviewDto>>(HttpStatusCode.OK, "Reviews.", list.Select(ToDto).ToList());
    }

    public async Task<ApiResponse<ReviewSummaryDto>> GetReviewSummaryAsync()
    {
        var list = await extras.GetReviewsAsync();

        var summary = new ReviewSummaryDto
        {
            ReviewsCount = list.Count,
            AverageRating = list.Count == 0 ? 0 : Math.Round(list.Average(r => r.Rating), 2),
            Rooms = list
                .GroupBy(r => new { r.RoomId, r.Room.RoomNumber })
                .Select(g => new RoomRatingDto
                {
                    RoomId = g.Key.RoomId,
                    RoomNumber = g.Key.RoomNumber,
                    AverageRating = Math.Round(g.Average(r => r.Rating), 2),
                    ReviewsCount = g.Count()
                })
                .OrderByDescending(x => x.AverageRating)
                .ToList(),
            Latest = list.Take(10).Select(ToDto).ToList()
        };

        return new ApiResponse<ReviewSummaryDto>(HttpStatusCode.OK, "Review summary.", summary);
    }

    private static ReviewDto ToDto(Review r) => new()
    {
        Id = r.Id,
        ReservationId = r.ReservationId,
        GuestName = r.Guest.FullName,
        RoomNumber = r.Room.RoomNumber,
        Rating = r.Rating,
        Comment = r.Comment,
        CreatedAt = r.CreatedAt
    };

    // ───────────────────────── блокировки номеров ─────────────────────────

    public async Task<ApiResponse<List<RoomBlockDto>>> GetBlocksAsync()
    {
        var list = await extras.GetBlocksAsync();
        var dtos = list.Select(b => new RoomBlockDto
        {
            Id = b.Id,
            RoomId = b.RoomId,
            RoomNumber = b.Room.RoomNumber,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            Reason = b.Reason,
            CreatedBy = b.CreatedBy
        }).ToList();

        return new ApiResponse<List<RoomBlockDto>>(HttpStatusCode.OK, "Room blocks.", dtos);
    }

    public async Task<ApiResponse<string>> CreateBlockAsync(CreateRoomBlockDto request)
    {
        var start = request.StartDate.Date;
        var end = request.EndDate.Date;
        var reason = request.Reason.Trim();

        if (reason.Length == 0)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Reason is required.");
        if (end < start)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "EndDate must not be earlier than StartDate.");
        if (end < DateHelper.Today)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "The block period is already over.");

        var room = await rooms.GetByIdAsync(request.RoomId);
        if (room == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Room with id {request.RoomId} not found.");

        // в период блокировки не должно быть броней
        if (await reservations.HasOverlapAsync(room.Id, start, end.AddDays(1), null))
            return new ApiResponse<string>(HttpStatusCode.Conflict, "Room has reservations in this period. Block is not possible.");

        var block = new RoomBlock
        {
            RoomId = room.Id,
            StartDate = start,
            EndDate = end,
            Reason = reason,
            CreatedBy = currentUser.UserName
        };
        await extras.AddBlockAsync(block);
        await extras.AddAuditAsync(currentUser.UserName, "RoomBlockCreated", room.Id, $"{start:yyyy-MM-dd} - {end:yyyy-MM-dd}");

        return new ApiResponse<string>(HttpStatusCode.OK, "Room blocked.", block.Id.ToString());
    }

    public async Task<ApiResponse<string>> DeleteBlockAsync(int id)
    {
        var block = await extras.GetBlockAsync(id);
        if (block == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Block with id {id} not found.");

        var roomId = block.RoomId;
        await extras.DeleteBlockAsync(block);
        await extras.AddAuditAsync(currentUser.UserName, "RoomBlockDeleted", roomId, null);

        return new ApiResponse<string>(HttpStatusCode.OK, "Block removed.");
    }

    // ───────────────────────── журнал уборки и заявки ─────────────────────────

    public async Task<ApiResponse<List<CleaningLogDto>>> GetCleaningLogAsync()
    {
        var list = await extras.GetCleaningLogAsync(50);
        var dtos = list.Select(l => new CleaningLogDto
        {
            Id = l.Id,
            RoomNumber = l.Room.RoomNumber,
            CleanedBy = l.CleanedBy,
            CleanedAt = l.CleanedAt
        }).ToList();

        return new ApiResponse<List<CleaningLogDto>>(HttpStatusCode.OK, "Cleaning log.", dtos);
    }

    public async Task<ApiResponse<List<MaintenanceDto>>> GetMaintenanceAsync()
    {
        var list = await extras.GetMaintenanceAsync();
        return new ApiResponse<List<MaintenanceDto>>(HttpStatusCode.OK, "Maintenance requests.", list.Select(ToDto).ToList());
    }

    public async Task<ApiResponse<string>> CreateMaintenanceAsync(CreateMaintenanceDto request)
    {
        var description = request.Description.Trim();
        if (description.Length == 0)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Description is required.");

        var room = await rooms.GetByIdAsync(request.RoomId);
        if (room == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Room with id {request.RoomId} not found.");

        var item = new MaintenanceRequest
        {
            RoomId = room.Id,
            Description = description,
            Status = MaintenanceStatus.New,
            CreatedBy = currentUser.UserName
        };
        await extras.AddMaintenanceAsync(item);

        return new ApiResponse<string>(HttpStatusCode.OK, "Request created.", item.Id.ToString());
    }

    public async Task<ApiResponse<string>> UpdateMaintenanceStatusAsync(int id, UpdateMaintenanceStatusDto request)
    {
        var status = MaintenanceStatus.Normalize(request.Status);
        if (status == null)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, $"Unknown status. Allowed: {string.Join(", ", MaintenanceStatus.All)}.");

        var item = await extras.GetMaintenanceForUpdateAsync(id);
        if (item == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Request with id {id} not found.");

        item.Status = status;
        await extras.SaveChangesAsync();
        await extras.AddAuditAsync(currentUser.UserName, "MaintenanceStatus", item.Id, status);

        return new ApiResponse<string>(HttpStatusCode.OK, "Request updated.");
    }

    private static MaintenanceDto ToDto(MaintenanceRequest m) => new()
    {
        Id = m.Id,
        RoomId = m.RoomId,
        RoomNumber = m.Room.RoomNumber,
        Description = m.Description,
        Status = m.Status,
        CreatedBy = m.CreatedBy,
        CreatedAt = m.CreatedAt
    };

    // ───────────────────────── журнал действий ─────────────────────────

    public async Task<ApiResponse<List<AuditLogDto>>> GetAuditAsync()
    {
        var list = await extras.GetAuditAsync(100);
        var dtos = list.Select(a => new AuditLogDto
        {
            Id = a.Id,
            UserName = a.UserName,
            Action = a.Action,
            ObjectId = a.ObjectId,
            Details = a.Details,
            CreatedAt = a.CreatedAt
        }).ToList();

        return new ApiResponse<List<AuditLogDto>>(HttpStatusCode.OK, "Audit log.", dtos);
    }

    // ───────────────────────── уведомления ─────────────────────────

    public async Task<ApiResponse<List<NotificationDto>>> GetNotificationsAsync(int guestId)
    {
        var list = await extras.GetNotificationsAsync(guestId, 30);
        var dtos = list.Select(n => new NotificationDto
        {
            Id = n.Id,
            Type = n.Type,
            ReservationId = n.ReservationId,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        }).ToList();

        return new ApiResponse<List<NotificationDto>>(HttpStatusCode.OK, "Notifications.", dtos);
    }

    public async Task<ApiResponse<string>> MarkNotificationsReadAsync(int guestId)
    {
        await extras.MarkAllNotificationsReadAsync(guestId);
        return new ApiResponse<string>(HttpStatusCode.OK, "Notifications marked as read.");
    }

    /// <summary>Напоминание гостю накануне заезда (вызывается раз в день из ReminderJob).</summary>
    public async Task CreateCheckInRemindersAsync()
    {
        var tomorrow = DateHelper.Today.AddDays(1);
        var arrivals = await reservations.GetArrivalsAsync(tomorrow);

        foreach (var r in arrivals.Where(x => x.Status == ReservationStatus.Confirmed))
        {
            if (!await extras.ReminderExistsAsync(r.Id))
                await extras.AddNotificationAsync(r.GuestId, "CheckInReminder", r.Id);
        }
    }

    // ───────────────────────── публичный каталог ─────────────────────────

    public async Task<ApiResponse<List<PublicRoomTypeDto>>> GetPublicRoomTypesAsync()
    {
        var types = await rooms.GetRoomTypesAsync();
        var allRooms = await rooms.GetAllAsync();

        var dtos = types.Select(t => new PublicRoomTypeDto
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            BasePrice = t.BasePrice,
            Capacity = t.Capacity,
            RoomsCount = allRooms.Count(r => r.RoomTypeId == t.Id && r.IsActive)
        }).ToList();

        return new ApiResponse<List<PublicRoomTypeDto>>(HttpStatusCode.OK, "Room types.", dtos);
    }
}
