using System.Net;
using Application.Common;
using Application.Dtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;
using Application.Responses;
using Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class ServiceService(
    IServiceRepository serviceRepository,
    IExtraRepository extraRepository,
    ICurrentUserService currentUser,
    IMemoryCache memoryCache) : IServiceService
{
    private readonly IServiceRepository repository = serviceRepository;
    private readonly IExtraRepository extras = extraRepository;
    private readonly IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<List<ServiceDto>>> GetAllAsync()
    {
        var list = await repository.GetAllAsync();
        return new ApiResponse<List<ServiceDto>>(HttpStatusCode.OK, "Services.", list.Select(ServiceMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<string>> CreateAsync(CreateServiceDto request)
    {
        if (request.Price <= 0)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Price must be greater than 0.");

        var service = new Service
        {
            Name = request.Name.Trim(),
            Price = request.Price,
            IsActive = true
        };
        await repository.AddAsync(service);

        return new ApiResponse<string>(HttpStatusCode.OK, "Service created.", service.Id.ToString());
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateServiceDto request)
    {
        var service = await repository.GetByIdForUpdateAsync(id);
        if (service == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Service with id {id} not found.");

        if (request.Price <= 0)
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Price must be greater than 0.");

        var oldPrice = service.Price;
        service.Name = request.Name.Trim();
        service.Price = request.Price;
        service.IsActive = request.IsActive;
        await repository.SaveChangesAsync();

        if (oldPrice != request.Price)
            await extras.AddAuditAsync(currentUser.UserName, "ServicePrice", id, $"{oldPrice} -> {request.Price}");

        cache.Remove(CacheKeys.Service(id));
        return new ApiResponse<string>(HttpStatusCode.OK, "Service updated.");
    }

    public async Task<ApiResponse<ServiceDto>> GetByIdAsync(int id)
    {
        var key = CacheKeys.Service(id);

        if (!cache.TryGetValue(key, out ServiceDto? dto))
        {
            var service = await repository.GetByIdAsync(id);
            if (service == null)
                return new ApiResponse<ServiceDto>(HttpStatusCode.NotFound, $"Service with id {id} not found.");

            dto = ServiceMapper.ToDto(service);
            cache.Set(key, dto, CacheKeys.Options());
        }

        return new ApiResponse<ServiceDto>(HttpStatusCode.OK, "Service with given id.", dto!);
    }

    public async Task<ApiResponse<List<ServicePopularityDto>>> GetPopularAsync(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            return new ApiResponse<List<ServicePopularityDto>>(HttpStatusCode.BadRequest, "'from' must not be later than 'to'.");

        var list = await repository.GetPopularAsync(from.Date, to.Date);
        return new ApiResponse<List<ServicePopularityDto>>(HttpStatusCode.OK, "Popular services.", list);
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var service = await repository.GetByIdForUpdateAsync(id);
        if (service == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Service with id {id} not found.");

        if (await repository.HasOrdersAsync(id))
            return new ApiResponse<string>(HttpStatusCode.BadRequest,
                "Service has been ordered and cannot be deleted. Disable it instead (isActive = false).");

        await repository.DeleteAsync(service);
        cache.Remove(CacheKeys.Service(id));
        return new ApiResponse<string>(HttpStatusCode.OK, "Service deleted.");
    }
}
