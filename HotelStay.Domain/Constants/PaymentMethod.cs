namespace Domain.Constants;

public static class PaymentMethod
{
    public const string Cash = "Cash";
    public const string Card = "Card";

    public static readonly string[] All = { Cash, Card };

    public static string? Normalize(string? method) =>
        All.FirstOrDefault(m => m.Equals(method?.Trim(), StringComparison.OrdinalIgnoreCase));
}
