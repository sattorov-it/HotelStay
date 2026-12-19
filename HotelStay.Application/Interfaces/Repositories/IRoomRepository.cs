using Application.Dtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<Room?> GetByIdForUpdateAsync(int id);
    Task<bool> RoomNumberExistsAsync(string roomNumber, int? excludeId = null);
    Task AddAsync(Room room);
    Task DeleteAsync(Room room);
    Task SaveChangesAsync();
    Task<bool> HasAnyReservationsAsync(int roomId);
    Task<int> CountActiveAsync();
    Task<List<Room>> GetAvailableAsync(DateTime checkIn, DateTime checkOut, int guestsCount);
    Task<(List<Room> Items, int TotalCount)> SearchAsync(RoomFilterDto filter);
    Task<List<Room>> GetForCleaningAsync();
    Task<List<int>> GetRoomIdsByTypeAsync(int roomTypeId);

    Task<List<RoomType>> GetRoomTypesAsync();
    Task<RoomType?> GetRoomTypeForUpdateAsync(int id);
    Task<bool> RoomTypeExistsAsync(int id);
    Task<bool> RoomTypeNameExistsAsync(string name, int excludeId);
}
