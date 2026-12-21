using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Номера, типы номеров и уборка.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rooms")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class RoomController(IRoomService roomService) : BaseApiController
{
    private readonly IRoomService service = roomService;

    /// <summary>Список всех номеров. Доступен и горничной (для заявок на обслуживание).</summary>
    [HttpGet]
    [Authorize(Roles = Roles.StaffAndHousekeeper)]
    [ProducesResponseType(typeof(ApiResponse<List<RoomDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => ToResult(await service.GetAllAsync());

    /// <summary>Номер по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<RoomDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<RoomDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) => ToResult(await service.GetByIdAsync(id));

    /// <summary>Добавление номера. 400, если номер комнаты уже занят.</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateRoomDto request) => ToResult(await service.CreateAsync(request));

    /// <summary>Обновление номера. Номер с активными бронированиями отключить нельзя.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomDto request) => ToResult(await service.UpdateAsync(id, request));

    /// <summary>Список типов номеров. Доступен и гостю.</summary>
    [HttpGet("types")]
    [Authorize(Roles = Roles.StaffAndGuest)]
    [ProducesResponseType(typeof(ApiResponse<List<RoomTypeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoomTypes() => ToResult(await service.GetRoomTypesAsync());

    /// <summary>Свободные номера на период с нужной вместимостью. Доступно и гостю.</summary>
    /// <param name="checkIn">Дата заезда.</param>
    /// <param name="checkOut">Дата выезда.</param>
    /// <param name="guestsCount">Количество гостей.</param>
    [HttpGet("available")]
    [Authorize(Roles = Roles.StaffAndGuest)]
    [ProducesResponseType(typeof(ApiResponse<List<RoomDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAvailable([FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut, [FromQuery] int guestsCount) =>
        ToResult(await service.GetAvailableRoomsAsync(checkIn, checkOut, guestsCount));

    /// <summary>Поиск номеров по этажу, типу, цене и активности с пагинацией (PageSize не больше 50).</summary>
    [HttpGet("search")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<RoomDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] RoomFilterDto filter) => ToResult(await service.SearchAsync(filter));

    /// <summary>Бронирования номера за период (календарь номера), включая отменённые.</summary>
    [HttpGet("{id:int}/reservations")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRoomReservations(int id, [FromQuery] DateTime from, [FromQuery] DateTime to) =>
        ToResult(await service.GetRoomReservationsAsync(id, from, to));

    /// <summary>Удаление номера, у которого никогда не было бронирований.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOnly)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) => ToResult(await service.DeleteAsync(id));

    /// <summary>Состояние всех номеров на дату (шахматка): Disabled, Occupied, Reserved, Free.</summary>
    [HttpGet("statuses")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<RoomStatusDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatuses([FromQuery] DateTime date) => ToResult(await service.GetStatusesAsync(date));

    /// <summary>Изменение типа номера и его цены (только Admin). Новая цена не влияет на созданные брони.</summary>
    [HttpPut("types/{id:int}")]
    [Authorize(Roles = Roles.AdminOnly)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRoomType(int id, [FromBody] UpdateRoomTypeDto request) =>
        ToResult(await service.UpdateRoomTypeAsync(id, request));

    /// <summary>Отметка «убран / требует уборки». Доступна горничной.</summary>
    [HttpPut("{id:int}/cleaning")]
    [Authorize(Roles = Roles.StaffAndHousekeeper)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetCleaningStatus(int id, [FromBody] SetCleaningStatusDto request) =>
        ToResult(await service.SetCleaningStatusAsync(id, request));

    /// <summary>Номера, требующие уборки. Доступно горничной.</summary>
    [HttpGet("cleaning")]
    [Authorize(Roles = Roles.StaffAndHousekeeper)]
    [ProducesResponseType(typeof(ApiResponse<List<RoomDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoomsForCleaning() => ToResult(await service.GetRoomsForCleaningAsync());
}
