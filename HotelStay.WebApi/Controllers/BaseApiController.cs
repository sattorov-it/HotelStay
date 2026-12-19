using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>
/// Базовый контроллер: все эндпоинты требуют токен, а HTTP-статус берётся из ApiResponse.
/// Роли задаются на каждом действии через [Authorize(Roles = ...)].
/// </summary>
[ApiController]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult ToResult<T>(ApiResponse<T> response) =>
        StatusCode((int)response.StatusCode, response);
}
