using System.Diagnostics;
using System.Net;
using Application.Responses;

namespace WebApi.Middlewares;

/// <summary>Логирует метод, путь, код ответа и время выполнения каждого запроса. Необработанные исключения пишет как Error.</summary>
public class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<RequestLoggingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
            stopwatch.Stop();

            _logger.LogInformation("HTTP {Method} {Path} -> {StatusCode} in {Elapsed} ms",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(ex, "HTTP {Method} {Path} -> unhandled exception in {Elapsed} ms",
                context.Request.Method, context.Request.Path, stopwatch.ElapsedMilliseconds);

            if (!context.Response.HasStarted)
            {
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(
                    new ApiResponse<string>(HttpStatusCode.InternalServerError, "Internal server error."));
            }
        }
    }
}
