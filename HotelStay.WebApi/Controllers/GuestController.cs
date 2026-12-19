using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Гости отеля.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/guests")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class GuestController(IGuestService guestService) : BaseApiController
{
    private readonly IGuestService service = guestService;

    /// <summary>Гость по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<GuestDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GuestDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) => ToResult(await service.GetByIdAsync(id));

    /// <summary>Регистрация гостя. 400, если телефон уже занят.</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateGuestDto request) => ToResult(await service.CreateAsync(request));

    /// <summary>Обновление данных гостя.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGuestDto request) => ToResult(await service.UpdateAsync(id, request));

    /// <summary>История бронирований гостя.</summary>
    [HttpGet("{id:int}/reservations")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<ReservationDto>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGuestReservations(int id) => ToResult(await service.GetGuestReservationsAsync(id));

    /// <summary>Поиск гостей по части имени и телефона с пагинацией (PageSize не больше 50).</summary>
    [HttpGet("search")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<GuestDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] GuestFilterDto filter) => ToResult(await service.SearchAsync(filter));

    /// <summary>Удаление гостя, у которого нет бронирований.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOnly)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) => ToResult(await service.DeleteAsync(id));

    /// <summary>Статистика гостя: визиты, ночи, траты (по бронированиям CheckedOut).</summary>
    [HttpGet("{id:int}/statistics")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<GuestStatisticsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GuestStatisticsDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatistics(int id) => ToResult(await service.GetStatisticsAsync(id));
}
