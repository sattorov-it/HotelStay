using System.Net;
using Application.Common;
using Application.Dtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;
using Application.Responses;
using Domain.Constants;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class RoomService(
    IRoomRepository roomRepository,
    IReservationRepository reservationRepository,
    IExtraRepository extraRepository,
    ICurrentUserService currentUser,
    IMemoryCache memoryCache) : IRoomService
{
    private readonly IRoomRepository rooms = roomRepository;
    private readonly IReservationRepository reservations = reservationRepository;
    private readonly IExtraRepository extras = extraRepository;
    private readonly IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<List<RoomDto>>> GetAllAsync()
    {
        var list = await rooms.GetAllAsync();
        return new ApiResponse<List<RoomDto>>(HttpStatusCode.OK, "Rooms.", list.Select(RoomMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<RoomDto>> GetByIdAsync(int id)
    {
        var key = CacheKeys.Room(id);

        if (!cache.TryGetValue(key, out RoomDto? dto))
        {
            var room = await rooms.GetByIdAsync(id);
            if (room == null)
                return new ApiResponse<RoomDto>(HttpStatusCode.NotFound, $"Room with id {id} not found.");

            dto = RoomMapper.ToDto(room);
            cache.Set(key, dto, CacheKeys.Options());
        }

        return new ApiResponse<RoomDto>(HttpStatusCode.OK, "Room with given id.", dto!);
    }

    public async Task<ApiResponse<string>> CreateAsync(CreateRoomDto request)
    {
        var roomNumber = request.RoomNumber.Trim();
        if (roomNumber.Length == 0)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "RoomNumber is required.");

        if (!await rooms.RoomTypeExistsAsync(request.RoomTypeId))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, $"Room type with id {request.RoomTypeId} does not exist.");

        if (await rooms.RoomNumberExistsAsync(roomNumber))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, $"Room number {roomNumber} is already taken.");

        var room = new Domain.Entities.Room
        {
            RoomNumber = roomNumber,
            RoomTypeId = request.RoomTypeId,
            Floor = request.Floor,
            IsActive = true
        };
        await rooms.AddAsync(room);

        return new ApiResponse<string>(HttpStatusCode.OK, "Room created.", room.Id.ToString());
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateRoomDto request)
    {
        var room = await rooms.GetByIdForUpdateAsync(id);
        if (room == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Room with id {id} not found.");

        if (!await rooms.RoomTypeExistsAsync(request.RoomTypeId))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, $"Room type with id {request.RoomTypeId} does not exist.");

        if (room.IsActive && !request.IsActive && await reservations.HasActiveForRoomAsync(id))
            return new ApiResponse<string>(HttpStatusCode.BadRequest,
                "Room has active reservations (Pending, Confirmed, CheckedIn) and cannot be disabled.");

        room.RoomTypeId = request.RoomTypeId;
        room.Floor = request.Floor;
        room.IsActive = request.IsActive;
        await rooms.SaveChangesAsync();

        cache.Remove(CacheKeys.Room(id));
        return new ApiResponse<string>(HttpStatusCode.OK, "Room updated.");
    }

    public async Task<ApiResponse<List<RoomTypeDto>>> GetRoomTypesAsync()
    {
        if (!cache.TryGetValue(CacheKeys.RoomTypes, out List<RoomTypeDto>? types))
        {
            var list = await rooms.GetRoomTypesAsync();
            types = list.Select(RoomMapper.ToDto).ToList();
            cache.Set(CacheKeys.RoomTypes, types, CacheKeys.Options());
        }

        return new ApiResponse<List<RoomTypeDto>>(HttpStatusCode.OK, "Room types.", types!);
    }

    public async Task<ApiResponse<List<RoomDto>>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, int guestsCount)
    {
        checkIn = checkIn.Date;
        checkOut = checkOut.Date;

        if (checkOut <= checkIn)
            return new ApiResponse<List<RoomDto>>(HttpStatusCode.BadRequest, "CheckOut must be later than CheckIn (at least one night).");
        if (guestsCount < 1)
            return new ApiResponse<List<RoomDto>>(HttpStatusCode.BadRequest, "GuestsCount must be at least 1.");

        var list = await rooms.GetAvailableAsync(checkIn, checkOut, guestsCount);

        // заблокированные номера не показываем
        var blockedIds = await extras.GetBlockedRoomIdsAsync(checkIn, checkOut);
        list = list.Where(r => !blockedIds.Contains(r.Id)).ToList();

        return new ApiResponse<List<RoomDto>>(HttpStatusCode.OK, "Available rooms.", list.Select(RoomMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<PagedResultDto<RoomDto>>> SearchAsync(RoomFilterDto filter)
    {
        var (pageNumber, pageSize, error) = Paging.Normalize(filter.PageNumber, filter.PageSize);
        if (error != null)
            return new ApiResponse<PagedResultDto<RoomDto>>(HttpStatusCode.BadRequest, error);
        if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            return new ApiResponse<PagedResultDto<RoomDto>>(HttpStatusCode.BadRequest, "MinPrice must not be greater than MaxPrice.");

        filter.PageNumber = pageNumber;
        filter.PageSize = pageSize;

        var (items, total) = await rooms.SearchAsync(filter);
        var page = Paging.ToPage(items.Select(RoomMapper.ToDto).ToList(), total, pageNumber, pageSize);
        return new ApiResponse<PagedResultDto<RoomDto>>(HttpStatusCode.OK, "Rooms found.", page);
    }

    public async Task<ApiResponse<List<ReservationDto>>> GetRoomReservationsAsync(int id, DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            return new ApiResponse<List<ReservationDto>>(HttpStatusCode.BadRequest, "'from' must not be later than 'to'.");

        if (await rooms.GetByIdAsync(id) == null)
            return new ApiResponse<List<ReservationDto>>(HttpStatusCode.NotFound, $"Room with id {id} not found.");

        var list = await reservations.GetByRoomAsync(id, from.Date, to.Date);
        return new ApiResponse<List<ReservationDto>>(HttpStatusCode.OK, "Room reservations.", list.Select(ReservationMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var room = await rooms.GetByIdForUpdateAsync(id);
        if (room == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Room with id {id} not found.");

        if (await rooms.HasAnyReservationsAsync(id))
            return new ApiResponse<string>(HttpStatusCode.BadRequest,
                "Room has reservation history and cannot be deleted. Disable it instead (isActive = false).");

        await rooms.DeleteAsync(room);
        cache.Remove(CacheKeys.Room(id));
        return new ApiResponse<string>(HttpStatusCode.OK, "Room deleted.");
    }

    public async Task<ApiResponse<List<RoomStatusDto>>> GetStatusesAsync(DateTime date)
    {
        date = date.Date;
        var allRooms = await rooms.GetAllAsync();
        var covering = await reservations.GetCoveringAsync(date);
        var blockedIds = await extras.GetBlockedRoomIdsAsync(date, date.AddDays(1));

        var result = allRooms.Select(room =>
        {
            var dto = new RoomStatusDto
            {
                RoomId = room.Id,
                RoomNumber = room.RoomNumber,
                Floor = room.Floor,
                NeedsCleaning = room.NeedsCleaning,
                Status = RoomStatus.Free
            };

            if (!room.IsActive)
            {
                dto.Status = RoomStatus.Disabled;
                return dto;
            }

            if (blockedIds.Contains(room.Id))
            {
                dto.Status = RoomStatus.Blocked;
                return dto;
            }

            var roomReservations = covering.Where(r => r.RoomId == room.Id).ToList();
            var occupied = roomReservations.FirstOrDefault(r => r.Status == ReservationStatus.CheckedIn);
            var reserved = roomReservations.FirstOrDefault(r =>
                r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed);

            if (occupied != null)
            {
                dto.Status = RoomStatus.Occupied;
                dto.ReservationId = occupied.Id;
                dto.GuestName = occupied.Guest.FullName;
            }
            else if (reserved != null)
            {
                dto.Status = RoomStatus.Reserved;
                dto.ReservationId = reserved.Id;
                dto.GuestName = reserved.Guest.FullName;
            }

            return dto;
        }).ToList();

        return new ApiResponse<List<RoomStatusDto>>(HttpStatusCode.OK, "Room statuses.", result);
    }

    public async Task<ApiResponse<string>> UpdateRoomTypeAsync(int id, UpdateRoomTypeDto request)
    {
        var type = await rooms.GetRoomTypeForUpdateAsync(id);
        if (type == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Room type with id {id} not found.");

        var name = request.Name.Trim();
        if (name.Length == 0)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Name is required.");
        if (request.BasePrice <= 0)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "BasePrice must be greater than 0.");
        if (request.Capacity < 1)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Capacity must be at least 1.");
        if (await rooms.RoomTypeNameExistsAsync(name, id))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, $"Room type name '{name}' is already used.");

        if (request.Capacity < type.Capacity && await reservations.HasActiveWithGuestsAboveAsync(id, request.Capacity))
            return new ApiResponse<string>(HttpStatusCode.BadRequest,
                "Capacity cannot be reduced: there are active reservations with more guests.");

        var oldPrice = type.BasePrice;
        type.Name = name;
        type.Description = request.Description;
        type.BasePrice = request.BasePrice;
        type.Capacity = request.Capacity;
        await rooms.SaveChangesAsync();

        if (oldPrice != request.BasePrice)
            await extras.AddAuditAsync(currentUser.UserName, "RoomTypePrice", id, $"{oldPrice} -> {request.BasePrice}");

        cache.Remove(CacheKeys.RoomTypes);
        foreach (var roomId in await rooms.GetRoomIdsByTypeAsync(id))
            cache.Remove(CacheKeys.Room(roomId));

        return new ApiResponse<string>(HttpStatusCode.OK, "Room type updated.");
    }

    public async Task<ApiResponse<string>> SetCleaningStatusAsync(int id, SetCleaningStatusDto request)
    {
        var room = await rooms.GetByIdForUpdateAsync(id);
        if (room == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Room with id {id} not found.");

        var wasDirty = room.NeedsCleaning;
        room.NeedsCleaning = request.NeedsCleaning;
        await rooms.SaveChangesAsync();

        // номер убран: записываем в журнал уборки, кто и когда
        if (wasDirty && !request.NeedsCleaning)
        {
            await extras.AddCleaningLogAsync(id, currentUser.UserName);
            await extras.AddAuditAsync(currentUser.UserName, "RoomCleaned", id, null);
        }

        cache.Remove(CacheKeys.Room(id));
        return new ApiResponse<string>(HttpStatusCode.OK, "Cleaning status updated.");
    }

    public async Task<ApiResponse<List<RoomDto>>> GetRoomsForCleaningAsync()
    {
        var list = await rooms.GetForCleaningAsync();
        return new ApiResponse<List<RoomDto>>(HttpStatusCode.OK, "Rooms that need cleaning.", list.Select(RoomMapper.ToDto).ToList());
    }
}
