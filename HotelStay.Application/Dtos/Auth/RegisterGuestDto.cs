using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class RegisterGuestDto
{
    [Required]
    [MaxLength(255)]
    public string FullName { get; set; } = null!;

    /// <summary>Номер телефона. Можно с + и пробелами, хранятся только цифры (от 9 до 15).</summary>
    [Required]
    [MaxLength(30)]
    public string Phone { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
