using System.Net;
using Application.Common;
using Application.Dtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;
using Application.Responses;
using Domain.Constants;
using Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Реализация IReservationService. Название отличается от сущности Domain.Entities.ReservationService.
/// </summary>
public class ReservationBookingService(
    IReservationRepository reservationRepository,
    IRoomRepository roomRepository,
    IGuestRepository guestRepository,
    IServiceRepository serviceRepository,
    IExtraRepository extraRepository,
    ICurrentUserService currentUser,
    IEmailSender emailSender,
    IMemoryCache memoryCache,
    ILogger<ReservationBookingService> logger) : IReservationService
{
    private readonly IReservationRepository reservations = reservationRepository;
    private readonly IRoomRepository rooms = roomRepository;
    private readonly IGuestRepository guests = guestRepository;
    private readonly IServiceRepository services = serviceRepository;
    private readonly IExtraRepository extras = extraRepository;
    private readonly IMemoryCache cache = memoryCache;

    // ───────────────────────── создание и чтение ─────────────────────────

    public async Task<ApiResponse<string>> CreateReservationAsync(CreateReservationDto request)
    {
        var checkIn = request.CheckInDate.Date;
        var checkOut = request.CheckOutDate.Date;

        var dateError = ValidateDates(checkIn, checkOut);
        if (dateError != null)
            return Fail(HttpStatusCode.BadRequest, dateError);

        var room = await rooms.GetByIdAsync(request.RoomId);
        if (room == null)
            return Fail(HttpStatusCode.NotFound, $"Room with id {request.RoomId} not found.");
        if (!room.IsActive)
            return Fail(HttpStatusCode.BadRequest, "Room is not active.");

        if (await guests.GetByIdAsync(request.GuestId) == null)
            return Fail(HttpStatusCode.NotFound, $"Guest with id {request.GuestId} not found.");

        if (request.GuestsCount < 1 || request.GuestsCount > room.RoomType.Capacity)
            return Fail(HttpStatusCode.BadRequest, $"GuestsCount must be between 1 and {room.RoomType.Capacity}.");

        return await RunAsync(async () =>
        {
            await reservations.LockRoomAsync(room.Id);

            if (await extras.IsRoomBlockedAsync(room.Id, checkIn, checkOut))
                return Fail(HttpStatusCode.Conflict, "Room is blocked for the selected dates.");

            if (await reservations.HasOverlapAsync(room.Id, checkIn, checkOut, null))
                return Fail(HttpStatusCode.Conflict, "Room is already booked for the selected dates.");

            var nightPrice = room.RoomType.BasePrice;
            var reservation = new Reservation
            {
                RoomId = room.Id,
                GuestId = request.GuestId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                GuestsCount = request.GuestsCount,
                Status = ReservationStatus.Pending,
                NightPrice = nightPrice,
                TotalAmount = (checkOut - checkIn).Days * nightPrice
            };
            AddHistory(reservation, ReservationStatus.Pending);
            await reservations.AddAsync(reservation);

            await extras.AddNotificationAsync(reservation.GuestId, "ReservationCreated", reservation.Id);
            await extras.AddAuditAsync(currentUser.UserName, "ReservationCreated", reservation.Id, null);

            return new ApiResponse<string>(HttpStatusCode.OK, "Reservation created.", reservation.Id.ToString());
        });
    }

    public async Task<ApiResponse<ReservationDto>> GetByIdAsync(int id)
    {
        var reservation = await reservations.GetByIdAsync(id);
        return reservation == null
            ? new ApiResponse<ReservationDto>(HttpStatusCode.NotFound, $"Reservation with id {id} not found.")
            : new ApiResponse<ReservationDto>(HttpStatusCode.OK, "Reservation with given id.", ReservationMapper.ToDto(reservation));
    }

    public async Task<ApiResponse<PagedResultDto<ReservationDto>>> SearchAsync(ReservationFilterDto filter)
    {
        var (pageNumber, pageSize, error) = Paging.Normalize(filter.PageNumber, filter.PageSize);
        if (error != null)
            return new ApiResponse<PagedResultDto<ReservationDto>>(HttpStatusCode.BadRequest, error);

        if (filter.DateFrom.HasValue && filter.DateTo.HasValue && filter.DateFrom.Value.Date > filter.DateTo.Value.Date)
            return new ApiResponse<PagedResultDto<ReservationDto>>(HttpStatusCode.BadRequest, "'dateFrom' must not be later than 'dateTo'.");

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = ReservationStatus.Normalize(filter.Status);
            if (status == null)
                return new ApiResponse<PagedResultDto<ReservationDto>>(HttpStatusCode.BadRequest,
                    $"Unknown status. Allowed: {string.Join(", ", ReservationStatus.All)}.");
            filter.Status = status;
        }

        filter.PageNumber = pageNumber;
        filter.PageSize = pageSize;

        var (items, total) = await reservations.SearchAsync(filter);
        var page = Paging.ToPage(items.Select(ReservationMapper.ToDto).ToList(), total, pageNumber, pageSize);
        return new ApiResponse<PagedResultDto<ReservationDto>>(HttpStatusCode.OK, "Reservations found.", page);
    }

    public async Task<ApiResponse<List<ReservationDto>>> GetArrivalsAsync(DateTime date)
    {
        var list = await reservations.GetArrivalsAsync(date.Date);
        return new ApiResponse<List<ReservationDto>>(HttpStatusCode.OK, "Expected arrivals.", list.Select(ReservationMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<List<ReservationDto>>> GetDeparturesAsync(DateTime date)
    {
        var list = await reservations.GetDeparturesAsync(date.Date);
        return new ApiResponse<List<ReservationDto>>(HttpStatusCode.OK, "Expected departures.", list.Select(ReservationMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<List<ReservationDto>>> GetCurrentAsync()
    {
        var list = await reservations.GetCurrentAsync();
        return new ApiResponse<List<ReservationDto>>(HttpStatusCode.OK, "Current guests.", list.Select(ReservationMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<PriceCalculationDto>> CalculateAsync(CalculatePriceDto request)
    {
        var checkIn = request.CheckInDate.Date;
        var checkOut = request.CheckOutDate.Date;

        var room = await rooms.GetByIdAsync(request.RoomId);
        if (room == null)
            return new ApiResponse<PriceCalculationDto>(HttpStatusCode.NotFound, $"Room with id {request.RoomId} not found.");
        if (!room.IsActive)
            return new ApiResponse<PriceCalculationDto>(HttpStatusCode.BadRequest, "Room is not active.");

        var dateError = ValidateDates(checkIn, checkOut);
        if (dateError != null)
            return new ApiResponse<PriceCalculationDto>(HttpStatusCode.BadRequest, dateError);

        var nights = (checkOut - checkIn).Days;
        var result = new PriceCalculationDto
        {
            RoomId = room.Id,
            Nights = nights,
            NightPrice = room.RoomType.BasePrice,
            TotalAmount = nights * room.RoomType.BasePrice,
            IsAvailable = !await reservations.HasOverlapAsync(room.Id, checkIn, checkOut, null)
        };

        return new ApiResponse<PriceCalculationDto>(HttpStatusCode.OK, "Price calculation.", result);
    }

    // ───────────────────────── статусы ─────────────────────────

    public async Task<ApiResponse<string>> UpdateReservationStatusAsync(int id, UpdateReservationStatusDto request)
    {
        var newStatus = ReservationStatus.Normalize(request.Status);
        if (newStatus == null)
            return Fail(HttpStatusCode.BadRequest, $"Unknown status. Allowed: {string.Join(", ", ReservationStatus.All)}.");
        if (newStatus == ReservationStatus.NoShow)
            return Fail(HttpStatusCode.BadRequest, "Use PUT /api/v1/reservations/{id}/no-show to mark a no-show.");

        string? mailTo = null, mailBody = null;
        int? cleanedRoomId = null;

        var response = await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (!ReservationStatus.CanTransition(r.Status, newStatus))
                return Fail(HttpStatusCode.BadRequest, $"Transition {r.Status} -> {newStatus} is not allowed.");

            if (newStatus == ReservationStatus.CheckedIn && r.Room.NeedsCleaning)
                return Fail(HttpStatusCode.BadRequest, "Room needs cleaning. Mark it as cleaned before check-in.");

            if (newStatus == ReservationStatus.CheckedOut)
            {
                var debt = r.TotalAmount - Paid(r);
                if (debt > 0)
                    return Fail(HttpStatusCode.BadRequest, $"Reservation has an unpaid debt of {debt}. Check-out is not allowed.");

                r.Room.NeedsCleaning = true;
                cleanedRoomId = r.RoomId;
            }

            r.Status = newStatus;
            AddHistory(r, newStatus);
            await reservations.SaveChangesAsync();

            await extras.AddNotificationAsync(r.GuestId, newStatus, r.Id);
            await extras.AddAuditAsync(currentUser.UserName, "ReservationStatus", r.Id, newStatus);

            if (newStatus == ReservationStatus.Confirmed && !string.IsNullOrWhiteSpace(r.Guest.Email))
            {
                mailTo = r.Guest.Email;
                mailBody = BuildConfirmationEmail(r);
            }

            return new ApiResponse<string>(HttpStatusCode.OK, $"Status changed to {newStatus}.");
        });

        if (response.StatusCode == HttpStatusCode.OK)
        {
            if (cleanedRoomId.HasValue)
                cache.Remove(CacheKeys.Room(cleanedRoomId.Value));

            if (mailTo != null)
                await TrySendEmailAsync(mailTo, "Reservation confirmed", mailBody!);
        }

        return response;
    }

    public async Task<ApiResponse<string>> MarkNoShowAsync(int id)
    {
        return await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (r.Status != ReservationStatus.Confirmed)
                return Fail(HttpStatusCode.BadRequest, "Only a Confirmed reservation can be marked as NoShow.");
            if (r.CheckInDate.Date >= DateHelper.Today)
                return Fail(HttpStatusCode.BadRequest, "NoShow is possible only after the check-in date has passed.");

            r.Status = ReservationStatus.NoShow;
            AddHistory(r, ReservationStatus.NoShow);
            await reservations.SaveChangesAsync();

            await extras.AddNotificationAsync(r.GuestId, ReservationStatus.NoShow, r.Id);
            await extras.AddAuditAsync(currentUser.UserName, "ReservationStatus", r.Id, ReservationStatus.NoShow);

            return new ApiResponse<string>(HttpStatusCode.OK, "Reservation marked as NoShow.");
        });
    }

    public async Task<ApiResponse<List<StatusHistoryDto>>> GetHistoryAsync(int id)
    {
        if (!await reservations.ExistsAsync(id))
            return new ApiResponse<List<StatusHistoryDto>>(HttpStatusCode.NotFound, $"Reservation with id {id} not found.");

        var history = await reservations.GetHistoryAsync(id);
        var list = history.Select(h => new StatusHistoryDto
        {
            Status = h.Status,
            ChangedBy = h.ChangedBy,
            ChangedAt = h.ChangedAt
        }).ToList();

        return new ApiResponse<List<StatusHistoryDto>>(HttpStatusCode.OK, "Status history.", list);
    }

    // ───────────────────────── даты и номер ─────────────────────────

    public async Task<ApiResponse<string>> ChangeDatesAsync(int id, ChangeReservationDatesDto request)
    {
        var newIn = request.CheckInDate.Date;
        var newOut = request.CheckOutDate.Date;

        return await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            switch (r.Status)
            {
                case ReservationStatus.Pending:
                case ReservationStatus.Confirmed:
                    var error = ValidateDates(newIn, newOut);
                    if (error != null)
                        return Fail(HttpStatusCode.BadRequest, error);
                    break;

                case ReservationStatus.CheckedIn:
                    if (newIn != r.CheckInDate.Date)
                        return Fail(HttpStatusCode.BadRequest, "For a CheckedIn reservation only the check-out date can be changed.");
                    if (newOut < DateHelper.Today.AddDays(1))
                        return Fail(HttpStatusCode.BadRequest, "Check-out date must not be earlier than tomorrow.");
                    if (newOut < r.CheckInDate.Date.AddDays(1))
                        return Fail(HttpStatusCode.BadRequest, "Stay must last at least one night after check-in.");
                    break;

                default:
                    return Fail(HttpStatusCode.BadRequest, $"Dates cannot be changed for a {r.Status} reservation.");
            }

            if (await extras.IsRoomBlockedAsync(r.RoomId, newIn, newOut))
                return Fail(HttpStatusCode.Conflict, "Room is blocked for the selected dates.");

            if (await reservations.HasOverlapAsync(r.RoomId, newIn, newOut, r.Id))
                return Fail(HttpStatusCode.Conflict, "Room is already booked for the selected dates.");

            var newTotal = (newOut - newIn).Days * r.NightPrice + ServicesAmount(r);
            if (newTotal < Paid(r))
                return Fail(HttpStatusCode.BadRequest, "New total amount is less than the amount already paid.");

            r.CheckInDate = newIn;
            r.CheckOutDate = newOut;
            r.TotalAmount = newTotal;
            await reservations.SaveChangesAsync();

            return new ApiResponse<string>(HttpStatusCode.OK, "Dates changed.");
        });
    }

    public async Task<ApiResponse<string>> ChangeRoomAsync(int id, ChangeReservationRoomDto request)
    {
        return await RunAsync(async () =>
        {
            if (!await LockAsync(id, request.RoomId))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (r.Status != ReservationStatus.Pending && r.Status != ReservationStatus.Confirmed)
                return Fail(HttpStatusCode.BadRequest, $"Room cannot be changed for a {r.Status} reservation.");

            if (r.RoomId == request.RoomId)
                return Fail(HttpStatusCode.BadRequest, "The reservation is already in this room.");

            var newRoom = await rooms.GetByIdAsync(request.RoomId);
            if (newRoom == null)
                return Fail(HttpStatusCode.NotFound, $"Room with id {request.RoomId} not found.");
            if (!newRoom.IsActive)
                return Fail(HttpStatusCode.BadRequest, "New room is not active.");
            if (newRoom.RoomType.Capacity < r.GuestsCount)
                return Fail(HttpStatusCode.BadRequest, $"New room holds {newRoom.RoomType.Capacity} guests, reservation has {r.GuestsCount}.");

            if (await extras.IsRoomBlockedAsync(newRoom.Id, r.CheckInDate, r.CheckOutDate))
                return Fail(HttpStatusCode.Conflict, "New room is blocked for these dates.");

            if (await reservations.HasOverlapAsync(newRoom.Id, r.CheckInDate, r.CheckOutDate, r.Id))
                return Fail(HttpStatusCode.Conflict, "New room is already booked for these dates.");

            var nightPrice = newRoom.RoomType.BasePrice;
            var newTotal = ReservationMapper.Nights(r) * nightPrice + ServicesAmount(r);
            if (newTotal < Paid(r))
                return Fail(HttpStatusCode.BadRequest, "New total amount is less than the amount already paid.");

            r.RoomId = newRoom.Id;
            r.NightPrice = nightPrice;
            r.TotalAmount = newTotal;
            await reservations.SaveChangesAsync();

            await extras.AddNotificationAsync(r.GuestId, "RoomChanged", r.Id);
            await extras.AddAuditAsync(currentUser.UserName, "RoomChanged", r.Id, newRoom.RoomNumber);

            return new ApiResponse<string>(HttpStatusCode.OK, "Room changed.");
        });
    }

    // ───────────────────────── услуги ─────────────────────────

    public async Task<ApiResponse<string>> AddServiceAsync(int id, AddReservationServiceDto request)
    {
        if (request.Quantity < 1)
            return Fail(HttpStatusCode.BadRequest, "Quantity must be at least 1.");

        return await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (r.Status != ReservationStatus.CheckedIn)
                return Fail(HttpStatusCode.BadRequest, "Services can be added only to a CheckedIn reservation.");

            var service = await services.GetByIdAsync(request.ServiceId);
            if (service == null)
                return Fail(HttpStatusCode.NotFound, $"Service with id {request.ServiceId} not found.");
            if (!service.IsActive)
                return Fail(HttpStatusCode.BadRequest, "Service is not active.");

            r.Services.Add(new ReservationService
            {
                ServiceId = service.Id,
                Quantity = request.Quantity,
                Price = service.Price
            });
            r.TotalAmount += service.Price * request.Quantity;
            await reservations.SaveChangesAsync();

            return new ApiResponse<string>(HttpStatusCode.OK, "Service added.");
        });
    }

    public async Task<ApiResponse<string>> RemoveServiceAsync(int id, int reservationServiceId)
    {
        return await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (r.Status != ReservationStatus.CheckedIn)
                return Fail(HttpStatusCode.BadRequest, "Services can be removed only from a CheckedIn reservation.");

            var line = r.Services.FirstOrDefault(s => s.Id == reservationServiceId);
            if (line == null)
                return Fail(HttpStatusCode.NotFound, $"Service line {reservationServiceId} not found in reservation {id}.");

            var newTotal = r.TotalAmount - line.Price * line.Quantity;
            if (newTotal < Paid(r))
                return Fail(HttpStatusCode.BadRequest, "New total amount is less than the amount already paid.");

            reservations.RemoveServiceLine(line);
            r.TotalAmount = newTotal;
            await reservations.SaveChangesAsync();

            return new ApiResponse<string>(HttpStatusCode.OK, "Service removed.");
        });
    }

    public async Task<ApiResponse<string>> UpdateServiceQuantityAsync(int id, int reservationServiceId, UpdateServiceQuantityDto request)
    {
        if (request.Quantity < 1)
            return Fail(HttpStatusCode.BadRequest, "Quantity must be at least 1.");

        return await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (r.Status != ReservationStatus.CheckedIn)
                return Fail(HttpStatusCode.BadRequest, "Service quantity can be changed only in a CheckedIn reservation.");

            var line = r.Services.FirstOrDefault(s => s.Id == reservationServiceId);
            if (line == null)
                return Fail(HttpStatusCode.NotFound, $"Service line {reservationServiceId} not found in reservation {id}.");

            var newTotal = r.TotalAmount + line.Price * (request.Quantity - line.Quantity);
            if (newTotal < Paid(r))
                return Fail(HttpStatusCode.BadRequest, "New total amount is less than the amount already paid.");

            line.Quantity = request.Quantity;
            r.TotalAmount = newTotal;
            await reservations.SaveChangesAsync();

            return new ApiResponse<string>(HttpStatusCode.OK, "Service quantity updated.");
        });
    }

    // ───────────────────────── удаление ─────────────────────────

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        return await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (r.Status != ReservationStatus.Pending && r.Status != ReservationStatus.Cancelled)
                return Fail(HttpStatusCode.BadRequest,
                    "Only Pending or Cancelled reservations can be deleted. Other statuses are stay and revenue history.");

            if (r.Payments.Count > 0)
                return Fail(HttpStatusCode.BadRequest, "Reservation has payments and cannot be deleted.");

            await reservations.DeleteAsync(r);
            return new ApiResponse<string>(HttpStatusCode.OK, "Reservation deleted.");
        });
    }

    // ───────────────────────── счёт и оплаты ─────────────────────────

    public async Task<ApiResponse<InvoiceDto>> GetInvoiceAsync(int id)
    {
        var r = await reservations.GetByIdAsync(id);
        if (r == null)
            return new ApiResponse<InvoiceDto>(HttpStatusCode.NotFound, $"Reservation with id {id} not found.");

        if (r.Status != ReservationStatus.CheckedIn && r.Status != ReservationStatus.CheckedOut)
            return new ApiResponse<InvoiceDto>(HttpStatusCode.BadRequest, "Invoice is available only for CheckedIn and CheckedOut reservations.");

        var nights = ReservationMapper.Nights(r);
        var lines = r.Services.Select(s => new InvoiceLineDto
        {
            ServiceName = s.Service.Name,
            Quantity = s.Quantity,
            UnitPrice = s.Price,
            Amount = s.Price * s.Quantity
        }).ToList();

        var roomsAmount = nights * r.NightPrice;
        var servicesAmount = lines.Sum(l => l.Amount);
        var total = roomsAmount + servicesAmount;
        var paid = Paid(r);

        var invoice = new InvoiceDto
        {
            ReservationId = r.Id,
            GuestName = r.Guest.FullName,
            RoomNumber = r.Room.RoomNumber,
            CheckInDate = r.CheckInDate,
            CheckOutDate = r.CheckOutDate,
            Nights = nights,
            NightPrice = r.NightPrice,
            RoomsAmount = roomsAmount,
            Lines = lines,
            ServicesAmount = servicesAmount,
            TotalAmount = total,
            PaidAmount = paid,
            Debt = total - paid
        };

        return new ApiResponse<InvoiceDto>(HttpStatusCode.OK, "Invoice.", invoice);
    }

    public async Task<ApiResponse<string>> AddPaymentAsync(int id, AddPaymentDto request)
    {
        var method = PaymentMethod.Normalize(request.Method);
        if (method == null)
            return Fail(HttpStatusCode.BadRequest, $"Unknown payment method. Allowed: {string.Join(", ", PaymentMethod.All)}.");

        var amount = decimal.Round(request.Amount, 2);
        if (amount <= 0)
            return Fail(HttpStatusCode.BadRequest, "Amount must be greater than 0.");

        return await RunAsync(async () =>
        {
            if (!await LockAsync(id))
                return NotFound(id);

            var r = await reservations.GetByIdForUpdateAsync(id);
            if (r == null)
                return NotFound(id);

            if (r.Status != ReservationStatus.Confirmed && r.Status != ReservationStatus.CheckedIn)
                return Fail(HttpStatusCode.BadRequest, "Payments are accepted only for Confirmed and CheckedIn reservations.");

            var debt = r.TotalAmount - Paid(r);
            if (debt <= 0)
                return Fail(HttpStatusCode.BadRequest, "Reservation is already paid.");

            // платить можно только ровно сумму долга: ни больше, ни меньше
            if (amount != debt)
                return Fail(HttpStatusCode.BadRequest, $"Payment must be exactly equal to the debt ({debt}).");

            r.Payments.Add(new Payment { Amount = amount, Method = method });
            await reservations.SaveChangesAsync();

            await extras.AddNotificationAsync(r.GuestId, "PaymentAccepted", r.Id);
            await extras.AddAuditAsync(currentUser.UserName, "PaymentAdded", r.Id, $"{amount} {method}");

            return new ApiResponse<string>(HttpStatusCode.OK, "Payment accepted.");
        });
    }

    public async Task<ApiResponse<List<PaymentDto>>> GetPaymentsAsync(int id)
    {
        if (!await reservations.ExistsAsync(id))
            return new ApiResponse<List<PaymentDto>>(HttpStatusCode.NotFound, $"Reservation with id {id} not found.");

        var payments = await reservations.GetPaymentsAsync(id);
        return new ApiResponse<List<PaymentDto>>(HttpStatusCode.OK, "Payments.", payments.Select(ReservationMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<List<DebtorDto>>> GetDebtorsAsync()
    {
        var debtors = await reservations.GetDebtorsAsync();
        return new ApiResponse<List<DebtorDto>>(HttpStatusCode.OK, "Debtors.", debtors);
    }

    // ───────────────────────── отчёты ─────────────────────────

    public async Task<ApiResponse<OccupancyDto>> GetOccupancyAsync(DateTime date)
    {
        date = date.Date;
        var totalRooms = await rooms.CountActiveAsync();
        var occupied = await reservations.CountOccupiedRoomsAsync(date);

        var dto = new OccupancyDto
        {
            Date = date,
            TotalRooms = totalRooms,
            OccupiedRooms = occupied,
            OccupancyPercent = totalRooms == 0 ? 0 : decimal.Round(occupied * 100m / totalRooms, 2)
        };

        return new ApiResponse<OccupancyDto>(HttpStatusCode.OK, "Occupancy.", dto);
    }

    public async Task<ApiResponse<RevenueDto>> GetRevenueAsync(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            return new ApiResponse<RevenueDto>(HttpStatusCode.BadRequest, "'from' must not be later than 'to'.");

        var list = await reservations.GetCheckedOutAsync(from.Date, to.Date);
        var roomsRevenue = list.Sum(r => ReservationMapper.Nights(r) * r.NightPrice);
        var servicesRevenue = list.Sum(ServicesAmount);

        var dto = new RevenueDto
        {
            DateFrom = from.Date,
            DateTo = to.Date,
            TotalReservations = list.Count,
            RoomsRevenue = roomsRevenue,
            ServicesRevenue = servicesRevenue,
            TotalRevenue = roomsRevenue + servicesRevenue
        };

        return new ApiResponse<RevenueDto>(HttpStatusCode.OK, "Revenue.", dto);
    }

    public async Task<ApiResponse<List<RoomTypeRevenueDto>>> GetRevenueByRoomTypeAsync(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            return new ApiResponse<List<RoomTypeRevenueDto>>(HttpStatusCode.BadRequest, "'from' must not be later than 'to'.");

        var list = await reservations.GetCheckedOutAsync(from.Date, to.Date);
        var result = list
            .GroupBy(r => new { r.Room.RoomTypeId, r.Room.RoomType.Name })
            .Select(g => new RoomTypeRevenueDto
            {
                RoomTypeId = g.Key.RoomTypeId,
                RoomTypeName = g.Key.Name,
                ReservationsCount = g.Count(),
                Nights = g.Sum(ReservationMapper.Nights),
                RoomsRevenue = g.Sum(r => ReservationMapper.Nights(r) * r.NightPrice)
            })
            .OrderByDescending(x => x.RoomsRevenue)
            .ToList();

        return new ApiResponse<List<RoomTypeRevenueDto>>(HttpStatusCode.OK, "Revenue by room type.", result);
    }

    // ───────────────────────── вспомогательное ─────────────────────────

    private static ApiResponse<string> Fail(HttpStatusCode code, string message) => new(code, message);

    private static ApiResponse<string> NotFound(int id) => Fail(HttpStatusCode.NotFound, $"Reservation with id {id} not found.");

    private static decimal Paid(Reservation r) => r.Payments.Sum(p => p.Amount);

    private static decimal ServicesAmount(Reservation r) => r.Services.Sum(s => s.Price * s.Quantity);

    private static string? ValidateDates(DateTime checkIn, DateTime checkOut)
    {
        if (checkOut <= checkIn)
            return "CheckOutDate must be later than CheckInDate (at least one night).";
        if (checkIn < DateHelper.Today)
            return "CheckInDate must not be in the past.";
        return null;
    }

    private void AddHistory(Reservation r, string status) => r.History.Add(new StatusHistory
    {
        Status = status,
        ChangedBy = currentUser.UserName,
        ChangedAt = DateTime.UtcNow
    });

    /// <summary>
    /// Блокирует строки номера (и при необходимости второго номера) и бронирования.
    /// Порядок всегда один: сначала номера по возрастанию id, потом бронирование.
    /// </summary>
    private async Task<bool> LockAsync(int reservationId, int? extraRoomId = null)
    {
        var roomId = await reservations.GetRoomIdAsync(reservationId);
        if (roomId == null)
            return false;

        var roomIds = new[] { roomId.Value, extraRoomId ?? roomId.Value }.Distinct().OrderBy(x => x);
        foreach (var rid in roomIds)
            await reservations.LockRoomAsync(rid);

        await reservations.LockReservationAsync(reservationId);
        return true;
    }

    /// <summary>Выполняет действие в транзакции: успех (200) фиксируется, любой другой ответ откатывает.</summary>
    private async Task<ApiResponse<string>> RunAsync(Func<Task<ApiResponse<string>>> action)
    {
        ApiResponse<string> result = null!;
        await reservations.InTransactionAsync(async () =>
        {
            result = await action();
            return result.StatusCode == HttpStatusCode.OK;
        });
        return result;
    }

    private static string BuildConfirmationEmail(Reservation r)
    {
        Func<string, string> enc = WebUtility.HtmlEncode;
        return $"<p>Dear {enc(r.Guest.FullName)}, your reservation #{r.Id} is confirmed.</p>" +
               $"<p>Room: {enc(r.Room.RoomNumber)}</p>" +
               $"<p>Check-in: {r.CheckInDate:yyyy-MM-dd}<br/>Check-out: {r.CheckOutDate:yyyy-MM-dd}</p>" +
               $"<p>Total amount: {r.TotalAmount:0.00}</p>";
    }

    private async Task TrySendEmailAsync(string to, string subject, string body)
    {
        try
        {
            await emailSender.SendEmailAsync(to, subject, body);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send e-mail to {Recipient}", to);
        }
    }
}
