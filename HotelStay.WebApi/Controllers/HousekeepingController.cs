using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Журнал уборки и заявки на обслуживание номеров. Доступно сотрудникам и горничной.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/housekeeping")]
[Authorize(Roles = Roles.StaffAndHousekeeper)]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class HousekeepingController(IExtraService extraService) : BaseApiController
{
    private readonly IExtraService service = extraService;

    /// <summary>Журнал уборки: кто и когда убрал номер (последние 50).</summary>
    [HttpGet("cleaning-log")]
    [ProducesResponseType(typeof(ApiResponse<List<CleaningLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCleaningLog() => ToResult(await service.GetCleaningLogAsync());

    /// <summary>Заявки на обслуживание: сначала невыполненные.</summary>
    [HttpGet("maintenance")]
    [ProducesResponseType(typeof(ApiResponse<List<MaintenanceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMaintenance() => ToResult(await service.GetMaintenanceAsync());

    /// <summary>Создать заявку (сломан кран, не работает кондиционер).</summary>
    [HttpPost("maintenance")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateMaintenance([FromBody] CreateMaintenanceDto request) =>
        ToResult(await service.CreateMaintenanceAsync(request));

    /// <summary>Сменить статус заявки: New, InProgress или Done.</summary>
    [HttpPut("maintenance/{id:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMaintenanceStatus(int id, [FromBody] UpdateMaintenanceStatusDto request) =>
        ToResult(await service.UpdateMaintenanceStatusAsync(id, request));
}
