using Application.Dtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IRoomService
{
    Task<ApiResponse<List<RoomDto>>> GetAllAsync();
    Task<ApiResponse<RoomDto>> GetByIdAsync(int id);
    Task<ApiResponse<string>> CreateAsync(CreateRoomDto request);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateRoomDto request);
    Task<ApiResponse<List<RoomTypeDto>>> GetRoomTypesAsync();
    Task<ApiResponse<List<RoomDto>>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, int guestsCount);
    Task<ApiResponse<PagedResultDto<RoomDto>>> SearchAsync(RoomFilterDto filter);
    Task<ApiResponse<List<ReservationDto>>> GetRoomReservationsAsync(int id, DateTime from, DateTime to);
    Task<ApiResponse<string>> DeleteAsync(int id);
    Task<ApiResponse<List<RoomStatusDto>>> GetStatusesAsync(DateTime date);
    Task<ApiResponse<string>> UpdateRoomTypeAsync(int id, UpdateRoomTypeDto request);
    Task<ApiResponse<string>> SetCleaningStatusAsync(int id, SetCleaningStatusDto request);
    Task<ApiResponse<List<RoomDto>>> GetRoomsForCleaningAsync();
}
