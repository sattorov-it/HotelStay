namespace Infrastructure.Data;

internal static class SqlLike
{
    /// <summary>Шаблон «содержит» для ILIKE с экранированием служебных символов.</summary>
    public static string Contains(string value)
    {
        var escaped = value.Trim()
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return $"%{escaped}%";
    }
}
