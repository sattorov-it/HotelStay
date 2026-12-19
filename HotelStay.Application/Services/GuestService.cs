using System.Net;
using Application.Common;
using Application.Dtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class GuestService(
    IGuestRepository guestRepository,
    IReservationRepository reservationRepository) : IGuestService
{
    private readonly IGuestRepository guests = guestRepository;
    private readonly IReservationRepository reservations = reservationRepository;

    public async Task<ApiResponse<GuestDto>> GetByIdAsync(int id)
    {
        var guest = await guests.GetByIdAsync(id);
        return guest == null
            ? new ApiResponse<GuestDto>(HttpStatusCode.NotFound, $"Guest with id {id} not found.")
            : new ApiResponse<GuestDto>(HttpStatusCode.OK, "Guest with given id.", GuestMapper.ToDto(guest));
    }

    public async Task<ApiResponse<string>> CreateAsync(CreateGuestDto request)
    {
        var phone = request.Phone.Trim();
        if (await guests.PhoneExistsAsync(phone))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, $"Phone {phone} is already registered.");

        var guest = new Guest
        {
            FullName = request.FullName.Trim(),
            Phone = phone,
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            PassportNumber = request.PassportNumber.Trim()
        };
        await guests.AddAsync(guest);

        return new ApiResponse<string>(HttpStatusCode.OK, "Guest registered.", guest.Id.ToString());
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateGuestDto request)
    {
        var guest = await guests.GetByIdForUpdateAsync(id);
        if (guest == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Guest with id {id} not found.");

        var phone = request.Phone.Trim();
        if (await guests.PhoneExistsAsync(phone, id))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, $"Phone {phone} is already registered.");

        guest.FullName = request.FullName.Trim();
        guest.Phone = phone;
        guest.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        guest.PassportNumber = request.PassportNumber.Trim();
        await guests.SaveChangesAsync();

        return new ApiResponse<string>(HttpStatusCode.OK, "Guest updated.");
    }

    public async Task<ApiResponse<List<ReservationDto>>> GetGuestReservationsAsync(int id)
    {
        if (await guests.GetByIdAsync(id) == null)
            return new ApiResponse<List<ReservationDto>>(HttpStatusCode.NotFound, $"Guest with id {id} not found.");

        var list = await reservations.GetByGuestAsync(id);
        return new ApiResponse<List<ReservationDto>>(HttpStatusCode.OK, "Guest reservations.", list.Select(ReservationMapper.ToDto).ToList());
    }

    public async Task<ApiResponse<PagedResultDto<GuestDto>>> SearchAsync(GuestFilterDto filter)
    {
        var (pageNumber, pageSize, error) = Paging.Normalize(filter.PageNumber, filter.PageSize);
        if (error != null)
            return new ApiResponse<PagedResultDto<GuestDto>>(HttpStatusCode.BadRequest, error);

        filter.PageNumber = pageNumber;
        filter.PageSize = pageSize;

        var (items, total) = await guests.SearchAsync(filter);
        var page = Paging.ToPage(items.Select(GuestMapper.ToDto).ToList(), total, pageNumber, pageSize);
        return new ApiResponse<PagedResultDto<GuestDto>>(HttpStatusCode.OK, "Guests found.", page);
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var guest = await guests.GetByIdForUpdateAsync(id);
        if (guest == null)
            return new ApiResponse<string>(HttpStatusCode.NotFound, $"Guest with id {id} not found.");

        if (await guests.HasReservationsAsync(id))
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Guest has reservations and cannot be deleted.");

        await guests.DeleteAsync(guest);
        return new ApiResponse<string>(HttpStatusCode.OK, "Guest deleted.");
    }

    public async Task<ApiResponse<GuestStatisticsDto>> GetStatisticsAsync(int id)
    {
        var guest = await guests.GetByIdAsync(id);
        if (guest == null)
            return new ApiResponse<GuestStatisticsDto>(HttpStatusCode.NotFound, $"Guest with id {id} not found.");

        var stays = await reservations.GetCheckedOutByGuestAsync(id);
        var stats = new GuestStatisticsDto
        {
            GuestId = guest.Id,
            FullName = guest.FullName,
            StaysCount = stays.Count,
            TotalNights = stays.Sum(ReservationMapper.Nights),
            TotalSpent = stays.Sum(r => r.TotalAmount),
            LastCheckOutDate = stays.Count == 0 ? null : stays.Max(r => r.CheckOutDate)
        };

        return new ApiResponse<GuestStatisticsDto>(HttpStatusCode.OK, "Guest statistics.", stats);
    }
}
