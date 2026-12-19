using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Дополнительные услуги отеля.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/services")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class ServiceController(IServiceService serviceService) : BaseApiController
{
    private readonly IServiceService service = serviceService;

    /// <summary>Список услуг.</summary>
    [HttpGet]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ServiceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => ToResult(await service.GetAllAsync());

    /// <summary>Добавление услуги.</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateServiceDto request) => ToResult(await service.CreateAsync(request));

    /// <summary>Обновление услуги.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateServiceDto request) => ToResult(await service.UpdateAsync(id, request));

    /// <summary>Услуга по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<ServiceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ServiceDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) => ToResult(await service.GetByIdAsync(id));

    /// <summary>Самые заказываемые услуги за период (по записям, созданным в этом периоде).</summary>
    [HttpGet("popular")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ServicePopularityDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPopular([FromQuery] DateTime from, [FromQuery] DateTime to) =>
        ToResult(await service.GetPopularAsync(from, to));

    /// <summary>Удаление услуги, которую ещё ни разу не заказывали.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOnly)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) => ToResult(await service.DeleteAsync(id));
}
