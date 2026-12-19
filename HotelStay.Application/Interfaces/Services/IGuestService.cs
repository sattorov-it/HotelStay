using Application.Dtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IGuestService
{
    Task<ApiResponse<GuestDto>> GetByIdAsync(int id);
    Task<ApiResponse<string>> CreateAsync(CreateGuestDto request);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateGuestDto request);
    Task<ApiResponse<List<ReservationDto>>> GetGuestReservationsAsync(int id);
    Task<ApiResponse<PagedResultDto<GuestDto>>> SearchAsync(GuestFilterDto filter);
    Task<ApiResponse<string>> DeleteAsync(int id);
    Task<ApiResponse<GuestStatisticsDto>> GetStatisticsAsync(int id);
}
