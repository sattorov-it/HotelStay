namespace WebApi.BackgroundTasks;

public class StartupLoggerService(ILogger<StartupLoggerService> logger) : IHostedService
{
    private readonly ILogger<StartupLoggerService> _logger = logger;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Application started {Time}", DateTime.Now);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Application is stopping {Time}", DateTime.Now);
        return Task.CompletedTask;
    }
}
