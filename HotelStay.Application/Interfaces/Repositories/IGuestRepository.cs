using Application.Dtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IGuestRepository
{
    Task<Guest?> GetByIdAsync(int id);
    Task<Guest?> GetByIdForUpdateAsync(int id);
    Task<bool> PhoneExistsAsync(string phone, int? excludeId = null);
    Task AddAsync(Guest guest);
    Task DeleteAsync(Guest guest);
    Task SaveChangesAsync();
    Task<bool> HasReservationsAsync(int guestId);
    Task<(List<Guest> Items, int TotalCount)> SearchAsync(GuestFilterDto filter);
}
