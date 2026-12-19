using Application.Dtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IServiceService
{
    Task<ApiResponse<List<ServiceDto>>> GetAllAsync();
    Task<ApiResponse<string>> CreateAsync(CreateServiceDto request);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateServiceDto request);
    Task<ApiResponse<ServiceDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<ServicePopularityDto>>> GetPopularAsync(DateTime from, DateTime to);
    Task<ApiResponse<string>> DeleteAsync(int id);
}
