using System.Net;
using System.Security.Claims;
using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Кабинет гостя: свои брони, заявка на бронь, отмена и заказ услуг.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/my")]
[Authorize(Roles = Roles.Guest)]
public class MyController(
    IGuestService guestService,
    IReservationService reservationService,
    IServiceService serviceService,
    IExtraService extraService,
    UserManager<AppUser> userManager) : BaseApiController
{
    // Находим карточку гостя по телефону (телефон = логин). Если её нет, создаём.
    private async Task<int?> GetMyGuestIdAsync(bool createIfMissing)
    {
        var phone = User.Identity?.Name ?? "";

        var found = await guestService.SearchAsync(new GuestFilterDto { Phone = phone, PageSize = 50 });
        var mine = found.Data?.Items.FirstOrDefault(g => g.Phone == phone);
        if (mine != null)
            return mine.Id;

        if (!createIfMissing)
            return null;

        var user = await userManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "");
        var created = await guestService.CreateAsync(new CreateGuestDto
        {
            FullName = user?.FullName ?? phone,
            Phone = phone,
            PassportNumber = "-" // паспорт сотрудник заполнит при заселении
        });
        return created.StatusCode == HttpStatusCode.OK ? int.Parse(created.Data!) : null;
    }

    private async Task<bool> IsMyReservationAsync(int reservationId)
    {
        var guestId = await GetMyGuestIdAsync(false);
        if (guestId == null)
            return false;

        var mine = await guestService.GetGuestReservationsAsync(guestId.Value);
        return mine.Data != null && mine.Data.Any(r => r.Id == reservationId);
    }

    private IActionResult NotYours(int id) =>
        ToResult(new ApiResponse<string>(HttpStatusCode.NotFound, $"Reservation with id {id} not found."));

    /// <summary>Активные услуги отеля.</summary>
    [HttpGet("services")]
    [ProducesResponseType(typeof(ApiResponse<List<ServiceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServices()
    {
        var all = await serviceService.GetAllAsync();
        if (all.Data != null)
            all.Data = all.Data.Where(s => s.IsActive).ToList();
        return ToResult(all);
    }

    /// <summary>Расчёт цены брони.</summary>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(ApiResponse<PriceCalculationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Calculate([FromBody] CalculatePriceDto request) =>
        ToResult(await reservationService.CalculateAsync(request));

    /// <summary>Мои брони.</summary>
    [HttpGet("reservations")]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyReservations()
    {
        var guestId = await GetMyGuestIdAsync(false);
        if (guestId == null)
            return ToResult(new ApiResponse<List<ReservationDto>>(HttpStatusCode.OK, "Guest reservations.", new List<ReservationDto>()));

        return ToResult(await guestService.GetGuestReservationsAsync(guestId.Value));
    }

    /// <summary>Заявка на бронь. Бронь создаётся со статусом Pending, сотрудник её подтверждает.</summary>
    [HttpPost("reservations")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateMyReservation([FromBody] GuestBookingDto request)
    {
        var guestId = await GetMyGuestIdAsync(true);
        if (guestId == null)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, "Invalid request."));

        return ToResult(await reservationService.CreateReservationAsync(new CreateReservationDto
        {
            RoomId = request.RoomId,
            GuestId = guestId.Value,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            GuestsCount = request.GuestsCount
        }));
    }

    /// <summary>Отмена своей брони (пока она Pending или Confirmed).</summary>
    [HttpPut("reservations/{id:int}/cancel")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CancelMyReservation(int id)
    {
        if (!await IsMyReservationAsync(id))
            return NotYours(id);

        return ToResult(await reservationService.UpdateReservationStatusAsync(id,
            new UpdateReservationStatusDto { Status = "Cancelled" }));
    }

    /// <summary>Счёт по своей брони: сколько оплачено и какой долг (когда гость заселён).</summary>
    [HttpGet("reservations/{id:int}/invoice")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyInvoice(int id)
    {
        if (!await IsMyReservationAsync(id))
            return NotYours(id);

        return ToResult(await reservationService.GetInvoiceAsync(id));
    }

    /// <summary>Оплата своей брони. Платит только заселённый гость, сумма строго равна долгу.</summary>
    [HttpPost("reservations/{id:int}/payments")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> PayMyReservation(int id, [FromBody] AddPaymentDto request)
    {
        if (!await IsMyReservationAsync(id))
            return NotYours(id);

        var reservation = await reservationService.GetByIdAsync(id);
        if (reservation.Data == null || reservation.Data.Status != "CheckedIn")
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest,
                "Payments are accepted only for CheckedIn reservations."));

        return ToResult(await reservationService.AddPaymentAsync(id, request));
    }

    /// <summary>Заказ услуги в своей брони (только когда гость уже заселён).</summary>
    [HttpPost("reservations/{id:int}/services")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddMyService(int id, [FromBody] AddReservationServiceDto request)
    {
        if (!await IsMyReservationAsync(id))
            return NotYours(id);

        return ToResult(await reservationService.AddServiceAsync(id, request));
    }

    /// <summary>Оставить отзыв о проживании: оценка 1-5 и комментарий, только после выезда.</summary>
    [HttpPost("reservations/{id:int}/review")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddMyReview(int id, [FromBody] CreateReviewDto request)
    {
        var guestId = await GetMyGuestIdAsync(false);
        if (guestId == null || !await IsMyReservationAsync(id))
            return NotYours(id);

        return ToResult(await extraService.CreateReviewAsync(guestId.Value, id, request));
    }

    /// <summary>Мои отзывы.</summary>
    [HttpGet("reviews")]
    [ProducesResponseType(typeof(ApiResponse<List<ReviewDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyReviews()
    {
        var guestId = await GetMyGuestIdAsync(false);
        if (guestId == null)
            return ToResult(new ApiResponse<List<ReviewDto>>(HttpStatusCode.OK, "My reviews.", new List<ReviewDto>()));

        return ToResult(await extraService.GetMyReviewsAsync(guestId.Value));
    }

    /// <summary>Мои уведомления (последние 30).</summary>
    [HttpGet("notifications")]
    [ProducesResponseType(typeof(ApiResponse<List<NotificationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyNotifications()
    {
        var guestId = await GetMyGuestIdAsync(false);
        if (guestId == null)
            return ToResult(new ApiResponse<List<NotificationDto>>(HttpStatusCode.OK, "Notifications.", new List<NotificationDto>()));

        return ToResult(await extraService.GetNotificationsAsync(guestId.Value));
    }

    /// <summary>Отметить все мои уведомления прочитанными.</summary>
    [HttpPut("notifications/read")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReadMyNotifications()
    {
        var guestId = await GetMyGuestIdAsync(false);
        if (guestId == null)
            return ToResult(new ApiResponse<string>(HttpStatusCode.OK, "Notifications marked as read."));

        return ToResult(await extraService.MarkNotificationsReadAsync(guestId.Value));
    }
}
