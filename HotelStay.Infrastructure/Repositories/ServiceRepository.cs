using Application.Dtos;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ServiceRepository(ApplicationDbContext context) : IServiceRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<List<Service>> GetAllAsync()
    {
        return await _context.Services.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        return await _context.Services.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Service?> GetByIdForUpdateAsync(int id)
    {
        return await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(Service service)
    {
        _context.Services.Add(service);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Service service)
    {
        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasOrdersAsync(int serviceId)
    {
        return await _context.ReservationServices.AsNoTracking().AnyAsync(rs => rs.ServiceId == serviceId);
    }

    public async Task<List<ServicePopularityDto>> GetPopularAsync(DateTime from, DateTime to)
    {
        var toExclusive = to.Date.AddDays(1);

        return await _context.ReservationServices.AsNoTracking()
            .Where(rs => rs.CreatedAt >= from.Date && rs.CreatedAt < toExclusive)
            .GroupBy(rs => new { rs.ServiceId, rs.Service.Name })
            .Select(g => new ServicePopularityDto
            {
                ServiceId = g.Key.ServiceId,
                Name = g.Key.Name,
                TotalQuantity = g.Sum(x => x.Quantity),
                ReservationsCount = g.Select(x => x.ReservationId).Distinct().Count(),
                Revenue = g.Sum(x => x.Price * x.Quantity)
            })
            .OrderByDescending(x => x.Revenue)
            .ToListAsync();
    }
}
