using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class LoginDto
{
    /// <summary>Телефон (для гостя) или email (для сотрудника).</summary>
    [Required]
    public string Login { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
