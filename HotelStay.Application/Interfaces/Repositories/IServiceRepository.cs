using Application.Dtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IServiceRepository
{
    Task<List<Service>> GetAllAsync();
    Task<Service?> GetByIdAsync(int id);
    Task<Service?> GetByIdForUpdateAsync(int id);
    Task AddAsync(Service service);
    Task DeleteAsync(Service service);
    Task SaveChangesAsync();
    Task<bool> HasOrdersAsync(int serviceId);
    Task<List<ServicePopularityDto>> GetPopularAsync(DateTime from, DateTime to);
}
