using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Каталог номеров для всех: токен не нужен.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public")]
public class PublicController(IExtraService extraService) : BaseApiController
{
    private readonly IExtraService service = extraService;

    /// <summary>Типы номеров с ценой, вместимостью и количеством номеров.</summary>
    [HttpGet("room-types")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<PublicRoomTypeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoomTypes() => ToResult(await service.GetPublicRoomTypesAsync());
}
