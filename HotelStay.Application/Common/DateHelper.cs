namespace Application.Common;

public static class DateHelper
{
    private static readonly TimeZoneInfo Zone = FindZone();

    /// <summary>Сегодняшняя дата по времени Asia/Dushanbe (UTC+5).</summary>
    public static DateTime Today => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone).Date;

    private static TimeZoneInfo FindZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Dushanbe");
        }
        catch (Exception)
        {
            return TimeZoneInfo.CreateCustomTimeZone("Asia/Dushanbe", TimeSpan.FromHours(5), "Dushanbe", "Dushanbe");
        }
    }
}
