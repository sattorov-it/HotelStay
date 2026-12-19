using Application.Dtos;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RoomRepository(ApplicationDbContext context) : IRoomRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<List<Room>> GetAllAsync()
    {
        return await _context.Rooms.AsNoTracking()
            .Include(r => r.RoomType)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await _context.Rooms.AsNoTracking()
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Room?> GetByIdForUpdateAsync(int id)
    {
        return await _context.Rooms
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<bool> RoomNumberExistsAsync(string roomNumber, int? excludeId = null)
    {
        return await _context.Rooms.AsNoTracking()
            .AnyAsync(r => r.RoomNumber == roomNumber && (excludeId == null || r.Id != excludeId));
    }

    public async Task AddAsync(Room room)
    {
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Room room)
    {
        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasAnyReservationsAsync(int roomId)
    {
        return await _context.Reservations.AsNoTracking().AnyAsync(r => r.RoomId == roomId);
    }

    public async Task<int> CountActiveAsync()
    {
        return await _context.Rooms.AsNoTracking().CountAsync(r => r.IsActive);
    }

    public async Task<List<Room>> GetAvailableAsync(DateTime checkIn, DateTime checkOut, int guestsCount)
    {
        var notBlocking = ReservationStatus.NotBlocking;

        return await _context.Rooms.AsNoTracking()
            .Include(r => r.RoomType)
            .Where(r => r.IsActive
                        && r.RoomType.Capacity >= guestsCount
                        && !r.Reservations.Any(x => x.CheckInDate < checkOut
                                                    && x.CheckOutDate > checkIn
                                                    && !notBlocking.Contains(x.Status)))
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<(List<Room> Items, int TotalCount)> SearchAsync(RoomFilterDto filter)
    {
        var query = _context.Rooms.AsNoTracking().AsQueryable();

        if (filter.Floor.HasValue)
            query = query.Where(r => r.Floor == filter.Floor.Value);
        if (filter.RoomTypeId.HasValue)
            query = query.Where(r => r.RoomTypeId == filter.RoomTypeId.Value);
        if (filter.MinPrice.HasValue)
            query = query.Where(r => r.RoomType.BasePrice >= filter.MinPrice.Value);
        if (filter.MaxPrice.HasValue)
            query = query.Where(r => r.RoomType.BasePrice <= filter.MaxPrice.Value);
        if (filter.IsActive.HasValue)
            query = query.Where(r => r.IsActive == filter.IsActive.Value);

        var total = await query.CountAsync();

        var skip = ((long)filter.PageNumber - 1) * filter.PageSize;
        if (skip > int.MaxValue)
            return (new List<Room>(), total);

        var items = await query
            .Include(r => r.RoomType)
            .OrderBy(r => r.RoomNumber)
            .Skip((int)skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<Room>> GetForCleaningAsync()
    {
        return await _context.Rooms.AsNoTracking()
            .Include(r => r.RoomType)
            .Where(r => r.NeedsCleaning)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<List<int>> GetRoomIdsByTypeAsync(int roomTypeId)
    {
        return await _context.Rooms.AsNoTracking()
            .Where(r => r.RoomTypeId == roomTypeId)
            .Select(r => r.Id)
            .ToListAsync();
    }

    public async Task<List<RoomType>> GetRoomTypesAsync()
    {
        return await _context.RoomTypes.AsNoTracking().OrderBy(t => t.Id).ToListAsync();
    }

    public async Task<RoomType?> GetRoomTypeForUpdateAsync(int id)
    {
        return await _context.RoomTypes.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<bool> RoomTypeExistsAsync(int id)
    {
        return await _context.RoomTypes.AsNoTracking().AnyAsync(t => t.Id == id);
    }

    public async Task<bool> RoomTypeNameExistsAsync(string name, int excludeId)
    {
        return await _context.RoomTypes.AsNoTracking()
            .AnyAsync(t => t.Id != excludeId && t.Name.ToLower() == name.ToLower());
    }
}
