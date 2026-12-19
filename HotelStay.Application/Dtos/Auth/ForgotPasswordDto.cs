using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class ForgotPasswordDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}
