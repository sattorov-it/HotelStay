using Application.Dtos;
using Domain.Entities;

namespace Application.Mappers;

public static class ReservationMapper
{
    public static ReservationDto ToDto(Reservation r) => new()
    {
        Id = r.Id,
        RoomId = r.RoomId,
        RoomNumber = r.Room.RoomNumber,
        GuestId = r.GuestId,
        GuestName = r.Guest.FullName,
        CheckInDate = r.CheckInDate,
        CheckOutDate = r.CheckOutDate,
        GuestsCount = r.GuestsCount,
        Status = r.Status,
        NightPrice = r.NightPrice,
        TotalAmount = r.TotalAmount,
        Services = r.Services.Select(s => new ReservationServiceDto
        {
            Id = s.Id,
            ServiceId = s.ServiceId,
            ServiceName = s.Service.Name,
            Quantity = s.Quantity,
            Price = s.Price
        }).ToList()
    };

    public static PaymentDto ToDto(Payment p) => new()
    {
        Id = p.Id,
        ReservationId = p.ReservationId,
        Amount = p.Amount,
        Method = p.Method,
        CreatedAt = p.CreatedAt
    };

    public static int Nights(Reservation r) => (r.CheckOutDate.Date - r.CheckInDate.Date).Days;
}
