using Application.Dtos;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GuestRepository(ApplicationDbContext context) : IGuestRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Guest?> GetByIdAsync(int id)
    {
        return await _context.Guests.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<Guest?> GetByIdForUpdateAsync(int id)
    {
        return await _context.Guests.FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<bool> PhoneExistsAsync(string phone, int? excludeId = null)
    {
        return await _context.Guests.AsNoTracking()
            .AnyAsync(g => g.Phone == phone && (excludeId == null || g.Id != excludeId));
    }

    public async Task AddAsync(Guest guest)
    {
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guest guest)
    {
        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasReservationsAsync(int guestId)
    {
        return await _context.Reservations.AsNoTracking().AnyAsync(r => r.GuestId == guestId);
    }

    public async Task<(List<Guest> Items, int TotalCount)> SearchAsync(GuestFilterDto filter)
    {
        var query = _context.Guests.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var pattern = SqlLike.Contains(filter.Name);
            query = query.Where(g => EF.Functions.ILike(g.FullName, pattern));
        }

        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            var pattern = SqlLike.Contains(filter.Phone);
            query = query.Where(g => EF.Functions.ILike(g.Phone, pattern));
        }

        var total = await query.CountAsync();

        var skip = ((long)filter.PageNumber - 1) * filter.PageSize;
        if (skip > int.MaxValue)
            return (new List<Guest>(), total);

        var items = await query
            .OrderBy(g => g.FullName)
            .ThenBy(g => g.Id)
            .Skip((int)skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, total);
    }
}
