using Application.Dtos;
using Domain.Entities;

namespace Application.Mappers;

public static class ServiceMapper
{
    public static ServiceDto ToDto(Service s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Price = s.Price,
        IsActive = s.IsActive
    };
}
