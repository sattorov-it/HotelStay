namespace Domain.Constants;

public static class ReservationStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string CheckedIn = "CheckedIn";
    public const string CheckedOut = "CheckedOut";
    public const string Cancelled = "Cancelled";
    public const string NoShow = "NoShow";

    public static readonly string[] All = { Pending, Confirmed, CheckedIn, CheckedOut, Cancelled, NoShow };

    /// <summary>Бронирования, которые занимают номер (Pending, Confirmed, CheckedIn).</summary>
    public static readonly string[] Active = { Pending, Confirmed, CheckedIn };

    /// <summary>Бронирования, которые не учитываются при проверке пересечения дат.</summary>
    public static readonly string[] NotBlocking = { Cancelled, CheckedOut, NoShow };

    /// <summary>Приводит строку к каноническому статусу (без учёта регистра) или возвращает null.</summary>
    public static string? Normalize(string? status) =>
        All.FirstOrDefault(s => s.Equals(status?.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>Разрешённые переходы через эндпоинт смены статуса. NoShow выполняется отдельным эндпоинтом.</summary>
    public static bool CanTransition(string from, string to) => (from, to) switch
    {
        (Pending, Confirmed) => true,
        (Pending, Cancelled) => true,
        (Confirmed, CheckedIn) => true,
        (Confirmed, Cancelled) => true,
        (CheckedIn, CheckedOut) => true,
        _ => false
    };
}
