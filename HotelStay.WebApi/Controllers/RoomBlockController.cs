using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Блокировка номеров на даты (ремонт, закрытие).</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/room-blocks")]
[Authorize(Roles = Roles.Staff)]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class RoomBlockController(IExtraService extraService) : BaseApiController
{
    private readonly IExtraService service = extraService;

    /// <summary>Список блокировок.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<RoomBlockDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => ToResult(await service.GetBlocksAsync());

    /// <summary>Заблокировать номер на период. 409, если в этот период есть брони.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateRoomBlockDto request) => ToResult(await service.CreateBlockAsync(request));

    /// <summary>Снять блокировку.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) => ToResult(await service.DeleteBlockAsync(id));
}
