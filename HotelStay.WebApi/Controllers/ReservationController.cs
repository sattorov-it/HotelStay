using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Бронирования: жизненный цикл, услуги, оплаты и отчёты.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reservations")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class ReservationController(IReservationService reservationService) : BaseApiController
{
    private readonly IReservationService service = reservationService;

    /// <summary>Создание бронирования. Сумма считается на сервере. 409, если даты пересекаются с другой бронью номера.</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationDto request) =>
        ToResult(await service.CreateReservationAsync(request));

    /// <summary>Бронирование вместе с услугами.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<ReservationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ReservationDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) => ToResult(await service.GetByIdAsync(id));

    /// <summary>
    /// Смена статуса. Разрешено: Pending → Confirmed/Cancelled, Confirmed → CheckedIn/Cancelled, CheckedIn → CheckedOut.
    /// NoShow выполняется отдельным эндпоинтом.
    /// </summary>
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateReservationStatus(int id, [FromBody] UpdateReservationStatusDto request) =>
        ToResult(await service.UpdateReservationStatusAsync(id, request));

    /// <summary>Добавление услуги в бронирование (только CheckedIn и активная услуга).</summary>
    [HttpPost("{id:int}/services")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddService(int id, [FromBody] AddReservationServiceDto request) =>
        ToResult(await service.AddServiceAsync(id, request));

    /// <summary>Загрузка отеля на дату.</summary>
    [HttpGet("occupancy")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<OccupancyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOccupancy([FromQuery] DateTime date) => ToResult(await service.GetOccupancyAsync(date));

    /// <summary>Выручка за период по бронированиям CheckedOut (только Manager).</summary>
    [HttpGet("revenue")]
    [Authorize(Roles = Roles.Manager)]
    [ProducesResponseType(typeof(ApiResponse<RevenueDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRevenue([FromQuery] DateTime from, [FromQuery] DateTime to) =>
        ToResult(await service.GetRevenueAsync(from, to));

    /// <summary>
    /// Поиск бронирований с пагинацией (PageSize не больше 50). Период dateFrom–dateTo выбирает брони,
    /// у которых проживание пересекается с этим периодом.
    /// </summary>
    [HttpGet("search")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<ReservationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] ReservationFilterDto filter) => ToResult(await service.SearchAsync(filter));

    /// <summary>Ожидаемые заезды на дату (Pending и Confirmed), по номеру комнаты.</summary>
    [HttpGet("arrivals")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetArrivals([FromQuery] DateTime date) => ToResult(await service.GetArrivalsAsync(date));

    /// <summary>Ожидаемые выезды на дату (CheckedIn), по номеру комнаты.</summary>
    [HttpGet("departures")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDepartures([FromQuery] DateTime date) => ToResult(await service.GetDeparturesAsync(date));

    /// <summary>Счёт за проживание с разбивкой по услугам (CheckedIn и CheckedOut).</summary>
    [HttpGet("{id:int}/invoice")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvoice(int id) => ToResult(await service.GetInvoiceAsync(id));

    /// <summary>Изменение дат заезда и выезда. Сумма пересчитывается, пересечения проверяются без учёта самой брони.</summary>
    [HttpPut("{id:int}/dates")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeDates(int id, [FromBody] ChangeReservationDatesDto request) =>
        ToResult(await service.ChangeDatesAsync(id, request));

    /// <summary>Переселение в другой номер (Pending и Confirmed). Цена за ночь берётся из типа нового номера.</summary>
    [HttpPut("{id:int}/room")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeRoom(int id, [FromBody] ChangeReservationRoomDto request) =>
        ToResult(await service.ChangeRoomAsync(id, request));

    /// <summary>Удаление услуги из бронирования с пересчётом суммы (только CheckedIn).</summary>
    [HttpDelete("{id:int}/services/{reservationServiceId:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveService(int id, int reservationServiceId) =>
        ToResult(await service.RemoveServiceAsync(id, reservationServiceId));

    /// <summary>Удаление бронирования со статусом Pending или Cancelled (только Admin).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOnly)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) => ToResult(await service.DeleteAsync(id));

    /// <summary>Предварительный расчёт стоимости без создания брони. Если даты заняты, IsAvailable = false.</summary>
    [HttpPost("calculate")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<PriceCalculationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PriceCalculationDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Calculate([FromBody] CalculatePriceDto request) => ToResult(await service.CalculateAsync(request));

    /// <summary>Гости, проживающие сейчас (CheckedIn).</summary>
    [HttpGet("current")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrent() => ToResult(await service.GetCurrentAsync());

    /// <summary>Изменение количества услуги с пересчётом суммы (только CheckedIn).</summary>
    [HttpPut("{id:int}/services/{reservationServiceId:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateServiceQuantity(int id, int reservationServiceId, [FromBody] UpdateServiceQuantityDto request) =>
        ToResult(await service.UpdateServiceQuantityAsync(id, reservationServiceId, request));

    /// <summary>Выручка за период по типам номеров, только стоимость проживания (только Manager).</summary>
    [HttpGet("revenue/room-types")]
    [Authorize(Roles = Roles.Manager)]
    [ProducesResponseType(typeof(ApiResponse<List<RoomTypeRevenueDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRevenueByRoomType([FromQuery] DateTime from, [FromQuery] DateTime to) =>
        ToResult(await service.GetRevenueByRoomTypeAsync(from, to));

    /// <summary>Отметка о неявке: только Confirmed, у которой дата заезда раньше сегодняшней.</summary>
    [HttpPut("{id:int}/no-show")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkNoShow(int id) => ToResult(await service.MarkNoShowAsync(id));

    /// <summary>Внесение оплаты (Confirmed и CheckedIn). Сумма строго равна долгу, способ Cash или Card.</summary>
    [HttpPost("{id:int}/payments")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddPayment(int id, [FromBody] AddPaymentDto request) => ToResult(await service.AddPaymentAsync(id, request));

    // Гость платит сам через api/v1/my/reservations/{id}/payments (та же проверка: сумма равна долгу).

    /// <summary>Оплаты по бронированию.</summary>
    [HttpGet("{id:int}/payments")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentDto>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayments(int id) => ToResult(await service.GetPaymentsAsync(id));

    /// <summary>Бронирования с неоплаченным остатком, по убыванию долга.</summary>
    [HttpGet("debtors")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<DebtorDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDebtors() => ToResult(await service.GetDebtorsAsync());

    /// <summary>История статусов брони.</summary>
    [HttpGet("{id:int}/history")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<StatusHistoryDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<StatusHistoryDto>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHistory(int id) => ToResult(await service.GetHistoryAsync(id));
}
