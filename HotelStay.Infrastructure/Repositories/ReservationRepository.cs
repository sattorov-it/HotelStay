using Application.Dtos;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReservationRepository(ApplicationDbContext context) : IReservationRepository
{
    private readonly ApplicationDbContext _context = context;

    // ───────────── транзакции и блокировки ─────────────

    public async Task InTransactionAsync(Func<Task<bool>> action)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            if (await action())
            {
                await transaction.CommitAsync();
            }
            else
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();
            }
        }
        catch
        {
            await transaction.RollbackAsync();
            _context.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task LockRoomAsync(int roomId)
    {
        await _context.Database.ExecuteSqlAsync($"SELECT id FROM rooms WHERE id = {roomId} FOR UPDATE");
    }

    public async Task LockReservationAsync(int reservationId)
    {
        await _context.Database.ExecuteSqlAsync($"SELECT id FROM reservations WHERE id = {reservationId} FOR UPDATE");
    }

    // ───────────── проверки ─────────────

    public async Task<int?> GetRoomIdAsync(int reservationId)
    {
        return await _context.Reservations.AsNoTracking()
            .Where(r => r.Id == reservationId)
            .Select(r => (int?)r.RoomId)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Reservations.AsNoTracking().AnyAsync(r => r.Id == id);
    }

    public async Task<bool> HasOverlapAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeReservationId)
    {
        var notBlocking = ReservationStatus.NotBlocking;

        return await _context.Reservations.AsNoTracking()
            .AnyAsync(r => r.RoomId == roomId
                           && r.CheckInDate < checkOut
                           && r.CheckOutDate > checkIn
                           && !notBlocking.Contains(r.Status)
                           && (excludeReservationId == null || r.Id != excludeReservationId));
    }

    public async Task<bool> HasActiveForRoomAsync(int roomId)
    {
        var active = ReservationStatus.Active;
        return await _context.Reservations.AsNoTracking()
            .AnyAsync(r => r.RoomId == roomId && active.Contains(r.Status));
    }

    public async Task<bool> HasActiveWithGuestsAboveAsync(int roomTypeId, int capacity)
    {
        var active = ReservationStatus.Active;
        return await _context.Reservations.AsNoTracking()
            .AnyAsync(r => r.Room.RoomTypeId == roomTypeId && active.Contains(r.Status) && r.GuestsCount > capacity);
    }

    // ───────────── чтение и запись одной брони ─────────────

    public async Task AddAsync(Reservation reservation)
    {
        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();
    }

    public async Task<Reservation?> GetByIdAsync(int id)
    {
        return await ListQuery()
            .Include(r => r.Payments)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Reservation?> GetByIdForUpdateAsync(int id)
    {
        return await _context.Reservations
            .Include(r => r.Room)
            .Include(r => r.Guest)
            .Include(r => r.Services).ThenInclude(s => s.Service)
            .Include(r => r.Payments)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public void RemoveServiceLine(ReservationService line)
    {
        _context.ReservationServices.Remove(line);
    }

    public async Task DeleteAsync(Reservation reservation)
    {
        var history = await _context.StatusHistory.Where(h => h.ReservationId == reservation.Id).ToListAsync();
        _context.StatusHistory.RemoveRange(history);
        _context.ReservationServices.RemoveRange(reservation.Services);
        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    // ───────────── списки ─────────────

    public async Task<(List<Reservation> Items, int TotalCount)> SearchAsync(ReservationFilterDto filter)
    {
        var query = _context.Reservations.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(r => r.Status == filter.Status);

        // период пересекается с проживанием
        if (filter.DateFrom.HasValue)
        {
            var from = filter.DateFrom.Value.Date;
            query = query.Where(r => r.CheckOutDate >= from);
        }

        if (filter.DateTo.HasValue)
        {
            var to = filter.DateTo.Value.Date;
            query = query.Where(r => r.CheckInDate <= to);
        }

        if (!string.IsNullOrWhiteSpace(filter.GuestName))
        {
            var pattern = SqlLike.Contains(filter.GuestName);
            query = query.Where(r => EF.Functions.ILike(r.Guest.FullName, pattern));
        }

        if (!string.IsNullOrWhiteSpace(filter.RoomNumber))
        {
            var pattern = SqlLike.Contains(filter.RoomNumber);
            query = query.Where(r => EF.Functions.ILike(r.Room.RoomNumber, pattern));
        }

        var total = await query.CountAsync();

        var skip = ((long)filter.PageNumber - 1) * filter.PageSize;
        if (skip > int.MaxValue)
            return (new List<Reservation>(), total);

        var items = await query
            .Include(r => r.Room)
            .Include(r => r.Guest)
            .Include(r => r.Services).ThenInclude(s => s.Service)
            .AsSplitQuery()
            .OrderByDescending(r => r.CheckInDate)
            .ThenByDescending(r => r.Id)
            .Skip((int)skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<Reservation>> GetArrivalsAsync(DateTime date)
    {
        var statuses = new[] { ReservationStatus.Pending, ReservationStatus.Confirmed, ReservationStatus.CheckedIn };
        return await ListQuery()
            .Where(r => statuses.Contains(r.Status) && r.CheckInDate == date)
            .OrderBy(r => r.Room.RoomNumber)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetDeparturesAsync(DateTime date)
    {
        return await ListQuery()
            .Where(r => (r.Status == ReservationStatus.CheckedIn || r.Status == ReservationStatus.CheckedOut) && r.CheckOutDate == date)
            .OrderBy(r => r.Room.RoomNumber)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetCurrentAsync()
    {
        return await ListQuery()
            .Where(r => r.Status == ReservationStatus.CheckedIn)
            .OrderBy(r => r.Room.RoomNumber)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetByRoomAsync(int roomId, DateTime from, DateTime to)
    {
        return await ListQuery()
            .Where(r => r.RoomId == roomId && r.CheckInDate <= to && r.CheckOutDate >= from)
            .OrderBy(r => r.CheckInDate)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetByGuestAsync(int guestId)
    {
        return await ListQuery()
            .Where(r => r.GuestId == guestId)
            .OrderByDescending(r => r.CheckInDate)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetCoveringAsync(DateTime date)
    {
        var active = ReservationStatus.Active;
        return await _context.Reservations.AsNoTracking()
            .Include(r => r.Guest)
            .Where(r => active.Contains(r.Status) && r.CheckInDate <= date && r.CheckOutDate > date)
            .ToListAsync();
    }

    public async Task<int> CountOccupiedRoomsAsync(DateTime date)
    {
        return await _context.Reservations.AsNoTracking()
            .Where(r => r.Status == ReservationStatus.CheckedIn && r.CheckInDate <= date && r.CheckOutDate > date)
            .Select(r => r.RoomId)
            .Distinct()
            .CountAsync();
    }

    public async Task<List<Reservation>> GetCheckedOutAsync(DateTime from, DateTime to)
    {
        return await _context.Reservations.AsNoTracking()
            .Include(r => r.Room).ThenInclude(x => x.RoomType)
            .Include(r => r.Services)
            .AsSplitQuery()
            .Where(r => r.Status == ReservationStatus.CheckedOut && r.CheckOutDate >= from && r.CheckOutDate <= to)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetCheckedOutByGuestAsync(int guestId)
    {
        return await _context.Reservations.AsNoTracking()
            .Where(r => r.GuestId == guestId && r.Status == ReservationStatus.CheckedOut)
            .ToListAsync();
    }

    public async Task<List<DebtorDto>> GetDebtorsAsync()
    {
        var statuses = new[] { ReservationStatus.Confirmed, ReservationStatus.CheckedIn };

        return await _context.Reservations.AsNoTracking()
            .Where(r => statuses.Contains(r.Status))
            .Select(r => new DebtorDto
            {
                ReservationId = r.Id,
                GuestName = r.Guest.FullName,
                Phone = r.Guest.Phone,
                RoomNumber = r.Room.RoomNumber,
                Status = r.Status,
                TotalAmount = r.TotalAmount,
                PaidAmount = r.Payments.Sum(p => p.Amount),
                Debt = r.TotalAmount - r.Payments.Sum(p => p.Amount)
            })
            .Where(d => d.Debt > 0)
            .OrderByDescending(d => d.Debt)
            .ToListAsync();
    }

    public async Task<List<Payment>> GetPaymentsAsync(int reservationId)
    {
        return await _context.Payments.AsNoTracking()
            .Where(p => p.ReservationId == reservationId)
            .OrderBy(p => p.CreatedAt).ThenBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<List<StatusHistory>> GetHistoryAsync(int reservationId)
    {
        return await _context.StatusHistory.AsNoTracking()
            .Where(h => h.ReservationId == reservationId)
            .OrderBy(h => h.ChangedAt).ThenBy(h => h.Id)
            .ToListAsync();
    }

    private IQueryable<Reservation> ListQuery()
    {
        return _context.Reservations.AsNoTracking()
            .Include(r => r.Room)
            .Include(r => r.Guest)
            .Include(r => r.Services).ThenInclude(s => s.Service)
            .AsSplitQuery();
    }
}
