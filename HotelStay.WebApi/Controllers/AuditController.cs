using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Журнал действий: кто подтвердил бронь, принял оплату, изменил цену.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/audit")]
public class AuditController(IExtraService extraService) : BaseApiController
{
    private readonly IExtraService service = extraService;

    /// <summary>Последние 100 действий, новые сверху.</summary>
    [HttpGet]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<AuditLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => ToResult(await service.GetAuditAsync());
}
