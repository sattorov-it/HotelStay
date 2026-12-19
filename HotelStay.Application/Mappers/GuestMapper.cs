using Application.Dtos;
using Domain.Entities;

namespace Application.Mappers;

public static class GuestMapper
{
    public static GuestDto ToDto(Guest guest) => new()
    {
        Id = guest.Id,
        FullName = guest.FullName,
        Phone = guest.Phone,
        Email = guest.Email,
        PassportNumber = guest.PassportNumber
    };
}
