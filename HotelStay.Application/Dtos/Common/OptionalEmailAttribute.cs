using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

/// <summary>Email необязателен: null и пустая строка допустимы, иначе проверяется формат.</summary>
[AttributeUsage(AttributeTargets.Property)]
public class OptionalEmailAttribute : ValidationAttribute
{
    private static readonly EmailAddressAttribute Email = new();

    public override bool IsValid(object? value) =>
        value is null || (value is string s && (string.IsNullOrWhiteSpace(s) || Email.IsValid(s)));

    public override string FormatErrorMessage(string name) => $"The {name} field is not a valid e-mail address.";
}
