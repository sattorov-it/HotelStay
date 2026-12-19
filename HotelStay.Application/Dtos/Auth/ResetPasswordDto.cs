using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class ResetPasswordDto
{
    [Required]
    public string UserId { get; set; } = null!;

    [Required]
    public string Token { get; set; } = null!;

    [Required]
    public string NewPassword { get; set; } = null!;
}
