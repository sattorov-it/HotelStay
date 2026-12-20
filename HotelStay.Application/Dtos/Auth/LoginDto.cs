using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class LoginDto
{
    /// <summary>Телефон (для всех: гость, Admin, Manager, Housekeeper).</summary>
    [Required]
    public string Login { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
