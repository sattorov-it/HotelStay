namespace Domain.Constants;

public static class MaintenanceStatus
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Done = "Done";

    public static readonly string[] All = { New, InProgress, Done };

    public static string? Normalize(string? status) =>
        All.FirstOrDefault(s => s.Equals(status?.Trim(), StringComparison.OrdinalIgnoreCase));
}
