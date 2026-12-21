using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Отзывы гостей: список и средние оценки (для сотрудников). Свой отзыв гость оставляет через api/v1/my.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reviews")]
public class ReviewController(IExtraService extraService) : BaseApiController
{
    private readonly IExtraService service = extraService;

    /// <summary>Все отзывы, новые сверху.</summary>
    [HttpGet]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<List<ReviewDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => ToResult(await service.GetReviewsAsync());

    /// <summary>Средняя оценка отеля, средние оценки номеров и последние отзывы.</summary>
    [HttpGet("summary")]
    [Authorize(Roles = Roles.Staff)]
    [ProducesResponseType(typeof(ApiResponse<ReviewSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary() => ToResult(await service.GetReviewSummaryAsync());
}
