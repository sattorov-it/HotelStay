using Application.Common;
using Application.Interfaces.Services;
using Quartz;

namespace WebApi.BackgroundTasks;

/// <summary>Каждый день в 02:00 (Asia/Dushanbe) отправляет администратору загрузку отеля и выручку за вчера.</summary>
[DisallowConcurrentExecution]
public class ReportJob(
    IReservationService reservationService,
    IEmailSender emailSender,
    IConfiguration config,
    ILogger<ReportJob> logger) : IJob
{
    private readonly IReservationService _reservations = reservationService;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly IConfiguration _config = config;
    private readonly ILogger<ReportJob> _logger = logger;

    public async Task Execute(IJobExecutionContext context)
    {
        var yesterday = DateHelper.Today.AddDays(-1);

        var occupancy = await _reservations.GetOccupancyAsync(yesterday);
        var revenue = await _reservations.GetRevenueAsync(yesterday, yesterday);

        var o = occupancy.Data!;
        var r = revenue.Data!;

        var body =
            $"<h3>HotelStay: report for {yesterday:yyyy-MM-dd}</h3>" +
            $"<p>Occupancy: {o.OccupiedRooms} of {o.TotalRooms} rooms ({o.OccupancyPercent}%)</p>" +
            $"<p>Check-outs: {r.TotalReservations}</p>" +
            $"<p>Rooms revenue: {r.RoomsRevenue:0.00}<br/>" +
            $"Services revenue: {r.ServicesRevenue:0.00}<br/>" +
            $"<b>Total revenue: {r.TotalRevenue:0.00}</b></p>";

        var to = _config["Admin:Email"];
        if (string.IsNullOrWhiteSpace(to))
        {
            _logger.LogWarning("Daily report was not sent: Admin:Email is not configured.");
            return;
        }

        try
        {
            await _emailSender.SendEmailAsync(to, $"HotelStay daily report {yesterday:yyyy-MM-dd}", body);
            _logger.LogInformation("Daily report for {Date} was sent to the administrator.", yesterday);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send the daily report.");
        }
    }
}
