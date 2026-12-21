using Application.Interfaces.Services;
using Quartz;

namespace WebApi.BackgroundTasks;

/// <summary>Каждый день в 09:00 (Asia/Dushanbe) создаёт гостям напоминание о заезде завтра.</summary>
[DisallowConcurrentExecution]
public class ReminderJob(IExtraService extraService, ILogger<ReminderJob> logger) : IJob
{
    private readonly IExtraService _extras = extraService;
    private readonly ILogger<ReminderJob> _logger = logger;

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            await _extras.CreateCheckInRemindersAsync();
            _logger.LogInformation("Check-in reminders were created.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create check-in reminders.");
        }
    }
}
